using LibraryFundApp;
using Microsoft.Win32;
using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace AkhmetshinLibraryFund
{
    public partial class AddEditFundPage : Page
    {
        private readonly Фонд_библиотеки _currentFund;

        public AddEditFundPage(Фонд_библиотеки selectedFund, Библиотека parentLibrary)
        {
            InitializeComponent();

            if (selectedFund != null)
            {
                _currentFund = selectedFund;
            }
            else
            {
                _currentFund = new Фонд_библиотеки
                {
                    Код_библиотеки = parentLibrary.Код_библиотеки,
                    Количество_книг = 0,
                    Количество_журналов = 0,
                    Количество_газет = 0,
                    Количество_сборников = 0,
                    Количество_диссертаций = 0,
                    Количество_рефератов = 0
                };
            }

            DataContext = _currentFund;
            LibNameTB.Text = parentLibrary.Название_библиотеки;
            UpdatePreviewImage(_currentFund.FundImagePath);
        }

        private void ImageBtn_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "Изображения|*.png;*.jpg;*.jpeg";

            if (dlg.ShowDialog() == true)
            {
                try
                {
                    string fileName = Path.GetFileName(dlg.FileName);

                    string binDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Picture");
                    if (!Directory.Exists(binDir)) Directory.CreateDirectory(binDir);
                    string binPath = Path.Combine(binDir, fileName);
                    File.Copy(dlg.FileName, binPath, true);

                    try
                    {
                        string projectDir = Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory).Parent.Parent.FullName;
                        string sourceDir = Path.Combine(projectDir, "AkhmetshinLibraryFund", "Picture");
                        if (!Directory.Exists(sourceDir))
                            sourceDir = Path.Combine(Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory).Parent.FullName, "Picture");

                        if (Directory.Exists(sourceDir))
                            File.Copy(dlg.FileName, Path.Combine(sourceDir, fileName), true);
                    }
                    catch { }

                    _currentFund.Изображение = fileName;
                    UpdatePreviewImage(binPath);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при загрузке фото: " + ex.Message);
                }
            }
        }

        private void UpdatePreviewImage(string path)
        {
            try
            {
                BitmapImage bi = new BitmapImage();
                bi.BeginInit();
                bi.CacheOption = BitmapCacheOption.OnLoad;
                bi.UriSource = new Uri(path, UriKind.RelativeOrAbsolute);
                bi.EndInit();
                CurrentImg.Source = bi;
            }
            catch
            {
                CurrentImg.Source = new BitmapImage(new Uri("/Picture/Empty.jpg", UriKind.RelativeOrAbsolute));
            }
        }

        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_currentFund.Название_фонда))
            {
                MessageBox.Show("Укажите название фонда!");
                return;
            }

            string fundName = _currentFund.Название_фонда.Trim();

            bool duplicateFund = LIB3Entities.GetContext().Фонд_библиотеки.ToList().Any(f =>
                f.Код_библиотеки == _currentFund.Код_библиотеки &&
                f.Код_фонда != _currentFund.Код_фонда &&
                string.Equals(f.Название_фонда, fundName, StringComparison.OrdinalIgnoreCase));

            if (duplicateFund)
            {
                MessageBox.Show($"В этой библиотеке уже существует фонд «{fundName}»!",
                                "Дубликат фонда", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _currentFund.Название_фонда = fundName;

            try
            {
                if (_currentFund.Код_фонда == 0)
                {
                    LIB3Entities.GetContext().Фонд_библиотеки.Add(_currentFund);
                }
                else
                {
                    var fundInDb = LIB3Entities.GetContext().Фонд_библиотеки.Find(_currentFund.Код_фонда);
                    if (fundInDb != null)
                    {
                        fundInDb.Название_фонда = _currentFund.Название_фонда;
                        fundInDb.Изображение = _currentFund.Изображение;
                    }
                }

                LIB3Entities.GetContext().SaveChanges();
                MessageBox.Show("Данные фонда сохранены!");
                Manager.MainFrame.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message);
            }
        }
    }
}