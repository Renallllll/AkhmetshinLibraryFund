using LibraryFundApp;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace AkhmetshinLibraryFund
{
    public partial class FundPage : Page
    {
        private readonly Библиотека _currentLibrary;

        public FundPage(Библиотека library)
        {
            InitializeComponent();
            _currentLibrary = library;

            LibraryHeaderTB.Text = $"{_currentLibrary.Название_библиотеки} ({_currentLibrary.Город}, {_currentLibrary.Адрес})";

            if (!UserSession.CanEditFunds)
                BottomPanel.Children.Remove(AddFundBtn);

            UpdateData();
        }

        private void UpdateData()
        {
            var funds = LIB3Entities.GetContext().Фонд_библиотеки
                .Where(f => f.Код_библиотеки == _currentLibrary.Код_библиотеки)
                .ToList();

            if (!string.IsNullOrWhiteSpace(SearchTB.Text))
            {
                funds = funds.Where(f => f.Название_фонда.ToLower().Contains(SearchTB.Text.ToLower())).ToList();
            }

            if (SortCB.SelectedIndex == 1)
                funds = funds.OrderBy(f => f.Количество_книг).ToList();
            else if (SortCB.SelectedIndex == 2)
                funds = funds.OrderByDescending(f => f.Количество_книг).ToList();

            FundLV.ItemsSource = funds;
        }

        private void SearchTB_TextChanged(object sender, TextChangedEventArgs e) => UpdateData();

        private void SortCB_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded) UpdateData();
        }

        private void ReplenishBtn_Click(object sender, RoutedEventArgs e)
        {
            if (!UserSession.CanReplenish) return;

            if ((sender as Button)?.DataContext is Фонд_библиотеки fund)
                Manager.MainFrame.Navigate(new AddReplenishmentPage(fund));
        }

        private void EditBtn_Click(object sender, RoutedEventArgs e)
        {
            if (!UserSession.CanEditFunds) return;

            if ((sender as Button)?.DataContext is Фонд_библиотеки fund)
                Manager.MainFrame.Navigate(new AddEditFundPage(fund, _currentLibrary));
        }

        private void AddFundBtn_Click(object sender, RoutedEventArgs e)
        {
            if (!UserSession.CanEditFunds) return;

            Manager.MainFrame.Navigate(new AddEditFundPage(null, _currentLibrary));
        }

        private void DeleteBtn_Click(object sender, RoutedEventArgs e)
        {
            if (!UserSession.CanDelete) return;

            var fund = (sender as Button)?.DataContext as Фонд_библиотеки;
            if (fund == null) return;

            if (fund.Пополнение_фонда.Count > 0)
            {
                MessageBox.Show("Нельзя удалить фонд, по которому есть записи о пополнении!",
                                "Запрет удаления", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (MessageBox.Show($"Удалить фонд «{fund.Название_фонда}»?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    LIB3Entities.GetContext().Фонд_библиотеки.Remove(fund);
                    LIB3Entities.GetContext().SaveChanges();
                    UpdateData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка удаления: " + ex.Message);
                }
            }
        }

        private void Page_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (Visibility == Visibility.Visible)
            {
                LIB3Entities.GetContext().ChangeTracker.Entries().ToList().ForEach(p => p.Reload());
                UpdateData();
            }
        }
    }
}