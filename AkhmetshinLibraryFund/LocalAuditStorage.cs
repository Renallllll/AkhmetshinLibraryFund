using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;

namespace AkhmetshinLibraryFund
{
    [DataContract]
    public class CanceledActRecord
    {
        [DataMember] public string RecordId { get; set; }
        [DataMember] public DateTime CanceledAt { get; set; }
        [DataMember] public string CanceledBy { get; set; }
        [DataMember] public int? FundId { get; set; }
        [DataMember] public string LibraryName { get; set; }
        [DataMember] public string FundName { get; set; }
        [DataMember] public int? EmployeeId { get; set; }
        [DataMember] public string EmployeeName { get; set; }
        [DataMember] public int? TypeId { get; set; }
        [DataMember] public string TypeName { get; set; }
        [DataMember] public DateTime ReplenishDate { get; set; }
        [DataMember] public DateTime PublishDate { get; set; }
        [DataMember] public string Source { get; set; }
        [DataMember] public string Publisher { get; set; }
        [DataMember] public int Quantity { get; set; }

        public string CanceledAtStr => CanceledAt.ToString("dd.MM.yyyy HH:mm");
        public string ReplenishDateStr => ReplenishDate.ToString("dd.MM.yyyy HH:mm");
    }

    [DataContract]
    public class EmployeeTransferRecord
    {
        [DataMember] public int EmployeeId { get; set; }
        [DataMember] public string EmployeeName { get; set; }
        [DataMember] public string FromLibrary { get; set; }
        [DataMember] public string ToLibrary { get; set; }
        [DataMember] public DateTime TransferDate { get; set; }
        [DataMember] public string ActionType { get; set; }

        public string TransferDateStr => TransferDate.ToString("dd.MM.yyyy HH:mm");
    }

    public static class LocalAuditStorage
    {
        private static readonly string DataDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
        private static readonly string CanceledFile = Path.Combine(DataDir, "CanceledActs.json");
        private static readonly string TransfersFile = Path.Combine(DataDir, "TransferHistory.json");

        private static List<T> LoadList<T>(string filePath)
        {
            try
            {
                if (!File.Exists(filePath))
                    return new List<T>();

                using (var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read))
                {
                    var serializer = new DataContractJsonSerializer(typeof(List<T>));
                    return (serializer.ReadObject(fs) as List<T>) ?? new List<T>();
                }
            }
            catch
            {
                return new List<T>();
            }
        }

        private static void SaveList<T>(string filePath, List<T> items)
        {
            if (!Directory.Exists(DataDir))
                Directory.CreateDirectory(DataDir);

            using (var fs = new FileStream(filePath, FileMode.Create, FileAccess.Write))
            {
                var serializer = new DataContractJsonSerializer(typeof(List<T>));
                serializer.WriteObject(fs, items);
            }
        }

        public static List<CanceledActRecord> GetCanceledActs()
        {
            return LoadList<CanceledActRecord>(CanceledFile)
                .OrderByDescending(x => x.CanceledAt)
                .ToList();
        }

        public static void AddCanceledAct(Пополнение_фонда act)
        {
            var list = LoadList<CanceledActRecord>(CanceledFile);
            list.Add(new CanceledActRecord
            {
                RecordId = Guid.NewGuid().ToString(),
                CanceledAt = DateTime.Now,
                CanceledBy = UserSession.CurrentUserName,
                FundId = act.Код_фонда,
                LibraryName = act.Фонд_библиотеки?.Библиотека?.Название_библиотеки ?? "Неизвестно",
                FundName = act.Фонд_библиотеки?.Название_фонда ?? "Неизвестно",
                EmployeeId = act.Код_сотрудника,
                EmployeeName = act.Сотрудники?.FullName ?? "Неизвестно",
                TypeId = act.Код_типа,
                TypeName = act.Тип_литературы?.Название_типа ?? "Неизвестно",
                ReplenishDate = act.Дата_пополнения,
                PublishDate = act.Дата_издания,
                Source = act.Название_источника_литературы,
                Publisher = act.Издательство,
                Quantity = act.Количество_экземпляров ?? 0
            });
            SaveList(CanceledFile, list);
        }

        public static void RemoveCanceledAct(string recordId)
        {
            var list = LoadList<CanceledActRecord>(CanceledFile);
            list.RemoveAll(x => x.RecordId == recordId);
            SaveList(CanceledFile, list);
        }

        public static List<EmployeeTransferRecord> GetEmployeeTransfers(int employeeId)
        {
            return LoadList<EmployeeTransferRecord>(TransfersFile)
                .Where(x => x.EmployeeId == employeeId)
                .OrderBy(x => x.TransferDate)
                .ToList();
        }

        public static void AddTransferRecord(int employeeId, string employeeName, string fromLib, string toLib, string actionType)
        {
            var list = LoadList<EmployeeTransferRecord>(TransfersFile);
            list.Add(new EmployeeTransferRecord
            {
                EmployeeId = employeeId,
                EmployeeName = employeeName,
                FromLibrary = fromLib,
                ToLibrary = toLib,
                TransferDate = DateTime.Now,
                ActionType = actionType
            });
            SaveList(TransfersFile, list);
        }
    }
}