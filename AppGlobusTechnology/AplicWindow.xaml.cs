using AppGlobusTechnology.Models;
using Azure.Core;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace AppGlobusTechnology
{
    /// <summary>
    /// Логика взаимодействия для AplicWindow.xaml
    /// </summary>
    public partial class AplicWindow : Window
    {
        private ObservableCollection<Aplic> _aplic = new ObservableCollection<Aplic>();
        private bool _isManager = false;
        public AplicWindow()
        {
            InitializeComponent();
            Loaded += AplicWindow_Loaded;
        }
        private void AplicWindow_Loaded(object sender, RoutedEventArgs e)
        {
            // Определяем роль пользователя
            if (App.CurrentUser?.Role == "Менеджер")
            {
                _isManager = true;
                btnAddRequest.Visibility = Visibility.Collapsed;
                btnDeleteRequest.Visibility = Visibility.Collapsed;
                Title = "Просмотр заявок (Менеджер)";
            }
            else if (App.CurrentUser?.Role == "Администратор")
            {
                _isManager = false;
                Title = "Управление заявками (Администратор)";
            }

            LoadAplic();
        }
        private void LoadAplic()
        {
            try
            {
                _aplic.Clear();

                using (SqlConnection conn = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    conn.Open();

                    string query = @"
                SELECT 
                    a.[Код заявки],
                    a.[Код услуги],
                    a.[Код клиента],
                    a.[Дата заявки],
                    a.[Статус заявки],
                    a.[Количество требуемых специалистов],
                    a.[Комментарий]
                FROM Aplic a
                ORDER BY a.[Дата заявки] DESC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var request = new Aplic
                            {
                                IdAplic = GetIntSafe(reader, "Код заявки"),
                                IdServ = GetIntSafe(reader, "Код услуги"),
                                IdClient = GetIntSafe(reader, "Код клиента"),
                                DateAplic = GetDateTimeSafe(reader, "Дата заявки"),
                                Status = GetStringSafe(reader, "Статус заявки"),
                                CountPeople = GetIntSafe(reader, "Количество требуемых специалистов"),
                                Comment = GetStringOrNullSafe(reader, "Комментарий")
                            };

                            

        _aplic.Add(request);
                        }
                    }
                }

                dgAplic.ItemsSource = _aplic;
                txtStatus.Text = $"Загружено {_aplic.Count} заявок";
                txtAplicCount.Text = $"Заявок: {_aplic.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки заявок: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        // Вспомогательные методы для безопасного чтения
        private int GetIntSafe(SqlDataReader reader, string columnName)
        {
            try
            {
                int ordinal = reader.GetOrdinal(columnName);
                return reader.IsDBNull(ordinal) ? 0 : reader.GetInt32(ordinal);
            }
            catch
            {
                return 0;
            }
        }

        private string GetStringSafe(SqlDataReader reader, string columnName)
        {
            try
            {
                int ordinal = reader.GetOrdinal(columnName);
                return reader.IsDBNull(ordinal) ? string.Empty : reader.GetString(ordinal);
            }
            catch
            {
                return string.Empty;
            }
        }

        private DateTime GetDateTimeSafe(SqlDataReader reader, string columnName)
        {
            try
            {
                int ordinal = reader.GetOrdinal(columnName);
                return reader.IsDBNull(ordinal) ? DateTime.MinValue : reader.GetDateTime(ordinal);
            }
            catch
            {
                return DateTime.MinValue;
            }
        }

        private decimal GetDecimalSafe(SqlDataReader reader, string columnName)
        {
            try
            {
                int ordinal = reader.GetOrdinal(columnName);
                return reader.IsDBNull(ordinal) ? 0 : reader.GetDecimal(ordinal);
            }
            catch
            {
                return 0;
            }
        }

        private string? GetStringOrNullSafe(SqlDataReader reader, string columnName)
        {
            try
            {
                int ordinal = reader.GetOrdinal(columnName);
                return reader.IsDBNull(ordinal) ? null : reader.GetString(ordinal);
            }
            catch
            {
                return null;
            }
        }

        private void DgRequests_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            bool hasSelection = dgAplic.SelectedItem != null;
            btnEditRequest.IsEnabled = hasSelection;

            // Администратор может удалять, менеджер - нет
            if (!_isManager)
            {
                btnDeleteRequest.IsEnabled = hasSelection;
            }
        }

        private void BtnAddRequest_Click(object sender, RoutedEventArgs e)
        {
            // Окно для добавления новой заявки
            var editWindow = new EditAplicWindow();
            if (editWindow.ShowDialog() == true)
            {
                LoadAplic();
            }
        }
        //private void BtnCheckData_Click(object sender, RoutedEventArgs e)
        //{
        //    try
        //    {
        //        using (SqlConnection conn = new SqlConnection(DatabaseHelper.ConnectionString))
        //        {
        //            conn.Open();

        //            string query = @"
        //        SELECT TOP 5
        //            a.[Код заявки],
        //            a.[Количество человек],
        //            a.[Общая стоимость (руб.)],
        //            t.[Стоимость (руб.)] as ЦенаЗаЧеловека,
        //            a.[Количество человек] * t.[Стоимость (руб.)] as ДолжноБыть
        //        FROM Aplic a
        //        LEFT JOIN Tours t ON a.[Код тура] = t.[Код тура]
        //        ORDER BY a.[Код заявки] DESC";

        //            using (SqlCommand cmd = new SqlCommand(query, conn))
        //            using (SqlDataReader reader = cmd.ExecuteReader())
        //            {
        //                string info = "Проверка данных (последние 5 заявок):\n\n";

        //                while (reader.Read())
        //                {
        //                    int requestId = reader.GetInt32(0);
        //                    int peopleCount = reader.GetInt32(1);
        //                    decimal currentPrice = reader.GetDecimal(2);
        //                    decimal pricePerPerson = reader.GetDecimal(3);
        //                    decimal shouldBe = reader.GetDecimal(4);

        //                    info += $"Заявка #{requestId}:\n";
        //                    info += $"  Людей: {peopleCount}\n";
        //                    info += $"  Цена за чел: {pricePerPerson:N0} руб.\n";
        //                    info += $"  Текущая стоимость: {currentPrice:N0} руб.\n";
        //                    info += $"  Должно быть: {shouldBe:N0} руб.\n";
        //                    info += $"  Совпадение: {(currentPrice == shouldBe ? "✅" : "❌")}\n\n";
        //                }

        //                MessageBox.Show(info, "Проверка данных",
        //                    MessageBoxButton.OK, MessageBoxImage.Information);
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show($"Ошибка проверки: {ex.Message}", "Ошибка",
        //            MessageBoxButton.OK, MessageBoxImage.Error);
        //    }
        //}
        private void BtnEditRequest_Click(object sender, RoutedEventArgs e)
        {
            if (dgAplic.SelectedItem is Aplic selectedAplic)
            {
                // Окно редактирования заявки
                var editAplicWindow = new EditAplicWindow(selectedAplic, _isManager);
                if (editAplicWindow.ShowDialog() == true)
                {
                    LoadAplic();
                }
            }
        }

        private void BtnDeleteRequest_Click(object sender, RoutedEventArgs e)
        {
            if (dgAplic.SelectedItem is Aplic selectedAplic)
            {
                var result = MessageBox.Show(
                    $"Вы уверены, что хотите удалить заявку #{selectedAplic.IdAplic}?\n",
                    "Подтверждение удаления",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    DeleteRequest(selectedAplic.IdAplic);
                }
            }
        }

        private void DeleteRequest(int requestId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    conn.Open();
                    string query = "DELETE FROM Aplic WHERE [Код заявки] = @id";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", requestId);
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Заявка успешно удалена", "Успех",
                                MessageBoxButton.OK, MessageBoxImage.Information);
                            LoadAplic();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления заявки: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadAplic();
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }

        private void DgAplic_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            LoadAplic();
        }
    }
}
