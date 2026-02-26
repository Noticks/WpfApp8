using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using PhoneDataGridApp.Models;

namespace PhoneDataGridApp.Pages
{
    public partial class PhoneDetailsPage : Page
    {
        private readonly Phone _phone;

        public PhoneDetailsPage(Phone phone)
        {
            InitializeComponent();

            if (phone == null)
                throw new ArgumentNullException(nameof(phone));

            _phone = phone;
            LoadPhoneDetails();
        }

        private void LoadPhoneDetails()
        {
            try
            {
                txtTitle.Text = _phone.Title;
                txtCompany.Text = _phone.Company?.Title ?? "Не указан";
                txtPrice.Text = $"{_phone.Price:C}";
                txtDescription.Text = string.IsNullOrEmpty(_phone.Description)
                    ? "Описание отсутствует"
                    : _phone.Description;
                txtId.Text = $"#{_phone.Id}";

                LoadImage();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadImage()
        {
            try
            {
                string imagePath = _phone.ImagePath;

                if (string.IsNullOrEmpty(imagePath) || !System.IO.File.Exists(imagePath))
                {
                    imagePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", "no-image.png");
                }

                var uri = new Uri(imagePath, UriKind.Absolute);
                var bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.UriSource = uri;
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.EndInit();

                imgPhone.Source = bitmap;
                txtImagePath.Text = System.IO.Path.GetFileName(imagePath);
            }
            catch (Exception ex)
            {
                string defaultImage = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", "no-image.png");

                if (System.IO.File.Exists(defaultImage))
                {
                    var uri = new Uri(defaultImage, UriKind.Absolute);
                    var bitmap = new BitmapImage(uri);
                    imgPhone.Source = bitmap;
                }

                txtImagePath.Text = "Изображение не найдено";
            }
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            if (FrameManager.MainFrame != null)
            {
                FrameManager.MainFrame.Visibility = Visibility.Collapsed;
                FrameManager.MainFrame.Navigate(null);
            }
        }
    }
}
