using LibraryFundApp;
using System.Windows;
using System.Windows.Controls;

namespace AkhmetshinLibraryFund
{
    public partial class LoginPage : Page
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private void LoginBtn_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginTB.Text.Trim();
            string pass = PasswordPB.Password;

            if (login == "admin_login" && pass == "Adm@12345")
            {
                UserSession.CurrentRole = UserRole.Admin;
                UserSession.CurrentUserName = "Администратор БД";
            }
            else if (login == "manager_login" && pass == "Mng@12345")
            {
                UserSession.CurrentRole = UserRole.Manager;
                UserSession.CurrentUserName = "Заведующий библиотекой";
            }
            else if (login == "librarian_login" && pass == "Lib@12345")
            {
                UserSession.CurrentRole = UserRole.Librarian;
                UserSession.CurrentUserName = "Библиотекарь";
            }
            else if (login == "analyst_login" && pass == "Anl@12345")
            {
                UserSession.CurrentRole = UserRole.Analyst;
                UserSession.CurrentUserName = "Аналитик";
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль!", "Ошибка авторизации", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            Manager.MainFrame.Navigate(new LibrariesPage());
        }

        private void GuestBtn_Click(object sender, RoutedEventArgs e)
        {
            UserSession.CurrentRole = UserRole.Analyst;
            UserSession.CurrentUserName = "Аналитик (Гость)";
            Manager.MainFrame.Navigate(new LibrariesPage());
        }
    }
}