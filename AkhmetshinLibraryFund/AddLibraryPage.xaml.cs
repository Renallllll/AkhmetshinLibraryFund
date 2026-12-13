using LibraryFundApp;
using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace AkhmetshinLibraryFund
{
    public partial class AddLibraryPage : Page
    {
        public AddLibraryPage()
        {
            InitializeComponent();
        }

        private void StreetNameTB_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (!Regex.IsMatch(e.Text, @"^[а-яА-ЯёЁ\-]+$"))
            {
                e.Handled = true;
                return;
            }

            if (e.Text == "-" && (StreetNameTB.CaretIndex == 0 || StreetNameTB.Text.EndsWith("-")))
            {
                e.Handled = true;
            }
        }

        private void StreetNameTB_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Space)
            {
                if (StreetNameTB.CaretIndex == 0 || StreetNameTB.Text.EndsWith(" ") || StreetNameTB.Text.EndsWith("-"))
                {
                    e.Handled = true;
                }
            }
        }

        private void StreetNameTB_Pasting(object sender, DataObjectPastingEventArgs e)
        {
            if (e.DataObject.GetDataPresent(typeof(string)))
            {
                string text = (string)e.DataObject.GetData(typeof(string));
                if (!Regex.IsMatch(text, @"^[а-яА-ЯёЁ\s\-]+$"))
                {
                    e.CancelCommand();
                }
            }
            else
            {
                e.CancelCommand();
            }
        }

        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            string name = NameTB.Text.Trim();
            string city = CityTB.Text.Trim();
            string streetType = (StreetTypeCB.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "ул.";
            string streetName = Regex.Replace(StreetNameTB.Text.Trim(), @"\s+", " ");
            string house = HouseTB.Text.Trim();

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(city) ||
                string.IsNullOrWhiteSpace(streetName) || string.IsNullOrWhiteSpace(house))
            {
                MessageBox.Show("Заполните название, город, улицу и номер дома!");
                return;
            }

            if (name.Length < 3 || !Regex.IsMatch(name, @"^[а-яА-ЯёЁa-zA-Z0-9\s\-«»""№\.]+$"))
            {
                MessageBox.Show("Название библиотеки должно содержать минимум 3 символа и не содержать спецсимволов!");
                return;
            }

            if (city.Length < 2 || !Regex.IsMatch(city, @"^[а-яА-ЯёЁ\s\-]+$"))
            {
                MessageBox.Show("Название города должно состоять только из русских букв, пробелов или дефиса!");
                return;
            }

            if (streetName.Length < 2 || !Regex.IsMatch(streetName, @"^[а-яА-ЯёЁ]+(?:[\s\-][а-яА-ЯёЁ]+)*$"))
            {
                MessageBox.Show("Название улицы должно содержать только русские буквы (без цифр и спецсимволов)!");
                return;
            }

            if (!Regex.IsMatch(house, @"^\d+[а-яА-ЯёЁa-zA-Z0-9\/\-]*$"))
            {
                MessageBox.Show("Номер дома должен начинаться с цифры (например: 10, 12А или 45/2)!");
                return;
            }

            city = char.ToUpper(city[0]) + city.Substring(1);
            streetName = char.ToUpper(streetName[0]) + streetName.Substring(1);
            string fullAddress = $"{streetType} {streetName}, д. {house}";

            var existingLibs = LIB3Entities.GetContext().Библиотека.ToList();

            bool duplicateName = existingLibs.Any(b =>
                string.Equals(b.Город, city, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(b.Название_библиотеки, name, StringComparison.OrdinalIgnoreCase));

            if (duplicateName)
            {
                MessageBox.Show($"В городе {city} уже зарегистрирована библиотека «{name}»!",
                                "Дубликат", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            bool duplicateAddress = existingLibs.Any(b =>
                string.Equals(b.Город, city, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(b.Адрес, fullAddress, StringComparison.OrdinalIgnoreCase));

            if (duplicateAddress)
            {
                MessageBox.Show($"По адресу {city}, {fullAddress} уже зарегистрирована другая библиотека!",
                                "Дубликат адреса", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var newLib = new Библиотека
                {
                    Название_библиотеки = name,
                    Город = city,
                    Адрес = fullAddress
                };

                LIB3Entities.GetContext().Библиотека.Add(newLib);
                LIB3Entities.GetContext().SaveChanges();

                MessageBox.Show("Библиотека успешно добавлена!");
                Manager.MainFrame.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении: " + ex.Message);
            }
        }

        private void CancelBtn_Click(object sender, RoutedEventArgs e)
        {
            Manager.MainFrame.GoBack();
        }
    }
}