using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

using Tyuiu.RomashkinaPB.Sprint7.Project.V11.Lib;

namespace Tyuiu.RomashkinaPB.Sprint7.Project.V11
{
    public partial class FormMain : Form
    {
        private readonly DataService _dataService = new();
        private List<EmployeeRecord> _allEmployees = new();
        private BindingList<EmployeeRecord> _viewEmployees = new();

        public FormMain()
        {
            InitializeComponent();
            ConfigureGrid();
            BindDesignerEvents();

        }

        private void ConfigureGrid()
        {
            dataGridViewSpisok_RPB.AutoGenerateColumns = false;
            dataGridViewSpisok_RPB.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewSpisok_RPB.MultiSelect = false;

            ColumnФио.DataPropertyName = nameof(EmployeeRecord.FullName);
            ColumnОтдел.DataPropertyName = nameof(EmployeeRecord.Department);
            ColumnДолжность.DataPropertyName = nameof(EmployeeRecord.Position);
            ColumnТелефон.DataPropertyName = nameof(EmployeeRecord.Phone);
            ColumnСтаж.DataPropertyName = nameof(EmployeeRecord.ExperienceYears);
            ColumnОклад.DataPropertyName = nameof(EmployeeRecord.Salary);

            dataGridViewSpisok_RPB.DataSource = _viewEmployees;
        }

        private void BindDesignerEvents()
        {
            toolStripButtonOpen_RPB.Click += (_, _) => OpenCsv();
            toolStripButtonSave_RPB.Click += (_, _) => SaveCsv();
            toolStripButtonNew_RPB.Click += (_, _) => ClearInputs();
            toolStripButtonAdd_RPB.Click += (_, _) => AddEmployee();
            toolStripButtonDelete_RPB.Click += (_, _) => DeleteSelectedEmployee();
            toolStripButtonHelp_RPB.Click += (_, _) => ShowAbout();

            ToolStripMenuItemFile_RPB.DropDownItems.Clear();
            ToolStripMenuItemFile_RPB.DropDownItems.Add("Открыть CSV...", null, (_, _) => OpenCsv());
            ToolStripMenuItemFile_RPB.DropDownItems.Add("Сохранить CSV...", null, (_, _) => SaveCsv());
            ToolStripMenuItemFile_RPB.DropDownItems.Add(new ToolStripSeparator());
            ToolStripMenuItemFile_RPB.DropDownItems.Add("Выход", null, (_, _) => Close());

            ToolStripMenuItemHelp_RPB.DropDownItems.Clear();
            ToolStripMenuItemHelp_RPB.DropDownItems.Add("О программе / Руководство", null, (_, _) => ShowAbout());

            dataGridViewSpisok_RPB.SelectionChanged += (_, _) => LoadSelectedToInputs();
        }

