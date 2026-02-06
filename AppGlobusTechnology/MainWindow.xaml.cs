using AppGlobusTechnology.Models;
using Microsoft.Data.SqlClient;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace AppGlobusTechnology
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private ObservableCollection<Service> _service = new ObservableCollection<Service>();
        public MainWindow()
        {
            InitializeComponent();
            Loaded += MainWindow_Loaded;
        }
        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            // Показываем информацию о пользователе
            if (App.CurrentUser != null)
            {
                txtUserInfo.Text = $"{App.CurrentUser.FullName} ({App.CurrentUser.Role})";

                // Показываем кнопки управления только для менеджеров и администраторов
                if (App.CurrentUser.Role == "Менеджер проектов" || App.CurrentUser.Role == "Администратор")
                {
                    btnManageTours.Visibility = Visibility.Visible;
                    btnRequests.Visibility = Visibility.Visible;
                }
            }
            else
            {
                txtUserInfo.Text = "Гость";
            }

            LoadService();
        }
        private void BtnManageTours_Click(object sender, RoutedEventArgs e)
        {
            var managerWindow = new ManagerWindow();
            managerWindow.Show();
            this.Close();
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

                itemsTServices.ItemsSource = _service;
                txtStatus.Text = "Услуги загружены";
                txtToursCount.Text = _service.Count.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки услуг: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void BtnRequests_Click(object sender, RoutedEventArgs e)
        {
            var aplicWindow = new AplicWindow();
            aplicWindow.Show();
            this.Close();
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            App.CurrentUser = null;
            var loginWindow = new LoginWindow();
            loginWindow.Show();
            this.Close();
        }

        private void BtnBookTour_Click(object sender, RoutedEventArgs e)
        {
            //if (sender is Button button && button.Tag != null && int.TryParse(button.Tag.ToString(), out int tourId))
            //{
            //    var selectedTour = _tours.FirstOrDefault(t => t.Id == tourId);

            //    if (selectedTour != null)
            //    {
            //        if (App.CurrentUser?.Role == "Авторизированный клиент")
            //        {
            //            var bookingWindow = new BookingWindow(selectedTour);
            //            if (bookingWindow.ShowDialog() == true)
            //            {
            //                // Обновляем список туров (количество свободных мест изменилось)
            //                LoadTours();

            //                MessageBox.Show($"Заявка на тур '{selectedTour.Name}' оформлена!\n" +
            //                              $"С вами свяжется менеджер для подтверждения.",
            //                              "Заявка оформлена",
            //                              MessageBoxButton.OK,
            //                              MessageBoxImage.Information);
            //            }
            //        }
            //        else
            //        {
            //            MessageBox.Show("Только авторизованные клиенты могут оформлять заявки",
            //                          "Внимание",
            //                          MessageBoxButton.OK,
            //                          MessageBoxImage.Warning);
            //        }
            //    }
            //}
        }
    }
}
