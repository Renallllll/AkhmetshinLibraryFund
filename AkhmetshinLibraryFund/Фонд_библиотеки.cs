namespace AkhmetshinLibraryFund
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Windows;

    public partial class Фонд_библиотеки
    {
        public Фонд_библиотеки()
        {
            this.Пополнение_фонда = new HashSet<Пополнение_фонда>();
        }

        public int Код_фонда { get; set; }
        public Nullable<int> Код_библиотеки { get; set; }
        public string Название_фонда { get; set; }
        public int Количество_книг { get; set; }
        public int Количество_журналов { get; set; }
        public int Количество_газет { get; set; }
        public int Количество_сборников { get; set; }
        public int Количество_диссертаций { get; set; }
        public int Количество_рефератов { get; set; }
        public string Изображение { get; set; }

        public string FundImagePath
        {
            get
            {
                if (string.IsNullOrWhiteSpace(Изображение))
                    return "/Picture/Empty.jpg";

                string fileName = Path.GetFileName(Изображение);

                string fullDiskPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Picture", fileName);
                if (File.Exists(fullDiskPath))
                {
                    return new Uri(fullDiskPath).AbsoluteUri;
                }

                return "/Picture/" + fileName;
            }
        }

        public string FundCompositionText
        {
            get
            {
                var parts = new List<string>();

                if (Количество_книг > 0) parts.Add($"Книг: {Количество_книг}");
                if (Количество_журналов > 0) parts.Add($"Журналов: {Количество_журналов}");
                if (Количество_газет > 0) parts.Add($"Газет: {Количество_газет}");
                if (Количество_сборников > 0) parts.Add($"Сборников: {Количество_сборников}");
                if (Количество_диссертаций > 0) parts.Add($"Диссертаций: {Количество_диссертаций}");
                if (Количество_рефератов > 0) parts.Add($"Рефератов: {Количество_рефератов}");

                return parts.Count > 0 ? string.Join("  |  ", parts) : "Фонд пока пуст (0 экз.)";
            }
        }

        public Visibility CanReplenishVis => UserSession.CanReplenish ? Visibility.Visible : Visibility.Collapsed;
        public Visibility CanEditVis => UserSession.CanEditFunds ? Visibility.Visible : Visibility.Collapsed;
        public Visibility CanDeleteVis => UserSession.CanDelete ? Visibility.Visible : Visibility.Collapsed;
        public GridLength ActionColumnWidth => UserSession.CanReplenish ? new GridLength(130) : new GridLength(0);

        public virtual Библиотека Библиотека { get; set; }
        public virtual ICollection<Пополнение_фонда> Пополнение_фонда { get; set; }
    }
}