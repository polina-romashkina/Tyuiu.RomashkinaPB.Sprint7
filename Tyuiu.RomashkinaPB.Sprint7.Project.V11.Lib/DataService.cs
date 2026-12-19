using System;
using System.Collections.Generic;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;


namespace Tyuiu.RomashkinaPB.Sprint7.Project.V11.Lib
{
    public sealed class EmployeeRecord
    {
        public string FullName { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public DateTime BirthDate { get; set; }
        public string Position { get; set; } = string.Empty;
        public DateTime HireDate { get; set; }
        public int ExperienceYears { get; set; }
        public string Education { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public decimal Salary { get; set; }
    }
        public sealed class HrStatistics
        {
            public int Count { get; init; }
            public decimal SalarySum { get; init; }
            public decimal SalaryAverage { get; init; }
            public decimal SalaryMin { get; init; }
            public decimal SalaryMax { get; init; }
            public Dictionary<string, decimal> SalaryByDepartment { get; init; } = new();
        }
    public class DataService
    {
        private const char Separator = ';';

        public List<EmployeeRecord> LoadFromCsv(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
                throw new ArgumentException("Путь к CSV-файлу не задан.", nameof(path));
            if (!File.Exists(path))
                throw new FileNotFoundException("CSV-файл не найден.", path);

            var result = new List<EmployeeRecord>();
            string[] lines = File.ReadAllLines(path, Encoding.UTF8);

            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                // Пропускаем заголовок, если он есть
                if (i == 0 && line.StartsWith("FullName;", StringComparison.OrdinalIgnoreCase))
                    continue;

                string[] p = line.Split(Separator);
                if (p.Length < 10)
                    throw new FormatException($"Строка {i + 1} содержит меньше 10 полей.");

                result.Add(new EmployeeRecord
                {
                    FullName = p[0].Trim(),
                    Address = p[1].Trim(),
                    Phone = p[2].Trim(),
                    BirthDate = DateTime.Parse(p[3].Trim(), CultureInfo.InvariantCulture),
                    Position = p[4].Trim(),
                    HireDate = DateTime.Parse(p[5].Trim(), CultureInfo.InvariantCulture),
                    ExperienceYears = int.Parse(p[6].Trim(), CultureInfo.InvariantCulture),
                    Education = p[7].Trim(),
                    Department = p[8].Trim(),
                    Salary = decimal.Parse(p[9].Trim().Replace(',', '.'), CultureInfo.InvariantCulture)
                });
            }

            return result;
        }

        public void SaveToCsv(string path, IEnumerable<EmployeeRecord> records)
        {
            if (string.IsNullOrWhiteSpace(path))
                throw new ArgumentException("Путь к CSV-файлу не задан.", nameof(path));
            if (records == null)
                throw new ArgumentNullException(nameof(records));

            var lines = new List<string>
            {
                "FullName;Address;Phone;BirthDate;Position;HireDate;ExperienceYears;Education;Department;Salary"
            };

            foreach (EmployeeRecord r in records)
            {
                lines.Add(string.Join(Separator,
                    Escape(r.FullName),
                    Escape(r.Address),
                    Escape(r.Phone),
                    r.BirthDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                    Escape(r.Position),
                    r.HireDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                    r.ExperienceYears.ToString(CultureInfo.InvariantCulture),
                    Escape(r.Education),
                    Escape(r.Department),
                    r.Salary.ToString(CultureInfo.InvariantCulture)));
            }

            File.WriteAllLines(path, lines, Encoding.UTF8);
        }

        public List<EmployeeRecord> FilterAndSearch(
            IEnumerable<EmployeeRecord> source,
            string? searchText,
            string? departmentFilter,
            string sortBy = "FullName",
            bool descending = false)
        {
            IEnumerable<EmployeeRecord> query = source ?? Enumerable.Empty<EmployeeRecord>();

            if (!string.IsNullOrWhiteSpace(departmentFilter) && departmentFilter != "Все")
            {
                query = query.Where(e => string.Equals(e.Department, departmentFilter, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                string term = searchText.Trim();
                query = query.Where(e =>
                e.FullName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    e.Position.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    e.Department.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    e.Phone.Contains(term, StringComparison.OrdinalIgnoreCase));
            }

            query = sortBy switch
            {
                "Salary" => descending ? query.OrderByDescending(e => e.Salary) : query.OrderBy(e => e.Salary),
                "ExperienceYears" => descending ? query.OrderByDescending(e => e.ExperienceYears) : query.OrderBy(e => e.ExperienceYears),
                "Department" => descending ? query.OrderByDescending(e => e.Department) : query.OrderBy(e => e.Department),
                _ => descending ? query.OrderByDescending(e => e.FullName) : query.OrderBy(e => e.FullName)
            };

            return query.ToList();
        }

        public HrStatistics CalculateStatistics(IEnumerable<EmployeeRecord> records)
        {
            List<EmployeeRecord> list = records?.ToList() ?? new List<EmployeeRecord>();
            if (list.Count == 0)
            {
                return new HrStatistics();
            }

            Dictionary<string, decimal> byDept = list
                .GroupBy(e => string.IsNullOrWhiteSpace(e.Department) ? "Без отдела" : e.Department)
                .ToDictionary(g => g.Key, g => g.Sum(x => x.Salary));

            return new HrStatistics
            {
                Count = list.Count,
                SalarySum = list.Sum(e => e.Salary),
                SalaryAverage = list.Average(e => e.Salary),
                SalaryMin = list.Min(e => e.Salary),
                SalaryMax = list.Max(e => e.Salary),
                SalaryByDepartment = byDept
            };
        }

        private static string Escape(string value) => (value ?? string.Empty).Replace(';', ',');
    }
}
