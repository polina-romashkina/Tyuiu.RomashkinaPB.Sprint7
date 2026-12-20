using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.RomashkinaPB.Sprint7.Project.V11.Lib;

namespace Tyuiu.RomashkinaPB.Sprint7.Project.V11.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidSaveLoadFilterAndStatistics()
        {
            string tempPath = Path.Combine(Path.GetTempPath(), $"hr_test_{Guid.NewGuid():N}.csv");

            try
            {
                var service = new DataService();
                var initial = new List<EmployeeRecord>
                {
                    new()
                    {
                        FullName = "Иванов Иван Иванович",
                        Address = "ул. Ленина, 10",
                        Phone = "+79001112233",
                        BirthDate = new DateTime(1990, 5, 12),
                        Position = "Инженер",
                        HireDate = new DateTime(2020, 1, 15),
                        ExperienceYears = 6,
                        Education = "Высшее",
                        Department = "ИТ",
                        Salary = 100000m
                    },
                    new()
                    {
                        FullName = "Петрова Анна Сергеевна",
                        Address = "ул. Республики, 25",
                        Phone = "+79004445566",
                        BirthDate = new DateTime(1995, 9, 3),
                        Position = "Кадровик",
                        HireDate = new DateTime(2022, 3, 1),
                        ExperienceYears = 4,
                        Education = "Высшее",
                        Department = "HR",
                        Salary = 60000m
                    }
                };

                service.SaveToCsv(tempPath, initial);
                List<EmployeeRecord> loaded = service.LoadFromCsv(tempPath);

                Assert.AreEqual(2, loaded.Count);

                List<EmployeeRecord> filtered = service.FilterAndSearch(loaded, "Иван", "ИТ");
                Assert.AreEqual(1, filtered.Count);
                Assert.AreEqual("Иванов Иван Иванович", filtered[0].FullName);

                HrStatistics stats = service.CalculateStatistics(loaded);
                Assert.AreEqual(2, stats.Count);
                Assert.AreEqual(160000m, stats.SalarySum);
                Assert.AreEqual(80000m, stats.SalaryAverage);
                Assert.AreEqual(60000m, stats.SalaryMin);
                Assert.AreEqual(100000m, stats.SalaryMax);
            }
            finally
            {
                if (File.Exists(tempPath))
                    File.Delete(tempPath);
            }
        }
    }
}