        private void OpenCsv()
        {
            using var dialog = new OpenFileDialog
            {
                Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*"
            };

            if (dialog.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                _allEmployees = _dataService.LoadFromCsv(dialog.FileName);
                RefreshGridAndChart();
                SetStatus($"Загружено записей: {_allEmployees.Count}");
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Ошибка загрузки", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SaveCsv()
        {
            using var dialog = new SaveFileDialog
            {
                Filter = "CSV files (*.csv)|*.csv",
                FileName = "Employees_V11.csv"
            };

            if (dialog.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                _dataService.SaveToCsv(dialog.FileName, _allEmployees);
                SetStatus("Данные сохранены в CSV.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Ошибка сохранения", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private EmployeeRecord ReadInputs()
        {
            DateTime.TryParse(textBoxДата_RPB.Text.Trim(), CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime birthDate);
            DateTime.TryParse(textBoxНайм_RPB.Text.Trim(), CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime hireDate);
            int.TryParse(textBoxСтаж_RPB.Text.Trim(), out int experience);
            decimal.TryParse(textBoxОклад_RPB.Text.Trim().Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal salary);

            return new EmployeeRecord
            {
                FullName = textBoxФИО_RPB.Text.Trim(),
                Department = string.IsNullOrWhiteSpace(textBoxПодразделение_RPB.Text) ? "Общий" : textBoxПодразделение_RPB.Text.Trim(),
                Position = textBoxДолжность_RPB.Text.Trim(),
                Education = textBoxОбразование_RPB.Text.Trim(),
                Phone = textBoxТелефон_RPB.Text.Trim(),
                Address = textBoxАдрес_RPB.Text.Trim(),
                BirthDate = birthDate,
                HireDate = hireDate,
                ExperienceYears = experience,
                Salary = salary
            };
        }

        private void AddEmployee()
        {
            EmployeeRecord record = ReadInputs();
            if (string.IsNullOrWhiteSpace(record.FullName))
            {
                MessageBox.Show(this, "Укажите ФИО сотрудника.", "Проверка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _allEmployees.Add(record);
            RefreshGridAndChart();
            SetStatus($"Добавлен сотрудник. Всего: {_allEmployees.Count}");
        }

        private void DeleteSelectedEmployee()
        {
            if (dataGridViewSpisok_RPB.CurrentRow?.DataBoundItem is not EmployeeRecord selected)
                return;

            _allEmployees.Remove(selected);
            RefreshGridAndChart();
            SetStatus($"Удалено. Всего: {_allEmployees.Count}");
        }

        private void LoadSelectedToInputs()
        {
            if (dataGridViewSpisok_RPB.CurrentRow?.DataBoundItem is not EmployeeRecord selected)
                return;

            textBoxФИО_RPB.Text = selected.FullName;
            textBoxПодразделение_RPB.Text = selected.Department;
            textBoxДолжность_RPB.Text = selected.Position;
            textBoxОбразование_RPB.Text = selected.Education;
            textBoxТелефон_RPB.Text = selected.Phone;
            textBoxАдрес_RPB.Text = selected.Address;
            textBoxДата_RPB.Text = selected.BirthDate == default ? string.Empty : selected.BirthDate.ToString("yyyy-MM-dd");
            textBoxНайм_RPB.Text = selected.HireDate == default ? string.Empty : selected.HireDate.ToString("yyyy-MM-dd");
            textBoxСтаж_RPB.Text = selected.ExperienceYears.ToString(CultureInfo.InvariantCulture);
            textBoxОклад_RPB.Text = selected.Salary.ToString(CultureInfo.InvariantCulture);
        }

        private void ClearInputs()
        {
            textBoxФИО_RPB.Clear();
            textBoxПодразделение_RPB.Clear();
            textBoxДолжность_RPB.Clear();
            textBoxОбразование_RPB.Clear();
            textBoxТелефон_RPB.Clear();
            textBoxАдрес_RPB.Clear();
            textBoxДата_RPB.Clear();
            textBoxНайм_RPB.Clear();
            textBoxСтаж_RPB.Clear();
            textBoxОклад_RPB.Clear();
        }

        private void RefreshGridAndChart()
        {
            _viewEmployees = new BindingList<EmployeeRecord>(_allEmployees.ToList());
            dataGridViewSpisok_RPB.DataSource = _viewEmployees;

            HrStatistics stats = _dataService.CalculateStatistics(_allEmployees);
            UpdateChart(stats);
        }

        private Dictionary<string, decimal> _departmentSalaries = new();

        private void UpdateChart(HrStatistics stats)
        {
            _departmentSalaries = stats.SalaryByDepartment ?? new Dictionary<string, decimal>();

            chartФОТ_RPB.Paint -= ChartFot_Paint;
            chartФОТ_RPB.Paint += ChartFot_Paint;
            chartФОТ_RPB.Invalidate();
        }

        private void ChartFot_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Color.White);

            if (_departmentSalaries.Count == 0)
            {
                using var fontEmpty = new Font("Segoe UI", 9f);
                g.DrawString("Нет данных для графика", fontEmpty, Brushes.Gray, 12, 12);
                return;
            }

            int width = chartФОТ_RPB.ClientSize.Width;
            int height = chartФОТ_RPB.ClientSize.Height;
            int bottomMargin = 28;
            int topMargin = 24;
            int usableHeight = Math.Max(20, height - topMargin - bottomMargin);

            decimal maxVal = _departmentSalaries.Values.Max();
            if (maxVal <= 0) maxVal = 1;

            var items = _departmentSalaries.ToList();
            float slotWidth = (float)width / items.Count;
            float barWidth = Math.Max(18f, slotWidth * 0.55f);

            using var barBrush = new SolidBrush(Color.SteelBlue);
            using var labelFont = new Font("Segoe UI", 8.5f);

            for (int i = 0; i < items.Count; i++)
            {
                string dept = items[i].Key;
                decimal sum = items[i].Value;

                float barHeight = (float)(sum / maxVal) * usableHeight;
                float x = i * slotWidth + (slotWidth - barWidth) / 2f;
                float y = topMargin + (usableHeight - barHeight);

                g.FillRectangle(barBrush, x, y, barWidth, barHeight);
                g.DrawString($"{sum:0}", labelFont, Brushes.Black, x, Math.Max(2, y - 16));
                g.DrawString(dept, labelFont, Brushes.Black, x, height - bottomMargin + 6);
            }
        }
        private void SetStatus(string text)
        {
            if (statusStrip_RPB.Items.OfType<ToolStripStatusLabel>().FirstOrDefault() is { } statusLabel)
            {
                statusLabel.Text = text;
            }
        }

        private void ShowAbout()
        {
            using var about = new FormAbout();
            about.ShowDialog(this);
        }
    }
}
    
