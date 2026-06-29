using ClosedXML.Excel;
using DocumentFormat.OpenXml.ExtendedProperties;
using LiveCharts;
using MySql.Data.MySqlClient;
using SDVN.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace SDVN.ViewModel.Trouble
{
    public class TroubleList_ViewModel : BaseViewModel
    {
        public ChartValues<int> FrequencyValues { get; set; }
        public ChartValues<double> CumulativeValues { get; set; }
        public List<string> Labels { get; set; }
        public ObservableCollection<ProductionLine> Lines { get; set; } = new ObservableCollection<ProductionLine>();
        public ObservableCollection<Machine> Machines { get; set; } = new ObservableCollection<Machine>();
        public ObservableCollection<int> Years { get; set; } = new ObservableCollection<int>();
        public ObservableCollection<int> Months { get; set; } = new ObservableCollection<int>();
        public ICommand FindDayCommand { get; set; }
        public ICommand ExcelDayCommand { get; set; }
        public ICommand FindMonthCommand { get; set; }
        public ICommand ExcelMonthCommand { get; set; }
        public ICommand FindYearCommand { get; set; }
        public ICommand ExcelYearCommand { get; set; }

        private ObservableCollection<AlarmList> _ListAlarmDays;
        public ObservableCollection<AlarmList> ListAlarmDays
        {
            get => _ListAlarmDays;
            set
            {
                _ListAlarmDays = value;
                OnPropertyChanged(nameof(ListAlarmDays));
            }
        }
        private ObservableCollection<AlarmList> _ListAlarmMonths;
        public ObservableCollection<AlarmList> ListAlarmMonths
        {
            get => _ListAlarmMonths;
            set
            {
                _ListAlarmMonths = value;
                OnPropertyChanged(nameof(ListAlarmMonths));
            }
        }
        private ObservableCollection<AlarmList> _ListAlarmYears;
        public ObservableCollection<AlarmList> ListAlarmYears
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
        public TroubleList_ViewModel()
        {

            try
            {

            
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
                //LoadDayAlarm();
                LoadAlarmDays();
            });
            ExcelDayCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
            {
                ExportExcelAlarmDays();       
            });
             FindMonthCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
            {
                LoadAlarmByMonth();
            });
             ExcelMonthCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
            {
                ExportExcelAlarmMonth();           
            });           
            FindYearCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
            {
                //LoadDayAlarm();
                LoadAlarmByYearRange(SelectedYear, SelectedYearEnd);
            });
            ExcelYearCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
            {
                ExportExcelAlarmYear();
            });
                ListAlarmDays = new ObservableCollection<AlarmList>();
            ListAlarmMonths = new ObservableCollection<AlarmList>();
            ListAlarmYears = new ObservableCollection<AlarmList>();
            }
            catch (Exception ex)
            {
                //MessageBox.Show("Lỗi khi tải danh sách Máy: " + ex.Message);
            }
        }
        private string FormatDurationHms(double hours)
        {
            if (hours < 0) hours = 0;

            var totalSeconds = (int)Math.Round(hours * 3600.0, MidpointRounding.AwayFromZero);
            var ts = TimeSpan.FromSeconds(totalSeconds);

            int h = (int)ts.TotalHours;     // lấy tổng giờ (không bị reset về 0 sau 24h)
            int m = ts.Minutes;
            int s = ts.Seconds;

            return $"{h}h {m}m {s}s";
        }
        private void LoadAlarmDays()
        {
            try
            {
                if (SelectedLine == null || selectedDate == DateTime.MinValue)
                    return;

                ListAlarmDays.Clear();

                var day = selectedDate.Date;

                using (var conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    // Lấy toàn bộ lỗi trong NGÀY, đánh số thứ tự xuất hiện per (MachineID, ErrorTypeID)
                    var sql = @"
WITH filtered AS (
    SELECT 
        e.EventID, e.MachineID, e.ErrorTypeID, e.StartTime, e.EndTime, e.Notes,
        m.MachineName, m.LineID,
        t.ErrorCode, t.ErrorName_Vie
    FROM errorevent e
    JOIN machine m    ON e.MachineID   = m.MachineID
    JOIN errortype t  ON e.ErrorTypeID = t.ErrorTypeID
    WHERE m.LineID = @lineID
      AND DATE(e.StartTime) = @day
),
numbered AS (
    SELECT
        EventID,
        MachineID,
        MachineName,
        ErrorTypeID,
        ErrorCode,
        ErrorName_Vie,
        StartTime,
        EndTime,
        Notes,
        ROW_NUMBER() OVER (PARTITION BY MachineID, ErrorTypeID ORDER BY StartTime) AS OccurNo,
        TIMESTAMPDIFF(SECOND, StartTime, IFNULL(EndTime, StartTime)) / 3600.0 AS RecoveryTimeHours
    FROM filtered
    /** optional filter by machine will be appended **/
)
SELECT
    MachineName,
    ErrorCode,
    ErrorName_Vie,
    OccurNo,
    StartTime AS LatestStart,
    IFNULL(EndTime, StartTime) AS LatestEnd,
    RecoveryTimeHours
FROM numbered
";

                    // Thêm lọc máy nếu có chọn
                    if (SelectedMachine?.MachineID != -1)
                    {
                        // Thêm WHERE vào CTE numbered bằng cách bọc nó
                        sql = @"
WITH filtered AS (
    SELECT 
        e.EventID, e.MachineID, e.ErrorTypeID, e.StartTime, e.EndTime, e.Notes,
        m.MachineName, m.LineID,
        t.ErrorCode, t.ErrorName_Vie
    FROM errorevent e
    JOIN machine m    ON e.MachineID   = m.MachineID
    JOIN errortype t  ON e.ErrorTypeID = t.ErrorTypeID
    WHERE m.LineID = @lineID
      AND DATE(e.StartTime) = @day
),
numbered AS (
    SELECT
        EventID,
        MachineID,
        MachineName,
        ErrorTypeID,
        ErrorCode,
        ErrorName_Vie,
        StartTime,
        EndTime,
        Notes,
        ROW_NUMBER() OVER (PARTITION BY MachineID, ErrorTypeID ORDER BY StartTime) AS OccurNo,
        TIMESTAMPDIFF(SECOND, StartTime, IFNULL(EndTime, StartTime)) / 3600.0 AS RecoveryTimeHours
    FROM filtered
    WHERE MachineID = @machineID
)
SELECT
    MachineName,
    ErrorCode,
    ErrorName_Vie,
    OccurNo,
    StartTime AS LatestStart,
    IFNULL(EndTime, StartTime) AS LatestEnd,
    RecoveryTimeHours
FROM numbered
";
                    }

                    // Thêm ORDER BY StartTime DESC (mới nhất lên đầu)
                    sql += "\nORDER BY LatestStart DESC;";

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
                                // Đọc thời gian (đã IFNULL EndTime ở SQL)
                                var startTime = reader.GetDateTime("LatestStart");
                                var endTime = reader.GetDateTime("LatestEnd");

                                ListAlarmDays.Add(new AlarmList
                                {
                                    MachineName = reader.IsDBNull(reader.GetOrdinal("MachineName")) ? "" : reader.GetString("MachineName"),
                                    StartTime = startTime,
                                    EndTime = endTime,
                                    // Map sang model hiện tại:
                                    AlarmNo = reader.IsDBNull(reader.GetOrdinal("ErrorCode")) ? "" : reader.GetString("ErrorCode"),
                                    Count = reader.IsDBNull(reader.GetOrdinal("OccurNo")) ? 0 : reader.GetInt32("OccurNo"), // thứ tự xuất hiện
                                    Message = reader.IsDBNull(reader.GetOrdinal("ErrorName_Vie")) ? "" : reader.GetString("ErrorName_Vie"),
                                    RecoveryTime = reader.IsDBNull(reader.GetOrdinal("RecoveryTimeHours")) ? 0.0 : reader.GetDouble("RecoveryTimeHours")
                                });
                            }
                        }
                    }
                }

                // Binding DataGrid
                // alarmGrid.AutoGenerateColumns = true;
                // alarmGrid.DataSource = null;
                // alarmGrid.DataSource = ListAlarmDays;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách cảnh báo: " + ex.Message);
            }
        }
        private void ExportExcelAlarmDays()
        {
            try
            {
                if (ListAlarmDays == null || ListAlarmDays.Count == 0)
                    return;

                var day = selectedDate.Date;
                string exportFolder = Path.Combine(
    Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
    "ExportedAlarm"
);

                if (!Directory.Exists(exportFolder))
                    Directory.CreateDirectory(exportFolder);

                // Làm sạch tên để tránh lỗi path
                string Safe(string s)
                {
                    if (string.IsNullOrWhiteSpace(s)) return "";
                    foreach (var c in Path.GetInvalidFileNameChars())
                        s = s.Replace(c, '_');
                    return s.Trim();
                }

                string lineName = Safe(SelectedLine.LineName);

                // Nếu có chọn máy thì thêm, không thì bỏ
                string machinePart = "";
                if (SelectedMachine != null && SelectedMachine.MachineID != -1)
                {
                    machinePart = "_" + Safe(SelectedMachine.MachineName);
                }

                // TÊN FILE: thêm máy nếu có
                string exportPath = Path.Combine(
                    exportFolder,
                    $"Alarm_Day{day:ddMMyyyy}{machinePart}_{lineName}_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"
                );

                using (var workbook = new XLWorkbook())
                {
                    var ws = workbook.Worksheets.Add("Alarm");
                    int startRow = 3;

                    // ===== TITLE =====
                    ws.Cell("A1").Value =
                        $"Alarm List - {SelectedLine.LineName}" +
                        (SelectedMachine?.MachineID != -1 ? $" - {SelectedMachine.MachineName}" : " - ALL") +
                        $" - {day:dd/MM/yyyy}";

                    ws.Range("A1:G1").Merge();
                    ws.Cell("A1").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Cell("A1").Style.Font.Bold = true;
                    ws.Cell("A1").Style.Font.FontSize = 18;

                    // ===== HEADER =====
                    ws.Cell(2, 1).Value = "Machine";
                    ws.Cell(2, 2).Value = "AlarmNo";
                    ws.Cell(2, 3).Value = "Message";
                    ws.Cell(2, 4).Value = "Count";
                    ws.Cell(2, 5).Value = "StartTime";
                    ws.Cell(2, 6).Value = "EndTime";
                    ws.Cell(2, 7).Value = "Recovery (h)";

                    var header = ws.Range("A2:G2");
                    header.Style.Font.Bold = true;
                    header.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    header.Style.Fill.BackgroundColor = XLColor.LightGray;
                    header.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    header.Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                    // ===== DATA: LẤY ĐÚNG DATA GRID ĐANG HIỂN THỊ =====
                    for (int i = 0; i < ListAlarmDays.Count; i++)
                    {
                        var a = ListAlarmDays[i];
                        int r = startRow + i;

                        ws.Cell(r, 1).Value = a.MachineName;
                        ws.Cell(r, 2).Value = a.AlarmNo;
                        ws.Cell(r, 3).Value = a.Message;
                        ws.Cell(r, 4).Value = a.Count;

                        // DateTime thật (không ToString)
                        ws.Cell(r, 5).Value = a.StartTime;
                        ws.Cell(r, 6).Value = a.EndTime;

                        ws.Cell(r, 7).Value = FormatDurationHms(a.RecoveryTime);
                    }

                    // ===== FORMAT =====
                    ws.Column(5).Style.NumberFormat.Format = "dd/MM/yyyy HH:mm:ss";
                    ws.Column(6).Style.NumberFormat.Format = "dd/MM/yyyy HH:mm:ss";


                    ws.Columns(1, 7).AdjustToContents();
                    ws.SheetView.FreezeRows(2);

                    var dataRange = ws.Range($"A2:G{startRow + ListAlarmDays.Count - 1}");
                    dataRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    dataRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                    workbook.SaveAs(exportPath);
                }

                MessageBox.Show("Export Excel thành công! tại " + exportPath);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi export Excel: " + ex.Message);
            }
        }    
        private void LoadAlarmByMonth()
        {
            try
            {
                if (SelectedLine == null || selectedDate == DateTime.MinValue)
                    return;

                ListAlarmMonths.Clear();

                // int year = selectedDate.Year;
                int year = SelectedYear;   // lấy từ combobox năm
                int month = SelectedMonth;

                using (var conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    var sql = @"
WITH filtered AS (
    SELECT 
        e.EventID, e.MachineID, e.ErrorTypeID, e.StartTime, e.EndTime, e.Notes,
        m.MachineName, m.LineID,
        t.ErrorCode, t.ErrorName_Vie
    FROM errorevent e
    JOIN machine m    ON e.MachineID   = m.MachineID
    JOIN errortype t  ON e.ErrorTypeID = t.ErrorTypeID
    WHERE m.LineID = @lineID
      AND YEAR(e.StartTime)  = @year
      AND MONTH(e.StartTime) = @month
),
numbered AS (
    SELECT
        EventID,
        MachineID,
        MachineName,
        ErrorTypeID,
        ErrorCode,
        ErrorName_Vie,
        StartTime,
        EndTime,
        Notes,
        ROW_NUMBER() OVER (
            PARTITION BY MachineID, ErrorTypeID 
            ORDER BY StartTime
        ) AS OccurNo,
        TIMESTAMPDIFF(SECOND, StartTime, IFNULL(EndTime, StartTime)) / 3600.0 AS RecoveryTimeHours
    FROM filtered
    /** optional filter by machine below **/
)
SELECT
    MachineName,
    ErrorCode,
    ErrorName_Vie,
    OccurNo,
    StartTime,
    IFNULL(EndTime, StartTime) AS EndTime,
    RecoveryTimeHours
FROM numbered
";

                    if (SelectedMachine?.MachineID != -1)
                        sql += "WHERE MachineID = @machineID\n";

                    sql += "ORDER BY StartTime DESC;"; // mới nhất lên đầu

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
                                var startTime = reader.GetDateTime("StartTime");
                                var endTime = reader.GetDateTime("EndTime");

                                ListAlarmMonths.Add(new AlarmList
                                {
                                    MachineName = reader.GetString("MachineName"),
                                    StartTime = startTime,
                                    EndTime = endTime,
                                    AlarmNo = reader.GetString("ErrorCode"),      // map sang model hiện có
                                    Count = reader.GetInt32("OccurNo"),         // thứ tự xuất hiện trong THÁNG
                                    Message = reader.GetString("ErrorName_Vie"),
                                    RecoveryTime = reader.GetDouble("RecoveryTimeHours")
                                });
                            }
                        }
                    }
                }

                // alarmGrid.DataSource = null;
                // alarmGrid.DataSource = ListAlarmDays;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách cảnh báo theo tháng: " + ex.Message);
            }
        }
        private void ExportExcelAlarmMonth()
        {
            try
            {
                if (ListAlarmMonths == null || ListAlarmMonths.Count == 0)
                    return;

                var month = selectedDate.Month;
                string exportFolder = Path.Combine(
    Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
    "ExportedAlarm"
);

                if (!Directory.Exists(exportFolder))
                    Directory.CreateDirectory(exportFolder);

                // Làm sạch tên để tránh lỗi path
                string Safe(string s)
                {
                    if (string.IsNullOrWhiteSpace(s)) return "";
                    foreach (var c in Path.GetInvalidFileNameChars())
                        s = s.Replace(c, '_');
                    return s.Trim();
                }

                string lineName = Safe(SelectedLine.LineName);

                // Nếu có chọn máy thì thêm, không thì bỏ
                string machinePart = "";
                if (SelectedMachine != null && SelectedMachine.MachineID != -1)
                {
                    machinePart = "_" + Safe(SelectedMachine.MachineName);
                }

                // TÊN FILE: thêm máy nếu có
                string exportPath = Path.Combine(
                    exportFolder,
                    $"Alarm_Month{month}{machinePart}_{lineName}_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"
                );

                using (var workbook = new XLWorkbook())
                {
                    var ws = workbook.Worksheets.Add("Alarm");
                    int startRow = 3;

                    // ===== TITLE =====
                    ws.Cell("A1").Value =
                        $"Alarm List - {SelectedLine.LineName}" +
                        (SelectedMachine?.MachineID != -1 ? $" - {SelectedMachine.MachineName}" : " - ALL") +
                        $" - Month {month}";

                    ws.Range("A1:G1").Merge();
                    ws.Cell("A1").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Cell("A1").Style.Font.Bold = true;
                    ws.Cell("A1").Style.Font.FontSize = 18;

                    // ===== HEADER =====
                    ws.Cell(2, 1).Value = "Machine";
                    ws.Cell(2, 2).Value = "AlarmNo";
                    ws.Cell(2, 3).Value = "Message";
                    ws.Cell(2, 4).Value = "Count";
                    ws.Cell(2, 5).Value = "StartTime";
                    ws.Cell(2, 6).Value = "EndTime";
                    ws.Cell(2, 7).Value = "Recovery (h)";

                    var header = ws.Range("A2:G2");
                    header.Style.Font.Bold = true;
                    header.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    header.Style.Fill.BackgroundColor = XLColor.LightGray;
                    header.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    header.Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                    // ===== DATA: LẤY ĐÚNG DATA GRID ĐANG HIỂN THỊ =====
                    for (int i = 0; i < ListAlarmMonths.Count; i++)
                    {
                        var a = ListAlarmMonths[i];
                        int r = startRow + i;

                        ws.Cell(r, 1).Value = a.MachineName;
                        ws.Cell(r, 2).Value = a.AlarmNo;
                        ws.Cell(r, 3).Value = a.Message;
                        ws.Cell(r, 4).Value = a.Count;

                        // DateTime thật (không ToString)
                        ws.Cell(r, 5).Value = a.StartTime;
                        ws.Cell(r, 6).Value = a.EndTime;

                        ws.Cell(r, 7).Value = FormatDurationHms(a.RecoveryTime);
                    }

                    // ===== FORMAT =====
                    ws.Column(5).Style.NumberFormat.Format = "dd/MM/yyyy HH:mm:ss";
                    ws.Column(6).Style.NumberFormat.Format = "dd/MM/yyyy HH:mm:ss";


                    ws.Columns(1, 7).AdjustToContents();
                    ws.SheetView.FreezeRows(2);

                    var dataRange = ws.Range($"A2:G{startRow + ListAlarmMonths.Count - 1}");
                    dataRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    dataRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                    workbook.SaveAs(exportPath);
                }

                MessageBox.Show("Export Excel thành công! tại " + exportPath);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi export Excel: " + ex.Message);
            }
        }
      
        private void LoadAlarmByYearRange(int fromYear, int toYear)
        {
            try
            {
                if (SelectedLine == null || fromYear <= 0 || toYear <= 0)
                    return;

                // Chuẩn hoá khoảng năm
                if (fromYear > toYear)
                {
                    var tmp = fromYear;
                    fromYear = toYear;
                    toYear = tmp;
                }

                ListAlarmYears.Clear();

                // Dùng mốc ngày để tận dụng index, tránh YEAR() trên cột StartTime
                var periodStart = new DateTime(fromYear, 1, 1);                 // inclusive
                var periodEndEx = new DateTime(toYear + 1, 1, 1);               // exclusive

                using (var conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    var sql = @"
WITH filtered AS (
    SELECT 
        e.EventID, e.MachineID, e.ErrorTypeID, e.StartTime, e.EndTime, e.Notes,
        m.MachineName, m.LineID,
        t.ErrorCode, t.ErrorName_Vie
    FROM errorevent e
    JOIN machine m    ON e.MachineID   = m.MachineID
    JOIN errortype t  ON e.ErrorTypeID = t.ErrorTypeID
    WHERE m.LineID = @lineID
      AND e.StartTime >= @startDate
      AND e.StartTime <  @endDateEx
),
numbered AS (
    SELECT
        EventID,
        MachineID,
        MachineName,
        ErrorTypeID,
        ErrorCode,
        ErrorName_Vie,
        StartTime,
        EndTime,
        Notes,
        ROW_NUMBER() OVER (
            PARTITION BY MachineID, ErrorTypeID 
            ORDER BY StartTime
        ) AS OccurNo,
        TIMESTAMPDIFF(SECOND, StartTime, IFNULL(EndTime, StartTime)) / 3600.0 AS RecoveryTimeHours
    FROM filtered
    /** optional filter by machine below **/
)
SELECT
    MachineName,
    ErrorCode,
    ErrorName_Vie,
    OccurNo,
    StartTime,
    IFNULL(EndTime, StartTime) AS EndTime,
    RecoveryTimeHours
FROM numbered
";

                    if (SelectedMachine?.MachineID != -1)
                        sql += "WHERE MachineID = @machineID\n";

                    sql += "ORDER BY StartTime DESC;"; // mới nhất lên đầu

                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@lineID", SelectedLine.LineID);
                        cmd.Parameters.AddWithValue("@startDate", periodStart);
                        cmd.Parameters.AddWithValue("@endDateEx", periodEndEx);
                        if (SelectedMachine?.MachineID != -1)
                            cmd.Parameters.AddWithValue("@machineID", SelectedMachine.MachineID);

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                var startTime = reader.GetDateTime("StartTime");
                                var endTime = reader.GetDateTime("EndTime");

                                ListAlarmYears.Add(new AlarmList
                                {
                                    MachineName = reader.GetString("MachineName"),
                                    StartTime = startTime,
                                    EndTime = endTime,
                                    AlarmNo = reader.GetString("ErrorCode"),
                                    Count = reader.GetInt32("OccurNo"),
                                    Message = reader.GetString("ErrorName_Vie"),
                                    RecoveryTime = reader.GetDouble("RecoveryTimeHours")
                                });
                            }
                        }
                    }
                }

                // alarmGrid.DataSource = null;
                // alarmGrid.DataSource = ListAlarmDays;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách cảnh báo theo năm: " + ex.Message);
            }
        }
        private void ExportExcelAlarmYear()
        {
            try
            {
                if (ListAlarmYears == null || ListAlarmYears.Count == 0)
                    return;

                var year = selectedDate.Year;
                string exportFolder = Path.Combine(
    Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
    "ExportedAlarm"
);

                if (!Directory.Exists(exportFolder))
                    Directory.CreateDirectory(exportFolder);

                // Làm sạch tên để tránh lỗi path
                string Safe(string s)
                {
                    if (string.IsNullOrWhiteSpace(s)) return "";
                    foreach (var c in Path.GetInvalidFileNameChars())
                        s = s.Replace(c, '_');
                    return s.Trim();
                }

                string lineName = Safe(SelectedLine.LineName);

                // Nếu có chọn máy thì thêm, không thì bỏ
                string machinePart = "";
                if (SelectedMachine != null && SelectedMachine.MachineID != -1)
                {
                    machinePart = "_" + Safe(SelectedMachine.MachineName);
                }

                // TÊN FILE: thêm máy nếu có
                string exportPath = Path.Combine(
                    exportFolder,
                    $"Alarm_Year{year}{machinePart}_{lineName}_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"
                );

                using (var workbook = new XLWorkbook())
                {
                    var ws = workbook.Worksheets.Add("Alarm");
                    int startRow = 3;

                    // ===== TITLE =====
                    ws.Cell("A1").Value =
                        $"Alarm List - {SelectedLine.LineName}" +
                        (SelectedMachine?.MachineID != -1 ? $" - {SelectedMachine.MachineName}" : " - ALL") +
                        $" - Year";

                    ws.Range("A1:G1").Merge();
                    ws.Cell("A1").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Cell("A1").Style.Font.Bold = true;
                    ws.Cell("A1").Style.Font.FontSize = 18;

                    // ===== HEADER =====
                    ws.Cell(2, 1).Value = "Machine";
                    ws.Cell(2, 2).Value = "AlarmNo";
                    ws.Cell(2, 3).Value = "Message";
                    ws.Cell(2, 4).Value = "Count";
                    ws.Cell(2, 5).Value = "StartTime";
                    ws.Cell(2, 6).Value = "EndTime";
                    ws.Cell(2, 7).Value = "Recovery (h)";

                    var header = ws.Range("A2:G2");
                    header.Style.Font.Bold = true;
                    header.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    header.Style.Fill.BackgroundColor = XLColor.LightGray;
                    header.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    header.Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                    // ===== DATA: LẤY ĐÚNG DATA GRID ĐANG HIỂN THỊ =====
                    for (int i = 0; i < ListAlarmYears.Count; i++)
                    {
                        var a = ListAlarmYears[i];
                        int r = startRow + i;

                        ws.Cell(r, 1).Value = a.MachineName;
                        ws.Cell(r, 2).Value = a.AlarmNo;
                        ws.Cell(r, 3).Value = a.Message;
                        ws.Cell(r, 4).Value = a.Count;

                        // DateTime thật (không ToString)
                        ws.Cell(r, 5).Value = a.StartTime;
                        ws.Cell(r, 6).Value = a.EndTime;

                        ws.Cell(r, 7).Value = FormatDurationHms(a.RecoveryTime);
                    }

                    // ===== FORMAT =====
                    ws.Column(5).Style.NumberFormat.Format = "dd/MM/yyyy HH:mm:ss";
                    ws.Column(6).Style.NumberFormat.Format = "dd/MM/yyyy HH:mm:ss";


                    ws.Columns(1, 7).AdjustToContents();
                    ws.SheetView.FreezeRows(2);

                    var dataRange = ws.Range($"A2:G{startRow + ListAlarmYears.Count - 1}");
                    dataRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    dataRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                    workbook.SaveAs(exportPath);
                }

                MessageBox.Show("Export Excel thành công! tại " + exportPath);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi export Excel: " + ex.Message);
            }
        }

        private void LoadLines()
        {
            try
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
            catch (Exception ex)
            {
                //MessageBox.Show("Lỗi khi tải danh sách Line: " + ex.Message);
            }
        }
        private void LoadMachinesByLine(int lineID)
        {
            try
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
            catch (Exception ex)
            {
                //MessageBox.Show("Lỗi khi tải danh sách Máy: " + ex.Message);
            }
            
        }
    }
}
