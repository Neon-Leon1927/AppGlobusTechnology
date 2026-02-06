using AppGlobusTechnology.Models;
using Azure.Core;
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
    /// Логика взаимодействия для EditAplicWindow.xaml
    /// </summary>
    public partial class EditAplicWindow : Window
    {
        private Aplic _aplic;
        private bool _isNew;
        private bool _isManager;
        public EditAplicWindow(Aplic aplic = null, bool isManager = false)
        {
            InitializeComponent();
            _isManager = isManager;

            if (aplic == null)
            {
                _aplic = new Aplic();
                _isNew = true;
                Title = "Добавление новой заявки";
                borderId.Visibility = Visibility.Collapsed;
                dpAplicDate.IsEnabled = true;
                dpAplicDate.SelectedDate = DateTime.Now;

                if (_isManager)
                {
                    txtIdAplic.IsEnabled = false;
                    txtIdClient.IsEnabled = false;
                    txtPeopleCount.IsEnabled = false;
                }
            }
            else
            {
                _aplic = aplic;
                _isNew = false;
                Title = "Редактирование заявки";
                borderId.Visibility = Visibility.Visible;

                if (_isManager)
                {
                    txtIdAplic.IsEnabled = false;
                    txtIdClient.IsEnabled = false;
                    txtPeopleCount.IsEnabled = false;
                    dpAplicDate.IsEnabled = false;
                }
            }

            LoadAplicData();
        }
        private void LoadAplicData()
        {
            if (!_isNew)
            {
                txtId.Text = _aplic.IdAplic.ToString();
            }

            txtIdAplic.Text = _aplic.IdAplic.ToString();
            txtIdClient.Text = _aplic.IdClient.ToString();
            dpAplicDate.SelectedDate = _aplic.DateAplic > DateTime.MinValue ?
                _aplic.DateAplic : DateTime.Now;
            txtPeopleCount.Text = _aplic.CountPeople.ToString();
            txtComment.Text = _aplic.Comment ?? "";

            if (!string.IsNullOrEmpty(_aplic.Status))
            {
                foreach (var item in cbStatus.Items)
                {
                    if (item is ComboBoxItem comboBoxItem &&
                        comboBoxItem.Content.ToString() == _aplic.Status)
                    {
                        cbStatus.SelectedItem = item;
                        break;
                    }
                }
            }

            if (cbStatus.SelectedItem == null && cbStatus.Items.Count > 0)
            {
                cbStatus.SelectedIndex = 0;
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
