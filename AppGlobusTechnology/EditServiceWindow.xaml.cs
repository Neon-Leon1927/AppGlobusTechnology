using AppGlobusTechnology.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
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
    /// Логика взаимодействия для EditServiceWindow.xaml
    /// </summary>
    public partial class EditServiceWindow : Window
    {
        private Service _service;
        private bool _isNew;
        public EditServiceWindow(Service service = null)
        {
            InitializeComponent();
            if (service == null)
            {
                _service = new Service();
                _isNew = true;
                Title = "Добавление новой улуги";
                borderId.Visibility = Visibility.Collapsed;
            }
            else
            {
                _service = service;
                _isNew = false;
                Title = "Редактирование услуги";
                borderId.Visibility = Visibility.Visible;
            }

            LoadServiceData();
        }

        private void LoadServiceData()
        {
            if (!_isNew)
            {
                txtId.Text = _service.IdService.ToString();
            }

            txtName.Text = _service.Name;
            txtArea.Text = _service.Area;
            txtDuration.Text = _service.Duration.ToString();
            dpStartDate.SelectedDate = _service.StartDate > DateTime.MinValue ? _service.StartDate : DateTime.Now;
            txtPrice.Text = _service.Price.ToString("F2");
            txtCommType.Text = _service.CommType;
            txtTeamCapacity.Text = _service.TeamCapacity.ToString();
            txtFreeSlots.Text = _service.FreeSlots.ToString();
            txtPhoto.Text = _service.PhotoFileName ?? "";
        }
        private bool SaveServiceToDatabase()
        {
            try
            {
                using (var conn = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    conn.Open();

                    if (_isNew)
                    {
                        string getMaxIdQuery = "SELECT ISNULL(MAX([Код услуги]), 0) + 1 FROM ITServices";
                        int newId;

                        using (var cmdId = new SqlCommand(getMaxIdQuery, conn))
                        {
                            newId = (int)cmdId.ExecuteScalar();
                        }

                        string query = @"
                    INSERT INTO ITServices (
                        [Код услуги],
                    [Наименование услуги],
                    [Область разработки],
                    [Длительность],
                    [Дата начала],
                    [Стоимость],
                    [Тип команды],
                    [Вместимость команды],
                    [Свободных слотов],
                    [Имя файла изображения]
                    ) VALUES (
                        @id,
                        @name, 
                        @area, 
                        @duration, 
                        @startDate, 
                        @price, 
                        @commType, 
                        @teamCapacity, 
                        @freeSlots, 
                        @photo
                    )";

                        using (var cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@id", newId);
                            AddParameters(cmd);
                            cmd.ExecuteNonQuery();

                            _service.IdService = newId;
                        }

                        MessageBox.Show($"Услуга успешно добавлена (ID: {newId})", "Успех",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        string query = @"
                    UPDATE ITServices SET
                        [Наименование услуги] = @name,
                        [Область разработки] = @area,
                        [Длительность] = @duration,
                        [Дата начала] = @startDate,
                        [Стоимость (руб.)] = @price,
                        [Тип команды] = @commType,
                        [Вместимость команды] = @teamCapacity,
                        [Свободных слотов] = @freeSlots,
                        [Имя файла фото] = @photo
                    WHERE [Код услуги] = @id";

                        using (var cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@id", _service.IdService);
                            AddParameters(cmd);
                            int rowsAffected = cmd.ExecuteNonQuery();

                            if (rowsAffected == 0)
                            {
                                MessageBox.Show("Услуга не найдена в базе данных", "Ошибка",
                                    MessageBoxButton.OK, MessageBoxImage.Error);
                                return false;
                            }
                        }

                        MessageBox.Show("Услуга успешно обновлена", "Успех",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                    }

                    return true;
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Ошибка базы данных: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                _service.Name = txtName.Text.Trim();
                _service.Area = txtArea.Text.Trim();
                _service.Duration = int.Parse(txtDuration.Text);
                _service.StartDate = dpStartDate.SelectedDate.Value;
                _service.Price = decimal.Parse(txtPrice.Text);
                _service.CommType = txtCommType.Text.Trim();
                _service.TeamCapacity = int.Parse(txtTeamCapacity.Text);
                _service.FreeSlots = int.Parse(txtFreeSlots.Text);
                _service.PhotoFileName = string.IsNullOrWhiteSpace(txtPhoto.Text) ? null : txtPhoto.Text.Trim();

                if (SaveServiceToDatabase())
                {
                    DialogResult = true;
                    Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }



        private void AddParameters(SqlCommand cmd)
        {
            cmd.Parameters.AddWithValue("@name", _service.Name);
            cmd.Parameters.AddWithValue("@country", _service.Area);
            cmd.Parameters.AddWithValue("@duration", _service.Duration);
            cmd.Parameters.AddWithValue("@startDate", _service.StartDate);
            cmd.Parameters.AddWithValue("@price", _service.Price);
            cmd.Parameters.AddWithValue("@busType", _service.CommType);
            cmd.Parameters.AddWithValue("@capacity", _service.TeamCapacity);
            cmd.Parameters.AddWithValue("@freeSeats", _service.FreeSlots);

            if (string.IsNullOrEmpty(_service.PhotoFileName))
                cmd.Parameters.AddWithValue("@photo", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@photo", _service.PhotoFileName);
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

    }
}
