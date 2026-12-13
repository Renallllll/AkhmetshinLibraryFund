namespace AkhmetshinLibraryFund
{
    using System;
    using System.Collections.Generic;
    using System.Windows;

    public partial class Библиотека
    {
        public Библиотека()
        {
            this.Сотрудники = new HashSet<Сотрудники>();
            this.Фонд_библиотеки = new HashSet<Фонд_библиотеки>();
        }

        public int Код_библиотеки { get; set; }
        public string Название_библиотеки { get; set; }
        public string Адрес { get; set; }
        public string Город { get; set; }

        public Visibility CanDeleteLibraryVis => UserSession.CanDelete ? Visibility.Visible : Visibility.Collapsed;

        public virtual ICollection<Сотрудники> Сотрудники { get; set; }
        public virtual ICollection<Фонд_библиотеки> Фонд_библиотеки { get; set; }
    }
}