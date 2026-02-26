using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using PhoneDataGridApp.Models;
using PhoneDataGridApp.Data;
using PhoneDataGridApp.Pages;

namespace PhoneDataGridApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            FrameManager.MainFrame = mainFrame;

            LoadData();
        }

        public void LoadData()
        {
            try
            {
                var phones = DatabaseControl.GetPhonesForView();
                phonesDataGrid.ItemsSource = phones;
                UpdateStatistics();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void UpdateStatistics()
        {
            try
            {
                var phones = DatabaseControl.GetPhonesForView();

                int totalCount = phones.Count;
                decimal totalPrice = phones.Sum(p => p.Price);
                decimal averagePrice = totalCount > 0 ? totalPrice / totalCount : 0;

                txtTotalPhones.Text = totalCount.ToString();
                txtTotalPrice.Text = $"{totalPrice:C}";
                txtAveragePrice.Text = $"{averagePrice:C}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления статистики: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ShowPhoneDetails(Phone phone)
        {
            if (phone == null) return;

            mainFrame.Visibility = Visibility.Visible;
            mainFrame.Navigate(new PhoneDetailsPage(phone));
        }

        private void HidePhoneDetails()
        {
            mainFrame.Visibility = Visibility.Collapsed;
            mainFrame.Navigate(null);
        }

        private void MenuItemDetails_Click(object sender, RoutedEventArgs e)
        {
            var selectedPhone = phonesDataGrid.SelectedItem as Phone;
            ShowPhoneDetails(selectedPhone);
        }

        private void DataGridRow_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            var row = sender as DataGridRow;
            var phone = row?.DataContext as Phone;
            ShowPhoneDetails(phone);
        }

        private void BtnAddNew_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var addWindow = new AddPhoneWindow
                {
                    Owner = this
                };

                if (addWindow.ShowDialog() == true)
                {
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при открытии окна добавления: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnEditInGrid_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Phone phone = null;

                if (sender is Button button)
                {
                    phone = button.DataContext as Phone;
                }
                else if (sender is MenuItem)
                {
                    phone = phonesDataGrid.SelectedItem as Phone;
                }

                if (phone == null) return;

                var editWindow = new EditPhoneWindow(phone)
                {
                    Owner = this
                };

                if (editWindow.ShowDialog() == true)
                {
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при редактировании: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnDeleteInGrid_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Phone phone = null;

                if (sender is Button button)
                {
                    phone = button.DataContext as Phone;
                }
                else if (sender is MenuItem)
                {
                    phone = phonesDataGrid.SelectedItem as Phone;
                }

                if (phone == null) return;

                var result = MessageBox.Show($"Вы уверены, что хотите удалить телефон '{phone.Title}'?",
                    "Подтверждение удаления",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    DatabaseControl.DeletePhone(phone.Id);
                    LoadData();

                    MessageBox.Show("Телефон успешно удален!", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadData();
        }
    }

    public static class FrameManager
    {
        public static Frame MainFrame { get; set; }
    }
}
