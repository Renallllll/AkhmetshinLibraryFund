using LibraryFundApp;
using System;
using System.Windows;

namespace AkhmetshinLibraryFund
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new LoginPage());
            Manager.MainFrame = MainFrame;
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            if (MainFrame.CanGoBack)
                MainFrame.GoBack();
        }

        private void MainFrame_ContentRendered(object sender, EventArgs e)
        {
            if (MainFrame.Content is LoginPage)
            {
                BtnBack.Visibility = Visibility.Collapsed;
                LogoutBtn.Visibility = Visibility.Collapsed;
            }
            else
            {
                LogoutBtn.Visibility = Visibility.Visible;
                BtnBack.Visibility = (MainFrame.CanGoBack && !(MainFrame.Content is LibrariesPage))
                    ? Visibility.Visible
                    : Visibility.Collapsed;
            }
        }

        private void LogoutBtn_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Выйти из учётной записи?", "Выход",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                UserSession.CurrentRole = UserRole.Analyst;
                UserSession.CurrentUserName = null;

                MainFrame.Navigate(new LoginPage());

                while (MainFrame.CanGoBack)
                    MainFrame.RemoveBackEntry();
            }
        }
    }
}