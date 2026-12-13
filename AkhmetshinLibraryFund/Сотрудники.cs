namespace AkhmetshinLibraryFund
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public partial class Сотрудники
    {
        public Сотрудники()
        {
            this.Пополнение_фонда = new HashSet<Пополнение_фонда>();
        }

        public int Код_сотрудника { get; set; }
        public Nullable<int> Код_библиотеки { get; set; }
        public int Код_должность { get; set; }
        public string Фамилия_сотрудника { get; set; }
        public string Имя_сотрудника { get; set; }
        public string Отчество_сотрудника { get; set; }
        public string Год_поступления_на_работу { get; set; }
        public string Год_рождения { get; set; }
        public string Образование { get; set; }

        public string FullName => string.Join(" ", new[] { Фамилия_сотрудника, Имя_сотрудника, Отчество_сотрудника }
            .Where(s => !string.IsNullOrWhiteSpace(s)));

        public virtual Библиотека Библиотека { get; set; }
        public virtual Должности Должности { get; set; }
        public virtual ICollection<Пополнение_фонда> Пополнение_фонда { get; set; }
    }
}