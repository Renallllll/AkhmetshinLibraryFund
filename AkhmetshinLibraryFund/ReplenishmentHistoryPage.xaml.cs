using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace AkhmetshinLibraryFund
{
    public partial class ReplenishmentHistoryPage : Page
    {
        public ReplenishmentHistoryPage()
        {
            InitializeComponent();

            if (!UserSession.CanDelete)
            {
                TopActionPanel.Visibility = Visibility.Collapsed;
                BottomActionPanel.Visibility = Visibility.Collapsed;
            }

            UpdateHistory();
        }

        private void UpdateHistory()
        {
            var list = LIB3Entities.GetContext().Пополнение_фонда.ToList();

            if (SourceFilterCB.SelectedIndex > 0)
            {
                string selectedSource = (SourceFilterCB.SelectedItem as ComboBoxItem).Content.ToString();
                list = list.Where(p => p.Название_источника_литературы == selectedSource).ToList();
            }

            HistoryDG.ItemsSource = list.OrderByDescending(p => p.Дата_пополнения).ToList();
            CanceledDG.ItemsSource = LocalAuditStorage.GetCanceledActs();
        }

        private void SourceFilterCB_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded) UpdateHistory();
        }

        private void ApplyFundDelta(Фонд_библиотеки fund, string typeName, int delta)
        {
            if (fund == null || string.IsNullOrWhiteSpace(typeName))
                return;

            switch (typeName.ToLower().Trim())
            {
                case "книга":
                    fund.Количество_книг = Math.Max(0, fund.Количество_книг + delta);
                    break;
                case "журнал":
                    fund.Количество_журналов = Math.Max(0, fund.Количество_журналов + delta);
                    break;
                case "газета":
                    fund.Количество_газет = Math.Max(0, fund.Количество_газет + delta);
                    break;
                case "сборник":
                    fund.Количество_сборников = Math.Max(0, fund.Количество_сборников + delta);
                    break;
                case "диссертация":
                    fund.Количество_диссертаций = Math.Max(0, fund.Количество_диссертаций + delta);
                    break;
                case "реферат":
                    fund.Количество_рефератов = Math.Max(0, fund.Количество_рефератов + delta);
                    break;
            }
        }

        private void DeleteActBtn_Click(object sender, RoutedEventArgs e)
        {
            if (!UserSession.CanDelete) return;

            var selectedAct = HistoryDG.SelectedItem as Пополнение_фонда;
            if (selectedAct == null)
            {
                MessageBox.Show("Выберите запись в верхней таблице!");
                return;
            }

            if (MessageBox.Show($"Аннулировать поступление на {selectedAct.Количество_экземпляров} экз.?",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    LocalAuditStorage.AddCanceledAct(selectedAct);

                    var fund = LIB3Entities.GetContext().Фонд_библиотеки.Find(selectedAct.Код_фонда);
                    int qty = selectedAct.Количество_экземпляров ?? 0;
                    ApplyFundDelta(fund, selectedAct.Тип_литературы?.Название_типа, -qty);

                    LIB3Entities.GetContext().Пополнение_фонда.Remove(selectedAct);
                    LIB3Entities.GetContext().SaveChanges();

                    UpdateHistory();
                    MessageBox.Show("Запись аннулирована и перемещена в нижний список.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при аннулировании: " + ex.Message);
                }
            }
        }

        private void RestoreActBtn_Click(object sender, RoutedEventArgs e)
        {
            if (!UserSession.CanDelete) return;

            var record = CanceledDG.SelectedItem as CanceledActRecord;
            if (record == null)
            {
                MessageBox.Show("Выберите запись в нижней таблице аннулирований!");
                return;
            }

            var fund = LIB3Entities.GetContext().Фонд_библиотеки.Find(record.FundId);
            if (fund == null)
            {
                MessageBox.Show("Невозможно восстановить: целевой фонд был удалён из базы данных!",
                                "Ошибка восстановления", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (MessageBox.Show($"Восстановить пополнение на {record.Quantity} экз. в фонд «{fund.Название_фонда}»?",
                "Подтверждение восстановления", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    var restoredAct = new Пополнение_фонда
                    {
                        Код_фонда = record.FundId,
                        Код_сотрудника = record.EmployeeId,
                        Код_типа = record.TypeId,
                        Дата_пополнения = record.ReplenishDate,
                        Название_источника_литературы = record.Source,
                        Издательство = record.Publisher,
                        Дата_издания = record.PublishDate,
                        Количество_экземпляров = record.Quantity
                    };

                    LIB3Entities.GetContext().Пополнение_фонда.Add(restoredAct);
                    ApplyFundDelta(fund, record.TypeName, record.Quantity);
                    LIB3Entities.GetContext().SaveChanges();

                    LocalAuditStorage.RemoveCanceledAct(record.RecordId);
                    UpdateHistory();
                    MessageBox.Show("Пополнение успешно восстановлено, остатки фонда пересчитаны!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при восстановлении: " + ex.Message);
                }
            }
        }
    }
}