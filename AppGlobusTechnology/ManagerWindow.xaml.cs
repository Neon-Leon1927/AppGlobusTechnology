using AppGlobusTechnology.Models;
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
    /// Логика взаимодействия для ManagerWindow.xaml
    /// </summary>
    public partial class ManagerWindow : Window
    {
        private ObservableCollection<Service> _service = new ObservableCollection<Service>();
        public ManagerWindow()
        {
            InitializeComponent();
            Loaded += ManagerWindow_Loaded;
        }
        private void ManagerWindow_Loaded(object sender, RoutedEventArgs e)
        {
            LoadService();
        }
        private void LoadService()
        {
            try
            {
                _service.Clear();

                using (SqlConnection conn = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    conn.Open();
                    string query = @"
                SELECT 
                    [Код услуги],
                    [Наименование услуги],
                    [Область разработки],
                    [Длительность],
                    [Дата начала],
                    [Стоимость],
                    [Тип команды],
                    [Вместимость],
                    [Свободных слотов],
                    [Имя файла изображения]
                FROM ITServices
                ORDER BY [Дата начала]";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var service = new Service
                            {
                                IdService = reader.GetInt("Код услуги"),
                                Name = reader.GetString("Наименование услуги"),
                                Area = reader.GetString("Область разработки"),
                                Duration = reader.GetInt("Длительность"),
                                StartDate = reader.GetDateTime("Дата начала"),
                                Price = reader.GetDecimal("Стоимость"),
                                CommType = reader.GetString("Тип команды"),
                                TeamCapacity = reader.GetInt("Вместимость"),
                                FreeSlots = reader.GetInt("Свободных слотов"),
                                PhotoFileName = reader.GetStringOrNull("Имя файла изображения")
                            };

                            _service.Add(service);
                        }
                    }
                }

                dgService.ItemsSource = _service;
                txtStatus.Text = $"Загружено {_service.Count} услуг";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки услуг: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void DgService_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            bool hasSelection = dgService.SelectedItem != null;
            btnEditService.IsEnabled = hasSelection;
            btnDeleteService.IsEnabled = hasSelection;
        }

        private void BtnAddService_Click(object sender, RoutedEventArgs e)
        {
            var editWindow = new EditServiceWindow();
            if (editWindow.ShowDialog() == true)
            {
                LoadService();
            }
        }

        private void BtnEditService_Click(object sender, RoutedEventArgs e)
        {
            if (dgService.SelectedItem is Service selectedService)
            {
                var editWindow = new EditServiceWindow(selectedService);
                if (editWindow.ShowDialog() == true)
                {
                    LoadService();
                }
            }
        }

        private void BtnDeleteService_Click(object sender, RoutedEventArgs e)
        {
            if (dgService.SelectedItem is Service selectedService)
            {
                var result = MessageBox.Show(
                    $"Вы уверены, что хотите удалить услугу?\n\"{selectedService.Name}\"",
                    "Подтверждение удаления",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    DeleteService(selectedService.IdService);
                }
            }
        }

        private void DeleteService(int serviceId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    conn.Open();
                    string query = "DELETE FROM ITServices WHERE [Код услуги] = @id";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", serviceId);
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Тур успешно удален", "Успех",
                                MessageBoxButton.OK, MessageBoxImage.Information);
                            LoadService();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления тура: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadService();
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }
    }
}

