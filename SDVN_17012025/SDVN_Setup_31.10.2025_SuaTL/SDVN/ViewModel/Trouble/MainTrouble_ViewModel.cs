using DocumentFormat.OpenXml.Drawing.Charts;
using LiveCharts;
using MySql.Data.MySqlClient;
using SDVN.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace SDVN.ViewModel.Trouble
{
    public class MainTrouble_ViewModel : BaseViewModel
    {
        #region Variables
        public ObservableCollection<ProductionLine> Lines { get; set; } = new ObservableCollection<ProductionLine>();
        public ObservableCollection<Machine> Machines { get; set; } = new ObservableCollection<Machine>();
        public ObservableCollection<int> Years { get; set; } = new ObservableCollection<int>();
        public ObservableCollection<int> Months { get; set; } = new ObservableCollection<int>();
        public ICommand FindDayCommand { get; set; }
        public ICommand FindMonthCommand { get; set; }
        public ICommand FindYearCommand { get; set; }
        private ObservableCollection<ParetoItem> _ListAlarmDays;
        public ObservableCollection<ParetoItem> ListAlarmDays
        {
            get => _ListAlarmDays;
            set
            {
                _ListAlarmDays = value;
                OnPropertyChanged(nameof(ListAlarmDays));
            }
        }
        private ObservableCollection<ParetoItem> _ListAlarmMonths;
        public ObservableCollection<ParetoItem> ListAlarmMonths
        {
            get => _ListAlarmMonths;
            set
            {
                _ListAlarmMonths = value;
                OnPropertyChanged(nameof(ListAlarmMonths));
            }
        }
        private ObservableCollection<ParetoItem> _ListAlarmYears;
        public ObservableCollection<ParetoItem> ListAlarmYears
        {
            get => _ListAlarmYears;
            set
            {
                _ListAlarmYears = value;
                OnPropertyChanged(nameof(ListAlarmYears));
            }
        }
        private DateTime _selectedDate;
        public DateTime selectedDate
        {
            get => _selectedDate;
            set
            {
                _selectedDate = value;
                OnPropertyChanged(nameof(selectedDate));
                //LoadDayPlanForSelectedMachineAndDate();
            }
        }
        private int _selectedYear;
        public int SelectedYear
        {
            get => _selectedYear;
            set
            {
                _selectedYear = value;
                OnPropertyChanged(nameof(SelectedYear));
            }
        }

        private int _selectedYearEnd;
        public int SelectedYearEnd
        {
            get => _selectedYearEnd;
            set
            {
                _selectedYearEnd = value;
                OnPropertyChanged(nameof(SelectedYearEnd));
            }
        }

        private int _selectedMonth;
        public int SelectedMonth
        {
            get => _selectedMonth;
            set
            {
                _selectedMonth = value;
                OnPropertyChanged(nameof(SelectedMonth));
            }
        }
        private ProductionLine _selectedLine;
        public ProductionLine SelectedLine
        {
            get => _selectedLine;
            set
            {
                _selectedLine = value;
                OnPropertyChanged(nameof(SelectedLine));
                LoadMachinesByLine(_selectedLine?.LineID ?? 0);
            }
        }

        private Machine _selectedMachine;
        public Machine SelectedMachine
        {
            get => _selectedMachine;
            set
            {
                _selectedMachine = value;
                OnPropertyChanged(nameof(SelectedMachine));
                //LoadDayPlanForSelectedMachineAndDate();
            }
        }
        string connectionString = "";
        public MysqlHelper MainMySql { get; private set; }
        public List<KeyValuePair<ParetoMetric, string>> MetricOptions { get; } =
        new List<KeyValuePair<ParetoMetric, string>>
        {
            new KeyValuePair<ParetoMetric,string>(ParetoMetric.RecoveryTimeSeconds, "Recovery Time (h)"),
            new KeyValuePair<ParetoMetric,string>(ParetoMetric.Count, "Count")
        };
        private ChartValues<double> _frequencyValues = new ChartValues<double>();
        public ChartValues<double> FrequencyValues
        {
            get => _frequencyValues;
            set { _frequencyValues = value; OnPropertyChanged(nameof(FrequencyValues)); }
        }

        private ChartValues<double> _cumulativeValues = new ChartValues<double>();
        public ChartValues<double> CumulativeValues
        {
            get => _cumulativeValues;
            set { _cumulativeValues = value; OnPropertyChanged(nameof(CumulativeValues)); }
        }
        private List<string> _labels = new List<string>();
        public List<string> Labels
        {
            get => _labels;
            set { _labels = value; OnPropertyChanged(nameof(Labels)); }
        }

        // Nhãn cột (hiển thị số/thời gian)
        public Func<LiveCharts.ChartPoint, string> LabelFormatter { get; }

        // Đổi giữa hai chế độ Pareto
        private ParetoMetric _selectedMetric = ParetoMetric.RecoveryTimeSeconds;
        public ParetoMetric SelectedMetric
        {
            get => _selectedMetric;
            set
            {
                if (_selectedMetric != value)
                {
                    _selectedMetric = value;
                    OnPropertyChanged(nameof(SelectedMetric));
                    // Rebuild khi người dùng đổi trên ComboBox
                    //Rebuild();
                    //UpdateParetoChart(ListAlarmDays, _selectedMetric);
                }
            }
        }
        private int _topN = 0;
        public int TopN
        {
            get => _topN;
            set { _topN = value; OnPropertyChanged(nameof(TopN)); Rebuild(); }
        }
        #endregion
        // Dữ liệu nguồn (được set từ VM khác sau khi query xong)
        private IEnumerable<AlarmList> _source = Enumerable.Empty<AlarmList>();
        private ObservableCollection<Alarm> _ListAlarm;
        public ObservableCollection<Alarm> ListAlarm
        {
            get => _ListAlarm;
            set
            {
                _ListAlarm = value;
                OnPropertyChanged(nameof(ListAlarm));
            }
        }
        
        public MainTrouble_ViewModel()
        {
            try
            {
                LabelFormatter = chartPoint => chartPoint.Y.ToString("N2");
                SelectedMonth = DateTime.Now.Month;
                SelectedYear = DateTime.Now.Year;
                selectedDate = DateTime.Now.Date;

                MainMySql = new MysqlHelper();
                connectionString = MainMySql.ConnectionString();
                LoadLines();
                Months = new ObservableCollection<int>();
                for (int i = 1; i <= 12; i++)
                {
                    Months.Add(i);
                }
                Years = MainMySql.LoadAvailableYears();
                FindDayCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    LoadParetoByDay();
                });
                FindMonthCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    LoadParetoByMonth();
                });
                FindYearCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    LoadParetoByYear(SelectedYear, SelectedYearEnd);
                });
                ListAlarmDays = new ObservableCollection<ParetoItem>();
                ListAlarmMonths = new ObservableCollection<ParetoItem>();
                ListAlarmYears = new ObservableCollection<ParetoItem>();
            }
            catch (Exception ex)
            {
                //MessageBox.Show("Lỗi khi tải danh sách Máy: " + ex.Message);
            }
            
        }
        private void Rebuild()
        {
            // Nhóm theo mã lỗi (AlarmNo). Bạn có thể gộp thêm theo ErrorName nếu cần.
            var groups = _source
                .GroupBy(r => r.AlarmNo ?? string.Empty)
                .Select(g =>
                {
                    // Tổng RecoveryTime theo giây: ưu tiên tính từ (End - Start) để chính xác tuyệt đối.
                    // (Trường RecoveryTime trong AlarmList là giờ, nhưng có thể không luôn đồng bộ nếu sau này bạn thay đổi)
                    double totalSeconds = g.Sum(x =>
                    {
                        var sec = (x.EndTime - x.StartTime).TotalSeconds;
                        return sec < 0 ? 0 : sec; // đề phòng dữ liệu lệch
                    });

                    int occurrences = g.Count();
                    string errorCode = g.Key;
                    string errorName = g.FirstOrDefault()?.Message ?? ""; // nếu muốn show tooltip

                    return new
                    {
                        ErrorCode = errorCode,
                        ErrorName = errorName,
                        TotalSeconds = totalSeconds,
                        Count = occurrences
                    };
                });

            // Chọn metric để sort + build giá trị
            Func<dynamic, double> metricSelector = SelectedMetric == ParetoMetric.Count
                ? (Func<dynamic, double>)(x => (double)x.Count)
                : (Func<dynamic, double>)(x => x.TotalSeconds);

            var sorted = groups
                .Where(x => metricSelector(x) > 0) // bỏ các lỗi không đóng góp
                .OrderByDescending(metricSelector)
                .ToList();

            if (TopN > 0) sorted = sorted.Take(TopN).ToList();

            // Build trục X (Labels) = ErrorCode
            Labels = sorted.Select(x => (string)x.ErrorCode).ToList();

            // Tần suất (cột)
            var freq = sorted.Select(metricSelector).ToList();

            // Cumulative %
            double total = freq.Sum();
            var cumulative = new List<double>();
            double run = 0;
            foreach (var v in freq)
            {
                run += v;
                double pct = (total > 0) ? (run / total * 100.0) : 0;
                cumulative.Add(pct);
            }

            // Đổ vào ChartValues
            FrequencyValues = new ChartValues<double>(freq);
            CumulativeValues = new ChartValues<double>(cumulative);

            // Notify các thuộc tính khác nếu bạn bind thêm vào UI (ví dụ dynamic MaxValue)
            OnPropertyChanged(nameof(FrequencyValues));
            OnPropertyChanged(nameof(CumulativeValues));
            OnPropertyChanged(nameof(Labels));
        }
        public void SetSource(IEnumerable<AlarmList> records, ParetoMetric? metricOverride = null)
        {
            _source = records ?? Enumerable.Empty<AlarmList>();
            if (metricOverride.HasValue) _selectedMetric = metricOverride.Value;
            Rebuild();
        }
        private void LoadMachinesByLine(int lineID)
        {
            Machines.Clear();
            if (lineID == 0) return;

            Machines.Add(new Machine { MachineID = -1, MachineName = "All" });

            using (var conn = new MySqlConnection(connectionString))
            using (var cmd = new MySqlCommand("SELECT MachineID, MachineName, LineID FROM machine WHERE LineID = @lineID AND MachineName <> 'Spare'", conn))
            {
                cmd.Parameters.AddWithValue("@lineID", lineID);
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Machines.Add(new Machine
                        {
                            MachineID = reader.GetInt32("MachineID"),
                            MachineName = reader.GetString("MachineName"),
                            LineID = reader.GetInt32("LineID")
                        });
                    }
                }
            }
            SelectedMachine = Machines.FirstOrDefault();
        }
        private void LoadLines()
        {
            Lines.Clear();
            using (var conn = new MySqlConnection(connectionString))
            using (var cmd = new MySqlCommand("SELECT LineID, LineName FROM productionLine", conn))
            {
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Lines.Add(new ProductionLine
                        {
                            LineID = reader.GetInt32("LineID"),
                            LineName = reader.GetString("LineName")
                        });
                    }
                }
            }
            SelectedLine = Lines.FirstOrDefault();
        }
        
        public void LoadParetoByDay()
        {
            if (SelectedLine == null || selectedDate == DateTime.MinValue) return;

            ListAlarmDays.Clear();
            var day = selectedDate.Date;

            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                var sql = @"
SELECT 
    m.MachineName,
    t.ErrorCode,
    t.ErrorName_Vie AS ErrorName,
    /* Tổng thời gian theo GIỜ */
    SUM(
        GREATEST(
            TIMESTAMPDIFF(SECOND, e.StartTime, IFNULL(e.EndTime, e.StartTime)),
            0
        )
    ) / 3600.0 AS RecoveryTime,
    COUNT(*) AS Cnt
FROM errorevent e
JOIN machine   m ON e.MachineID   = m.MachineID
JOIN errortype t ON e.ErrorTypeID = t.ErrorTypeID
WHERE m.LineID = @lineID
  AND DATE(e.StartTime) = @day
";

                if (SelectedMachine?.MachineID != -1)
                    sql += "  AND e.MachineID = @machineID\n";

                sql += @"
GROUP BY m.MachineName, t.ErrorCode, t.ErrorName_Vie
ORDER BY RecoveryTime DESC, Cnt DESC LIMIT 30;";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@lineID", SelectedLine.LineID);
                    cmd.Parameters.AddWithValue("@day", day);
                    if (SelectedMachine?.MachineID != -1)
                        cmd.Parameters.AddWithValue("@machineID", SelectedMachine.MachineID);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            ListAlarmDays.Add(new ParetoItem
                            {
                                MachineName = reader.IsDBNull(reader.GetOrdinal("MachineName")) ? "" : reader.GetString("MachineName"),
                                ErrorCode = reader.IsDBNull(reader.GetOrdinal("ErrorCode")) ? "" : reader.GetString("ErrorCode"),
                                ErrorName = reader.IsDBNull(reader.GetOrdinal("ErrorName")) ? "" : reader.GetString("ErrorName"),
                                RecoveryTime = reader.IsDBNull(reader.GetOrdinal("RecoveryTime")) ? 0.0 : reader.GetDouble("RecoveryTime"),
                                Count = reader.IsDBNull(reader.GetOrdinal("Cnt")) ? 0 : reader.GetInt32("Cnt")
                            });
                        }
                    }
                }
                UpdateParetoChart(ListAlarmDays, SelectedMetric);
            }

            // DataGrid bind:
            // myDataGrid.ItemsSource = null;
            // myDataGrid.ItemsSource = ListAlarmDays;
        }
        public void LoadParetoByMonth()
        {
            if (SelectedLine == null || selectedDate == DateTime.MinValue) return;

            ListAlarmMonths.Clear();

          //  int year = selectedDate.Year;
            int year = SelectedYear;   // lấy từ combobox năm
            int month = SelectedMonth;

            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                var sql = @"
SELECT 
    m.MachineName,
    t.ErrorCode,
    t.ErrorName_Vie AS ErrorName,
    /* Tổng thời gian theo GIỜ trong THÁNG */
    SUM(
        GREATEST(
            TIMESTAMPDIFF(SECOND, e.StartTime, IFNULL(e.EndTime, e.StartTime)),
            0
        )
    ) / 3600.0 AS RecoveryTime,
    COUNT(*) AS Cnt
FROM errorevent e
JOIN machine   m ON e.MachineID   = m.MachineID
JOIN errortype t ON e.ErrorTypeID = t.ErrorTypeID
WHERE m.LineID = @lineID
  AND YEAR(e.StartTime)  = @year
  AND MONTH(e.StartTime) = @month
";

                if (SelectedMachine?.MachineID != -1)
                    sql += "  AND e.MachineID = @machineID\n";

                sql += @"
GROUP BY m.MachineName, t.ErrorCode, t.ErrorName_Vie
ORDER BY RecoveryTime DESC, Cnt DESC LIMIT 30;";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@lineID", SelectedLine.LineID);
                    cmd.Parameters.AddWithValue("@year", year);
                    cmd.Parameters.AddWithValue("@month", month);
                    if (SelectedMachine?.MachineID != -1)
                        cmd.Parameters.AddWithValue("@machineID", SelectedMachine.MachineID);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            ListAlarmMonths.Add(new ParetoItem
                            {
                                MachineName = reader.IsDBNull(reader.GetOrdinal("MachineName")) ? "" : reader.GetString("MachineName"),
                                ErrorCode = reader.IsDBNull(reader.GetOrdinal("ErrorCode")) ? "" : reader.GetString("ErrorCode"),
                                ErrorName = reader.IsDBNull(reader.GetOrdinal("ErrorName")) ? "" : reader.GetString("ErrorName"),
                                RecoveryTime = reader.IsDBNull(reader.GetOrdinal("RecoveryTime")) ? 0.0 : reader.GetDouble("RecoveryTime"),
                                Count = reader.IsDBNull(reader.GetOrdinal("Cnt")) ? 0 : reader.GetInt32("Cnt")
                            });
                        }
                    }
                }

                // Cập nhật biểu đồ Pareto theo metric đang chọn (RecoveryTime / Count)
                UpdateParetoChart(ListAlarmMonths, SelectedMetric);
            }

            // Nếu cần bind lại DataGrid:
            // myDataGrid.ItemsSource = null;
            // myDataGrid.ItemsSource = ListAlarmDays;
        }
        public void LoadParetoByYear(int fromYear, int toYear)
        {
            if (SelectedLine == null || fromYear <= 0 || toYear <= 0) return;

            ListAlarmYears.Clear();

            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string sql = @"
SELECT 
    m.MachineName,
    t.ErrorCode,
    t.ErrorName_Vie AS ErrorName,
    /* Tổng thời gian theo GIỜ trong NĂM/KHOẢNG NĂM */
    SUM(
        GREATEST(
            TIMESTAMPDIFF(SECOND, e.StartTime, IFNULL(e.EndTime, e.StartTime)),
            0
        )
    ) / 3600.0 AS RecoveryTime,
    COUNT(*) AS Cnt
FROM errorevent e
JOIN machine   m ON e.MachineID   = m.MachineID
JOIN errortype t ON e.ErrorTypeID = t.ErrorTypeID
WHERE m.LineID = @lineID
";

                if (fromYear == toYear)
                {
                    sql += "  AND YEAR(e.StartTime) = @year\n";
                }
                else
                {
                    sql += "  AND YEAR(e.StartTime) BETWEEN @fromYear AND @toYear\n";
                }

                if (SelectedMachine?.MachineID != -1)
                    sql += "  AND e.MachineID = @machineID\n";

                sql += @"
GROUP BY m.MachineName, t.ErrorCode, t.ErrorName_Vie
ORDER BY RecoveryTime DESC, Cnt DESC LIMIT 30;";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@lineID", SelectedLine.LineID);

                    if (fromYear == toYear)
                    {
                        cmd.Parameters.AddWithValue("@year", fromYear);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@fromYear", fromYear);
                        cmd.Parameters.AddWithValue("@toYear", toYear);
                    }

                    if (SelectedMachine?.MachineID != -1)
                        cmd.Parameters.AddWithValue("@machineID", SelectedMachine.MachineID);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            ListAlarmYears.Add(new ParetoItem
                            {
                                MachineName = reader.IsDBNull(reader.GetOrdinal("MachineName")) ? "" : reader.GetString("MachineName"),
                                ErrorCode = reader.IsDBNull(reader.GetOrdinal("ErrorCode")) ? "" : reader.GetString("ErrorCode"),
                                ErrorName = reader.IsDBNull(reader.GetOrdinal("ErrorName")) ? "" : reader.GetString("ErrorName"),
                                RecoveryTime = reader.IsDBNull(reader.GetOrdinal("RecoveryTime")) ? 0.0 : reader.GetDouble("RecoveryTime"),
                                Count = reader.IsDBNull(reader.GetOrdinal("Cnt")) ? 0 : reader.GetInt32("Cnt")
                            });
                        }
                    }
                }

                // Cập nhật Pareto chart
                UpdateParetoChart(ListAlarmYears, SelectedMetric);
            }

            // Nếu muốn bind lại DataGrid:
            // myDataGrid.ItemsSource = null;
            // myDataGrid.ItemsSource = ListAlarmDays;
        }

        public void UpdateParetoChart(IEnumerable<ParetoItem> items, ParetoMetric metric)
        {
            // 1) Gộp theo lỗi (ErrorCode + ErrorName)
            var grouped = items
                .GroupBy(x => new { x.ErrorCode, x.ErrorName })
                .Select(g => new
                {
                    Label = string.IsNullOrWhiteSpace(g.Key.ErrorName) ? g.Key.ErrorCode : $"{g.Key.ErrorCode}",
                    TotalHours = g.Sum(z => Math.Max(0, z.RecoveryTime)), // RecoveryTime đã là GIỜ
                    TotalCount = g.Sum(z => z.Count) > 0 ? g.Sum(z => z.Count) : g.Count()
                });

            // 2) Chọn metric & sắp xếp giảm dần
            Func<dynamic, double> pick = metric == ParetoMetric.Count
                ? (Func<dynamic, double>)(x => (double)x.TotalCount)
                : (Func<dynamic, double>)(x => (double)x.TotalHours);

            var sorted = grouped.Where(x => pick(x) > 0)
                                .OrderByDescending(pick)
                                .ThenBy(x => x.Label)
                                .ToList();

            // 3) Build Labels, Frequency (cột), Cumulative % (đường)

            //var labels = sorted.Select(x => x.Label).ToList();
            var labels = sorted.Select(x => (string)x.Label).ToList();
            var freq = sorted.Select(pick).ToList();

            double sum = freq.Sum();
            double run = 0;
            var cum = new List<double>(freq.Count);
            foreach (var v in freq) { run += v; cum.Add(sum > 0 ? run / sum * 100.0 : 0); }

            // 4) Gán vào properties đang Bind của LiveCharts
            Labels = labels;                                   // List<string>
            FrequencyValues = new LiveCharts.ChartValues<double>(freq);
            CumulativeValues = new LiveCharts.ChartValues<double>(cum);

            // (optional) cập nhật tiêu đề/nhãn nếu bạn bind theo SelectedMetric
            SelectedMetric = metric;

            // Notify nếu cần
            OnPropertyChanged(nameof(Labels));
            OnPropertyChanged(nameof(FrequencyValues));
            OnPropertyChanged(nameof(CumulativeValues));
            OnPropertyChanged(nameof(SelectedMetric));
        }
    }

    public enum ParetoMetric
    {
        RecoveryTimeSeconds, // Pareto theo tổng thời gian khắc phục (giây)
        Count                // Pareto theo số lần xảy ra
    }
    public class ParetoItem
    {
        public string MachineName { get; set; }
        public string ErrorCode { get; set; }
        public string ErrorName { get; set; }
        public double RecoveryTime { get; set; }
        public int Count { get; set; }
    }
}
