namespace AkhmetshinLibraryFund
{
    public enum UserRole
    {
        Analyst,    // Аналитик (только просмотр)
        Librarian,  // Библиотекарь (просмотр + пополнение фондов)
        Manager,    // Заведующий (фонды + сотрудники + пополнение)
        Admin       // Администратор (полный доступ + библиотеки + удаление)
    }

    public static class UserSession
    {
        public static UserRole CurrentRole { get; set; }
        public static string CurrentUserName { get; set; }

        public static bool CanReplenish => CurrentRole == UserRole.Librarian || CurrentRole == UserRole.Manager || CurrentRole == UserRole.Admin;
        public static bool CanEditFunds => CurrentRole == UserRole.Manager || CurrentRole == UserRole.Admin;
        public static bool CanManageStaff => CurrentRole == UserRole.Manager || CurrentRole == UserRole.Admin;
        public static bool CanManageLibraries => CurrentRole == UserRole.Admin;
        public static bool CanDelete => CurrentRole == UserRole.Admin;
    }
}