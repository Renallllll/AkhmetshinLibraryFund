using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace AkhmetshinLibraryFund
{
    public partial class EmployeesPage : Page
    {
        private readonly Dictionary<int, string> _educationLevels = new Dictionary<int, string>
        {
            { 1, "Среднее общее" },
            { 2, "Среднее профессиональное" },
            { 3, "Неоконченное высшее" },
            { 4, "Высшее" }
        };

        public EmployeesPage()
        {
            InitializeComponent();
            BirthDateDP.SelectedDate = DateTime.Today.AddYears(-25);
            HireDateDP.SelectedDate = DateTime.Today;
            LoadData();
        }

        private void LoadData()
        {
            var libraries = LIB3Entities.GetContext().Библиотека.ToList();
            NewLibCB.ItemsSource = libraries;
            TransferLibCB.ItemsSource = libraries;
            if (libraries.Count > 0)
            {
                NewLibCB.SelectedIndex = 0;
                TransferLibCB.SelectedIndex = 0;
            }

            var positions = LIB3Entities.GetContext().Должности.ToList();
            PositionCB.ItemsSource = positions;
            if (positions.Count > 0)
            {
                PositionCB.SelectedIndex = 0;
                UpdateEducationOptions();
            }

            StaffDG.ItemsSource = LIB3Entities.GetContext().Сотрудники.ToList();
        }

        private int GetMinEducationLevel(string positionName)
        {
            if (string.IsNullOrWhiteSpace(positionName))
                return 1;

            string pos = positionName.ToLower();

            if (pos.Contains("заведующ") || pos.Contains("директор") || pos.Contains("руководител"))
                return 4;

            if (pos.Contains("главн") || pos.Contains("ведущ") || pos.Contains("методист"))
                return 3;

            if (pos.Contains("библиотекар") || pos.Contains("библиограф") || pos.Contains("архивариус"))
                return 2;

            return 1;
        }

        private void UpdateEducationOptions()
        {
            var selectedPos = PositionCB.SelectedItem as Должности;
            int minLevel = GetMinEducationLevel(selectedPos?.Название_должности);

            var allowed = _educationLevels
                .Where(x => x.Key >= minLevel)
                .Select(x => x.Value)
                .ToList();

            EducationCB.ItemsSource = allowed;
            if (allowed.Count > 0)
                EducationCB.SelectedIndex = 0;
        }

        private void PositionCB_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded)
                UpdateEducationOptions();
        }

        private void UpdateTransferHistoryView(Сотрудники emp)
        {
            if (emp == null)
            {
                TransferHeaderTB.Text = "История перемещений сотрудника (выберите сотрудника выше)";
                TransfersDG.ItemsSource = null;
                return;
            }

            TransferHeaderTB.Text = $"Маршрут по филиалам: {emp.FullName}";
            var history = LocalAuditStorage.GetEmployeeTransfers(emp.Код_сотрудника);

            if (history.Count == 0 && emp.Библиотека != null)
            {
                history.Add(new EmployeeTransferRecord
                {
                    EmployeeId = emp.Код_сотрудника,
                    EmployeeName = emp.FullName,
                    FromLibrary = "—",
                    ToLibrary = emp.Библиотека.Название_библиотеки,
                    TransferDate = DateTime.Now,
                    ActionType = "Текущий филиал"
                });
            }

            TransfersDG.ItemsSource = history;
        }

        private void StaffDG_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (StaffDG.SelectedItem is Сотрудники emp)
            {
                if (emp.Код_библиотеки != null)
                    TransferLibCB.SelectedValue = emp.Код_библиотеки;

                UpdateTransferHistoryView(emp);
            }
        }

        private void TransferBtn_Click(object sender, RoutedEventArgs e)
        {
            if (!(StaffDG.SelectedItem is Сотрудники emp))
            {
                MessageBox.Show("Выберите сотрудника в таблице слева!");
                return;
            }

            if (!(TransferLibCB.SelectedItem is Библиотека targetLib))
                return;

            if (emp.Код_библиотеки == targetLib.Код_библиотеки)
            {
                MessageBox.Show("Сотрудник уже работает в этой библиотеке!");
                return;
            }

            try
            {
                var empInDb = LIB3Entities.GetContext().Сотрудники.Find(emp.Код_сотрудника);
                if (empInDb != null)
                {
                    string oldLibName = empInDb.Библиотека?.Название_библиотеки ?? "Не назначен";
                    int empId = empInDb.Код_сотрудника;
                    string fullName = empInDb.FullName;

                    empInDb.Код_библиотеки = targetLib.Код_библиотеки;
                    LIB3Entities.GetContext().SaveChanges();

                    LocalAuditStorage.AddTransferRecord(empId, fullName, oldLibName, targetLib.Название_библиотеки, "Перевод");

                    LoadData();
                    var updatedEmp = (StaffDG.ItemsSource as System.Collections.Generic.List<Сотрудники>)
                        ?.FirstOrDefault(x => x.Код_сотрудника == empId);
                    if (updatedEmp != null)
                    {
                        StaffDG.SelectedItem = updatedEmp;
                        UpdateTransferHistoryView(updatedEmp);
                    }

                    MessageBox.Show($"Сотрудник {emp.Фамилия_сотрудника} переведён в «{targetLib.Название_библиотеки}»!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при переводе: " + ex.Message);
            }
        }

        private void AddStaffBtn_Click(object sender, RoutedEventArgs e)
        {
            var selectedLib = NewLibCB.SelectedItem as Библиотека;
            var selectedPos = PositionCB.SelectedItem as Должности;
            string selectedEdu = EducationCB.SelectedItem as string;

            if (selectedLib == null || selectedPos == null || string.IsNullOrWhiteSpace(selectedEdu) ||
                string.IsNullOrWhiteSpace(LastNameTB.Text) || string.IsNullOrWhiteSpace(FirstNameTB.Text))
            {
                MessageBox.Show("Заполните библиотеку, должность, образование, фамилию и имя сотрудника!");
                return;
            }

            if (!BirthDateDP.SelectedDate.HasValue || !HireDateDP.SelectedDate.HasValue)
            {
                MessageBox.Show("Выберите дату рождения и дату поступления на работу!");
                return;
            }

            DateTime birthDate = BirthDateDP.SelectedDate.Value;
            DateTime hireDate = HireDateDP.SelectedDate.Value;
            DateTime today = DateTime.Today;

            int age = today.Year - birthDate.Year;
            if (birthDate.Date > today.AddYears(-age)) age--;

            if (age < 18 || age > 80)
            {
                MessageBox.Show("Возраст сотрудника должен быть от 18 до 80 лет!");
                return;
            }

            if (hireDate.Date > today || hireDate.Date < birthDate.AddYears(18).Date)
            {
                MessageBox.Show($"Дата поступления на работу должна быть не раньше {birthDate.AddYears(18):dd.MM.yyyy} и не позже {today:dd.MM.yyyy}!");
                return;
            }

            string lastName = LastNameTB.Text.Trim();
            string firstName = FirstNameTB.Text.Trim();
            string middleName = string.IsNullOrWhiteSpace(MiddleNameTB.Text) ? null : MiddleNameTB.Text.Trim();
            string birthDateStr = birthDate.ToString("dd.MM.yyyy");
            string hireDateStr = hireDate.ToString("dd.MM.yyyy");

            bool isDuplicate = LIB3Entities.GetContext().Сотрудники.ToList().Any(s =>
                s.Код_библиотеки == selectedLib.Код_библиотеки &&
                string.Equals(s.Фамилия_сотрудника, lastName, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(s.Имя_сотрудника, firstName, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(s.Отчество_сотрудника ?? "", middleName ?? "", StringComparison.OrdinalIgnoreCase) &&
                (s.Год_рождения != null && s.Год_рождения.Trim() == birthDateStr));

            if (isDuplicate)
            {
                MessageBox.Show("Такой сотрудник уже числится в выбранной библиотеке!", "Дубликат", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var newEmp = new Сотрудники
                {
                    Код_библиотеки = selectedLib.Код_библиотеки,
                    Код_должность = selectedPos.Код_должности,
                    Фамилия_сотрудника = lastName,
                    Имя_сотрудника = firstName,
                    Отчество_сотрудника = middleName,
                    Год_рождения = birthDateStr,
                    Год_поступления_на_работу = hireDateStr,
                    Образование = selectedEdu
                };

                LIB3Entities.GetContext().Сотрудники.Add(newEmp);
                LIB3Entities.GetContext().SaveChanges();

                LocalAuditStorage.AddTransferRecord(newEmp.Код_сотрудника, newEmp.FullName, "—", selectedLib.Название_библиотеки, "Приём на работу");

                LastNameTB.Clear();
                FirstNameTB.Clear();
                MiddleNameTB.Clear();
                BirthDateDP.SelectedDate = DateTime.Today.AddYears(-25);
                HireDateDP.SelectedDate = DateTime.Today;

                LoadData();
                MessageBox.Show("Сотрудник успешно добавлен в штат филиала!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при добавлении: " + ex.Message);
            }
        }
    }
}