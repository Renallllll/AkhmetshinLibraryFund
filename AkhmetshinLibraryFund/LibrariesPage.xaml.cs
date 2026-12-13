using LibraryFundApp;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace AkhmetshinLibraryFund
{
    public partial class LibrariesPage : Page
    {
        public LibrariesPage()
        {
            InitializeComponent();
            RoleStatusTB.Text = $"Пользователь: {UserSession.CurrentUserName}";

            if (!UserSession.CanManageStaff)
                AdminButtonsPanel.Children.Remove(StaffBtn);

            if (!UserSession.CanManageLibraries)
                AdminButtonsPanel.Children.Remove(AddLibBtn);

            LoadCities();
            UpdateLibraries();
        }

        private void LoadCities()
        {
            var cities = LIB3Entities.GetContext().Библиотека
                .Select(b => b.Город)
                .Distinct()
                .ToList();

            cities.Insert(0, "Все города");
            CityFilterCB.ItemsSource = cities;
            CityFilterCB.SelectedIndex = 0;
        }

        private void UpdateLibraries()
        {
            var list = LIB3Entities.GetContext().Библиотека.ToList();

            if (!string.IsNullOrWhiteSpace(SearchTB.Text))
            {
                var terms = SearchTB.Text.ToLower()
                    .Split(new[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries);

                list = list.Where(b =>
                {
                    string fullInfo = $"{b.Название_библиотеки} {b.Город} {b.Адрес}".ToLower();
                    return terms.All(term => fullInfo.Contains(term));
                }).ToList();
            }

            if (CityFilterCB.SelectedIndex > 0)
            {
                string selectedCity = CityFilterCB.SelectedItem.ToString();
                list = list.Where(b => b.Город == selectedCity).ToList();
            }

            switch (SortCB.SelectedIndex)
            {
                case 1:
                    list = list.OrderByDescending(b => b.Фонд_библиотеки.Count).ToList();
                    break;
                case 2:
                    list = list.OrderBy(b => b.Фонд_библиотеки.Count).ToList();
                    break;
            }

            LibrariesLV.ItemsSource = list;
        }

        private void SearchTB_TextChanged(object sender, TextChangedEventArgs e) => UpdateLibraries();

        private void CityFilterCB_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded) UpdateLibraries();
        }

        private void SortCB_SelectionChanged_1(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded) UpdateLibraries();
        }

        private void OpenFundsBtn_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.DataContext is Библиотека selectedLib)
                Manager.MainFrame.Navigate(new FundPage(selectedLib));
        }

        private void DeleteLibBtn_Click(object sender, RoutedEventArgs e)
        {
            if (!UserSession.CanDelete) return;

            var lib = (sender as Button)?.DataContext as Библиотека;
            if (lib == null) return;

            if (lib.Фонд_библиотеки.Count > 0)
            {
                MessageBox.Show("Нельзя удалить библиотеку, пока в ней есть фонды!",
                                "Запрет удаления", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (lib.Сотрудники.Count > 0)
            {
                MessageBox.Show("Нельзя удалить библиотеку, пока за ней закреплены сотрудники! Сначала переведите их в другие филиалы.",
                                "Запрет удаления", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (MessageBox.Show($"Удалить библиотеку «{lib.Название_библиотеки}»?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    LIB3Entities.GetContext().Библиотека.Remove(lib);
                    LIB3Entities.GetContext().SaveChanges();
                    LoadCities();
                    UpdateLibraries();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка удаления: " + ex.Message);
                }
            }
        }

        private void HistoryBtn_Click(object sender, RoutedEventArgs e)
        {
            Manager.MainFrame.Navigate(new ReplenishmentHistoryPage());
        }

        private void StaffBtn_Click(object sender, RoutedEventArgs e)
        {
            Manager.MainFrame.Navigate(new EmployeesPage());
        }

        private void AddLibBtn_Click(object sender, RoutedEventArgs e)
        {
            Manager.MainFrame.Navigate(new AddLibraryPage());
        }

        private void Page_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (Visibility == Visibility.Visible)
            {
                LIB3Entities.GetContext().ChangeTracker.Entries().ToList().ForEach(p => p.Reload());
                LoadCities();
                UpdateLibraries();
            }
        }
    }
}