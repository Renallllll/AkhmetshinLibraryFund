using LibraryFundApp;
using System;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace AkhmetshinLibraryFund
{
    public partial class AddReplenishmentPage : Page
    {
        private readonly Фонд_библиотеки _currentFund;

        public AddReplenishmentPage(Фонд_библиотеки fund)
        {
            InitializeComponent();
            _currentFund = fund;

            FundInfoTB.Text = $"{_currentFund.Название_фонда} ({_currentFund.Библиотека.Название_библиотеки})";

            ReplenishDateDP.SelectedDate = DateTime.Now;
            ReplenishDateDP.DisplayDateEnd = DateTime.Now;
            ReplenishTimeTB.Text = DateTime.Now.ToString("HH:mm");
            PublishDateDP.SelectedDate = DateTime.Now.AddYears(-1);
            PublishDateDP.DisplayDateEnd = DateTime.Now;

            var staff = LIB3Entities.GetContext().Сотрудники
                .Where(s => s.Код_библиотеки == _currentFund.Код_библиотеки)
                .ToList();

            EmployeeCB.ItemsSource = staff;
            if (staff.Count > 0)
            {
                EmployeeCB.SelectedIndex = 0;
            }
            else
            {
                MessageBox.Show("В данном филиале пока не назначен ни один сотрудник.\nОбратитесь к Заведующему для назначения сотрудника в этот филиал.",
                    "Нет сотрудников в филиале", MessageBoxButton.OK, MessageBoxImage.Warning);
            }

            var allowedTypes = new[] { "книга", "журнал", "газета", "сборник", "диссертация", "реферат" };
            TypeCB.ItemsSource = LIB3Entities.GetContext().Тип_литературы
                .ToList()
                .Where(t => allowedTypes.Contains(t.Название_типа.ToLower().Trim()))
                .ToList();

            if (TypeCB.Items.Count > 0)
                TypeCB.SelectedIndex = 0;
        }

        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            StringBuilder errors = new StringBuilder();

            if (EmployeeCB.SelectedItem == null)
                errors.AppendLine("Выберите сотрудника (в данном филиале должен числиться хотя бы один сотрудник)");

            if (TypeCB.SelectedItem == null)
                errors.AppendLine("Выберите тип литературы");

            if (ReplenishDateDP.SelectedDate == null)
                errors.AppendLine("Укажите дату пополнения");

            if (!TimeSpan.TryParseExact(ReplenishTimeTB.Text.Trim(), @"hh\:mm", CultureInfo.InvariantCulture, out TimeSpan replenishTime))
                errors.AppendLine("Укажите корректное время пополнения в формате ЧЧ:ММ (например, 14:30)");

            if (PublishDateDP.SelectedDate != null && PublishDateDP.SelectedDate.Value.Date > DateTime.Now.Date)
                errors.AppendLine("Дата издания не может быть в будущем");

            if (!int.TryParse(CountTB.Text, out int count) || count <= 0)
                errors.AppendLine("Количество экземпляров должно быть целым положительным числом");

            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString(), "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DateTime fullReplenishDateTime = ReplenishDateDP.SelectedDate.Value.Date.Add(replenishTime);
            if (fullReplenishDateTime > DateTime.Now.AddMinutes(1))
            {
                MessageBox.Show("Дата и время пополнения не могут быть в будущем!", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var selectedEmployee = EmployeeCB.SelectedItem as Сотрудники;
            var selectedType = TypeCB.SelectedItem as Тип_литературы;
            string source = string.IsNullOrWhiteSpace(SourceCB.Text) ? null : SourceCB.Text.Trim();
            string publisher = string.IsNullOrWhiteSpace(PublisherTB.Text) ? null : PublisherTB.Text.Trim();

            bool similarToday = LIB3Entities.GetContext().Пополнение_фонда.ToList().Any(p =>
                p.Код_фонда == _currentFund.Код_фонда &&
                p.Код_типа == selectedType.Код_типа &&
                p.Количество_экземпляров == count &&
                p.Дата_пополнения.Date == fullReplenishDateTime.Date &&
                string.Equals(p.Издательство ?? "", publisher ?? "", StringComparison.OrdinalIgnoreCase));

            if (similarToday)
            {
                var confirm = MessageBox.Show(
                    "Сегодня в этот фонд уже оформлялось аналогичное пополнение (тот же тип литературы, издательство и количество).\n\nВы уверены, что это не повторный ввод?",
                    "Возможный дубликат пополнения", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (confirm != MessageBoxResult.Yes)
                    return;
            }

            try
            {
                var replenishment = new Пополнение_фонда
                {
                    Код_фонда = _currentFund.Код_фонда,
                    Код_сотрудника = selectedEmployee.Код_сотрудника,
                    Код_типа = selectedType.Код_типа,
                    Дата_пополнения = fullReplenishDateTime,
                    Название_источника_литературы = source,
                    Издательство = publisher,
                    Дата_издания = PublishDateDP.SelectedDate ?? fullReplenishDateTime.Date,
                    Количество_экземпляров = count
                };

                LIB3Entities.GetContext().Пополнение_фонда.Add(replenishment);

                var fundInDb = LIB3Entities.GetContext().Фонд_библиотеки.Find(_currentFund.Код_фонда);
                if (fundInDb != null)
                {
                    switch (selectedType.Название_типа.ToLower().Trim())
                    {
                        case "книга":
                            fundInDb.Количество_книг += count;
                            break;
                        case "журнал":
                            fundInDb.Количество_журналов += count;
                            break;
                        case "газета":
                            fundInDb.Количество_газет += count;
                            break;
                        case "сборник":
                            fundInDb.Количество_сборников += count;
                            break;
                        case "диссертация":
                            fundInDb.Количество_диссертаций += count;
                            break;
                        case "реферат":
                            fundInDb.Количество_рефератов += count;
                            break;
                    }
                }

                LIB3Entities.GetContext().SaveChanges();

                MessageBox.Show("Пополнение успешно зарегистрировано!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                Manager.MainFrame.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении: " + ex.Message, "Ошибка БД", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelBtn_Click(object sender, RoutedEventArgs e)
        {
            Manager.MainFrame.GoBack();
        }
    }
}