using MaterialDesignThemes.Wpf;
using MySql.Data.MySqlClient;
using SDVN.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace SDVN.ViewModel
{
    public class Setting_ViewModel : BaseViewModel
    {
        public Setting_ViewModel() 
        {
            ServerManager = TCPServerManager.Instance;
            string exePath = System.Reflection.Assembly.GetExecutingAssembly().Location;
            appFolder = System.IO.Path.GetDirectoryName(exePath);
            SettingConfigPath = appFolder + settingFileName;
            selectedDate = DateTime.Today;
            StartShift1Text = FormatDateTimeEN(selectedDate.AddHours(6));
            EndShift1Text = FormatDateTimeEN(selectedDate.AddHours(14));

            StartShift2Text = FormatDateTimeEN(selectedDate.AddHours(14));
            EndShift2Text = FormatDateTimeEN(selectedDate.AddHours(22));

            StartExceed1Text = FormatDateTimeEN(selectedDate.AddHours(10));
            EndExceed1Text = FormatDateTimeEN(selectedDate.AddHours(11));

            StartExceed2Text = FormatDateTimeEN(selectedDate.AddHours(19));
            EndExceed2Text = FormatDateTimeEN(selectedDate.AddHours(20));

            StartExceedOT1Text = FormatDateTimeEN(selectedDate.AddHours(12));
            EndExceedOT1Text = FormatDateTimeEN(selectedDate.AddHours(12));

            StartExceedOT2Text = FormatDateTimeEN(selectedDate.AddHours(12));
            EndExceedOT2Text = FormatDateTimeEN(selectedDate.AddHours(12));
            Months = new ObservableCollection<int>();
            for (int i = 1; i <= 12; i++)
            {
                Months.Add(i);
            }
            SelectedMonth = DateTime.Now.Month;
            SelectedYear = DateTime.Now.Year;
            MainMySql = new MysqlHelper();
            connectionString = MainMySql.ConnectionString();
            LoadLines();
            LoadAvailableYears();

            PreviewTextCommand = new RelayCommand<TextCompositionEventArgs>((p) => { return true; }, (p) =>
            {
                OnPreviewTextInput(p);
            });
            ConnectPLCCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
            {
                ConnectPLC();
            });
            DisconnectPLCCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
            {
                Disconnect();
            });
            UpdateDayPlanCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
            {
                UpdateDailyPlans();
                //UpdateDayPlan();
            });
            UpdateAllPlanCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
            {
                //UpdateDailyPlans();
                //UpdateDayPlan();
                UpdateAllPlans();
            });
            UpdateAllMonthPlanCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
            {
                UpdateAllMonthPlans();
            });
            UpdateChartDayCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
            {
                RecalculateRatiosByDay(selectedDate, SelectedLine, SelectedMachine);
            });
            FindDayCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
            {
                LoadDailyPlan();
                
            });
            FindMonthCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
            {
                //LoadMonthlyPlan();
                LoadMonthlyPlan_Table_PlanProduction();
            });
            UpdatePlanMonthCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
            {
                UpdateMonthlyPlans();
            });

            UpdateChartMonthCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
            {
                RecalculateRatiosByMonth();
            });
            FindMonthProductCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
            {
                LoadMonthProductionOutput();
            });
            
            FindDayProductCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
            {
                LoadDayProductionOutput();
            });
            UpdateDayProductCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
            {
                UpdateDayProductionOutput();
            });
            UpdateMonthProductCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
            {
                UpdateMonthProduct();
            });
            LoadSettingConfig();
            CheckConnection();
        }
        #region Events
        void ConnectPLC()
        {
            try
            {
                ServerManager.Disconnect();
                if (IpPLC != null || IpPLC != "" || PortPLC != null || PortPLC != "" || SubnetPLC != null || SubnetPLC != "" || GatewayPLC != null || GatewayPLC != "")
                {
                    SettingData[0] = IpPLC;
                    SettingData[1] = PortPLC;
                    SettingData[2] = SubnetPLC;
                    SettingData[3] = GatewayPLC;
                    SaveSettingConfig();
                    int port = Convert.ToInt32(PortPLC);
                    ServerManager.Connect(port);
                    CheckConnection();
                }
                else
                {
                    MessageBox.Show("Fill Properties first!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Can't Connect to PLC!");
            }
        }
        private string FormatDateTimeEN(DateTime dt)
        {
            return dt.ToString(
                "MM/dd/yyyy h:mm:ss tt",
                new CultureInfo("en-US")
            );
        }
        void Disconnect()
        {
            try 
            {
                ServerManager.Disconnect();
                CheckConnection();
            }
            catch(Exception ex)
            {

            }
        }
        void CheckConnection()
        {
            IsStartes = ServerManager.IsStarted();
            if(IsStartes)
            {
                PLCStatusColor = Colors.Green;
                ConnectPLCStatus = "Connected";
                
            }
            else
            {
                PLCStatusColor = Colors.Red;
                ConnectPLCStatus = "Disconnected";
            }
            isConnectDB = MainMySql.TestConnection();
            if (isConnectDB)
            {
                DbStatusColor = Colors.Green;
                ConnectDbStatus = "Connected";
            }
            else
            {
                DbStatusColor = Colors.Red;
                ConnectDbStatus = "Disconnected";
            }
        }
        private void OnPreviewTextInput(object parameter)
        {
            if (parameter is TextCompositionEventArgs e)
            {
                e.Handled = !Regex.IsMatch(e.Text, "^[0-9.]$"); // Chặn ký tự không phải số
            }
        }
        private void LoadSettingConfig()
        {
            SettingData = new List<string>();
            if (File.Exists(SettingConfigPath))
            {
                //SettingData.Add("IPAddress: 127.0.0.1");
                //SettingData.Add("Port: 8080");
                //SettingData.Add("Subnet Mask: 255.255.255.0");
                //SettingData.Add("Default GateWay: ");
                //SettingData.Add("ConnectionString: server=127.0.0.1;port=3306;database=sdvn;uid=root;password=1234;SslMode=None;");
                //SaveSettingConfig();
                string json = File.ReadAllText(SettingConfigPath);
                SettingData = JsonSerializer.Deserialize<List<string>>(json);
                PortPLC = SettingData[1];
                IpPLC = SettingData[0];
                SubnetPLC = SettingData[2];
                GatewayPLC = SettingData[3];
                string[] conn = SettingData[4].Split(';');
                ServerDb = conn[0].Replace("server=", "");
                PortDb = conn[1].Replace("port=", "");
                Db = conn[2].Replace("database=", "");
            }
            else
            {
                

            }
        }
        private void SaveSettingConfig()
        {
            string json = JsonSerializer.Serialize(SettingData, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(SettingConfigPath, json);
        }

        private void UpdateDayPlan()
        {
            
            try
            {
                double dayPlan = Convert.ToInt32(DayPlan);
                if(dayPlan <= 24 && dayPlan >= 0)
                {
                    using (var conn = new MySqlConnection(connectionString))
                    using (var cmd = new MySqlCommand("UPDATE dayvalues SET TargetDayHours = @dayplan WHERE Days = @day AND MachineID = @machineID", conn))
                    {
                        cmd.Parameters.AddWithValue("@dayplan", DayPlan);
                        cmd.Parameters.AddWithValue("@day", selectedDate.Date);
                        cmd.Parameters.AddWithValue("@machineID", SelectedMachine.MachineID);
                        conn.Open();
                        int affected = cmd.ExecuteNonQuery();

                        MessageBox.Show(affected > 0 ? "Update Successful!" : "No line found to update.");
                    }
                }
                else 
                {
                    MessageBox.Show("Time of day must not exceed 24 hours");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update Error: " + ex.Message);
            }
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
        }
        private void LoadDayPlanForSelectedMachineAndDate()
        {
            if (SelectedMachine == null || selectedDate == null)
                return;

            using (var conn = new MySqlConnection(connectionString))
            using (var cmd = new MySqlCommand("SELECT TargetDayHours FROM dayvalues WHERE MachineID = @machineID AND Days = @day", conn))
            {
                cmd.Parameters.AddWithValue("@machineID", SelectedMachine.MachineID);
                cmd.Parameters.AddWithValue("@day", selectedDate.Date);

                conn.Open();
                var result = cmd.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                    DayPlan = result.ToString();
                else
                    DayPlan = string.Empty; // hoặc mặc định "24h" nếu muốn
            }
        }
        private void LoadAvailableYears()
        {
            Years.Clear();

            using (var conn = new MySqlConnection(connectionString))
            using (var cmd = new MySqlCommand("SELECT DISTINCT YEAR(Days) AS Year FROM dayvalues ORDER BY Year", conn))
            {
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Years.Add(reader.GetInt32("Year"));
                    }
                }
            }

            // Nếu muốn mặc định chọn năm hiện tại
            if (Years.Contains(DateTime.Now.Year))
                SelectedYear = DateTime.Now.Year;
        }

        private void LoadMonthlyPlan()
        {
            try
            {
                if (SelectedLine == null || SelectedMonth == 0 || SelectedYear == 0)
                    return;

                MonthlyPlans.Clear();
                var startDate = new DateTime(SelectedYear, SelectedMonth, 1);
                var endDate = startDate.AddMonths(1).AddDays(-1);

                // 1. Ensure all days/machines exist in dayvalues
                using (var conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    // Get all machines in the selected line
                    var machineList = new List<Machine>();
                    using (var cmd = new MySqlCommand("SELECT MachineID, MachineName FROM machine WHERE LineID = @lineID", conn))
                    {
                        cmd.Parameters.AddWithValue("@lineID", SelectedLine.LineID);
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                machineList.Add(new Machine
                                {
                                    MachineID = reader.GetInt32("MachineID"),
                                    MachineName = reader.GetString("MachineName")
                                });
                            }
                        }
                    }

                    // For each day and each machine, check and insert if missing
                    for (var day = startDate; day <= endDate; day = day.AddDays(1))
                    {
                        foreach (var machine in machineList)
                        {
                            // Check if exists
                            using (var checkCmd = new MySqlCommand("SELECT COUNT(*) FROM dayvalues WHERE Days = @day AND MachineID = @machineID", conn))
                            {
                                checkCmd.Parameters.AddWithValue("@day", day);
                                checkCmd.Parameters.AddWithValue("@machineID", machine.MachineID);
                                int count = Convert.ToInt32(checkCmd.ExecuteScalar());
                                if (count == 0)
                                {
                                    // Insert default row
                                    using (var insertCmd = new MySqlCommand(
                                        @"INSERT INTO dayvalues 
                                        (Days, MachineID, Operation, SmallStop, Fault, Break, Maintenance, Eat, Waiting, CheckMachinery, ChangeProductCode, Glue_CleaningPaper, Others, TargetDayHours, OEERatio, OKProductRatio, OutputRatio, ActivityRatio, StartTime_1, EndTime_1, StartTime_2, EndTime_2, StartTime_3, EndTime_3)
                                        VALUES
                                        (@day, @machineID, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 24, 0, 0, 0, 0, @StartTime_1, @EndTime_1, @StartTime_2, @EndTime_2, @StartTime_3, @EndTime_3)", conn))
                                    {
                                        var startTime_1 = day.AddHours(6);
                                        var endTime_1 = day.AddHours(14);
                                        var startTime_2 = day.AddHours(14);
                                        var endTime_2 = day.AddHours(22);
                                        var startTime_3 = day.AddHours(22);
                                        var endTime_3 = day.AddDays(1).AddHours(6);

                                        insertCmd.Parameters.AddWithValue("@day", day);
                                        insertCmd.Parameters.AddWithValue("@machineID", machine.MachineID);
                                        insertCmd.Parameters.AddWithValue("@StartTime_1", startTime_1);
                                        insertCmd.Parameters.AddWithValue("@EndTime_1", endTime_1);
                                        insertCmd.Parameters.AddWithValue("@StartTime_2", startTime_2);
                                        insertCmd.Parameters.AddWithValue("@EndTime_2", endTime_2);
                                        insertCmd.Parameters.AddWithValue("@StartTime_3", startTime_3);
                                        insertCmd.Parameters.AddWithValue("@EndTime_3", endTime_3);
                                        insertCmd.ExecuteNonQuery();
                                    }
                                }
                            }
                        }
                    }

                    // 2. Load monthly plan as before
                    string query = @"
                        SELECT dv.Days, dv.TargetDayHours, dv.StartTime_1, dv.EndTime_1, dv.StartTime_2, dv.EndTime_2, dv.StartTime_3, dv.EndTime_3, m.MachineName, l.LineName 
                        FROM dayvalues dv 
                        JOIN machine m ON dv.MachineID = m.MachineID 
                        JOIN productionLine l ON m.LineID = l.LineID 
                        WHERE m.LineID = @lineID 
                          AND dv.Days BETWEEN @start AND @end";

                    if (SelectedMachine?.MachineID != -1)
                    {
                        query += " AND m.MachineID = @machineID";
                    }

                    query += " ORDER BY dv.Days, m.MachineName";

                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@lineID", SelectedLine.LineID);
                        cmd.Parameters.AddWithValue("@start", startDate);
                        cmd.Parameters.AddWithValue("@end", endDate);

                        if (SelectedMachine?.MachineID != -1)
                            cmd.Parameters.AddWithValue("@machineID", SelectedMachine.MachineID);

                        using (var reader = cmd.ExecuteReader())
                        {
                            int dayPlanOrdinal = reader.GetOrdinal("TargetDayHours");
                            while (reader.Read())
                            {
                                MonthlyPlans.Add(new DayPlanModel
                                {
                                    Day = reader.GetDateTime("Days"),
                                    DayPlan = reader.IsDBNull(dayPlanOrdinal) ? "" : reader.GetString(dayPlanOrdinal),
                                    LineName = reader.IsDBNull(reader.GetOrdinal("LineName")) ? "" : reader.GetString("LineName"),
                                    MachineName = reader.IsDBNull(reader.GetOrdinal("MachineName")) ? "" : reader.GetString("MachineName"),
                                    StartShift_1 = reader.IsDBNull(reader.GetOrdinal("StartTime_1")) ? (DateTime?)null : reader.GetDateTime("StartTime_1"),
                                    EndShift_1 = reader.IsDBNull(reader.GetOrdinal("EndTime_1")) ? (DateTime?)null : reader.GetDateTime("EndTime_1"),
                                    StartShift_2 = reader.IsDBNull(reader.GetOrdinal("StartTime_2")) ? (DateTime?)null : reader.GetDateTime("StartTime_2"),
                                    EndShift_2 = reader.IsDBNull(reader.GetOrdinal("EndTime_2")) ? (DateTime?)null : reader.GetDateTime("EndTime_2")
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        //private void LoadMonthlyPlan_Table_PlanProduction()
        //{
        //    try
        //    {
        //        if (SelectedLine == null || SelectedMonth == 0 || SelectedYear == 0)
        //            return;

        //        MonthlyPlans.Clear();
        //        var startDate = new DateTime(SelectedYear, SelectedMonth, 1);
        //        var endDate = startDate.AddMonths(1).AddDays(-1);

        //        using (var conn = new MySqlConnection(connectionString))
        //        {
        //            conn.Open();

        //            // Lấy danh sách máy thuộc Line
        //            var machineList = new List<Machine>();
        //            using (var cmd = new MySqlCommand("SELECT MachineID, MachineName FROM machine WHERE LineID = @lineID", conn))
        //            {
        //                cmd.Parameters.AddWithValue("@lineID", SelectedLine.LineID);
        //                using (var reader = cmd.ExecuteReader())
        //                {
        //                    while (reader.Read())
        //                    {
        //                        machineList.Add(new Machine
        //                        {
        //                            MachineID = reader.GetInt32("MachineID"),
        //                            MachineName = reader.GetString("MachineName")
        //                        });
        //                    }
        //                }
        //            }

        //            // Kiểm tra và thêm dòng mặc định nếu chưa có cho từng ngày & máy
        //            for (var day = startDate; day <= endDate; day = day.AddDays(1))
        //            {
        //                foreach (var machine in machineList)
        //                {
        //                    using (var checkCmd = new MySqlCommand(
        //                        "SELECT COUNT(*) FROM plan_production WHERE Days = @day AND MachineID = @machineID", conn))
        //                    {
        //                        checkCmd.Parameters.AddWithValue("@day", day);
        //                        checkCmd.Parameters.AddWithValue("@machineID", machine.MachineID);
        //                        int count = Convert.ToInt32(checkCmd.ExecuteScalar());

        //                        if (count == 0)
        //                        {
        //                            var startTime_1 = day.AddHours(6);
        //                            var endTime_1 = day.AddHours(14);
        //                            var startTime_2 = day.AddHours(14);
        //                            var endTime_2 = day.AddHours(22);

        //                            using (var insertCmd = new MySqlCommand(
        //                                @"INSERT INTO plan_production 
        //                          (Days, MachineID, DayPlan, Target_Product, StartTime_1, EndTime_1, StartTime_2, EndTime_2)
        //                          VALUES 
        //                          (@day, @machineID, @DayPlan, @Target_Product, @StartTime_1, @EndTime_1, @StartTime_2, @EndTime_2)", conn))
        //                            {
        //                                insertCmd.Parameters.AddWithValue("@day", day);
        //                                insertCmd.Parameters.AddWithValue("@machineID", machine.MachineID);
        //                                insertCmd.Parameters.AddWithValue("@DayPlan", 24);
        //                                insertCmd.Parameters.AddWithValue("@Target_Product", 0);
        //                                insertCmd.Parameters.AddWithValue("@StartTime_1", startTime_1);
        //                                insertCmd.Parameters.AddWithValue("@EndTime_1", endTime_1);
        //                                insertCmd.Parameters.AddWithValue("@StartTime_2", startTime_2);
        //                                insertCmd.Parameters.AddWithValue("@EndTime_2", endTime_2);
        //                                insertCmd.ExecuteNonQuery();
        //                            }
        //                        }
        //                    }
        //                }
        //            }

        //            // Truy vấn toàn bộ dữ liệu kế hoạch trong tháng
        //            string query = @"
        //        SELECT dv.Days, dv.DayPlan, dv.Target_Product,
        //               dv.StartTime_1, dv.EndTime_1, 
        //               dv.StartTime_2, dv.EndTime_2,
        //               m.MachineName, m.cycleTime, l.LineName
        //        FROM plan_production dv
        //        JOIN machine m ON dv.MachineID = m.MachineID
        //        JOIN productionLine l ON m.LineID = l.LineID
        //        WHERE m.LineID = @lineID AND dv.Days BETWEEN @start AND @end";

        //            if (SelectedMachine?.MachineID != -1)
        //            {
        //                query += " AND m.MachineID = @machineID";
        //            }

        //            query += " ORDER BY dv.Days, m.MachineName";

        //            using (var cmd = new MySqlCommand(query, conn))
        //            {
        //                cmd.Parameters.AddWithValue("@lineID", SelectedLine.LineID);
        //                cmd.Parameters.AddWithValue("@start", startDate);
        //                cmd.Parameters.AddWithValue("@end", endDate);

        //                if (SelectedMachine?.MachineID != -1)
        //                    cmd.Parameters.AddWithValue("@machineID", SelectedMachine.MachineID);

        //                using (var reader = cmd.ExecuteReader())
        //                {
        //                    while (reader.Read())
        //                    {
        //                        MonthlyPlans.Add(new DayPlanModel
        //                        {
        //                            Day = reader.GetDateTime("Days"),
        //                            DayPlan = reader.IsDBNull(reader.GetOrdinal("DayPlan")) ? "" : reader.GetString("DayPlan"),
        //                            LineName = reader.IsDBNull(reader.GetOrdinal("LineName")) ? "" : reader.GetString("LineName"),
        //                            MachineName = reader.IsDBNull(reader.GetOrdinal("MachineName")) ? "" : reader.GetString("MachineName"),
        //                            TargetProduct = reader.IsDBNull(reader.GetOrdinal("Target_Product")) ? "" : reader.GetString("Target_Product"),

        //                            StartShift_1 = reader.IsDBNull(reader.GetOrdinal("StartTime_1")) ? (DateTime?)null : reader.GetDateTime("StartTime_1"),
        //                            EndShift_1 = reader.IsDBNull(reader.GetOrdinal("EndTime_1")) ? (DateTime?)null : reader.GetDateTime("EndTime_1"),
        //                            StartShift_2 = reader.IsDBNull(reader.GetOrdinal("StartTime_2")) ? (DateTime?)null : reader.GetDateTime("StartTime_2"),
        //                            EndShift_2 = reader.IsDBNull(reader.GetOrdinal("EndTime_2")) ? (DateTime?)null : reader.GetDateTime("EndTime_2"),

        //                            CycleTime = reader.IsDBNull(reader.GetOrdinal("cycleTime")) ? "" : reader.GetString("cycleTime")
        //                        });
        //                    }
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show("Lỗi khi tải kế hoạch tháng: " + ex.Message);
        //    }
        //}
        private void LoadMonthlyPlan_Table_PlanProduction()
        {
            //QUY
            //try
            //{
            //    if (SelectedLine == null || SelectedMonth == 0 || SelectedYear == 0)
            //        return;

            //    MonthlyPlans.Clear();
            //    var startDate = new DateTime(SelectedYear, SelectedMonth, 1);
            //    var endDate = startDate.AddMonths(1).AddDays(-1);

            //    using (var conn = new MySqlConnection(connectionString))
            //    {
            //        conn.Open();

            //        // Lấy danh sách máy trong Line kèm theo CycleTime
            //        var machineList = new List<Machine>();
            //        using (var cmd = new MySqlCommand("SELECT MachineID, MachineName, cycleTime FROM machine WHERE LineID = @lineID", conn))
            //        {
            //            cmd.Parameters.AddWithValue("@lineID", SelectedLine.LineID);
            //            using (var reader = cmd.ExecuteReader())
            //            {
            //                while (reader.Read())
            //                {
            //                    machineList.Add(new Machine
            //                    {
            //                        MachineID = reader.GetInt32("MachineID"),
            //                        MachineName = reader.GetString("MachineName"),
            //                        CycleTime = reader.IsDBNull(reader.GetOrdinal("cycleTime")) ? 0 : reader.GetDouble("cycleTime")
            //                    });
            //                }
            //            }
            //        }

            //        // Đảm bảo mỗi máy/ngày đều có dòng dữ liệu
            //        for (var day = startDate; day <= endDate; day = day.AddDays(1))
            //        {
            //            foreach (var machine in machineList)
            //            {
            //                using (var checkCmd = new MySqlCommand(
            //                    "SELECT COUNT(*) FROM plan_production WHERE Days = @day AND MachineID = @machineID", conn))
            //                {
            //                    checkCmd.Parameters.AddWithValue("@day", day);
            //                    checkCmd.Parameters.AddWithValue("@machineID", machine.MachineID);
            //                    int count = Convert.ToInt32(checkCmd.ExecuteScalar());

            //                    if (count == 0)
            //                    {
            //                        var startTime_1 = day.AddHours(6);
            //                        var endTime_1 = day.AddHours(18);
            //                        var startTime_2 = day.AddHours(18);
            //                        var endTime_2 = day.AddHours(6).AddDays(1);

            //                        double hours1 = (endTime_1 - startTime_1).TotalHours;
            //                        double hours2 = (endTime_2 - startTime_2).TotalHours;
            //                        double totalHours = hours1 + hours2;

            //                        double cycleTime = machine.CycleTime > 0 ? machine.CycleTime : 1;
            //                        int targetProduct = (int)Math.Floor(totalHours * 60 * 60 / cycleTime);

            //                        using (var insertCmd = new MySqlCommand(
            //                            @"INSERT INTO plan_production 
            //                      (Days, MachineID, DayPlan, Target_Product, StartTime_1, EndTime_1, StartTime_2, EndTime_2)
            //                      VALUES 
            //                      (@day, @machineID, @DayPlan, @Target_Product, @StartTime_1, @EndTime_1, @StartTime_2, @EndTime_2)", conn))
            //                        {
            //                            insertCmd.Parameters.AddWithValue("@day", day);
            //                            insertCmd.Parameters.AddWithValue("@machineID", machine.MachineID);
            //                            insertCmd.Parameters.AddWithValue("@DayPlan", totalHours);
            //                            insertCmd.Parameters.AddWithValue("@Target_Product", targetProduct);
            //                            insertCmd.Parameters.AddWithValue("@StartTime_1", startTime_1);
            //                            insertCmd.Parameters.AddWithValue("@EndTime_1", endTime_1);
            //                            insertCmd.Parameters.AddWithValue("@StartTime_2", startTime_2);
            //                            insertCmd.Parameters.AddWithValue("@EndTime_2", endTime_2);
            //                            insertCmd.ExecuteNonQuery();
            //                        }
            //                    }
            //                }
            //            }
            //        }

            //        // Truy vấn toàn bộ kế hoạch của tháng
            //        string query = @"
            //    SELECT dv.Days, dv.DayPlan, dv.Target_Product,
            //           dv.StartTime_1, dv.EndTime_1, 
            //           dv.StartTime_2, dv.EndTime_2,
            //           m.MachineName, m.cycleTime, l.LineName
            //    FROM plan_production dv
            //    JOIN machine m ON dv.MachineID = m.MachineID
            //    JOIN productionLine l ON m.LineID = l.LineID
            //    WHERE m.LineID = @lineID AND m.MachineName <> 'Spare' AND dv.Days BETWEEN @start AND @end";

            //        if (SelectedMachine?.MachineID != -1)
            //            query += " AND m.MachineID = @machineID";

            //        query += " ORDER BY dv.Days, m.MachineName";

            //        using (var cmd = new MySqlCommand(query, conn))
            //        {
            //            cmd.Parameters.AddWithValue("@lineID", SelectedLine.LineID);
            //            cmd.Parameters.AddWithValue("@start", startDate);
            //            cmd.Parameters.AddWithValue("@end", endDate);

            //            if (SelectedMachine?.MachineID != -1)
            //                cmd.Parameters.AddWithValue("@machineID", SelectedMachine.MachineID);

            //            using (var reader = cmd.ExecuteReader())
            //            {
            //                while (reader.Read())
            //                {
            //                    var start1 = reader.IsDBNull(reader.GetOrdinal("StartTime_1")) ? (DateTime?)null : reader.GetDateTime("StartTime_1");
            //                    var end1 = reader.IsDBNull(reader.GetOrdinal("EndTime_1")) ? (DateTime?)null : reader.GetDateTime("EndTime_1");
            //                    var start2 = reader.IsDBNull(reader.GetOrdinal("StartTime_2")) ? (DateTime?)null : reader.GetDateTime("StartTime_2");
            //                    var end2 = reader.IsDBNull(reader.GetOrdinal("EndTime_2")) ? (DateTime?)null : reader.GetDateTime("EndTime_2");

            //                    double hours1 = (start1 != null && end1 != null) ? (end1.Value - start1.Value).TotalHours : 0;
            //                    double hours2 = (start2 != null && end2 != null) ? (end2.Value - start2.Value).TotalHours : 0;
            //                    double totalHours = hours1 + hours2;

            //                    double cycleTime = reader.IsDBNull(reader.GetOrdinal("cycleTime")) ? 0 : reader.GetDouble("cycleTime");
            //                    //int targetProduct = cycleTime > 0 ? (int)Math.Floor(totalHours * 60 * 60 / cycleTime) : 0;
            //                    int targetProduct = reader.IsDBNull(reader.GetOrdinal("Target_Product")) ? 0 : reader.GetInt32("Target_Product");
            //                    MonthlyPlans.Add(new DayPlanModel
            //                    {
            //                        Day = reader.GetDateTime("Days"),
            //                        LineName = reader.IsDBNull(reader.GetOrdinal("LineName")) ? "" : reader.GetString("LineName"),
            //                        MachineName = reader.IsDBNull(reader.GetOrdinal("MachineName")) ? "" : reader.GetString("MachineName"),

            //                        StartShift_1 = start1,
            //                        EndShift_1 = end1,
            //                        StartShift_2 = start2,
            //                        EndShift_2 = end2,

            //                        DayPlan = totalHours.ToString("0.##"),
            //                        TargetProduct = targetProduct.ToString(),
            //                        CycleTime = cycleTime.ToString("0.##")
            //                    });
            //                }
            //            }
            //        }
            //    }
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show("Error load Month Plan: " + ex.Message);
            //}
            //try
            //{
            //    if (SelectedLine == null || SelectedMonth == 0 || SelectedYear == 0)
            //        return;

            //    MonthlyPlans.Clear();
            //    var startDate = new DateTime(SelectedYear, SelectedMonth, 1);
            //    var endDate = startDate.AddMonths(1).AddDays(-1);

            //    using (var conn = new MySqlConnection(connectionString))
            //    {
            //        conn.Open();

            //        // 1) Lấy danh sách máy trong Line kèm CycleTime
            //        var machineList = new List<Machine>();
            //        using (var cmd = new MySqlCommand(
            //            "SELECT MachineID, MachineName, cycleTime FROM machine WHERE LineID = @lineID AND MachineName <> 'Spare'", conn))
            //        {
            //            cmd.Parameters.AddWithValue("@lineID", SelectedLine.LineID);
            //            using (var reader = cmd.ExecuteReader())
            //            {
            //                while (reader.Read())
            //                {
            //                    machineList.Add(new Machine
            //                    {
            //                        MachineID = reader.GetInt32("MachineID"),
            //                        MachineName = reader.GetString("MachineName"),
            //                        CycleTime = reader.IsDBNull(reader.GetOrdinal("cycleTime")) ? 0 : reader.GetDouble("cycleTime")
            //                    });
            //                }
            //            }
            //        }

            //        // 2) Ensure row exists cho từng ngày/máy (THÊM ExceedTime_1/2)
            //        for (var day = startDate; day <= endDate; day = day.AddDays(1))
            //        {
            //            foreach (var machine in machineList)
            //            {
            //                using (var checkCmd = new MySqlCommand(
            //                    "SELECT COUNT(*) FROM plan_production WHERE Days = @day AND MachineID = @machineID", conn))
            //                {
            //                    checkCmd.Parameters.AddWithValue("@day", day.Date);
            //                    checkCmd.Parameters.AddWithValue("@machineID", machine.MachineID);
            //                    int count = Convert.ToInt32(checkCmd.ExecuteScalar());

            //                    if (count == 0)
            //                    {
            //                        var startTime_1 = day.AddHours(6);
            //                        var endTime_1 = day.AddHours(18);
            //                        var startTime_2 = day.AddHours(18);
            //                        var endTime_2 = day.AddHours(6).AddDays(1);

            //                        double hours1 = (endTime_1 - startTime_1).TotalHours;
            //                        double hours2 = (endTime_2 - startTime_2).TotalHours;

            //                        int exceed1 = 0; // phút
            //                        int exceed2 = 0; // phút
            //                        double exceedHours = (exceed1 + exceed2) / 60.0;

            //                        double totalHours = hours1 + hours2 - exceedHours;
            //                        if (totalHours < 0) totalHours = 0;

            //                        double cycleTime = machine.CycleTime > 0 ? machine.CycleTime : 1;
            //                        int targetProduct = (int)Math.Floor(totalHours * 3600 / cycleTime);

            //                        using (var insertCmd = new MySqlCommand(
            //                            @"INSERT INTO plan_production 
            //                      (Days, MachineID, DayPlan, Target_Product, StartTime_1, EndTime_1, StartTime_2, EndTime_2, ExceedTime_1, ExceedTime_2)
            //                      VALUES 
            //                      (@day, @machineID, @DayPlan, @Target_Product, @StartTime_1, @EndTime_1, @StartTime_2, @EndTime_2, @Exceed1, @Exceed2)", conn))
            //                        {
            //                            insertCmd.Parameters.AddWithValue("@day", day.Date);
            //                            insertCmd.Parameters.AddWithValue("@machineID", machine.MachineID);
            //                            insertCmd.Parameters.AddWithValue("@DayPlan", totalHours);
            //                            insertCmd.Parameters.AddWithValue("@Target_Product", targetProduct);
            //                            insertCmd.Parameters.AddWithValue("@StartTime_1", startTime_1);
            //                            insertCmd.Parameters.AddWithValue("@EndTime_1", endTime_1);
            //                            insertCmd.Parameters.AddWithValue("@StartTime_2", startTime_2);
            //                            insertCmd.Parameters.AddWithValue("@EndTime_2", endTime_2);
            //                            insertCmd.Parameters.AddWithValue("@Exceed1", exceed1);
            //                            insertCmd.Parameters.AddWithValue("@Exceed2", exceed2);

            //                            insertCmd.ExecuteNonQuery();
            //                        }
            //                    }
            //                }
            //            }
            //        }

            //        // 3) Query load tháng (THÊM dv.ExceedTime_1/2)
            //        string query = @"
            //    SELECT dv.Days, dv.DayPlan, dv.Target_Product,
            //           dv.StartTime_1, dv.EndTime_1, 
            //           dv.StartTime_2, dv.EndTime_2,
            //           dv.ExceedTime_1, dv.ExceedTime_2,
            //           m.MachineName, m.cycleTime, l.LineName
            //    FROM plan_production dv
            //    JOIN machine m ON dv.MachineID = m.MachineID
            //    JOIN productionLine l ON m.LineID = l.LineID
            //    WHERE m.LineID = @lineID
            //      AND m.MachineName <> 'Spare'
            //      AND dv.Days BETWEEN @start AND @end";

            //        if (SelectedMachine?.MachineID != -1)
            //            query += " AND m.MachineID = @machineID";

            //        query += " ORDER BY dv.Days, m.MachineName";

            //        using (var cmd = new MySqlCommand(query, conn))
            //        {
            //            cmd.Parameters.AddWithValue("@lineID", SelectedLine.LineID);
            //            cmd.Parameters.AddWithValue("@start", startDate.Date);
            //            cmd.Parameters.AddWithValue("@end", endDate.Date);

            //            if (SelectedMachine?.MachineID != -1)
            //                cmd.Parameters.AddWithValue("@machineID", SelectedMachine.MachineID);

            //            using (var reader = cmd.ExecuteReader())
            //            {
            //                while (reader.Read())
            //                {
            //                    var start1 = reader.IsDBNull(reader.GetOrdinal("StartTime_1")) ? (DateTime?)null : reader.GetDateTime("StartTime_1");
            //                    var end1 = reader.IsDBNull(reader.GetOrdinal("EndTime_1")) ? (DateTime?)null : reader.GetDateTime("EndTime_1");
            //                    var start2 = reader.IsDBNull(reader.GetOrdinal("StartTime_2")) ? (DateTime?)null : reader.GetDateTime("StartTime_2");
            //                    var end2 = reader.IsDBNull(reader.GetOrdinal("EndTime_2")) ? (DateTime?)null : reader.GetDateTime("EndTime_2");

            //                    double hours1 = (start1 != null && end1 != null) ? (end1.Value - start1.Value).TotalHours : 0;
            //                    double hours2 = (start2 != null && end2 != null) ? (end2.Value - start2.Value).TotalHours : 0;

            //                    int exceed1 = reader.IsDBNull(reader.GetOrdinal("ExceedTime_1")) ? 0 : reader.GetInt32("ExceedTime_1");
            //                    int exceed2 = reader.IsDBNull(reader.GetOrdinal("ExceedTime_2")) ? 0 : reader.GetInt32("ExceedTime_2");
            //                    if (exceed1 < 0) exceed1 = 0;
            //                    if (exceed2 < 0) exceed2 = 0;

            //                    double exceedHours = (exceed1 + exceed2) / 60.0;
            //                    double totalHours = hours1 + hours2 - exceedHours;
            //                    if (totalHours < 0) totalHours = 0;

            //                    double cycleTime = reader.IsDBNull(reader.GetOrdinal("cycleTime")) ? 0 : reader.GetDouble("cycleTime");
            //                    int targetProduct = reader.IsDBNull(reader.GetOrdinal("Target_Product")) ? 0 : reader.GetInt32("Target_Product");

            //                    MonthlyPlans.Add(new DayPlanModel
            //                    {
            //                        Day = reader.GetDateTime("Days"),
            //                        LineName = reader.IsDBNull(reader.GetOrdinal("LineName")) ? "" : reader.GetString("LineName"),
            //                        MachineName = reader.IsDBNull(reader.GetOrdinal("MachineName")) ? "" : reader.GetString("MachineName"),

            //                        StartShift_1 = start1,
            //                        EndShift_1 = end1,
            //                        ExceedTime_1 = exceed1.ToString(),

            //                        StartShift_2 = start2,
            //                        EndShift_2 = end2,
            //                        ExceedTime_2 = exceed2.ToString(),

            //                        DayPlan = totalHours.ToString("0.##"),
            //                        TargetProduct = targetProduct.ToString(),
            //                        CycleTime = cycleTime.ToString("0.##")
            //                    });
            //                }
            //            }
            //        }
            //    }
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show("Error load Month Plan: " + ex.Message);
            //}
            try
            {
                if (SelectedLine == null || SelectedMonth == 0 || SelectedYear == 0)
                    return;

                MonthlyPlans.Clear();

                var startDate = new DateTime(SelectedYear, SelectedMonth, 1).Date;
                var endNextDate = startDate.AddMonths(1).Date; // exclusive

                // helper tính giờ: null hoặc end <= start => 0
                double HoursBetween(DateTime? s, DateTime? e)
                {
                    if (!s.HasValue || !e.HasValue) return 0;
                    var h = (e.Value - s.Value).TotalHours;
                    return h > 0 ? h : 0;
                }

                using (var conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    // 1) Lấy danh sách máy trong Line kèm CycleTime (không lấy Spare)
                    var machineList = new List<Machine>();
                    using (var cmd = new MySqlCommand(
                        "SELECT MachineID, MachineName, cycleTime FROM machine WHERE LineID = @lineID AND MachineName <> 'Spare'", conn))
                    {
                        cmd.Parameters.AddWithValue("@lineID", SelectedLine.LineID);
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                machineList.Add(new Machine
                                {
                                    MachineID = reader.GetInt32("MachineID"),
                                    MachineName = reader.GetString("MachineName"),
                                    CycleTime = reader.IsDBNull(reader.GetOrdinal("cycleTime")) ? 0 : reader.GetDouble("cycleTime")
                                });
                            }
                        }
                    }

                    // 2) Ensure row exists cho từng ngày/máy (thêm các cột exceed mới = NULL)
                    for (var day = startDate; day < endNextDate; day = day.AddDays(1))
                    {
                        foreach (var machine in machineList)
                        {
                            using (var checkCmd = new MySqlCommand(
                                "SELECT COUNT(*) FROM plan_production WHERE DATE(Days) = @day AND MachineID = @machineID", conn))
                            {
                                checkCmd.Parameters.AddWithValue("@day", day.ToString("yyyy-MM-dd"));
                                checkCmd.Parameters.AddWithValue("@machineID", machine.MachineID);

                                int count = Convert.ToInt32(checkCmd.ExecuteScalar());
                                if (count == 0)
                                {
                                    var startTime_1 = day.AddHours(6);
                                    var endTime_1 = day.AddHours(18);
                                    var startTime_2 = day.AddHours(18);
                                    var endTime_2 = day.AddHours(6).AddDays(1);

                                    // mặc định exceed = null
                                    double totalHours =
                                        HoursBetween(startTime_1, endTime_1) +
                                        HoursBetween(startTime_2, endTime_2);

                                    if (totalHours < 0) totalHours = 0;

                                    double cycleTime = machine.CycleTime > 0 ? machine.CycleTime : 1;
                                    int targetProduct = (int)Math.Floor(totalHours * 3600 / cycleTime);

                                    using (var insertCmd = new MySqlCommand(@"
INSERT INTO plan_production 
(Days, MachineID, DayPlan, Target_Product,
 StartTime_1, EndTime_1, StartTime_2, EndTime_2,
 StartExceedTime_1, EndExceedTime_1, StartExceedTime_OT1, EndExceedTime_OT1,
 StartExceedTime_2, EndExceedTime_2, StartExceedTime_OT2, EndExceedTime_OT2)
VALUES
(@dayFull, @machineID, @DayPlan, @Target_Product,
 @StartTime_1, @EndTime_1, @StartTime_2, @EndTime_2,
 NULL, NULL, NULL, NULL,
 NULL, NULL, NULL, NULL);", conn))
                                    {
                                        // Days lưu chuẩn 00:00:00 (dễ query)
                                        insertCmd.Parameters.AddWithValue("@dayFull", day.Date);
                                        insertCmd.Parameters.AddWithValue("@machineID", machine.MachineID);
                                        insertCmd.Parameters.AddWithValue("@DayPlan", totalHours);
                                        insertCmd.Parameters.AddWithValue("@Target_Product", targetProduct);

                                        insertCmd.Parameters.AddWithValue("@StartTime_1", startTime_1);
                                        insertCmd.Parameters.AddWithValue("@EndTime_1", endTime_1);
                                        insertCmd.Parameters.AddWithValue("@StartTime_2", startTime_2);
                                        insertCmd.Parameters.AddWithValue("@EndTime_2", endTime_2);

                                        insertCmd.ExecuteNonQuery();
                                    }
                                }
                            }
                        }
                    }

                    // 3) Query load cả tháng (lấy thêm các cột exceed mới)
                    string query = @"
SELECT dv.Days, dv.DayPlan, dv.Target_Product,
       dv.StartTime_1, dv.EndTime_1,
       dv.StartTime_2, dv.EndTime_2,

       dv.StartExceedTime_1, dv.EndExceedTime_1,
       dv.StartExceedTime_OT1, dv.EndExceedTime_OT1,
       dv.StartExceedTime_2, dv.EndExceedTime_2,
       dv.StartExceedTime_OT2, dv.EndExceedTime_OT2,

       m.MachineName, m.cycleTime, l.LineName
FROM plan_production dv
JOIN machine m ON dv.MachineID = m.MachineID
JOIN productionLine l ON m.LineID = l.LineID
WHERE m.LineID = @lineID
  AND m.MachineName <> 'Spare'
  AND dv.Days >= @start AND dv.Days < @endNext";

                    if (SelectedMachine?.MachineID != -1)
                        query += " AND m.MachineID = @machineID";

                    query += " ORDER BY dv.Days, m.MachineName";

                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@lineID", SelectedLine.LineID);
                        cmd.Parameters.AddWithValue("@start", startDate);
                        cmd.Parameters.AddWithValue("@endNext", endNextDate);

                        if (SelectedMachine?.MachineID != -1)
                            cmd.Parameters.AddWithValue("@machineID", SelectedMachine.MachineID);

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                DateTime? GetDt(string col)
                                {
                                    int idx = reader.GetOrdinal(col);
                                    return reader.IsDBNull(idx) ? (DateTime?)null : reader.GetDateTime(idx);
                                }

                                var start1 = GetDt("StartTime_1");
                                var end1 = GetDt("EndTime_1");
                                var start2 = GetDt("StartTime_2");
                                var end2 = GetDt("EndTime_2");

                                var startEx1 = GetDt("StartExceedTime_1");
                                var endEx1 = GetDt("EndExceedTime_1");
                                var startOt1 = GetDt("StartExceedTime_OT1");
                                var endOt1 = GetDt("EndExceedTime_OT1");

                                var startEx2 = GetDt("StartExceedTime_2");
                                var endEx2 = GetDt("EndExceedTime_2");
                                var startOt2 = GetDt("StartExceedTime_OT2");
                                var endOt2 = GetDt("EndExceedTime_OT2");

                                // TÍNH DayPlan theo công thức mới
                                double totalHours =
                                    HoursBetween(start1, end1) +
                                    HoursBetween(start2, end2) -
                                    HoursBetween(startEx1, endEx1) -
                                    HoursBetween(startEx2, endEx2) -
                                    HoursBetween(startOt1, endOt1) -
                                    HoursBetween(startOt2, endOt2);

                                if (totalHours < 0) totalHours = 0;

                                double cycleTime = reader.IsDBNull(reader.GetOrdinal("cycleTime")) ? 0 : reader.GetDouble("cycleTime");

                                // (Khuyến nghị) tính lại target theo totalHours mới để luôn đúng khi exceed thay đổi
                                double ct = cycleTime > 0 ? cycleTime : 1;
                                int targetProduct = (int)Math.Floor(totalHours * 3600 / ct);

                                MonthlyPlans.Add(new DayPlanModel
                                {
                                    Day = reader.GetDateTime("Days"),
                                    LineName = reader.IsDBNull(reader.GetOrdinal("LineName")) ? "" : reader.GetString("LineName"),
                                    MachineName = reader.IsDBNull(reader.GetOrdinal("MachineName")) ? "" : reader.GetString("MachineName"),

                                    StartShift_1 = start1,
                                    EndShift_1 = end1,
                                    StartShift_2 = start2,
                                    EndShift_2 = end2,

                                    StartExceedTime_1 = startEx1,
                                    EndExceedTime_1 = endEx1,
                                    StartExceedTime_OT1 = startOt1,
                                    EndExceedTime_OT1 = endOt1,

                                    StartExceedTime_2 = startEx2,
                                    EndExceedTime_2 = endEx2,
                                    StartExceedTime_OT2 = startOt2,
                                    EndExceedTime_OT2 = endOt2,

                                    DayPlan = totalHours.ToString("0.##"),
                                    TargetProduct = targetProduct.ToString(),
                                    CycleTime = cycleTime.ToString("0.##")
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error load Month Plan: " + ex.Message);
            }

        }



        private void LoadDailyPlan()
        {
            //Cong
            //try
            //{
            //    if (SelectedLine == null || selectedDate == DateTime.MinValue)
            //        return;

            //    DayPlans.Clear();
            //    var day = selectedDate.Date;

            //    using (var conn = new MySqlConnection(connectionString))
            //    {
            //        conn.Open();

            //        // Lấy danh sách máy trong Line kèm CycleTime
            //        var machineList = new List<Machine>();
            //        using (var cmd = new MySqlCommand("SELECT MachineID, MachineName, cycleTime FROM machine WHERE LineID = @lineID", conn))
            //        {
            //            cmd.Parameters.AddWithValue("@lineID", SelectedLine.LineID);
            //            using (var reader = cmd.ExecuteReader())
            //            {
            //                while (reader.Read())
            //                {
            //                    machineList.Add(new Machine
            //                    {
            //                        MachineID = reader.GetInt32("MachineID"),
            //                        MachineName = reader.GetString("MachineName"),
            //                        CycleTime = reader.IsDBNull(reader.GetOrdinal("cycleTime")) ? 0 : reader.GetDouble("cycleTime")
            //                    });
            //                }
            //            }
            //        }

            //        // Đảm bảo có dòng dữ liệu mỗi máy/ngày
            //        foreach (var machine in machineList)
            //        {
            //            using (var checkCmd = new MySqlCommand(
            //                "SELECT COUNT(*) FROM plan_production WHERE Days = @day AND MachineID = @machineID", conn))
            //            {
            //                checkCmd.Parameters.AddWithValue("@day", day);
            //                checkCmd.Parameters.AddWithValue("@machineID", machine.MachineID);
            //                int count = Convert.ToInt32(checkCmd.ExecuteScalar());

            //                if (count == 0)
            //                {
            //                    var startTime_1 = day.AddHours(6);
            //                    var endTime_1 = day.AddHours(18);
            //                    var startTime_2 = day.AddHours(18);
            //                    var endTime_2 = day.AddHours(6).AddDays(1);

            //                    double hours1 = (endTime_1 - startTime_1).TotalHours;
            //                    double hours2 = (endTime_2 - startTime_2).TotalHours;
            //                    double totalHours = hours1 + hours2;

            //                    double cycleTime = machine.CycleTime > 0 ? machine.CycleTime : 1;
            //                    int targetProduct = (int)Math.Floor(totalHours * 60 * 60 / cycleTime);

            //                    using (var insertCmd = new MySqlCommand(
            //                        @"INSERT INTO plan_production 
            //                  (Days, MachineID, DayPlan, Target_Product, StartTime_1, EndTime_1, StartTime_2, EndTime_2)
            //                  VALUES 
            //                  (@day, @machineID, @DayPlan, @Target_Product, @StartTime_1, @EndTime_1, @StartTime_2, @EndTime_2)", conn))
            //                    {
            //                        insertCmd.Parameters.AddWithValue("@day", day);
            //                        insertCmd.Parameters.AddWithValue("@machineID", machine.MachineID);
            //                        insertCmd.Parameters.AddWithValue("@DayPlan", totalHours);
            //                        insertCmd.Parameters.AddWithValue("@Target_Product", targetProduct);
            //                        insertCmd.Parameters.AddWithValue("@StartTime_1", startTime_1);
            //                        insertCmd.Parameters.AddWithValue("@EndTime_1", endTime_1);
            //                        insertCmd.Parameters.AddWithValue("@StartTime_2", startTime_2);
            //                        insertCmd.Parameters.AddWithValue("@EndTime_2", endTime_2);
            //                        insertCmd.ExecuteNonQuery();
            //                    }
            //                }
            //            }
            //        }

            //        // Truy vấn kế hoạch theo ngày
            //        string query = @"
            //    SELECT dv.Days, dv.DayPlan, dv.Target_Product,
            //           dv.StartTime_1, dv.EndTime_1, 
            //           dv.StartTime_2, dv.EndTime_2,
            //           m.MachineName, m.cycleTime, l.LineName
            //    FROM plan_production dv
            //    JOIN machine m ON dv.MachineID = m.MachineID
            //    JOIN productionLine l ON m.LineID = l.LineID
            //    WHERE m.LineID = @lineID AND dv.Days = @day";

            //        if (SelectedMachine?.MachineID != -1)
            //            query += " AND m.MachineID = @machineID";

            //        query += " ORDER BY dv.Days, m.MachineName";

            //        using (var cmd = new MySqlCommand(query, conn))
            //        {
            //            cmd.Parameters.AddWithValue("@lineID", SelectedLine.LineID);
            //            cmd.Parameters.AddWithValue("@day", day);
            //            if (SelectedMachine?.MachineID != -1)
            //                cmd.Parameters.AddWithValue("@machineID", SelectedMachine.MachineID);

            //            using (var reader = cmd.ExecuteReader())
            //            {
            //                while (reader.Read())
            //                {
            //                    var start1 = reader.IsDBNull(reader.GetOrdinal("StartTime_1")) ? (DateTime?)null : reader.GetDateTime("StartTime_1");
            //                    var end1 = reader.IsDBNull(reader.GetOrdinal("EndTime_1")) ? (DateTime?)null : reader.GetDateTime("EndTime_1");
            //                    var start2 = reader.IsDBNull(reader.GetOrdinal("StartTime_2")) ? (DateTime?)null : reader.GetDateTime("StartTime_2");
            //                    var end2 = reader.IsDBNull(reader.GetOrdinal("EndTime_2")) ? (DateTime?)null : reader.GetDateTime("EndTime_2");

            //                    double hours1 = (start1 != null && end1 != null) ? (end1.Value - start1.Value).TotalHours : 0;
            //                    double hours2 = (start2 != null && end2 != null) ? (end2.Value - start2.Value).TotalHours : 0;
            //                    double totalHours = hours1 + hours2;

            //                    double cycleTime = reader.IsDBNull(reader.GetOrdinal("cycleTime")) ? 0 : reader.GetDouble("cycleTime");

            //                    //int targetProduct = cycleTime > 0 ? (int)Math.Floor(totalHours * 60 * 60 / cycleTime) : 0;
            //                    int targetProduct = reader.IsDBNull(reader.GetOrdinal("Target_Product")) ? 0 : reader.GetInt32("Target_Product");
            //                    DayPlans.Add(new DayPlanModel
            //                    {
            //                        Day = reader.GetDateTime("Days"),
            //                        LineName = reader.IsDBNull(reader.GetOrdinal("LineName")) ? "" : reader.GetString("LineName"),
            //                        MachineName = reader.IsDBNull(reader.GetOrdinal("MachineName")) ? "" : reader.GetString("MachineName"),

            //                        StartShift_1 = start1,
            //                        EndShift_1 = end1,
            //                        StartShift_2 = start2,
            //                        EndShift_2 = end2,

            //                        DayPlan = totalHours.ToString("0.##"),
            //                        TargetProduct = targetProduct.ToString(),
            //                        CycleTime = cycleTime.ToString("0.##")
            //                    });
            //                }
            //            }
            //        }
            //    }
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show("Lỗi khi tải kế hoạch: " + ex.Message);

            //Quy
            //15012025
            //try
            //{
            //    if (SelectedLine == null || selectedDate == DateTime.MinValue)
            //        return;

            //    DayPlans.Clear();
            //    var day = selectedDate.Date;

            //    using (var conn = new MySqlConnection(connectionString))
            //    {
            //        conn.Open();

            //        // 1) Lấy danh sách máy trong Line kèm CycleTime
            //        var machineList = new List<Machine>();
            //        using (var cmd = new MySqlCommand(
            //            "SELECT MachineID, MachineName, cycleTime FROM machine WHERE LineID = @lineID", conn))
            //        {
            //            cmd.Parameters.AddWithValue("@lineID", SelectedLine.LineID);
            //            using (var reader = cmd.ExecuteReader())
            //            {
            //                while (reader.Read())
            //                {
            //                    machineList.Add(new Machine
            //                    {
            //                        MachineID = reader.GetInt32("MachineID"),
            //                        MachineName = reader.GetString("MachineName"),
            //                        CycleTime = reader.IsDBNull(reader.GetOrdinal("cycleTime")) ? 0 : reader.GetDouble("cycleTime")
            //                    });
            //                }
            //            }
            //        }

            //        // 2) Đảm bảo có dòng dữ liệu mỗi máy/ngày
            //        foreach (var machine in machineList)
            //        {
            //            using (var checkCmd = new MySqlCommand(
            //                "SELECT COUNT(*) FROM plan_production WHERE Days = @day AND MachineID = @machineID", conn))
            //            {
            //                checkCmd.Parameters.AddWithValue("@day", day);
            //                checkCmd.Parameters.AddWithValue("@machineID", machine.MachineID);

            //                int count = Convert.ToInt32(checkCmd.ExecuteScalar());

            //                if (count == 0)
            //                {
            //                    var startTime_1 = day.AddHours(6);
            //                    var endTime_1 = day.AddHours(18);
            //                    var startTime_2 = day.AddHours(18);
            //                    var endTime_2 = day.AddHours(6).AddDays(1);

            //                    double hours1 = (endTime_1 - startTime_1).TotalHours;
            //                    double hours2 = (endTime_2 - startTime_2).TotalHours;
            //                    double totalHours = hours1 + hours2;

            //                    double cycleTime = machine.CycleTime > 0 ? machine.CycleTime : 1;
            //                    int targetProduct = (int)Math.Floor(totalHours * 60 * 60 / cycleTime);

            //                    using (var insertCmd = new MySqlCommand(
            //                        @"INSERT INTO plan_production 
            //                  (Days, MachineID, DayPlan, Target_Product, StartTime_1, EndTime_1, StartTime_2, EndTime_2, ExceedTime_1, ExceedTime_2)
            //                  VALUES 
            //                  (@day, @machineID, @DayPlan, @Target_Product, @StartTime_1, @EndTime_1, @StartTime_2, @EndTime_2, @ExceedTime_1, @ExceedTime_2)", conn))
            //                    {
            //                        insertCmd.Parameters.AddWithValue("@day", day);
            //                        insertCmd.Parameters.AddWithValue("@machineID", machine.MachineID);
            //                        insertCmd.Parameters.AddWithValue("@DayPlan", totalHours);
            //                        insertCmd.Parameters.AddWithValue("@Target_Product", targetProduct);
            //                        insertCmd.Parameters.AddWithValue("@StartTime_1", startTime_1);
            //                        insertCmd.Parameters.AddWithValue("@EndTime_1", endTime_1);
            //                        insertCmd.Parameters.AddWithValue("@StartTime_2", startTime_2);
            //                        insertCmd.Parameters.AddWithValue("@EndTime_2", endTime_2);

            //                        // Mặc định 0 phút vượt
            //                        insertCmd.Parameters.AddWithValue("@ExceedTime_1", 0);
            //                        insertCmd.Parameters.AddWithValue("@ExceedTime_2", 0);

            //                        insertCmd.ExecuteNonQuery();
            //                    }
            //                }
            //            }
            //        }

            //        // 3) Truy vấn kế hoạch theo ngày (load thêm ExceedTime_1/2)
            //        string query = @"
            //    SELECT dv.Days, dv.DayPlan, dv.Target_Product,
            //           dv.StartTime_1, dv.EndTime_1, 
            //           dv.StartTime_2, dv.EndTime_2,
            //           dv.ExceedTime_1, dv.ExceedTime_2,
            //           m.MachineName, m.cycleTime, l.LineName
            //    FROM plan_production dv
            //    JOIN machine m ON dv.MachineID = m.MachineID
            //    JOIN productionLine l ON m.LineID = l.LineID
            //    WHERE m.LineID = @lineID AND dv.Days = @day";

            //        if (SelectedMachine?.MachineID != -1)
            //            query += " AND m.MachineID = @machineID";

            //        query += " ORDER BY dv.Days, m.MachineName";

            //        using (var cmd = new MySqlCommand(query, conn))
            //        {
            //            cmd.Parameters.AddWithValue("@lineID", SelectedLine.LineID);
            //            cmd.Parameters.AddWithValue("@day", day);
            //            if (SelectedMachine?.MachineID != -1)
            //                cmd.Parameters.AddWithValue("@machineID", SelectedMachine.MachineID);

            //            using (var reader = cmd.ExecuteReader())
            //            {
            //                while (reader.Read())
            //                {
            //                    var start1 = reader.IsDBNull(reader.GetOrdinal("StartTime_1")) ? (DateTime?)null : reader.GetDateTime("StartTime_1");
            //                    var end1 = reader.IsDBNull(reader.GetOrdinal("EndTime_1")) ? (DateTime?)null : reader.GetDateTime("EndTime_1");
            //                    var start2 = reader.IsDBNull(reader.GetOrdinal("StartTime_2")) ? (DateTime?)null : reader.GetDateTime("StartTime_2");
            //                    var end2 = reader.IsDBNull(reader.GetOrdinal("EndTime_2")) ? (DateTime?)null : reader.GetDateTime("EndTime_2");

            //                    double hours1 = (start1 != null && end1 != null) ? (end1.Value - start1.Value).TotalHours : 0;
            //                    double hours2 = (start2 != null && end2 != null) ? (end2.Value - start2.Value).TotalHours : 0;
            //                    // ExceedTime: giả định INT (phút)
            //                    int exceed1 = reader.IsDBNull(reader.GetOrdinal("ExceedTime_1")) ? 0 : reader.GetInt32("ExceedTime_1");
            //                    int exceed2 = reader.IsDBNull(reader.GetOrdinal("ExceedTime_2")) ? 0 : reader.GetInt32("ExceedTime_2");
            //                    if (exceed1 < 0) exceed1 = 0;
            //                    if (exceed2 < 0) exceed2 = 0;
            //                    double exceedHours = (exceed1 + exceed2) / 60.0;
            //                    double totalHours = hours1 + hours2 - exceedHours;

            //                    double cycleTime = reader.IsDBNull(reader.GetOrdinal("cycleTime")) ? 0 : reader.GetDouble("cycleTime");

            //                    int targetProduct = reader.IsDBNull(reader.GetOrdinal("Target_Product"))
            //                        ? 0
            //                        : reader.GetInt32("Target_Product");

            //                    //// ExceedTime: giả định INT (phút)
            //                    //int exceed1 = reader.IsDBNull(reader.GetOrdinal("ExceedTime_1")) ? 0 : reader.GetInt32("ExceedTime_1");
            //                    //int exceed2 = reader.IsDBNull(reader.GetOrdinal("ExceedTime_2")) ? 0 : reader.GetInt32("ExceedTime_2");

            //                    DayPlans.Add(new DayPlanModel
            //                    {
            //                        Day = reader.GetDateTime("Days"),
            //                        LineName = reader.IsDBNull(reader.GetOrdinal("LineName")) ? "" : reader.GetString("LineName"),
            //                        MachineName = reader.IsDBNull(reader.GetOrdinal("MachineName")) ? "" : reader.GetString("MachineName"),

            //                        StartShift_1 = start1,
            //                        EndShift_1 = end1,
            //                        StartShift_2 = start2,
            //                        EndShift_2 = end2,

            //                        // hiển thị phút vượt lên grid (string như bạn đang làm với các field khác)
            //                        ExceedTime_1 = exceed1.ToString(),
            //                        ExceedTime_2 = exceed2.ToString(),

            //                        DayPlan = totalHours.ToString("0.##"),
            //                        TargetProduct = targetProduct.ToString(),
            //                        CycleTime = cycleTime.ToString("0.##")
            //                    });
            //                }
            //            }
            //        }
            //    }
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show("Lỗi khi tải kế hoạch: " + ex.Message);
            //}
            try
            {
                if (SelectedLine == null || selectedDate == DateTime.MinValue)
                    return;

                DayPlans.Clear();
                var day = selectedDate.Date;

                // helper tính giờ: null hoặc end <= start => 0
                double HoursBetween(DateTime? s, DateTime? e)
                {
                    if (!s.HasValue || !e.HasValue) return 0;
                    var h = (e.Value - s.Value).TotalHours;
                    return h > 0 ? h : 0;
                }

                using (var conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    // 1) Lấy danh sách máy trong Line kèm CycleTime
                    var machineList = new List<Machine>();
                    using (var cmd = new MySqlCommand(
                        "SELECT MachineID, MachineName, cycleTime FROM machine WHERE LineID = @lineID", conn))
                    {
                        cmd.Parameters.AddWithValue("@lineID", SelectedLine.LineID);
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                machineList.Add(new Machine
                                {
                                    MachineID = reader.GetInt32("MachineID"),
                                    MachineName = reader.GetString("MachineName"),
                                    CycleTime = reader.IsDBNull(reader.GetOrdinal("cycleTime")) ? 0 : reader.GetDouble("cycleTime")
                                });
                            }
                        }
                    }

                    // 2) Đảm bảo có dòng dữ liệu mỗi máy/ngày
                    foreach (var machine in machineList)
                    {
                        using (var checkCmd = new MySqlCommand(
                            "SELECT COUNT(*) FROM plan_production WHERE Days = @day AND MachineID = @machineID", conn))
                        {
                            checkCmd.Parameters.AddWithValue("@day", day);
                            checkCmd.Parameters.AddWithValue("@machineID", machine.MachineID);

                            int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                            if (count == 0)
                            {
                                var startTime_1 = day.AddHours(6);
                                var endTime_1 = day.AddHours(18);
                                var startTime_2 = day.AddHours(18);
                                var endTime_2 = day.AddHours(6).AddDays(1);

                                // mặc định exceed = null
                                DateTime? startEx1 = null, endEx1 = null, startOt1 = null, endOt1 = null;
                                DateTime? startEx2 = null, endEx2 = null, startOt2 = null, endOt2 = null;

                                double totalHours =
                                    HoursBetween(startTime_1, endTime_1) +
                                    HoursBetween(startTime_2, endTime_2) -
                                    HoursBetween(startEx1, endEx1) -
                                    HoursBetween(startEx2, endEx2) -
                                    HoursBetween(startOt1, endOt1) -
                                    HoursBetween(startOt2, endOt2);

                                if (totalHours < 0) totalHours = 0;

                                double cycleTime = machine.CycleTime > 0 ? machine.CycleTime : 1;
                                int targetProduct = (int)Math.Floor(totalHours * 3600 / cycleTime);

                                using (var insertCmd = new MySqlCommand(@"
INSERT INTO plan_production 
(Days, MachineID, DayPlan, Target_Product,
 StartTime_1, EndTime_1, StartTime_2, EndTime_2,
 StartExceedTime_1, EndExceedTime_1, StartExceedTime_OT1, EndExceedTime_OT1,
 StartExceedTime_2, EndExceedTime_2, StartExceedTime_OT2, EndExceedTime_OT2)
VALUES 
(@day, @machineID, @DayPlan, @Target_Product,
 @StartTime_1, @EndTime_1, @StartTime_2, @EndTime_2,
 NULL, NULL, NULL, NULL,
 NULL, NULL, NULL, NULL)", conn))
                                {
                                    insertCmd.Parameters.AddWithValue("@day", day);
                                    insertCmd.Parameters.AddWithValue("@machineID", machine.MachineID);
                                    insertCmd.Parameters.AddWithValue("@DayPlan", totalHours);
                                    insertCmd.Parameters.AddWithValue("@Target_Product", targetProduct);

                                    insertCmd.Parameters.AddWithValue("@StartTime_1", startTime_1);
                                    insertCmd.Parameters.AddWithValue("@EndTime_1", endTime_1);
                                    insertCmd.Parameters.AddWithValue("@StartTime_2", startTime_2);
                                    insertCmd.Parameters.AddWithValue("@EndTime_2", endTime_2);

                                    insertCmd.ExecuteNonQuery();
                                }
                            }
                        }
                    }

                    // 3) Truy vấn kế hoạch theo ngày (LOAD thêm các cột exceed mới)
                    string query = @"
SELECT dv.Days, dv.DayPlan, dv.Target_Product,
       dv.StartTime_1, dv.EndTime_1, 
       dv.StartTime_2, dv.EndTime_2,

       dv.StartExceedTime_1, dv.EndExceedTime_1,
       dv.StartExceedTime_OT1, dv.EndExceedTime_OT1,
       dv.StartExceedTime_2, dv.EndExceedTime_2,
       dv.StartExceedTime_OT2, dv.EndExceedTime_OT2,

       m.MachineName, m.cycleTime, l.LineName
FROM plan_production dv
JOIN machine m ON dv.MachineID = m.MachineID
JOIN productionLine l ON m.LineID = l.LineID
WHERE m.LineID = @lineID AND DATE(dv.Days) = @day";


                    if (SelectedMachine?.MachineID != -1)
                        query += " AND m.MachineID = @machineID";

                    query += " ORDER BY dv.Days, m.MachineName";

                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@lineID", SelectedLine.LineID);
                        cmd.Parameters.AddWithValue("@day", day);
                        if (SelectedMachine?.MachineID != -1)
                            cmd.Parameters.AddWithValue("@machineID", SelectedMachine.MachineID);

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                DateTime? GetDt(string col)
                                {
                                    int idx = reader.GetOrdinal(col);
                                    return reader.IsDBNull(idx) ? (DateTime?)null : reader.GetDateTime(idx);
                                }

                                var start1 = GetDt("StartTime_1");
                                var end1 = GetDt("EndTime_1");
                                var start2 = GetDt("StartTime_2");
                                var end2 = GetDt("EndTime_2");

                                var startEx1 = GetDt("StartExceedTime_1");
                                var endEx1 = GetDt("EndExceedTime_1");
                                var startOt1 = GetDt("StartExceedTime_OT1");
                                var endOt1 = GetDt("EndExceedTime_OT1");

                                var startEx2 = GetDt("StartExceedTime_2");
                                var endEx2 = GetDt("EndExceedTime_2");
                                var startOt2 = GetDt("StartExceedTime_OT2");
                                var endOt2 = GetDt("EndExceedTime_OT2");

                                // TÍNH DayPlan theo công thức mới
                                double totalHours =
                                    HoursBetween(start1, end1) +
                                    HoursBetween(start2, end2) -
                                    HoursBetween(startEx1, endEx1) -
                                    HoursBetween(startEx2, endEx2) -
                                    HoursBetween(startOt1, endOt1) -
                                    HoursBetween(startOt2, endOt2);

                                if (totalHours < 0) totalHours = 0;

                                double cycleTime = reader.IsDBNull(reader.GetOrdinal("cycleTime")) ? 0 : reader.GetDouble("cycleTime");
                                int targetProduct = reader.IsDBNull(reader.GetOrdinal("Target_Product")) ? 0 : reader.GetInt32("Target_Product");

                                DayPlans.Add(new DayPlanModel
                                {
                                    Day = reader.GetDateTime("Days"),
                                    LineName = reader.IsDBNull(reader.GetOrdinal("LineName")) ? "" : reader.GetString("LineName"),
                                    MachineName = reader.IsDBNull(reader.GetOrdinal("MachineName")) ? "" : reader.GetString("MachineName"),

                                    StartShift_1 = start1,
                                    EndShift_1 = end1,
                                    StartShift_2 = start2,
                                    EndShift_2 = end2,

                                    // NEW: các field exceed theo datetime (bạn cần add property tương ứng trong DayPlanModel)
                                    StartExceedTime_1 = startEx1,
                                    EndExceedTime_1 = endEx1,
                                    StartExceedTime_OT1 = startOt1,
                                    EndExceedTime_OT1 = endOt1,

                                    StartExceedTime_2 = startEx2,
                                    EndExceedTime_2 = endEx2,
                                    StartExceedTime_OT2 = startOt2,
                                    EndExceedTime_OT2 = endOt2,

                                    DayPlan = totalHours.ToString("0.##"),
                                    TargetProduct = targetProduct.ToString(),
                                    CycleTime = cycleTime.ToString("0.##")
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải kế hoạch: " + ex.Message);
            }


        }
        #region Event Prodcution Output
        private void LoadDayProductionOutput()
        {
            try
            {
                if (SelectedLine == null || selectedDate == DateTime.MinValue)
                    return;

                DayProduct.Clear();
                using (var conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    // Lấy danh sách máy thuộc line
                    var machineList = new List<Machine>();
                    using (var cmd = new MySqlCommand("SELECT MachineID, MachineName FROM machine WHERE LineID = @lineID", conn))
                    {
                        cmd.Parameters.AddWithValue("@lineID", SelectedLine.LineID);
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                machineList.Add(new Machine
                                {
                                    MachineID = reader.GetInt32("MachineID"),
                                    MachineName = reader.GetString("MachineName")
                                });
                            }
                        }
                    }

                    // Đảm bảo mỗi máy đều có dòng dữ liệu cho ngày đó
                    foreach (var machine in machineList)
                    {
                        string checkQuery = "SELECT COUNT(*) FROM production_output WHERE days = @day AND machineid = @machineid";
                        using (var checkCmd = new MySqlCommand(checkQuery, conn))
                        {
                            checkCmd.Parameters.AddWithValue("@day", selectedDate.Date);
                            checkCmd.Parameters.AddWithValue("@machineid", machine.MachineID);
                            int count = Convert.ToInt32(checkCmd.ExecuteScalar());
                            if (count == 0)
                            {
                                string insertQuery = @"
INSERT INTO production_output
(machineid, days, TotalProduct_Target, TotalProduct_Actual, TotalProduct_OK, TotalProduct_NG,
 ProductShift1_Target, ProductShift1_Actual, ProductShift1_OK, ProductShift1_NG,
 ProductShift2_Target, ProductShift2_Actual, ProductShift2_OK, ProductShift2_NG,
 ProductShift3_Target, ProductShift3_Actual, ProductShift3_OK, ProductShift3_NG)
VALUES
(@machineid, @day, 0,0,0,0, 0,0,0,0, 0,0,0,0, 0,0,0,0)";
                                using (var insertCmd = new MySqlCommand(insertQuery, conn))
                                {
                                    insertCmd.Parameters.AddWithValue("@machineid", machine.MachineID);
                                    insertCmd.Parameters.AddWithValue("@day", selectedDate.Date);
                                    insertCmd.ExecuteNonQuery();
                                }
                            }
                        }
                    }

                    // Load dữ liệu
                    string query = @"
SELECT po.days, l.LineName, m.MachineName,
       po.TotalProduct_Target, po.TotalProduct_Actual, po.TotalProduct_OK, po.TotalProduct_NG,
       po.ProductShift1_Target, po.ProductShift1_Actual, po.ProductShift1_OK, po.ProductShift1_NG,
       po.ProductShift2_Target, po.ProductShift2_Actual, po.ProductShift2_OK, po.ProductShift2_NG,
       po.ProductShift3_Target, po.ProductShift3_Actual, po.ProductShift3_OK, po.ProductShift3_NG
FROM production_output po
JOIN machine m ON po.machineid = m.MachineID
JOIN productionLine l ON m.LineID = l.LineID
WHERE po.days = @day AND l.LineID = @lineID";

                    if (SelectedMachine?.MachineID != -1)
                    {
                        query += " AND m.MachineID = @machineID";
                    }

                    query += " ORDER BY m.MachineName";

                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@day", selectedDate.Date);
                        cmd.Parameters.AddWithValue("@lineID", SelectedLine.LineID);
                        if (SelectedMachine?.MachineID != -1)
                            cmd.Parameters.AddWithValue("@machineID", SelectedMachine.MachineID);

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                DayProduct.Add(new ProductOutput
                                {
                                    Day = reader.GetDateTime("days"),
                                    LineName = reader["LineName"].ToString(),
                                    MachineName = reader["MachineName"].ToString(),
                                    TotalProduct_Target = reader.GetInt32(reader.GetOrdinal("TotalProduct_Target")),
                                    TotalProduct_Actual = reader.GetInt32(reader.GetOrdinal("TotalProduct_Actual")),
                                    TotalProduct_OK = reader.GetInt32(reader.GetOrdinal("TotalProduct_OK")),
                                    TotalProduct_NG = reader.GetInt32(reader.GetOrdinal("TotalProduct_NG")),
                                    ProductShift1_Target = reader.GetInt32(reader.GetOrdinal("ProductShift1_Target")),
                                    ProductShift1_Actual = reader.GetInt32(reader.GetOrdinal("ProductShift1_Actual")),
                                    ProductShift1_OK = reader.GetInt32(reader.GetOrdinal("ProductShift1_OK")),
                                    ProductShift1_NG = reader.GetInt32(reader.GetOrdinal("ProductShift1_NG")),
                                    ProductShift2_Target = reader.GetInt32(reader.GetOrdinal("ProductShift2_Target")),
                                    ProductShift2_Actual = reader.GetInt32(reader.GetOrdinal("ProductShift2_Actual")),
                                    ProductShift2_OK = reader.GetInt32(reader.GetOrdinal("ProductShift2_OK")),
                                    ProductShift2_NG = reader.GetInt32(reader.GetOrdinal("ProductShift2_NG")),
                                    ProductShift3_Target = reader.GetInt32(reader.GetOrdinal("ProductShift3_Target")),
                                    ProductShift3_Actual = reader.GetInt32(reader.GetOrdinal("ProductShift3_Actual")),
                                    ProductShift3_OK = reader.GetInt32(reader.GetOrdinal("ProductShift3_OK")),
                                    ProductShift3_NG = reader.GetInt32(reader.GetOrdinal("ProductShift3_NG"))
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load dữ liệu sản lượng: " + ex.Message);
            }
        }
        private void LoadMonthProductionOutput()
        {
            try
            {
                if (SelectedLine == null || SelectedMonth == 0 || SelectedYear == 0)
                    return;

                MonthProduct.Clear();
                var startDate = new DateTime(SelectedYear, SelectedMonth, 1);
                var endDate = startDate.AddMonths(1).AddDays(-1);

                using (var conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    // Lấy danh sách máy thuộc line
                    var machineList = new List<Machine>();
                    using (var cmd = new MySqlCommand("SELECT MachineID, MachineName FROM machine WHERE LineID = @lineID", conn))
                    {
                        cmd.Parameters.AddWithValue("@lineID", SelectedLine.LineID);
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                machineList.Add(new Machine
                                {
                                    MachineID = reader.GetInt32("MachineID"),
                                    MachineName = reader.GetString("MachineName")
                                });
                            }
                        }
                    }

                    // Đảm bảo mỗi ngày/máy đều có dòng dữ liệu
                    for (var day = startDate; day <= endDate; day = day.AddDays(1))
                    {
                        foreach (var machine in machineList)
                        {
                            string checkQuery = "SELECT COUNT(*) FROM production_output WHERE days = @day AND machineid = @machineid";
                            using (var checkCmd = new MySqlCommand(checkQuery, conn))
                            {
                                checkCmd.Parameters.AddWithValue("@day", day.Date);
                                checkCmd.Parameters.AddWithValue("@machineid", machine.MachineID);
                                int count = Convert.ToInt32(checkCmd.ExecuteScalar());
                                if (count == 0)
                                {
                                    string insertQuery = @"
INSERT INTO production_output
(machineid, days, TotalProduct_Target, TotalProduct_Actual, TotalProduct_OK, TotalProduct_NG,
 ProductShift1_Target, ProductShift1_Actual, ProductShift1_OK, ProductShift1_NG,
 ProductShift2_Target, ProductShift2_Actual, ProductShift2_OK, ProductShift2_NG,
 ProductShift3_Target, ProductShift3_Actual, ProductShift3_OK, ProductShift3_NG)
VALUES
(@machineid, @day, 0,0,0,0, 0,0,0,0, 0,0,0,0, 0,0,0,0)";
                                    using (var insertCmd = new MySqlCommand(insertQuery, conn))
                                    {
                                        insertCmd.Parameters.AddWithValue("@machineid", machine.MachineID);
                                        insertCmd.Parameters.AddWithValue("@day", day.Date);
                                        insertCmd.ExecuteNonQuery();
                                    }
                                }
                            }
                        }
                    }

                    // Load dữ liệu
                    string query = @"
SELECT po.days, l.LineName, m.MachineName,
       po.TotalProduct_Target, po.TotalProduct_Actual, po.TotalProduct_OK, po.TotalProduct_NG,
       po.ProductShift1_Target, po.ProductShift1_Actual, po.ProductShift1_OK, po.ProductShift1_NG,
       po.ProductShift2_Target, po.ProductShift2_Actual, po.ProductShift2_OK, po.ProductShift2_NG,
       po.ProductShift3_Target, po.ProductShift3_Actual, po.ProductShift3_OK, po.ProductShift3_NG
FROM production_output po
JOIN machine m ON po.machineid = m.MachineID
JOIN productionLine l ON m.LineID = l.LineID
WHERE po.days BETWEEN @start AND @end AND l.LineID = @lineID";

                    if (SelectedMachine?.MachineID != -1)
                    {
                        query += " AND m.MachineID = @machineID";
                    }

                    query += " ORDER BY po.days, m.MachineName";

                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@start", startDate.Date);
                        cmd.Parameters.AddWithValue("@end", endDate.Date);
                        cmd.Parameters.AddWithValue("@lineID", SelectedLine.LineID);
                        if (SelectedMachine?.MachineID != -1)
                            cmd.Parameters.AddWithValue("@machineID", SelectedMachine.MachineID);

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                MonthProduct.Add(new ProductOutput
                                {
                                    Day = reader.GetDateTime("days"),
                                    LineName = reader["LineName"].ToString(),
                                    MachineName = reader["MachineName"].ToString(),
                                    TotalProduct_Target = reader.GetInt32(reader.GetOrdinal("TotalProduct_Target")),
                                    TotalProduct_Actual = reader.GetInt32(reader.GetOrdinal("TotalProduct_Actual")),
                                    TotalProduct_OK = reader.GetInt32(reader.GetOrdinal("TotalProduct_OK")),
                                    TotalProduct_NG = reader.GetInt32(reader.GetOrdinal("TotalProduct_NG")),
                                    ProductShift1_Target = reader.GetInt32(reader.GetOrdinal("ProductShift1_Target")),
                                    ProductShift1_Actual = reader.GetInt32(reader.GetOrdinal("ProductShift1_Actual")),
                                    ProductShift1_OK = reader.GetInt32(reader.GetOrdinal("ProductShift1_OK")),
                                    ProductShift1_NG = reader.GetInt32(reader.GetOrdinal("ProductShift1_NG")),
                                    ProductShift2_Target = reader.GetInt32(reader.GetOrdinal("ProductShift2_Target")),
                                    ProductShift2_Actual = reader.GetInt32(reader.GetOrdinal("ProductShift2_Actual")),
                                    ProductShift2_OK = reader.GetInt32(reader.GetOrdinal("ProductShift2_OK")),
                                    ProductShift2_NG = reader.GetInt32(reader.GetOrdinal("ProductShift2_NG")),
                                    ProductShift3_Target = reader.GetInt32(reader.GetOrdinal("ProductShift3_Target")),
                                    ProductShift3_Actual = reader.GetInt32(reader.GetOrdinal("ProductShift3_Actual")),
                                    ProductShift3_OK = reader.GetInt32(reader.GetOrdinal("ProductShift3_OK")),
                                    ProductShift3_NG = reader.GetInt32(reader.GetOrdinal("ProductShift3_NG"))
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load dữ liệu sản lượng tháng: " + ex.Message);
            }
        }
        private void UpdateDayProductionOutput()
        {
            try
            {
                if (selectedDate == DateTime.MinValue || SelectedLine == null)
                    return;

                using (var conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    // Lọc các sản lượng theo đúng ngày được chọn
                    var dailyProducts = DayProduct.Where(p => p.Day.Date == selectedDate.Date).ToList();

                    foreach (var item in dailyProducts)
                    {
                        using (var cmd = new MySqlCommand(@"
UPDATE production_output po
JOIN machine m ON po.machineid = m.MachineID
SET 
    po.TotalProduct_Target = @TotalProduct_Target,
    po.TotalProduct_Actual = @TotalProduct_Actual,
    po.TotalProduct_OK = @TotalProduct_OK,
    po.TotalProduct_NG = @TotalProduct_NG,
    po.ProductShift1_Target = @ProductShift1_Target,
    po.ProductShift1_Actual = @ProductShift1_Actual,
    po.ProductShift1_OK = @ProductShift1_OK,
    po.ProductShift1_NG = @ProductShift1_NG,
    po.ProductShift2_Target = @ProductShift2_Target,
    po.ProductShift2_Actual = @ProductShift2_Actual,
    po.ProductShift2_OK = @ProductShift2_OK,
    po.ProductShift2_NG = @ProductShift2_NG,
    po.ProductShift3_Target = @ProductShift3_Target,
    po.ProductShift3_Actual = @ProductShift3_Actual,
    po.ProductShift3_OK = @ProductShift3_OK,
    po.ProductShift3_NG = @ProductShift3_NG
WHERE m.MachineName = @machineName 
  AND m.LineID = @lineID 
  AND po.days = @day", conn))
                        {
                            cmd.Parameters.AddWithValue("@TotalProduct_Target", item.TotalProduct_Target);
                            cmd.Parameters.AddWithValue("@TotalProduct_Actual", item.TotalProduct_Actual);
                            cmd.Parameters.AddWithValue("@TotalProduct_OK", item.TotalProduct_OK);
                            cmd.Parameters.AddWithValue("@TotalProduct_NG", item.TotalProduct_NG);
                            cmd.Parameters.AddWithValue("@ProductShift1_Target", item.ProductShift1_Target);
                            cmd.Parameters.AddWithValue("@ProductShift1_Actual", item.ProductShift1_Actual);
                            cmd.Parameters.AddWithValue("@ProductShift1_OK", item.ProductShift1_OK);
                            cmd.Parameters.AddWithValue("@ProductShift1_NG", item.ProductShift1_NG);
                            cmd.Parameters.AddWithValue("@ProductShift2_Target", item.ProductShift2_Target);
                            cmd.Parameters.AddWithValue("@ProductShift2_Actual", item.ProductShift2_Actual);
                            cmd.Parameters.AddWithValue("@ProductShift2_OK", item.ProductShift2_OK);
                            cmd.Parameters.AddWithValue("@ProductShift2_NG", item.ProductShift2_NG);
                            cmd.Parameters.AddWithValue("@ProductShift3_Target", item.ProductShift3_Target);
                            cmd.Parameters.AddWithValue("@ProductShift3_Actual", item.ProductShift3_Actual);
                            cmd.Parameters.AddWithValue("@ProductShift3_OK", item.ProductShift3_OK);
                            cmd.Parameters.AddWithValue("@ProductShift3_NG", item.ProductShift3_NG);
                            cmd.Parameters.AddWithValue("@machineName", item.MachineName);
                            cmd.Parameters.AddWithValue("@lineID", SelectedLine.LineID);
                            cmd.Parameters.AddWithValue("@day", item.Day.Date);

                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Update production output successful!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update production output error: " + ex.Message);
            }
        }
        private void UpdateMonthProduct()
        {
            try
            {
                if (SelectedLine == null || SelectedMonth == 0 || SelectedYear == 0)
                    return;

                using (var conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    foreach (var item in MonthProduct)
                    {
                        using (var cmd = new MySqlCommand(@"
UPDATE production_output po
JOIN machine m ON po.machineid = m.MachineID
SET 
    po.TotalProduct_Target = @TotalProduct_Target,
    po.TotalProduct_Actual = @TotalProduct_Actual,
    po.TotalProduct_OK = @TotalProduct_OK,
    po.TotalProduct_NG = @TotalProduct_NG,
    po.ProductShift1_Target = @ProductShift1_Target,
    po.ProductShift1_Actual = @ProductShift1_Actual,
    po.ProductShift1_OK = @ProductShift1_OK,
    po.ProductShift1_NG = @ProductShift1_NG,
    po.ProductShift2_Target = @ProductShift2_Target,
    po.ProductShift2_Actual = @ProductShift2_Actual,
    po.ProductShift2_OK = @ProductShift2_OK,
    po.ProductShift2_NG = @ProductShift2_NG,
    po.ProductShift3_Target = @ProductShift3_Target,
    po.ProductShift3_Actual = @ProductShift3_Actual,
    po.ProductShift3_OK = @ProductShift3_OK,
    po.ProductShift3_NG = @ProductShift3_NG
WHERE m.MachineName = @machineName 
  AND m.LineID = @lineID 
  AND po.days = @day", conn))
                        {
                            cmd.Parameters.AddWithValue("@TotalProduct_Target", item.TotalProduct_Target);
                            cmd.Parameters.AddWithValue("@TotalProduct_Actual", item.TotalProduct_Actual);
                            cmd.Parameters.AddWithValue("@TotalProduct_OK", item.TotalProduct_OK);
                            cmd.Parameters.AddWithValue("@TotalProduct_NG", item.TotalProduct_NG);
                            cmd.Parameters.AddWithValue("@ProductShift1_Target", item.ProductShift1_Target);
                            cmd.Parameters.AddWithValue("@ProductShift1_Actual", item.ProductShift1_Actual);
                            cmd.Parameters.AddWithValue("@ProductShift1_OK", item.ProductShift1_OK);
                            cmd.Parameters.AddWithValue("@ProductShift1_NG", item.ProductShift1_NG);
                            cmd.Parameters.AddWithValue("@ProductShift2_Target", item.ProductShift2_Target);
                            cmd.Parameters.AddWithValue("@ProductShift2_Actual", item.ProductShift2_Actual);
                            cmd.Parameters.AddWithValue("@ProductShift2_OK", item.ProductShift2_OK);
                            cmd.Parameters.AddWithValue("@ProductShift2_NG", item.ProductShift2_NG);
                            cmd.Parameters.AddWithValue("@ProductShift3_Target", item.ProductShift3_Target);
                            cmd.Parameters.AddWithValue("@ProductShift3_Actual", item.ProductShift3_Actual);
                            cmd.Parameters.AddWithValue("@ProductShift3_OK", item.ProductShift3_OK);
                            cmd.Parameters.AddWithValue("@ProductShift3_NG", item.ProductShift3_NG);
                            cmd.Parameters.AddWithValue("@machineName", item.MachineName);
                            cmd.Parameters.AddWithValue("@lineID", SelectedLine.LineID);
                            cmd.Parameters.AddWithValue("@day", item.Day.Date);

                            cmd.ExecuteNonQuery();
                        }
                    }
                    MessageBox.Show("Update production output (month) successful!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update production output (month) error: " + ex.Message);
            }
        }
        #endregion
//        private void UpdateDailyPlans()
//        {
//            try
//            {
//                if (selectedDate == DateTime.MinValue || SelectedLine == null)
//                    return;

//                using (var conn = new MySqlConnection(connectionString))
//                {
//                    conn.Open();

//                    var dailyPlans = DayPlans.Where(p => p.Day.Date == selectedDate.Date).ToList();

//                    foreach (var item in dailyPlans)
//                    {
//                        if (string.IsNullOrWhiteSpace(item.MachineName))
//                            continue;

//                        // Tính lại DayPlan và TargetProduct
//                        double hours1 = (item.StartShift_1 != null && item.EndShift_1 != null)
//                            ? (item.EndShift_1.Value - item.StartShift_1.Value).TotalHours : 0;

//                        double hours2 = (item.StartShift_2 != null && item.EndShift_2 != null)
//                            ? (item.EndShift_2.Value - item.StartShift_2.Value).TotalHours : 0;

//                        double totalHours = hours1 + hours2;
//                        double cycleTime = 0;

//                        // Parse CycleTime từ string (nếu có)
//                        double.TryParse(item.CycleTime, out cycleTime);

//                        int targetProduct = cycleTime > 0 ? (int)Math.Floor(totalHours * 60 * 60 / cycleTime) : 0;

//                        using (var cmd = new MySqlCommand(@"
//UPDATE plan_production pp
//JOIN machine m ON pp.MachineID = m.MachineID
//SET 
//    pp.DayPlan = @plan,
//    pp.Target_Product = @targetProduct,
//    pp.StartTime_1 = @start1,
//    pp.EndTime_1 = @end1,
//    pp.StartTime_2 = @start2,
//    pp.EndTime_2 = @end2
//WHERE m.MachineName = @machineName 
//  AND m.LineID = @lineID 
//  AND pp.Days = @day", conn))
//                        {
//                            cmd.Parameters.AddWithValue("@plan", totalHours);
//                            cmd.Parameters.AddWithValue("@targetProduct", targetProduct);
//                            cmd.Parameters.AddWithValue("@start1", item.StartShift_1 ?? (object)DBNull.Value);
//                            cmd.Parameters.AddWithValue("@end1", item.EndShift_1 ?? (object)DBNull.Value);
//                            cmd.Parameters.AddWithValue("@start2", item.StartShift_2 ?? (object)DBNull.Value);
//                            cmd.Parameters.AddWithValue("@end2", item.EndShift_2 ?? (object)DBNull.Value);
//                            cmd.Parameters.AddWithValue("@machineName", item.MachineName);
//                            cmd.Parameters.AddWithValue("@lineID", SelectedLine.LineID);
//                            cmd.Parameters.AddWithValue("@day", item.Day.Date);

//                            cmd.ExecuteNonQuery();
//                        }

//                        // Cập nhật lại dữ liệu hiển thị trên giao diện
//                        item.DayPlan = totalHours.ToString("0.##");
//                        item.TargetProduct = targetProduct.ToString();
//                    }

//                    MessageBox.Show("Cập nhật kế hoạch ngày thành công!");
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Lỗi khi cập nhật kế hoạch: " + ex.Message);
//            }
//        }

        private void UpdateDailyPlans()
        {
            //Cong
            //            try
            //            {
            //                if (selectedDate == DateTime.MinValue || SelectedLine == null)
            //                    return;

            //                using (var conn = new MySqlConnection(connectionString))
            //                {
            //                    conn.Open();

            //                    var dailyPlans = DayPlans.Where(p => p.Day.Date == selectedDate.Date).ToList();

            //                    foreach (var item in dailyPlans)
            //                    {
            //                        if (string.IsNullOrWhiteSpace(item.MachineName))
            //                            continue;

            //                        // Tính DayPlan (tổng giờ làm việc)
            //                        double hours1 = (item.StartShift_1 != null && item.EndShift_1 != null)
            //                            ? (item.EndShift_1.Value - item.StartShift_1.Value).TotalHours : 0;

            //                        double hours2 = (item.StartShift_2 != null && item.EndShift_2 != null)
            //                            ? (item.EndShift_2.Value - item.StartShift_2.Value).TotalHours : 0;

            //                        double totalHours = hours1 + hours2;

            //                        // Parse CycleTime
            //                        double cycleTime = 0;
            //                        double.TryParse(item.CycleTime, out cycleTime);
            //                        if (cycleTime <= 0) cycleTime = 1; // tránh chia cho 0

            //                        // Tính lại TargetProduct
            //                        int targetProduct = (int)Math.Floor(totalHours * 3600 / cycleTime);

            //                        // 1. Cập nhật CycleTime trong bảng machine
            //                        using (var updateCycleCmd = new MySqlCommand(@"
            //                    UPDATE machine 
            //                    SET cycleTime = @cycleTime 
            //                    WHERE MachineName = @machineName AND LineID = @lineID", conn))
            //                        {
            //                            updateCycleCmd.Parameters.AddWithValue("@cycleTime", cycleTime);
            //                            updateCycleCmd.Parameters.AddWithValue("@machineName", item.MachineName);
            //                            updateCycleCmd.Parameters.AddWithValue("@lineID", SelectedLine.LineID);
            //                            updateCycleCmd.ExecuteNonQuery();
            //                        }
            //                        //int targetProduct = cycleTime > 0 ? (int)Math.Floor(totalHours * 60 * 60 / cycleTime) : 0;
            //                        // 2. Cập nhật dữ liệu trong bảng plan_production
            //                        using (var cmd = new MySqlCommand(@"
            //UPDATE plan_production pp
            //JOIN machine m ON pp.MachineID = m.MachineID
            //SET 
            //    pp.DayPlan = @plan,
            //    pp.Target_Product = @targetProduct,
            //    pp.StartTime_1 = @start1,
            //    pp.EndTime_1 = @end1,
            //    pp.StartTime_2 = @start2,
            //    pp.EndTime_2 = @end2
            //WHERE m.MachineName = @machineName 
            //  AND m.LineID = @lineID 
            //  AND pp.Days = @day", conn))
            //                        {
            //                            cmd.Parameters.AddWithValue("@plan", totalHours);
            //                            cmd.Parameters.AddWithValue("@targetProduct", targetProduct);
            //                            cmd.Parameters.AddWithValue("@start1", item.StartShift_1 ?? (object)DBNull.Value);
            //                            cmd.Parameters.AddWithValue("@end1", item.EndShift_1 ?? (object)DBNull.Value);
            //                            cmd.Parameters.AddWithValue("@start2", item.StartShift_2 ?? (object)DBNull.Value);
            //                            cmd.Parameters.AddWithValue("@end2", item.EndShift_2 ?? (object)DBNull.Value);
            //                            cmd.Parameters.AddWithValue("@machineName", item.MachineName);
            //                            cmd.Parameters.AddWithValue("@lineID", SelectedLine.LineID);
            //                            cmd.Parameters.AddWithValue("@day", item.Day.Date);

            //                            cmd.ExecuteNonQuery();
            //                        }

            //                        // 3. Cập nhật lại giao diện
            //                        item.DayPlan = totalHours.ToString("0.##");
            //                        item.TargetProduct = targetProduct.ToString();
            //                        item.CycleTime = cycleTime.ToString("0.##");
            //                    }

            //                    MessageBox.Show("Cập nhật kế hoạch ngày và CycleTime thành công!");
            //                }
            //            }
            //            catch (Exception ex)
            //            {
            //                MessageBox.Show("Lỗi khi cập nhật kế hoạch: " + ex.Message);
            //            }
            //Quy
            //            try
            //            {
            //                if (selectedDate == DateTime.MinValue || SelectedLine == null)
            //                    return;

            //                using (var conn = new MySqlConnection(connectionString))
            //                {
            //                    conn.Open();

            //                    var dailyPlans = DayPlans.Where(p => p.Day.Date == selectedDate.Date).ToList();

            //                    foreach (var item in dailyPlans)
            //                    {
            //                        if (string.IsNullOrWhiteSpace(item.MachineName))
            //                            continue;

            //                        // Tính DayPlan (tổng giờ làm việc)
            //                        double hours1 = (item.StartShift_1 != null && item.EndShift_1 != null)
            //                            ? (item.EndShift_1.Value - item.StartShift_1.Value).TotalHours
            //                            : 0;

            //                        double hours2 = (item.StartShift_2 != null && item.EndShift_2 != null)
            //                            ? (item.EndShift_2.Value - item.StartShift_2.Value).TotalHours
            //                            : 0;

            //                        // Parse ExceedTime (phút)
            //                        int exceed1 = 0, exceed2 = 0;
            //                        if (!string.IsNullOrWhiteSpace(item.ExceedTime_1)) int.TryParse(item.ExceedTime_1, out exceed1);
            //                        if (!string.IsNullOrWhiteSpace(item.ExceedTime_2)) int.TryParse(item.ExceedTime_2, out exceed2);
            //                        if (exceed1 < 0) exceed1 = 0;
            //                        if (exceed2 < 0) exceed2 = 0;
            //                        double exceedHours = (exceed1 + exceed2) / 60.0;

            //                        double totalHours = hours1 + hours2 - exceedHours;
            //                        if (totalHours < 0) totalHours = 0;

            //                        // Parse CycleTime
            //                        double cycleTime = 0;
            //                        double.TryParse(item.CycleTime, out cycleTime);
            //                        if (cycleTime <= 0) cycleTime = 1; // tránh chia cho 0

            //                        // Tính lại TargetProduct
            //                        int targetProduct = (int)Math.Floor(totalHours * 3600 / cycleTime);

            //                        //// Parse ExceedTime (giả định INT phút)
            //                        //int exceed1 = 0;
            //                        //int exceed2 = 0;

            //                        //// nếu item.ExceedTime_1 null/empty => 0
            //                        //if (!string.IsNullOrWhiteSpace(item.ExceedTime_1))
            //                        //    int.TryParse(item.ExceedTime_1, out exceed1);

            //                        //if (!string.IsNullOrWhiteSpace(item.ExceedTime_2))
            //                        //    int.TryParse(item.ExceedTime_2, out exceed2);

            //                        //if (exceed1 < 0) exceed1 = 0;
            //                        //if (exceed2 < 0) exceed2 = 0;

            //                        // 1. Cập nhật CycleTime trong bảng machine
            //                        using (var updateCycleCmd = new MySqlCommand(@"
            //UPDATE machine 
            //SET cycleTime = @cycleTime 
            //WHERE MachineName = @machineName AND LineID = @lineID", conn))
            //                        {
            //                            updateCycleCmd.Parameters.AddWithValue("@cycleTime", cycleTime);
            //                            updateCycleCmd.Parameters.AddWithValue("@machineName", item.MachineName);
            //                            updateCycleCmd.Parameters.AddWithValue("@lineID", SelectedLine.LineID);
            //                            updateCycleCmd.ExecuteNonQuery();
            //                        }

            //                        // 2. Cập nhật dữ liệu trong bảng plan_production (thêm ExceedTime_1/2)
            //                        using (var cmd = new MySqlCommand(@"
            //UPDATE plan_production pp
            //JOIN machine m ON pp.MachineID = m.MachineID
            //SET 
            //    pp.DayPlan = @plan,
            //    pp.Target_Product = @targetProduct,
            //    pp.StartTime_1 = @start1,
            //    pp.EndTime_1 = @end1,
            //    pp.StartTime_2 = @start2,
            //    pp.EndTime_2 = @end2,
            //    pp.ExceedTime_1 = @exceed1,
            //    pp.ExceedTime_2 = @exceed2
            //WHERE m.MachineName = @machineName 
            //  AND m.LineID = @lineID 
            //  AND pp.Days = @day", conn))
            //                        {
            //                            cmd.Parameters.AddWithValue("@plan", totalHours);
            //                            cmd.Parameters.AddWithValue("@targetProduct", targetProduct);
            //                            cmd.Parameters.AddWithValue("@start1", item.StartShift_1 ?? (object)DBNull.Value);
            //                            cmd.Parameters.AddWithValue("@end1", item.EndShift_1 ?? (object)DBNull.Value);
            //                            cmd.Parameters.AddWithValue("@start2", item.StartShift_2 ?? (object)DBNull.Value);
            //                            cmd.Parameters.AddWithValue("@end2", item.EndShift_2 ?? (object)DBNull.Value);

            //                            cmd.Parameters.AddWithValue("@exceed1", exceed1);
            //                            cmd.Parameters.AddWithValue("@exceed2", exceed2);

            //                            cmd.Parameters.AddWithValue("@machineName", item.MachineName);
            //                            cmd.Parameters.AddWithValue("@lineID", SelectedLine.LineID);
            //                            cmd.Parameters.AddWithValue("@day", item.Day.Date);

            //                            cmd.ExecuteNonQuery();
            //                        }

            //                        // 3. Cập nhật lại giao diện (giữ đồng bộ UI)
            //                        item.DayPlan = totalHours.ToString("0.##");
            //                        item.TargetProduct = targetProduct.ToString();
            //                        item.CycleTime = cycleTime.ToString("0.##");
            //                        item.ExceedTime_1 = exceed1.ToString();
            //                        item.ExceedTime_2 = exceed2.ToString();
            //                    }

            //                    MessageBox.Show("Cập nhật kế hoạch ngày và CycleTime thành công!");
            //                }
            //            }
            //            catch (Exception ex)
            //            {
            //                MessageBox.Show("Lỗi khi cập nhật kế hoạch: " + ex.Message);
            //            }
            try
            {
                if (selectedDate == DateTime.MinValue || SelectedLine == null)
                    return;

                // helper tính giờ: null hoặc end <= start => 0
                double HoursBetween(DateTime? s, DateTime? e)
                {
                    if (!s.HasValue || !e.HasValue) return 0;
                    var h = (e.Value - s.Value).TotalHours;
                    return h > 0 ? h : 0;
                }

                using (var conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    // chỉ update các row đúng ngày đang chọn
                    var dailyPlans = DayPlans.Where(p => p.Day.Date == selectedDate.Date).ToList();

                    foreach (var item in dailyPlans)
                    {
                        if (string.IsNullOrWhiteSpace(item.MachineName))
                            continue;

                        // 1) TÍNH DayPlan theo công thức mới (giống UpdateAllPlans)
                        double totalHours =
                            HoursBetween(item.StartShift_1, item.EndShift_1) +
                            HoursBetween(item.StartShift_2, item.EndShift_2) -
                            HoursBetween(item.StartExceedTime_1, item.EndExceedTime_1) -
                            HoursBetween(item.StartExceedTime_2, item.EndExceedTime_2) -
                            HoursBetween(item.StartExceedTime_OT1, item.EndExceedTime_OT1) -
                            HoursBetween(item.StartExceedTime_OT2, item.EndExceedTime_OT2);

                        if (totalHours < 0) totalHours = 0;

                        // 2) Parse CycleTime
                        double cycleTime = 0;
                        double.TryParse(item.CycleTime, out cycleTime);
                        if (cycleTime <= 0) cycleTime = 1;

                        // 3) Tính TargetProduct theo totalHours mới
                        int targetProduct = (int)Math.Floor(totalHours * 3600 / cycleTime);

                        // 4) Update CycleTime trong machine
                        using (var updateCycleCmd = new MySqlCommand(@"
UPDATE machine 
SET cycleTime = @cycleTime 
WHERE MachineName = @machineName AND LineID = @lineID", conn))
                        {
                            updateCycleCmd.Parameters.AddWithValue("@cycleTime", cycleTime);
                            updateCycleCmd.Parameters.AddWithValue("@machineName", item.MachineName);
                            updateCycleCmd.Parameters.AddWithValue("@lineID", SelectedLine.LineID);
                            updateCycleCmd.ExecuteNonQuery();
                        }

                        // 5) Update plan_production (thêm các cột exceed mới)
                        using (var cmd = new MySqlCommand(@"
UPDATE plan_production pp
JOIN machine m ON pp.MachineID = m.MachineID
SET 
    pp.DayPlan = @plan,
    pp.Target_Product = @targetProduct,

    pp.StartTime_1 = @start1,
    pp.EndTime_1   = @end1,
    pp.StartTime_2 = @start2,
    pp.EndTime_2   = @end2,

    pp.StartExceedTime_1 = @startEx1,
    pp.EndExceedTime_1   = @endEx1,
    pp.StartExceedTime_OT1 = @startOt1,
    pp.EndExceedTime_OT1   = @endOt1,

    pp.StartExceedTime_2 = @startEx2,
    pp.EndExceedTime_2   = @endEx2,
    pp.StartExceedTime_OT2 = @startOt2,
    pp.EndExceedTime_OT2   = @endOt2

WHERE m.MachineName = @machineName 
  AND m.LineID = @lineID 
  AND DATE(pp.Days) = @day;", conn))
                        {
                            cmd.Parameters.AddWithValue("@plan", totalHours);
                            cmd.Parameters.AddWithValue("@targetProduct", targetProduct);

                            cmd.Parameters.AddWithValue("@start1", (object)item.StartShift_1 ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@end1", (object)item.EndShift_1 ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@start2", (object)item.StartShift_2 ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@end2", (object)item.EndShift_2 ?? DBNull.Value);

                            cmd.Parameters.AddWithValue("@startEx1", (object)item.StartExceedTime_1 ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@endEx1", (object)item.EndExceedTime_1 ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@startOt1", (object)item.StartExceedTime_OT1 ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@endOt1", (object)item.EndExceedTime_OT1 ?? DBNull.Value);

                            cmd.Parameters.AddWithValue("@startEx2", (object)item.StartExceedTime_2 ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@endEx2", (object)item.EndExceedTime_2 ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@startOt2", (object)item.StartExceedTime_OT2 ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@endOt2", (object)item.EndExceedTime_OT2 ?? DBNull.Value);

                            cmd.Parameters.AddWithValue("@machineName", item.MachineName);
                            cmd.Parameters.AddWithValue("@lineID", SelectedLine.LineID);
                            cmd.Parameters.AddWithValue("@day", item.Day.Date.ToString("yyyy-MM-dd"));

                            cmd.ExecuteNonQuery();
                        }

                        // 6) Đồng bộ lại UI row
                        item.DayPlan = totalHours.ToString("0.##");
                        item.TargetProduct = targetProduct.ToString();
                        item.CycleTime = cycleTime.ToString("0.##");

                        // (Nếu bạn có INotifyPropertyChanged trong DayPlanModel thì OK;
                        //  nếu không có, đôi khi cần refresh grid ItemsSource)
                    }

                    MessageBox.Show("Cập nhật kế hoạch ngày và CycleTime thành công!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật kế hoạch: " + ex.Message);
            }
        }
        private bool TryParseDateTimeFlexible(string input, out DateTime dt)
        {
            dt = default;
            if (string.IsNullOrWhiteSpace(input)) return false;

            input = input.Trim();

            // Nhận cả:
            //  - dd/MM/yyyy HH:mm:ss  (VD: 10/01/2026 06:00:00)
            //  - M/d/yyyy h:mm:ss tt  (VD: 1/10/2026 2:00:00 PM)
            //  - và các biến thể có/không có số 0 ở tháng/ngày
            string[] formats =
            {
        // 24h (dd/MM)
        "dd/MM/yyyy HH:mm:ss",
        "d/M/yyyy HH:mm:ss",
        "dd/MM/yyyy HH:mm",
        "d/M/yyyy HH:mm",

        // 24h (MM/dd)
        "MM/dd/yyyy HH:mm:ss",
        "M/d/yyyy HH:mm:ss",
        "MM/dd/yyyy HH:mm",
        "M/d/yyyy HH:mm",

        // 12h AM/PM (MM/dd)
        "MM/dd/yyyy h:mm:ss tt",
        "M/d/yyyy h:mm:ss tt",
        "MM/dd/yyyy h:mm tt",
        "M/d/yyyy h:mm tt",
    };

            // en-US để chắc chắn "AM/PM" parse ổn định
            var culture = new CultureInfo("en-US");

            return DateTime.TryParseExact(
                input,
                formats,
                culture,
                DateTimeStyles.AllowWhiteSpaces,
                out dt
            );
        }

        private bool TryParseNonNegativeInt(string input, out int val)
        {
            val = 0;
            if (string.IsNullOrWhiteSpace(input)) return false;
            if (!int.TryParse(input.Trim(), out val)) return false;
            if (val < 0) return false;
            return true;
        }
        //QUY
        //private void UpdateAllPlans()
        //{
        //    try
        //    {
        //        if (SelectedLine == null || selectedDate == DateTime.MinValue)
        //            return;

        //        var day = selectedDate.Date;

        //        // 1) Parse input header theo checkbox
        //        DateTime? start1 = null, end1 = null, start2 = null, end2 = null;
        //        int? exceed1 = null, exceed2 = null;

        //        if (IsShift1Enabled)
        //        {
        //            if (!TryParseDateTimeFlexible(StartShift1Text, out var s1))
        //            {
        //                MessageBox.Show("Start Shift 1 sai định dạng. Gợi ý: M/dd/yyyy h:mm:ss tt");
        //                return;
        //            }
        //            if (!TryParseDateTimeFlexible(EndShift1Text, out var e1))
        //            {
        //                MessageBox.Show("End Shift 1 sai định dạng. Gợi ý: M/dd/yyyy h:mm:ss tt");
        //                return;
        //            }
        //            string StartExceedMinus1 = (e1 - s1).TotalMinutes.ToString();
        //            if (!TryParseNonNegativeInt(StartExceedMinus1, out var ex1))
        //            {
        //                MessageBox.Show("Exceed Shift 1 phải là số nguyên >= 0");
        //                return;
        //            }

        //            start1 = s1;
        //            end1 = e1;
        //            exceed1 = ex1;
        //        }
        //        else
        //        {
        //            // shift off => null data
        //            start1 = null;
        //            end1 = null;
        //            exceed1 = null;
        //        }

        //        if (IsShift2Enabled)
        //        {
        //            if (!TryParseDateTimeFlexible(StartShift2Text, out var s2))
        //            {
        //                MessageBox.Show("Start Shift 2 sai định dạng. Gợi ý: DD/MM/YYYY hh:mm:ss");
        //                return;
        //            }
        //            if (!TryParseDateTimeFlexible(EndShift2Text, out var e2))
        //            {
        //                MessageBox.Show("End Shift 2 sai định dạng. Gợi ý: DD/MM/YYYY hh:mm:ss");
        //                return;
        //            }
        //            string StartExceedMinus2 = (e2 - s2).TotalMinutes.ToString();
        //            if (!TryParseNonNegativeInt(StartExceedMinus2, out var ex2))
        //            {
        //                MessageBox.Show("Exceed Shift 2 phải là số nguyên >= 0");
        //                return;
        //            }

        //            start2 = s2;
        //            end2 = e2;
        //            exceed2 = ex2;
        //        }
        //        else
        //        {
        //            start2 = null;
        //            end2 = null;
        //            exceed2 = null;
        //        }

        //        // Nếu cả 2 shift đều OFF thì không update
        //        if (!IsShift1Enabled && !IsShift2Enabled)
        //        {
        //            MessageBox.Show("Bạn đang tắt cả Shift 1 và Shift 2, không có dữ liệu để cập nhật.");
        //            return;
        //        }

        //        using (var conn = new MySqlConnection(connectionString))
        //        {
        //            conn.Open();

        //            using (var tran = conn.BeginTransaction())
        //            {
        //                // 2) Lấy danh sách máy thuộc Line + cycleTime
        //                var machines = new List<Machine>();
        //                using (var cmd = new MySqlCommand(@"
        //SELECT MachineID, MachineName, IFNULL(cycleTime,1) AS cycleTime
        //FROM machine
        //WHERE LineID = @lineID AND MachineName <> 'Spare'
        //ORDER BY MachineName;", conn, tran))
        //                {
        //                    cmd.Parameters.AddWithValue("@lineID", SelectedLine.LineID);
        //                    using (var rd = cmd.ExecuteReader())
        //                    {
        //                        while (rd.Read())
        //                        {
        //                            machines.Add(new Machine
        //                            {
        //                                MachineID = rd.GetInt32("MachineID"),
        //                                MachineName = rd.GetString("MachineName"),
        //                                CycleTime = rd.IsDBNull(rd.GetOrdinal("cycleTime")) ? 1 : rd.GetDouble("cycleTime")
        //                            });
        //                        }
        //                    }
        //                }

        //                if (machines.Count == 0)
        //                {
        //                    tran.Rollback();
        //                    MessageBox.Show("Không tìm thấy máy trong line này.");
        //                    return;
        //                }

        //                // 3) Với mỗi máy: đảm bảo có row trong plan_production rồi UPDATE theo header
        //                foreach (var m in machines)
        //                {
        //                    // 3.1 Ensure row exists
        //                    using (var checkCmd = new MySqlCommand(
        //                        "SELECT COUNT(*) FROM plan_production WHERE Days = @day AND MachineID = @machineID",
        //                        conn, tran))
        //                    {
        //                        checkCmd.Parameters.AddWithValue("@day", day);
        //                        checkCmd.Parameters.AddWithValue("@machineID", m.MachineID);
        //                        int count = Convert.ToInt32(checkCmd.ExecuteScalar());

        //                        if (count == 0)
        //                        {
        //                            using (var insertCmd = new MySqlCommand(@"
        //INSERT INTO plan_production
        //(Days, MachineID, DayPlan, Target_Product, StartTime_1, EndTime_1, StartTime_2, EndTime_2, ExceedTime_1, ExceedTime_2)
        //VALUES
        //(@day, @machineID, 0, 0, NULL, NULL, NULL, NULL, NULL, NULL);", conn, tran))
        //                            {
        //                                insertCmd.Parameters.AddWithValue("@day", day);
        //                                insertCmd.Parameters.AddWithValue("@machineID", m.MachineID);
        //                                insertCmd.ExecuteNonQuery();
        //                            }
        //                        }
        //                    }

        //                    // 3.2 Compute total hours based on enabled shifts (TRỪ EXCEED)
        //                    double hours1 = (start1 != null && end1 != null)
        //                        ? (end1.Value - start1.Value).TotalHours
        //                        : 0;

        //                    double hours2 = (start2 != null && end2 != null)
        //                        ? (end2.Value - start2.Value).TotalHours
        //                        : 0;

        //                    // ExceedTime là phút -> đổi sang giờ
        //                    double exceedHours = 0;

        //                    // Nếu shift bật thì exceed1/exceed2 chắc chắn có giá trị (do đã validate),
        //                    // còn nếu shift tắt thì exceed1/exceed2 = null -> coi như 0 giờ
        //                    if (exceed1.HasValue && exceed1.Value > 0)
        //                        exceedHours += exceed1.Value / 60.0;

        //                    if (exceed2.HasValue && exceed2.Value > 0)
        //                        exceedHours += exceed2.Value / 60.0;

        //                    // totalHours = hours1 + hours2 - exceedHours
        //                    double totalHours = hours1 + hours2 - exceedHours;
        //                    if (totalHours < 0) totalHours = 0;

        //                    // Tính TargetProduct theo totalHours mới
        //                    double cycleTime = m.CycleTime > 0 ? m.CycleTime : 1;
        //                    int targetProduct = (int)Math.Floor(totalHours * 3600 / cycleTime);

        //                    // 3.3 Update plan_production
        //                    using (var upCmd = new MySqlCommand(@"
        //UPDATE plan_production
        //SET
        //    DayPlan = @plan,
        //    Target_Product = @targetProduct,
        //    StartTime_1 = @start1,
        //    EndTime_1   = @end1,
        //    StartTime_2 = @start2,
        //    EndTime_2   = @end2,
        //    ExceedTime_1 = @exceed1,
        //    ExceedTime_2 = @exceed2
        //WHERE Days = @day AND MachineID = @machineID;", conn, tran))
        //                    {
        //                        upCmd.Parameters.AddWithValue("@plan", totalHours);
        //                        upCmd.Parameters.AddWithValue("@targetProduct", targetProduct);

        //                        upCmd.Parameters.AddWithValue("@start1", (object)start1 ?? DBNull.Value);
        //                        upCmd.Parameters.AddWithValue("@end1", (object)end1 ?? DBNull.Value);
        //                        upCmd.Parameters.AddWithValue("@start2", (object)start2 ?? DBNull.Value);
        //                        upCmd.Parameters.AddWithValue("@end2", (object)end2 ?? DBNull.Value);

        //                        // shift off => null, shift on => phút
        //                        upCmd.Parameters.AddWithValue("@exceed1", (object)exceed1 ?? DBNull.Value);
        //                        upCmd.Parameters.AddWithValue("@exceed2", (object)exceed2 ?? DBNull.Value);

        //                        upCmd.Parameters.AddWithValue("@day", day);
        //                        upCmd.Parameters.AddWithValue("@machineID", m.MachineID);

        //                        upCmd.ExecuteNonQuery();
        //                    }

        //                }

        //                tran.Commit();
        //            }
        //        }

        //        // Reload để đồng bộ UI grid
        //        LoadDailyPlan();

        //        MessageBox.Show("Update All thành công: đã cập nhật tất cả máy theo dữ liệu bạn nhập!");
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show("Lỗi Update All: " + ex.Message);
        //    }
        //}
        //15012025
        private void UpdateAllPlans()
        {
            try
            {
                if (SelectedLine == null || selectedDate == DateTime.MinValue)
                    return;

                var day = selectedDate.Date;

                // 1) Parse input header theo checkbox
                DateTime? start1 = null, end1 = null, start2 = null, end2 = null;

                DateTime? startEx1 = null, endEx1 = null;
                DateTime? startEx2 = null, endEx2 = null;

                DateTime? startOt1 = null, endOt1 = null;
                DateTime? startOt2 = null, endOt2 = null;

                // Shift 1
                if (IsShift1Enabled)
                {
                    if (!TryParseDateTimeFlexible(StartShift1Text, out var s1))
                    {
                        MessageBox.Show("Start Shift 1 sai định dạng. Gợi ý: M/dd/yyyy h:mm:ss tt");
                        return;
                    }
                    if (!TryParseDateTimeFlexible(EndShift1Text, out var e1))
                    {
                        MessageBox.Show("End Shift 1 sai định dạng. Gợi ý: M/dd/yyyy h:mm:ss tt");
                        return;
                    }

                    start1 = s1;
                    end1 = e1;

                    // Exceed 1 (range)
                    if (!string.IsNullOrWhiteSpace(StartExceed1Text) || !string.IsNullOrWhiteSpace(EndExceed1Text))
                    {
                        if (!TryParseDateTimeFlexible(StartExceed1Text, out var exs1) ||
                            !TryParseDateTimeFlexible(EndExceed1Text, out var exe1))
                        {
                            MessageBox.Show("Exceed Shift 1 sai định dạng. Gợi ý: M/dd/yyyy h:mm:ss tt");
                            return;
                        }
                        startEx1 = exs1;
                        endEx1 = exe1;
                    }

                    // OT1 (range)
                    if (IsOT1Enabled)
                    {
                        if (!TryParseDateTimeFlexible(StartExceedOT1Text, out var ots1) ||
                            !TryParseDateTimeFlexible(EndExceedOT1Text, out var ote1))
                        {
                            MessageBox.Show("Exceed OT1 sai định dạng. Gợi ý: M/dd/yyyy h:mm:ss tt");
                            return;
                        }
                        startOt1 = ots1;
                        endOt1 = ote1;
                    }
                }
                else
                {
                    // shift off => null hết
                    start1 = end1 = null;
                    startEx1 = endEx1 = null;
                    startOt1 = endOt1 = null;
                }

                // Shift 2
                if (IsShift2Enabled)
                {
                    if (!TryParseDateTimeFlexible(StartShift2Text, out var s2))
                    {
                        MessageBox.Show("Start Shift 2 sai định dạng. Gợi ý: M/dd/yyyy h:mm:ss tt");
                        return;
                    }
                    if (!TryParseDateTimeFlexible(EndShift2Text, out var e2))
                    {
                        MessageBox.Show("End Shift 2 sai định dạng. Gợi ý: M/dd/yyyy h:mm:ss tt");
                        return;
                    }

                    start2 = s2;
                    end2 = e2;

                    // Exceed 2 (range)
                    if (!string.IsNullOrWhiteSpace(StartExceed2Text) || !string.IsNullOrWhiteSpace(EndExceed2Text))
                    {
                        if (!TryParseDateTimeFlexible(StartExceed2Text, out var exs2) ||
                            !TryParseDateTimeFlexible(EndExceed2Text, out var exe2))
                        {
                            MessageBox.Show("Exceed Shift 2 sai định dạng. Gợi ý: M/dd/yyyy h:mm:ss tt");
                            return;
                        }
                        startEx2 = exs2;
                        endEx2 = exe2;
                    }

                    // OT2 (range)
                    if (IsOT2Enabled)
                    {
                        if (!TryParseDateTimeFlexible(StartExceedOT2Text, out var ots2) ||
                            !TryParseDateTimeFlexible(EndExceedOT2Text, out var ote2))
                        {
                            MessageBox.Show("Exceed OT2 sai định dạng. Gợi ý: M/dd/yyyy h:mm:ss tt");
                            return;
                        }
                        startOt2 = ots2;
                        endOt2 = ote2;
                    }
                }
                else
                {
                    start2 = end2 = null;
                    startEx2 = endEx2 = null;
                    startOt2 = endOt2 = null;
                }

                // Nếu cả 2 shift đều OFF thì không update
                if (!IsShift1Enabled && !IsShift2Enabled)
                {
                    MessageBox.Show("Bạn đang tắt cả Shift 1 và Shift 2, không có dữ liệu để cập nhật.");
                    return;
                }

                // 2) Hàm tính giờ (nếu null hoặc end <= start => 0)
                double HoursBetween(DateTime? s, DateTime? e)
                {
                    if (!s.HasValue || !e.HasValue) return 0;
                    var h = (e.Value - s.Value).TotalHours;
                    return h > 0 ? h : 0;
                }

                using (var conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    using (var tran = conn.BeginTransaction())
                    {
                        // 3) Lấy danh sách máy thuộc Line + cycleTime
                        var machines = new List<Machine>();
                        using (var cmd = new MySqlCommand(@"
        SELECT MachineID, MachineName, IFNULL(cycleTime,1) AS cycleTime
        FROM machine
        WHERE LineID = @lineID AND MachineName <> 'Spare'
        ORDER BY MachineName;", conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@lineID", SelectedLine.LineID);
                            using (var rd = cmd.ExecuteReader())
                            {
                                while (rd.Read())
                                {
                                    machines.Add(new Machine
                                    {
                                        MachineID = rd.GetInt32("MachineID"),
                                        MachineName = rd.GetString("MachineName"),
                                        CycleTime = rd.IsDBNull(rd.GetOrdinal("cycleTime")) ? 1 : rd.GetDouble("cycleTime")
                                    });
                                }
                            }
                        }

                        if (machines.Count == 0)
                        {
                            tran.Rollback();
                            MessageBox.Show("Không tìm thấy máy trong line này.");
                            return;
                        }

                        foreach (var m in machines)
                        {
                            // Ensure row exists
                            using (var checkCmd = new MySqlCommand(
                                "SELECT COUNT(*) FROM plan_production WHERE Days = @day AND MachineID = @machineID",
                                conn, tran))
                            {
                                checkCmd.Parameters.AddWithValue("@day", day);
                                checkCmd.Parameters.AddWithValue("@machineID", m.MachineID);
                                int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                                if (count == 0)
                                {
                                    using (var insertCmd = new MySqlCommand(@"
        INSERT INTO plan_production
        (Days, MachineID, DayPlan, Target_Product,
         StartTime_1, EndTime_1, StartTime_2, EndTime_2,
         StartExceedTime_1, EndExceedTime_1, StartExceedTime_OT1, EndExceedTime_OT1,
         StartExceedTime_2, EndExceedTime_2, StartExceedTime_OT2, EndExceedTime_OT2)
        VALUES
        (@day, @machineID, 0, 0,
         NULL, NULL, NULL, NULL,
         NULL, NULL, NULL, NULL,
         NULL, NULL, NULL, NULL);", conn, tran))
                                    {
                                        insertCmd.Parameters.AddWithValue("@day", day);
                                        insertCmd.Parameters.AddWithValue("@machineID", m.MachineID);
                                        insertCmd.ExecuteNonQuery();
                                    }
                                }
                            }

                            // Compute DayPlan theo công thức mới
                            double hoursShift1 = HoursBetween(start1, end1);
                            double hoursShift2 = HoursBetween(start2, end2);

                            double hoursEx1 = HoursBetween(startEx1, endEx1);
                            double hoursEx2 = HoursBetween(startEx2, endEx2);
                            double hoursOt1 = HoursBetween(startOt1, endOt1);
                            double hoursOt2 = HoursBetween(startOt2, endOt2);

                            double totalHours = hoursShift1 + hoursShift2 - hoursEx1 - hoursEx2 - hoursOt1 - hoursOt2;
                            if (totalHours < 0) totalHours = 0;

                            // TargetProduct
                            double cycleTime = m.CycleTime > 0 ? m.CycleTime : 1;
                            int targetProduct = (int)Math.Floor(totalHours * 3600 / cycleTime);

                            // Update plan_production
                            using (var upCmd = new MySqlCommand(@"
        UPDATE plan_production
        SET
            DayPlan = @plan,
            Target_Product = @targetProduct,

            StartTime_1 = @start1,
            EndTime_1   = @end1,
            StartTime_2 = @start2,
            EndTime_2   = @end2,

            StartExceedTime_1 = @startEx1,
            EndExceedTime_1   = @endEx1,
            StartExceedTime_OT1 = @startOt1,
            EndExceedTime_OT1   = @endOt1,

            StartExceedTime_2 = @startEx2,
            EndExceedTime_2   = @endEx2,
            StartExceedTime_OT2 = @startOt2,
            EndExceedTime_OT2   = @endOt2

        WHERE Days = @day AND MachineID = @machineID;", conn, tran))
                            {
                                upCmd.Parameters.AddWithValue("@plan", totalHours);
                                upCmd.Parameters.AddWithValue("@targetProduct", targetProduct);

                                upCmd.Parameters.AddWithValue("@start1", (object)start1 ?? DBNull.Value);
                                upCmd.Parameters.AddWithValue("@end1", (object)end1 ?? DBNull.Value);
                                upCmd.Parameters.AddWithValue("@start2", (object)start2 ?? DBNull.Value);
                                upCmd.Parameters.AddWithValue("@end2", (object)end2 ?? DBNull.Value);

                                upCmd.Parameters.AddWithValue("@startEx1", (object)startEx1 ?? DBNull.Value);
                                upCmd.Parameters.AddWithValue("@endEx1", (object)endEx1 ?? DBNull.Value);
                                upCmd.Parameters.AddWithValue("@startOt1", (object)startOt1 ?? DBNull.Value);
                                upCmd.Parameters.AddWithValue("@endOt1", (object)endOt1 ?? DBNull.Value);

                                upCmd.Parameters.AddWithValue("@startEx2", (object)startEx2 ?? DBNull.Value);
                                upCmd.Parameters.AddWithValue("@endEx2", (object)endEx2 ?? DBNull.Value);
                                upCmd.Parameters.AddWithValue("@startOt2", (object)startOt2 ?? DBNull.Value);
                                upCmd.Parameters.AddWithValue("@endOt2", (object)endOt2 ?? DBNull.Value);

                                upCmd.Parameters.AddWithValue("@day", day);
                                upCmd.Parameters.AddWithValue("@machineID", m.MachineID);

                                upCmd.ExecuteNonQuery();
                            }
                        }

                        tran.Commit();
                    }
                }

                LoadDailyPlan();

                MessageBox.Show("Update All thành công: đã cập nhật tất cả máy theo dữ liệu bạn nhập!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi Update All: " + ex.Message);
            }
        }

        // =========================
        // HELPERS (dùng chung 2 ca)
        // =========================

        // =========================
        // HELPERS (dùng chung 2 ca)
        // =========================

        private static DateTime BuildShiftPoint(DateTime day, TimeSpan shiftStartTod, TimeSpan pointTod)
        {
            // Neo theo "ngày của shift start"
            var dt = day.Date.Add(pointTod);

            // Nếu pointTod nằm trước giờ bắt đầu shift => hiểu là sau 0:00 (ngày hôm sau)
            if (pointTod < shiftStartTod)
                dt = dt.AddDays(1);

            return dt;
        }

        private static void BuildShiftRange(
            DateTime day,
            TimeSpan shiftStartTod,
            TimeSpan rangeStartTod,
            TimeSpan rangeEndTod,
            out DateTime start,
            out DateTime end)
        {
            start = BuildShiftPoint(day, shiftStartTod, rangeStartTod);
            end = BuildShiftPoint(day, shiftStartTod, rangeEndTod);

            // Nếu end <= start => qua ngày (hoặc nhập ngược)
            if (end <= start)
                end = end.AddDays(1);
        }

        private static bool ClampToShift(ref DateTime start, ref DateTime end, DateTime shiftStart, DateTime shiftEnd)
        {
            if (start < shiftStart) start = shiftStart;
            if (end > shiftEnd) end = shiftEnd;

            return end > start; // true nếu còn hợp lệ
        }

        private static double HoursBetween(DateTime? s, DateTime? e)
        {
            if (!s.HasValue || !e.HasValue) return 0;
            var h = (e.Value - s.Value).TotalHours;
            return h > 0 ? h : 0;
        }


        // =========================================
        // UPDATE ALL MONTH PLANS (FULL FUNCTION)
        // =========================================

        private void UpdateAllMonthPlans()
        {
            try
            {
                if (SelectedLine == null)
                    return;

                if (SelectedYear <= 0 || SelectedMonth <= 0)
                {
                    MessageBox.Show("Vui lòng chọn Month và Year.");
                    return;
                }

                int year = SelectedYear;
                int month = SelectedMonth;

                DateTime firstDay = new DateTime(year, month, 1);
                DateTime lastDay = firstDay.AddMonths(1).AddDays(-1);

                // =========================
                // 1) Parse INPUT -> TimeOfDay
                // =========================
                TimeSpan? tStart1 = null, tEnd1 = null, tStart2 = null, tEnd2 = null;
                TimeSpan? tStartEx1 = null, tEndEx1 = null, tStartEx2 = null, tEndEx2 = null;
                TimeSpan? tStartOt1 = null, tEndOt1 = null, tStartOt2 = null, tEndOt2 = null;

                TimeSpan? ParseTime(string text, string errLabel)
                {
                    if (string.IsNullOrWhiteSpace(text)) return null;
                    if (!TryParseDateTimeFlexible(text, out var dt))
                    {
                        MessageBox.Show($"{errLabel} sai định dạng. Gợi ý: M/dd/yyyy h:mm:ss tt");
                        throw new Exception("Invalid datetime format");
                    }
                    return dt.TimeOfDay;
                }

                // Shift 1
                if (IsShift1Enabled)
                {
                    tStart1 = ParseTime(StartShift1Text, "Start Shift 1");
                    tEnd1 = ParseTime(EndShift1Text, "End Shift 1");

                    if (!string.IsNullOrWhiteSpace(StartExceed1Text) || !string.IsNullOrWhiteSpace(EndExceed1Text))
                    {
                        tStartEx1 = ParseTime(StartExceed1Text, "Start Exceed (Shift 1)");
                        tEndEx1 = ParseTime(EndExceed1Text, "End Exceed (Shift 1)");
                    }

                    if (IsOT1Enabled)
                    {
                        tStartOt1 = ParseTime(StartExceedOT1Text, "Start Exceed OT1");
                        tEndOt1 = ParseTime(EndExceedOT1Text, "End Exceed OT1");
                    }
                }

                // Shift 2
                if (IsShift2Enabled)
                {
                    tStart2 = ParseTime(StartShift2Text, "Start Shift 2");
                    tEnd2 = ParseTime(EndShift2Text, "End Shift 2");

                    if (!string.IsNullOrWhiteSpace(StartExceed2Text) || !string.IsNullOrWhiteSpace(EndExceed2Text))
                    {
                        tStartEx2 = ParseTime(StartExceed2Text, "Start Exceed (Shift 2)");
                        tEndEx2 = ParseTime(EndExceed2Text, "End Exceed (Shift 2)");
                    }

                    if (IsOT2Enabled)
                    {
                        tStartOt2 = ParseTime(StartExceedOT2Text, "Start Exceed OT2");
                        tEndOt2 = ParseTime(EndExceedOT2Text, "End Exceed OT2");
                    }
                }

                if (!IsShift1Enabled && !IsShift2Enabled)
                {
                    MessageBox.Show("Bạn đang tắt cả Shift 1 và Shift 2, không có dữ liệu để cập nhật.");
                    return;
                }

                // =========================
                // 2) Open DB + Transaction
                // =========================
                using (var conn = new MySql.Data.MySqlClient.MySqlConnection(connectionString))
                {
                    conn.Open();

                    using (var tran = conn.BeginTransaction())
                    {
                        // =========================
                        // 3) Get machines (line or single)
                        //    FIX: MachineID=-1 (All) => query all machines in line
                        // =========================
                        var machines = new List<Machine>();

                        bool isAllMachine = (SelectedMachine == null || SelectedMachine.MachineID <= 0); // <=0 coi là ALL

                        if (!isAllMachine)
                        {
                            // chọn 1 máy thật
                            machines.Add(new Machine
                            {
                                MachineID = SelectedMachine.MachineID,
                                MachineName = SelectedMachine.MachineName,
                                CycleTime = SelectedMachine.CycleTime > 0 ? SelectedMachine.CycleTime : 1
                            });
                        }
                        else
                        {
                            // chọn ALL => query tất cả máy thật theo line (giống UpdateAllPlans)
                            using (var cmd = new MySql.Data.MySqlClient.MySqlCommand(@"
SELECT MachineID, MachineName, IFNULL(cycleTime,1) AS cycleTime
FROM machine
WHERE LineID = @lineID
  AND MachineName <> 'Spare'
  AND MachineID > 0
ORDER BY MachineName;", conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@lineID", SelectedLine.LineID);
                                using (var rd = cmd.ExecuteReader())
                                {
                                    while (rd.Read())
                                    {
                                        machines.Add(new Machine
                                        {
                                            MachineID = rd.GetInt32("MachineID"),
                                            MachineName = rd.GetString("MachineName"),
                                            CycleTime = rd.IsDBNull(rd.GetOrdinal("cycleTime")) ? 1 : rd.GetDouble("cycleTime")
                                        });
                                    }
                                }
                            }
                        }

                        // safety filter
                        machines = machines.Where(x => x.MachineID > 0).ToList();

                        if (machines.Count == 0)
                        {
                            tran.Rollback();
                            MessageBox.Show("Không tìm thấy máy trong line này.");
                            return;
                        }

                        // =========================
                        // 4) Loop each day in month
                        // =========================
                        for (var day = firstDay.Date; day <= lastDay.Date; day = day.AddDays(1))
                        {
                            DateTime? start1 = null, end1 = null, start2 = null, end2 = null;
                            DateTime? startEx1 = null, endEx1 = null, startEx2 = null, endEx2 = null;
                            DateTime? startOt1 = null, endOt1 = null, startOt2 = null, endOt2 = null;

                            // ===== SHIFT 1 =====
                            if (IsShift1Enabled)
                            {
                                if (!tStart1.HasValue || !tEnd1.HasValue)
                                    throw new Exception("Shift 1 thiếu Start/End.");

                                var shift1StartTod = tStart1.Value;

                                var s1 = day.Date.Add(tStart1.Value);
                                var e1 = day.Date.Add(tEnd1.Value);
                                if (e1 <= s1) e1 = e1.AddDays(1); // nếu ca 1 có qua ngày

                                start1 = s1;
                                end1 = e1;

                                if (tStartEx1.HasValue && tEndEx1.HasValue)
                                {
                                    BuildShiftRange(day, shift1StartTod, tStartEx1.Value, tEndEx1.Value, out var exS1, out var exE1);
                                    if (ClampToShift(ref exS1, ref exE1, start1.Value, end1.Value))
                                    {
                                        startEx1 = exS1;
                                        endEx1 = exE1;
                                    }
                                }

                                if (IsOT1Enabled && tStartOt1.HasValue && tEndOt1.HasValue)
                                {
                                    BuildShiftRange(day, shift1StartTod, tStartOt1.Value, tEndOt1.Value, out var otS1, out var otE1);
                                    if (ClampToShift(ref otS1, ref otE1, start1.Value, end1.Value))
                                    {
                                        startOt1 = otS1;
                                        endOt1 = otE1;
                                    }
                                }
                            }

                            // ===== SHIFT 2 =====
                            if (IsShift2Enabled)
                            {
                                if (!tStart2.HasValue || !tEnd2.HasValue)
                                    throw new Exception("Shift 2 thiếu Start/End.");

                                var shift2StartTod = tStart2.Value;

                                var s2 = day.Date.Add(tStart2.Value);
                                var e2 = day.Date.Add(tEnd2.Value);
                                if (e2 <= s2) e2 = e2.AddDays(1); // ca 2 qua ngày

                                start2 = s2;
                                end2 = e2;

                                if (tStartEx2.HasValue && tEndEx2.HasValue)
                                {
                                    BuildShiftRange(day, shift2StartTod, tStartEx2.Value, tEndEx2.Value, out var exS2, out var exE2);
                                    if (ClampToShift(ref exS2, ref exE2, start2.Value, end2.Value))
                                    {
                                        startEx2 = exS2;
                                        endEx2 = exE2;
                                    }
                                }

                                if (IsOT2Enabled && tStartOt2.HasValue && tEndOt2.HasValue)
                                {
                                    BuildShiftRange(day, shift2StartTod, tStartOt2.Value, tEndOt2.Value, out var otS2, out var otE2);
                                    if (ClampToShift(ref otS2, ref otE2, start2.Value, end2.Value))
                                    {
                                        startOt2 = otS2;
                                        endOt2 = otE2;
                                    }
                                }
                            }

                            // =========================
                            // 5) Compute hours (same for all machines for this day)
                            // =========================
                            double hoursShift1 = HoursBetween(start1, end1);
                            double hoursShift2 = HoursBetween(start2, end2);

                            double hoursEx1 = HoursBetween(startEx1, endEx1);
                            double hoursEx2 = HoursBetween(startEx2, endEx2);
                            double hoursOt1 = HoursBetween(startOt1, endOt1);
                            double hoursOt2 = HoursBetween(startOt2, endOt2);

                            double totalHours = hoursShift1 + hoursShift2 - hoursEx1 - hoursEx2 - hoursOt1 - hoursOt2;
                            if (totalHours < 0) totalHours = 0;

                            // =========================
                            // 6) Update for each machine
                            // =========================
                            foreach (var m in machines)
                            {
                                // Ensure row exists
                                int count;
                                using (var checkCmd = new MySql.Data.MySqlClient.MySqlCommand(
                                    "SELECT COUNT(*) FROM plan_production WHERE Days = @day AND MachineID = @machineID",
                                    conn, tran))
                                {
                                    checkCmd.Parameters.AddWithValue("@day", day);
                                    checkCmd.Parameters.AddWithValue("@machineID", m.MachineID);
                                    count = Convert.ToInt32(checkCmd.ExecuteScalar());
                                }

                                if (count == 0)
                                {
                                    using (var insertCmd = new MySql.Data.MySqlClient.MySqlCommand(@"
INSERT INTO plan_production
(Days, MachineID, DayPlan, Target_Product,
 StartTime_1, EndTime_1, StartTime_2, EndTime_2,
 StartExceedTime_1, EndExceedTime_1, StartExceedTime_OT1, EndExceedTime_OT1,
 StartExceedTime_2, EndExceedTime_2, StartExceedTime_OT2, EndExceedTime_OT2)
VALUES
(@day, @machineID, 0, 0,
 NULL, NULL, NULL, NULL,
 NULL, NULL, NULL, NULL,
 NULL, NULL, NULL, NULL);", conn, tran))
                                    {
                                        insertCmd.Parameters.AddWithValue("@day", day);
                                        insertCmd.Parameters.AddWithValue("@machineID", m.MachineID);
                                        insertCmd.ExecuteNonQuery();
                                    }
                                }

                                // TargetProduct
                                double cycleTime = m.CycleTime > 0 ? m.CycleTime : 1;
                                int targetProduct = (int)Math.Floor(totalHours * 3600 / cycleTime);

                                // Update plan_production
                                using (var upCmd = new MySql.Data.MySqlClient.MySqlCommand(@"
UPDATE plan_production
SET
    DayPlan = @plan,
    Target_Product = @targetProduct,

    StartTime_1 = @start1,
    EndTime_1   = @end1,
    StartTime_2 = @start2,
    EndTime_2   = @end2,

    StartExceedTime_1 = @startEx1,
    EndExceedTime_1   = @endEx1,
    StartExceedTime_OT1 = @startOt1,
    EndExceedTime_OT1   = @endOt1,

    StartExceedTime_2 = @startEx2,
    EndExceedTime_2   = @endEx2,
    StartExceedTime_OT2 = @startOt2,
    EndExceedTime_OT2   = @endOt2
WHERE Days = @day AND MachineID = @machineID;", conn, tran))
                                {
                                    upCmd.Parameters.AddWithValue("@plan", totalHours);
                                    upCmd.Parameters.AddWithValue("@targetProduct", targetProduct);

                                    upCmd.Parameters.AddWithValue("@start1", (object)start1 ?? DBNull.Value);
                                    upCmd.Parameters.AddWithValue("@end1", (object)end1 ?? DBNull.Value);
                                    upCmd.Parameters.AddWithValue("@start2", (object)start2 ?? DBNull.Value);
                                    upCmd.Parameters.AddWithValue("@end2", (object)end2 ?? DBNull.Value);

                                    upCmd.Parameters.AddWithValue("@startEx1", (object)startEx1 ?? DBNull.Value);
                                    upCmd.Parameters.AddWithValue("@endEx1", (object)endEx1 ?? DBNull.Value);
                                    upCmd.Parameters.AddWithValue("@startOt1", (object)startOt1 ?? DBNull.Value);
                                    upCmd.Parameters.AddWithValue("@endOt1", (object)endOt1 ?? DBNull.Value);

                                    upCmd.Parameters.AddWithValue("@startEx2", (object)startEx2 ?? DBNull.Value);
                                    upCmd.Parameters.AddWithValue("@endEx2", (object)endEx2 ?? DBNull.Value);
                                    upCmd.Parameters.AddWithValue("@startOt2", (object)startOt2 ?? DBNull.Value);
                                    upCmd.Parameters.AddWithValue("@endOt2", (object)endOt2 ?? DBNull.Value);

                                    upCmd.Parameters.AddWithValue("@day", day);
                                    upCmd.Parameters.AddWithValue("@machineID", m.MachineID);

                                    upCmd.ExecuteNonQuery();
                                }
                            }
                        }

                        tran.Commit();
                    }
                }

                LoadMonthlyPlan_Table_PlanProduction();
                MessageBox.Show("Update All Month thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi Update All Month: " + ex.Message);
            }
        }




        //        private void UpdateAllMonthPlans()
        //        {
        //            try
        //            {
        //                if (SelectedLine == null)
        //                    return;

        //                if (SelectedYear <= 0 || SelectedMonth <= 0)
        //                {
        //                    MessageBox.Show("Vui lòng chọn Month và Year.");
        //                    return;
        //                }

        //                // 1) Tạo range ngày trong tháng
        //                int year = SelectedYear;
        //                int month = SelectedMonth;

        //                DateTime firstDay = new DateTime(year, month, 1);
        //                DateTime lastDay = firstDay.AddMonths(1).AddDays(-1);

        //                // 2) Parse input header theo checkbox -> lấy TimeOfDay (khuyên dùng)
        //                //    Nếu bạn muốn vẫn cho nhập full datetime, vẫn OK, nhưng update month thì sẽ bị lệch ngày.
        //                //    Cách dưới: lấy TimeOfDay từ text (nếu parse được), sau đó ghép vào từng ngày.

        //                TimeSpan? tStart1 = null, tEnd1 = null, tStart2 = null, tEnd2 = null;
        //                TimeSpan? tStartEx1 = null, tEndEx1 = null, tStartEx2 = null, tEndEx2 = null;
        //                TimeSpan? tStartOt1 = null, tEndOt1 = null, tStartOt2 = null, tEndOt2 = null;

        //                // Helper: parse text -> TimeSpan (TimeOfDay)
        //                TimeSpan? ParseTime(string text, string errLabel)
        //                {
        //                    if (string.IsNullOrWhiteSpace(text)) return null;
        //                    if (!TryParseDateTimeFlexible(text, out var dt))
        //                    {
        //                        MessageBox.Show($"{errLabel} sai định dạng. Gợi ý: M/dd/yyyy h:mm:ss tt");
        //                        throw new Exception("Invalid datetime format");
        //                    }
        //                    return dt.TimeOfDay;
        //                }

        //                // SHIFT 1
        //                if (IsShift1Enabled)
        //                {
        //                    tStart1 = ParseTime(StartShift1Text, "Start Shift 1");
        //                    tEnd1 = ParseTime(EndShift1Text, "End Shift 1");

        //                    // Exceed 1
        //                    if (!string.IsNullOrWhiteSpace(StartExceed1Text) || !string.IsNullOrWhiteSpace(EndExceed1Text))
        //                    {
        //                        tStartEx1 = ParseTime(StartExceed1Text, "Start Exceed 1");
        //                        tEndEx1 = ParseTime(EndExceed1Text, "End Exceed 1");
        //                    }

        //                    // OT1
        //                    if (IsOT1Enabled)
        //                    {
        //                        tStartOt1 = ParseTime(StartExceedOT1Text, "Start Exceed OT1");
        //                        tEndOt1 = ParseTime(EndExceedOT1Text, "End Exceed OT1");
        //                    }
        //                }

        //                // SHIFT 2
        //                if (IsShift2Enabled)
        //                {
        //                    tStart2 = ParseTime(StartShift2Text, "Start Shift 2");
        //                    tEnd2 = ParseTime(EndShift2Text, "End Shift 2");

        //                    // Exceed 2
        //                    if (!string.IsNullOrWhiteSpace(StartExceed2Text) || !string.IsNullOrWhiteSpace(EndExceed2Text))
        //                    {
        //                        tStartEx2 = ParseTime(StartExceed2Text, "Start Exceed 2");
        //                        tEndEx2 = ParseTime(EndExceed2Text, "End Exceed 2");
        //                    }

        //                    // OT2
        //                    if (IsOT2Enabled)
        //                    {
        //                        tStartOt2 = ParseTime(StartExceedOT2Text, "Start Exceed OT2");
        //                        tEndOt2 = ParseTime(EndExceedOT2Text, "End Exceed OT2");
        //                    }
        //                }

        //                if (!IsShift1Enabled && !IsShift2Enabled)
        //                {
        //                    MessageBox.Show("Bạn đang tắt cả Shift 1 và Shift 2, không có dữ liệu để cập nhật.");
        //                    return;
        //                }

        //                // Helper: ghép ngày + TimeOfDay, xử lý qua ngày
        //                DateTime? BuildDateTime(DateTime day, TimeSpan? tStart, TimeSpan? tEnd, out DateTime? endFixed)
        //                {
        //                    endFixed = null;
        //                    if (!tStart.HasValue || !tEnd.HasValue) return null;

        //                    var s = day.Date.Add(tStart.Value);
        //                    var e = day.Date.Add(tEnd.Value);

        //                    // Nếu end < start => qua ngày (add 1 day)
        //                    if (e <= s) e = e.AddDays(1);

        //                    endFixed = e;
        //                    return s;
        //                }

        //                double HoursBetween(DateTime? s, DateTime? e)
        //                {
        //                    if (!s.HasValue || !e.HasValue) return 0;
        //                    var h = (e.Value - s.Value).TotalHours;
        //                    return h > 0 ? h : 0;
        //                }

        //                using (var conn = new MySqlConnection(connectionString))
        //                {
        //                    conn.Open();
        //                    using (var tran = conn.BeginTransaction())
        //                    {
        //                        // 3) Lấy danh sách máy cần update
        //                        var machines = new List<Machine>();

        //                        if (SelectedMachine != null)
        //                        {
        //                            // update riêng 1 máy (ưu tiên)
        //                            machines.Add(new Machine
        //                            {
        //                                MachineID = SelectedMachine.MachineID,
        //                                MachineName = SelectedMachine.MachineName,
        //                                CycleTime = SelectedMachine.CycleTime > 0 ? SelectedMachine.CycleTime : 1
        //                            });
        //                        }
        //                        else
        //                        {
        //                            // update cả line
        //                            using (var cmd = new MySqlCommand(@"
        //SELECT MachineID, MachineName, IFNULL(cycleTime,1) AS cycleTime
        //FROM machine
        //WHERE LineID = @lineID AND MachineName <> 'Spare'
        //ORDER BY MachineName;", conn, tran))
        //                            {
        //                                cmd.Parameters.AddWithValue("@lineID", SelectedLine.LineID);
        //                                using (var rd = cmd.ExecuteReader())
        //                                {
        //                                    while (rd.Read())
        //                                    {
        //                                        machines.Add(new Machine
        //                                        {
        //                                            MachineID = rd.GetInt32("MachineID"),
        //                                            MachineName = rd.GetString("MachineName"),
        //                                            CycleTime = rd.IsDBNull(rd.GetOrdinal("cycleTime")) ? 1 : rd.GetDouble("cycleTime")
        //                                        });
        //                                    }
        //                                }
        //                            }
        //                        }

        //                        if (machines.Count == 0)
        //                        {
        //                            tran.Rollback();
        //                            MessageBox.Show("Không tìm thấy máy để update.");
        //                            return;
        //                        }

        //                        // 4) Loop từng ngày trong tháng
        //                        for (var day = firstDay.Date; day <= lastDay.Date; day = day.AddDays(1))
        //                        {
        //                            // build datetime theo ngày hiện tại
        //                            DateTime? endFixed;

        //                            DateTime? start1 = null, end1 = null, start2 = null, end2 = null;
        //                            DateTime? startEx1 = null, endEx1 = null, startEx2 = null, endEx2 = null;
        //                            DateTime? startOt1 = null, endOt1 = null, startOt2 = null, endOt2 = null;

        //                            if (IsShift1Enabled)
        //                            {
        //                                start1 = BuildDateTime(day, tStart1, tEnd1, out endFixed);
        //                                end1 = endFixed;

        //                                if (tStartEx1.HasValue && tEndEx1.HasValue)
        //                                {
        //                                    startEx1 = BuildDateTime(day, tStartEx1, tEndEx1, out endFixed);
        //                                    endEx1 = endFixed;
        //                                }

        //                                if (IsOT1Enabled && tStartOt1.HasValue && tEndOt1.HasValue)
        //                                {
        //                                    startOt1 = BuildDateTime(day, tStartOt1, tEndOt1, out endFixed);
        //                                    endOt1 = endFixed;
        //                                }
        //                            }

        //                            if (IsShift2Enabled)
        //                            {
        //                                start2 = BuildDateTime(day, tStart2, tEnd2, out endFixed);
        //                                end2 = endFixed;

        //                                if (tStartEx2.HasValue && tEndEx2.HasValue)
        //                                {
        //                                    startEx2 = BuildDateTime(day, tStartEx2, tEndEx2, out endFixed);
        //                                    endEx2 = endFixed;
        //                                }

        //                                if (IsOT2Enabled && tStartOt2.HasValue && tEndOt2.HasValue)
        //                                {
        //                                    startOt2 = BuildDateTime(day, tStartOt2, tEndOt2, out endFixed);
        //                                    endOt2 = endFixed;
        //                                }
        //                            }

        //                            // tính giờ 1 lần theo ngày (áp dụng cho mọi máy)
        //                            double hoursShift1 = HoursBetween(start1, end1);
        //                            double hoursShift2 = HoursBetween(start2, end2);

        //                            double hoursEx1 = HoursBetween(startEx1, endEx1);
        //                            double hoursEx2 = HoursBetween(startEx2, endEx2);
        //                            double hoursOt1 = HoursBetween(startOt1, endOt1);
        //                            double hoursOt2 = HoursBetween(startOt2, endOt2);

        //                            double totalHours = hoursShift1 + hoursShift2 - hoursEx1 - hoursEx2 - hoursOt1 - hoursOt2;
        //                            if (totalHours < 0) totalHours = 0;

        //                            foreach (var m in machines)
        //                            {
        //                                // ensure row exists
        //                                using (var checkCmd = new MySqlCommand(
        //                                    "SELECT COUNT(*) FROM plan_production WHERE Days = @day AND MachineID = @machineID",
        //                                    conn, tran))
        //                                {
        //                                    checkCmd.Parameters.AddWithValue("@day", day);
        //                                    checkCmd.Parameters.AddWithValue("@machineID", m.MachineID);
        //                                    int count = Convert.ToInt32(checkCmd.ExecuteScalar());

        //                                    if (count == 0)
        //                                    {
        //                                        using (var insertCmd = new MySqlCommand(@"
        //INSERT INTO plan_production
        //(Days, MachineID, DayPlan, Target_Product,
        // StartTime_1, EndTime_1, StartTime_2, EndTime_2,
        // StartExceedTime_1, EndExceedTime_1, StartExceedTime_OT1, EndExceedTime_OT1,
        // StartExceedTime_2, EndExceedTime_2, StartExceedTime_OT2, EndExceedTime_OT2)
        //VALUES
        //(@day, @machineID, 0, 0,
        // NULL, NULL, NULL, NULL,
        // NULL, NULL, NULL, NULL,
        // NULL, NULL, NULL, NULL);", conn, tran))
        //                                        {
        //                                            insertCmd.Parameters.AddWithValue("@day", day);
        //                                            insertCmd.Parameters.AddWithValue("@machineID", m.MachineID);
        //                                            insertCmd.ExecuteNonQuery();
        //                                        }
        //                                    }
        //                                }

        //                                // targetProduct theo cycleTime
        //                                double cycleTime = m.CycleTime > 0 ? m.CycleTime : 1;
        //                                int targetProduct = (int)Math.Floor(totalHours * 3600 / cycleTime);

        //                                using (var upCmd = new MySqlCommand(@"
        //UPDATE plan_production
        //SET
        //    DayPlan = @plan,
        //    Target_Product = @targetProduct,

        //    StartTime_1 = @start1,
        //    EndTime_1   = @end1,
        //    StartTime_2 = @start2,
        //    EndTime_2   = @end2,

        //    StartExceedTime_1 = @startEx1,
        //    EndExceedTime_1   = @endEx1,
        //    StartExceedTime_OT1 = @startOt1,
        //    EndExceedTime_OT1   = @endOt1,

        //    StartExceedTime_2 = @startEx2,
        //    EndExceedTime_2   = @endEx2,
        //    StartExceedTime_OT2 = @startOt2,
        //    EndExceedTime_OT2   = @endOt2
        //WHERE Days = @day AND MachineID = @machineID;", conn, tran))
        //                                {
        //                                    upCmd.Parameters.AddWithValue("@plan", totalHours);
        //                                    upCmd.Parameters.AddWithValue("@targetProduct", targetProduct);

        //                                    upCmd.Parameters.AddWithValue("@start1", (object)start1 ?? DBNull.Value);
        //                                    upCmd.Parameters.AddWithValue("@end1", (object)end1 ?? DBNull.Value);
        //                                    upCmd.Parameters.AddWithValue("@start2", (object)start2 ?? DBNull.Value);
        //                                    upCmd.Parameters.AddWithValue("@end2", (object)end2 ?? DBNull.Value);

        //                                    upCmd.Parameters.AddWithValue("@startEx1", (object)startEx1 ?? DBNull.Value);
        //                                    upCmd.Parameters.AddWithValue("@endEx1", (object)endEx1 ?? DBNull.Value);
        //                                    upCmd.Parameters.AddWithValue("@startOt1", (object)startOt1 ?? DBNull.Value);
        //                                    upCmd.Parameters.AddWithValue("@endOt1", (object)endOt1 ?? DBNull.Value);

        //                                    upCmd.Parameters.AddWithValue("@startEx2", (object)startEx2 ?? DBNull.Value);
        //                                    upCmd.Parameters.AddWithValue("@endEx2", (object)endEx2 ?? DBNull.Value);
        //                                    upCmd.Parameters.AddWithValue("@startOt2", (object)startOt2 ?? DBNull.Value);
        //                                    upCmd.Parameters.AddWithValue("@endOt2", (object)endOt2 ?? DBNull.Value);

        //                                    upCmd.Parameters.AddWithValue("@day", day);
        //                                    upCmd.Parameters.AddWithValue("@machineID", m.MachineID);

        //                                    upCmd.ExecuteNonQuery();
        //                                }
        //                            }
        //                        }

        //                        tran.Commit();
        //                    }
        //                }

        //                // Load lại tháng (bạn sẽ có hàm này tương tự LoadDailyPlan)
        //                LoadMonthlyPlan_Table_PlanProduction(); // hoặc LoadDailyPlan() nếu bạn đang hiển thị theo filter tháng

        //                MessageBox.Show("Update All Month thành công!");
        //            }
        //            catch (Exception ex)
        //            {
        //                MessageBox.Show("Lỗi Update All Month: " + ex.Message);
        //            }
        //        }




        //        private void UpdateMonthlyPlans()
        //        {
        //            try
        //            {
        //                if (SelectedLine == null)
        //                    return;

        //                using (var conn = new MySqlConnection(connectionString))
        //                {
        //                    conn.Open();

        //                    foreach (var item in MonthlyPlans)
        //                    {
        //                        if (string.IsNullOrWhiteSpace(item.MachineName))
        //                            continue;

        //                        // Tính lại DayPlan
        //                        double hours1 = (item.StartShift_1 != null && item.EndShift_1 != null)
        //                            ? (item.EndShift_1.Value - item.StartShift_1.Value).TotalHours : 0;

        //                        double hours2 = (item.StartShift_2 != null && item.EndShift_2 != null)
        //                            ? (item.EndShift_2.Value - item.StartShift_2.Value).TotalHours : 0;

        //                        double totalHours = hours1 + hours2;

        //                        // Parse CycleTime từ string
        //                        double cycleTime = 0;
        //                        double.TryParse(item.CycleTime, out cycleTime);

        //                        int targetProduct = cycleTime > 0 ? (int)Math.Floor(totalHours * 60 * 60 / cycleTime) : 0;

        //                        using (var cmd = new MySqlCommand(@"
        //UPDATE plan_production pp
        //JOIN machine m ON pp.MachineID = m.MachineID
        //SET 
        //    pp.DayPlan = @plan,
        //    pp.Target_Product = @targetProduct,
        //    pp.StartTime_1 = @start1,
        //    pp.EndTime_1 = @end1,
        //    pp.StartTime_2 = @start2,
        //    pp.EndTime_2 = @end2
        //WHERE m.MachineName = @machineName 
        //  AND m.LineID = @lineID 
        //  AND pp.Days = @day", conn))
        //                        {
        //                            cmd.Parameters.AddWithValue("@plan", totalHours);
        //                            cmd.Parameters.AddWithValue("@targetProduct", targetProduct);
        //                            cmd.Parameters.AddWithValue("@start1", item.StartShift_1 ?? (object)DBNull.Value);
        //                            cmd.Parameters.AddWithValue("@end1", item.EndShift_1 ?? (object)DBNull.Value);
        //                            cmd.Parameters.AddWithValue("@start2", item.StartShift_2 ?? (object)DBNull.Value);
        //                            cmd.Parameters.AddWithValue("@end2", item.EndShift_2 ?? (object)DBNull.Value);
        //                            cmd.Parameters.AddWithValue("@machineName", item.MachineName);
        //                            cmd.Parameters.AddWithValue("@lineID", SelectedLine.LineID);
        //                            cmd.Parameters.AddWithValue("@day", item.Day.Date);

        //                            cmd.ExecuteNonQuery();
        //                        }

        //                        // Cập nhật lại giao diện
        //                        item.DayPlan = totalHours.ToString("0.##");
        //                        item.TargetProduct = targetProduct.ToString();
        //                    }

        //                    MessageBox.Show("Cập nhật kế hoạch tháng thành công!");
        //                }
        //            }
        //            catch (Exception ex)
        //            {
        //                MessageBox.Show("Lỗi khi cập nhật kế hoạch tháng: " + ex.Message);
        //            }
        //        }
        private void UpdateMonthlyPlans()
        {
            //Cong
            //            try
            //            {
            //                if (SelectedLine == null)
            //                    return;

            //                using (var conn = new MySqlConnection(connectionString))
            //                {
            //                    conn.Open();

            //                    foreach (var item in MonthlyPlans)
            //                    {
            //                        if (string.IsNullOrWhiteSpace(item.MachineName))
            //                            continue;

            //                        // 1. Tính lại DayPlan (tổng thời gian 2 ca)
            //                        double hours1 = (item.StartShift_1 != null && item.EndShift_1 != null)
            //                            ? (item.EndShift_1.Value - item.StartShift_1.Value).TotalHours : 0;

            //                        double hours2 = (item.StartShift_2 != null && item.EndShift_2 != null)
            //                            ? (item.EndShift_2.Value - item.StartShift_2.Value).TotalHours : 0;

            //                        double totalHours = hours1 + hours2;

            //                        // 2. Parse CycleTime
            //                        double cycleTime = 0;
            //                        double.TryParse(item.CycleTime, out cycleTime);
            //                        if (cycleTime <= 0) cycleTime = 1; // tránh chia cho 0

            //                        // 3. Tính lại TargetProduct
            //                        int targetProduct = (int)Math.Floor(totalHours * 3600 / cycleTime);

            //                        // 4. Cập nhật CycleTime vào bảng machine
            //                        using (var updateCycleCmd = new MySqlCommand(@"
            //                    UPDATE machine 
            //                    SET cycleTime = @cycleTime 
            //                    WHERE MachineName = @machineName AND LineID = @lineID", conn))
            //                        {
            //                            updateCycleCmd.Parameters.AddWithValue("@cycleTime", cycleTime);
            //                            updateCycleCmd.Parameters.AddWithValue("@machineName", item.MachineName);
            //                            updateCycleCmd.Parameters.AddWithValue("@lineID", SelectedLine.LineID);
            //                            updateCycleCmd.ExecuteNonQuery();
            //                        }

            //                        // 5. Cập nhật dữ liệu vào plan_production
            //                        using (var cmd = new MySqlCommand(@"
            //UPDATE plan_production pp
            //JOIN machine m ON pp.MachineID = m.MachineID
            //SET 
            //    pp.DayPlan = @plan,
            //    pp.Target_Product = @targetProduct,
            //    pp.StartTime_1 = @start1,
            //    pp.EndTime_1 = @end1,
            //    pp.StartTime_2 = @start2,
            //    pp.EndTime_2 = @end2
            //WHERE m.MachineName = @machineName 
            //  AND m.LineID = @lineID 
            //  AND pp.Days = @day", conn))
            //                        {
            //                            cmd.Parameters.AddWithValue("@plan", totalHours);
            //                            cmd.Parameters.AddWithValue("@targetProduct", targetProduct);
            //                            cmd.Parameters.AddWithValue("@start1", item.StartShift_1 ?? (object)DBNull.Value);
            //                            cmd.Parameters.AddWithValue("@end1", item.EndShift_1 ?? (object)DBNull.Value);
            //                            cmd.Parameters.AddWithValue("@start2", item.StartShift_2 ?? (object)DBNull.Value);
            //                            cmd.Parameters.AddWithValue("@end2", item.EndShift_2 ?? (object)DBNull.Value);
            //                            cmd.Parameters.AddWithValue("@machineName", item.MachineName);
            //                            cmd.Parameters.AddWithValue("@lineID", SelectedLine.LineID);
            //                            cmd.Parameters.AddWithValue("@day", item.Day.Date);

            //                            cmd.ExecuteNonQuery();
            //                        }

            //                        // 6. Cập nhật lại UI
            //                        item.DayPlan = totalHours.ToString("0.##");
            //                        item.TargetProduct = targetProduct.ToString();
            //                        item.CycleTime = cycleTime.ToString("0.##");
            //                    }

            //                    MessageBox.Show("Cập nhật kế hoạch tháng thành công!");
            //                }
            //            }
            //            catch (Exception ex)
            //            {
            //                MessageBox.Show("Lỗi khi cập nhật kế hoạch tháng: " + ex.Message);
            //            }
            //QUY
            //            try
            //            {
            //                if (SelectedLine == null || SelectedMonth == 0 || SelectedYear == 0)
            //                    return;

            //                using (var conn = new MySqlConnection(connectionString))
            //                {
            //                    conn.Open();

            //                    foreach (var item in MonthlyPlans)
            //                    {
            //                        if (string.IsNullOrWhiteSpace(item.MachineName))
            //                            continue;

            //                        // 1) Tính giờ 2 ca
            //                        double hours1 = (item.StartShift_1 != null && item.EndShift_1 != null)
            //                            ? (item.EndShift_1.Value - item.StartShift_1.Value).TotalHours
            //                            : 0;

            //                        double hours2 = (item.StartShift_2 != null && item.EndShift_2 != null)
            //                            ? (item.EndShift_2.Value - item.StartShift_2.Value).TotalHours
            //                            : 0;

            //                        // 2) Parse ExceedTime (phút)
            //                        int exceed1 = 0, exceed2 = 0;
            //                        if (!string.IsNullOrWhiteSpace(item.ExceedTime_1)) int.TryParse(item.ExceedTime_1, out exceed1);
            //                        if (!string.IsNullOrWhiteSpace(item.ExceedTime_2)) int.TryParse(item.ExceedTime_2, out exceed2);
            //                        if (exceed1 < 0) exceed1 = 0;
            //                        if (exceed2 < 0) exceed2 = 0;

            //                        double exceedHours = (exceed1 + exceed2) / 60.0;

            //                        // 3) DayPlan = hours1 + hours2 - exceed
            //                        double totalHours = hours1 + hours2 - exceedHours;
            //                        if (totalHours < 0) totalHours = 0;

            //                        // 4) Parse CycleTime
            //                        double cycleTime = 0;
            //                        double.TryParse(item.CycleTime, out cycleTime);
            //                        if (cycleTime <= 0) cycleTime = 1;

            //                        // 5) TargetProduct
            //                        int targetProduct = (int)Math.Floor(totalHours * 3600 / cycleTime);

            //                        // 6) Update CycleTime vào machine (nếu bạn muốn giữ behavior này)
            //                        using (var updateCycleCmd = new MySqlCommand(@"
            //UPDATE machine 
            //SET cycleTime = @cycleTime 
            //WHERE MachineName = @machineName AND LineID = @lineID", conn))
            //                        {
            //                            updateCycleCmd.Parameters.AddWithValue("@cycleTime", cycleTime);
            //                            updateCycleCmd.Parameters.AddWithValue("@machineName", item.MachineName);
            //                            updateCycleCmd.Parameters.AddWithValue("@lineID", SelectedLine.LineID);
            //                            updateCycleCmd.ExecuteNonQuery();
            //                        }

            //                        // 7) UPDATE plan_production (THÊM ExceedTime_1/2)
            //                        using (var cmd = new MySqlCommand(@"
            //UPDATE plan_production pp
            //JOIN machine m ON pp.MachineID = m.MachineID
            //SET 
            //    pp.DayPlan = @plan,
            //    pp.Target_Product = @targetProduct,
            //    pp.StartTime_1 = @start1,
            //    pp.EndTime_1 = @end1,
            //    pp.ExceedTime_1 = @exceed1,
            //    pp.StartTime_2 = @start2,
            //    pp.EndTime_2 = @end2,
            //    pp.ExceedTime_2 = @exceed2
            //WHERE m.MachineName = @machineName 
            //  AND m.LineID = @lineID 
            //  AND pp.Days = @day", conn))
            //                        {
            //                            cmd.Parameters.AddWithValue("@plan", totalHours);
            //                            cmd.Parameters.AddWithValue("@targetProduct", targetProduct);

            //                            cmd.Parameters.AddWithValue("@start1", item.StartShift_1 ?? (object)DBNull.Value);
            //                            cmd.Parameters.AddWithValue("@end1", item.EndShift_1 ?? (object)DBNull.Value);
            //                            cmd.Parameters.AddWithValue("@start2", item.StartShift_2 ?? (object)DBNull.Value);
            //                            cmd.Parameters.AddWithValue("@end2", item.EndShift_2 ?? (object)DBNull.Value);

            //                            cmd.Parameters.AddWithValue("@exceed1", exceed1);
            //                            cmd.Parameters.AddWithValue("@exceed2", exceed2);

            //                            cmd.Parameters.AddWithValue("@machineName", item.MachineName);
            //                            cmd.Parameters.AddWithValue("@lineID", SelectedLine.LineID);
            //                            cmd.Parameters.AddWithValue("@day", item.Day.Date);

            //                            cmd.ExecuteNonQuery();
            //                        }

            //                        // 8) Đồng bộ UI
            //                        item.DayPlan = totalHours.ToString("0.##");
            //                        item.TargetProduct = targetProduct.ToString();
            //                        item.CycleTime = cycleTime.ToString("0.##");
            //                        item.ExceedTime_1 = exceed1.ToString();
            //                        item.ExceedTime_2 = exceed2.ToString();
            //                    }

            //                    MessageBox.Show("Cập nhật kế hoạch tháng thành công!");
            //                }
            //            }
            //            catch (Exception ex)
            //            {
            //                MessageBox.Show("Lỗi khi cập nhật kế hoạch tháng: " + ex.Message);
            //            }
            try
            {
                if (SelectedLine == null || SelectedMonth == 0 || SelectedYear == 0)
                    return;

                // helper tính giờ: null hoặc end <= start => 0
                double HoursBetween(DateTime? s, DateTime? e)
                {
                    if (!s.HasValue || !e.HasValue) return 0;
                    var h = (e.Value - s.Value).TotalHours;
                    return h > 0 ? h : 0;
                }

                using (var conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    foreach (var item in MonthlyPlans)
                    {
                        if (string.IsNullOrWhiteSpace(item.MachineName))
                            continue;

                        // 1) DayPlan theo công thức mới (giống UpdateAllPlans)
                        double totalHours =
                            HoursBetween(item.StartShift_1, item.EndShift_1) +
                            HoursBetween(item.StartShift_2, item.EndShift_2) -
                            HoursBetween(item.StartExceedTime_1, item.EndExceedTime_1) -
                            HoursBetween(item.StartExceedTime_2, item.EndExceedTime_2) -
                            HoursBetween(item.StartExceedTime_OT1, item.EndExceedTime_OT1) -
                            HoursBetween(item.StartExceedTime_OT2, item.EndExceedTime_OT2);

                        if (totalHours < 0) totalHours = 0;

                        // 2) Parse CycleTime
                        double cycleTime = 0;
                        double.TryParse(item.CycleTime, out cycleTime);
                        if (cycleTime <= 0) cycleTime = 1;

                        // 3) TargetProduct theo totalHours mới
                        int targetProduct = (int)Math.Floor(totalHours * 3600 / cycleTime);

                        // 4) Update CycleTime vào machine (giữ behavior cũ)
                        using (var updateCycleCmd = new MySqlCommand(@"
UPDATE machine 
SET cycleTime = @cycleTime 
WHERE MachineName = @machineName AND LineID = @lineID", conn))
                        {
                            updateCycleCmd.Parameters.AddWithValue("@cycleTime", cycleTime);
                            updateCycleCmd.Parameters.AddWithValue("@machineName", item.MachineName);
                            updateCycleCmd.Parameters.AddWithValue("@lineID", SelectedLine.LineID);
                            updateCycleCmd.ExecuteNonQuery();
                        }

                        // 5) Update plan_production (thêm các cột exceed mới)
                        using (var cmd = new MySqlCommand(@"
UPDATE plan_production pp
JOIN machine m ON pp.MachineID = m.MachineID
SET 
    pp.DayPlan = @plan,
    pp.Target_Product = @targetProduct,

    pp.StartTime_1 = @start1,
    pp.EndTime_1   = @end1,
    pp.StartTime_2 = @start2,
    pp.EndTime_2   = @end2,

    pp.StartExceedTime_1   = @startEx1,
    pp.EndExceedTime_1     = @endEx1,
    pp.StartExceedTime_OT1 = @startOt1,
    pp.EndExceedTime_OT1   = @endOt1,

    pp.StartExceedTime_2   = @startEx2,
    pp.EndExceedTime_2     = @endEx2,
    pp.StartExceedTime_OT2 = @startOt2,
    pp.EndExceedTime_OT2   = @endOt2

WHERE m.MachineName = @machineName 
  AND m.LineID = @lineID 
  AND DATE(pp.Days) = @day;", conn))
                        {
                            cmd.Parameters.AddWithValue("@plan", totalHours);
                            cmd.Parameters.AddWithValue("@targetProduct", targetProduct);

                            cmd.Parameters.AddWithValue("@start1", (object)item.StartShift_1 ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@end1", (object)item.EndShift_1 ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@start2", (object)item.StartShift_2 ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@end2", (object)item.EndShift_2 ?? DBNull.Value);

                            cmd.Parameters.AddWithValue("@startEx1", (object)item.StartExceedTime_1 ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@endEx1", (object)item.EndExceedTime_1 ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@startOt1", (object)item.StartExceedTime_OT1 ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@endOt1", (object)item.EndExceedTime_OT1 ?? DBNull.Value);

                            cmd.Parameters.AddWithValue("@startEx2", (object)item.StartExceedTime_2 ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@endEx2", (object)item.EndExceedTime_2 ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@startOt2", (object)item.StartExceedTime_OT2 ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@endOt2", (object)item.EndExceedTime_OT2 ?? DBNull.Value);

                            cmd.Parameters.AddWithValue("@machineName", item.MachineName);
                            cmd.Parameters.AddWithValue("@lineID", SelectedLine.LineID);

                            // truyền dạng yyyy-MM-dd để DATE(pp.Days) match chắc chắn
                            cmd.Parameters.AddWithValue("@day", item.Day.Date.ToString("yyyy-MM-dd"));

                            cmd.ExecuteNonQuery();
                        }

                        // 6) Đồng bộ UI
                        item.DayPlan = totalHours.ToString("0.##");
                        item.TargetProduct = targetProduct.ToString();
                        item.CycleTime = cycleTime.ToString("0.##");
                    }

                    MessageBox.Show("Cập nhật kế hoạch tháng thành công!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật kế hoạch tháng: " + ex.Message);
            }
        }
        public void RecalculateRatiosByDay(DateTime day, ProductionLine SelectedLine, Machine SelectedMachine)
        {
            try
            {
                connectionString = MainMySql.ConnectionString();
                var machineList = new List<int>();

                using (var conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    // Lấy danh sách máy theo logic giống LoadDailyPlan
                    string query = @"
                SELECT MachineID, MachineName 
                FROM machine 
                WHERE LineID = @lineID";

                    if (SelectedMachine?.MachineID != -1)
                        query += " AND MachineID = @machineID";

                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@lineID", SelectedLine.LineID);
                        if (SelectedMachine?.MachineID != -1)
                            cmd.Parameters.AddWithValue("@machineID", SelectedMachine.MachineID);

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string name = reader.GetString("MachineName");
                                if (name.ToLower().Contains("spare")) continue; // Bỏ qua máy Spare
                                machineList.Add(reader.GetInt32("MachineID"));
                            }
                        }
                    }

                    foreach (var machineId in machineList)
                    {
                        // 1. Lấy dữ liệu cần thiết
                        var values = CalculateClass.GetMachineDayValues(day, machineId); // lấy Operation, Fault, ...
                        double operationTime = values.Operation;
                        //double powerRun = CalculateClass.GetPowerRunTime(day, machineId);

                        string[] outputData = MainMySql.GetProductionOutputByDay(machineId, day);
                        int.TryParse(outputData[1], out int totalOk);
                        int.TryParse(outputData[2], out int totalNg);
                        int idwithPLC = 0;
                        using (var getPlcCmd = new MySqlCommand("SELECT idwithPLC FROM machine WHERE MachineID = @machineId LIMIT 1", conn))
                        {
                            getPlcCmd.Parameters.AddWithValue("@machineId", machineId);
                            var plcResult = getPlcCmd.ExecuteScalar();
                            if (plcResult != null && plcResult != DBNull.Value)
                                idwithPLC = Convert.ToInt32(plcResult);
                        }
                        // 2. Tính toán bằng class chuẩn của bạn
                        double okRatio = CalculateClass.Calculate_OKRatio(totalOk, totalNg);
                        double activityRatio = CalculateClass.Calculate_ActivityRatio(operationTime, idwithPLC, day);
                        double outputRatio = CalculateClass.Calculate_OutputRatio(totalOk, totalNg, idwithPLC, day);
                        double oeeRatio = CalculateClass.Calculate_OEERatio(activityRatio, okRatio, outputRatio);

                        // 3. Cập nhật lại bảng dayvalues
                        using (var updateCmd = new MySqlCommand(@"
UPDATE dayvalues
SET 
    OEERatio = @oee,
    OKProductRatio = @ok,
    OutputRatio = @output,
    ActivityRatio = @activity
WHERE Days = @day AND MachineID = @machineId", conn))
                        {
                            updateCmd.Parameters.AddWithValue("@oee", Math.Round(oeeRatio, 2));
                            updateCmd.Parameters.AddWithValue("@ok", Math.Round(okRatio, 2));
                            updateCmd.Parameters.AddWithValue("@output", Math.Round(outputRatio, 2));
                            updateCmd.Parameters.AddWithValue("@activity", Math.Round(activityRatio, 2));
                            updateCmd.Parameters.AddWithValue("@day", day.Date);
                            updateCmd.Parameters.AddWithValue("@machineId", machineId);

                            updateCmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Đã tính lại toàn bộ tỉ lệ cho ngày " + day.ToString("dd/MM/yyyy"));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tính lại tỷ lệ: " + ex.Message);
            }
        }

        private void RecalculateRatiosByMonth()
        {
            if (SelectedLine == null || SelectedMonth == 0 || SelectedYear == 0)
                return;

            try
            {
                using (var conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    var machineList = new List<(int MachineID, int IdWithPLC)>();

                    string machineQuery = "SELECT MachineID, idwithPLC FROM machine WHERE LineID = @lineID";
                    if (SelectedMachine?.MachineID != -1)
                        machineQuery += " AND MachineID = @machineId";

                    using (var cmd = new MySqlCommand(machineQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@lineID", SelectedLine.LineID);
                        if (SelectedMachine?.MachineID != -1)
                            cmd.Parameters.AddWithValue("@machineId", SelectedMachine.MachineID);

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                machineList.Add((
                                    reader.GetInt32("MachineID"),
                                    reader.IsDBNull(reader.GetOrdinal("idwithPLC")) ? 0 : reader.GetInt32("idwithPLC")
                                ));
                            }
                        }
                    }

                    var startDate = new DateTime(SelectedYear, SelectedMonth, 1);
                    var endDate = startDate.AddMonths(1).AddDays(-1);

                    for (var day = startDate; day <= endDate; day = day.AddDays(1))
                    {
                        foreach (var machine in machineList)
                        {
                            var machineId = machine.MachineID;
                            var idwithPLC = machine.IdWithPLC;

                            var values = CalculateClass.GetMachineDayValues(day, machineId); // operation, faults,...
                            double operationTime = values.Operation;
                           

                            string[] outputData = MainMySql.GetProductionOutputByDay(machineId, day);
                            int.TryParse(outputData[1], out int totalOk);
                            int.TryParse(outputData[2], out int totalNg);

                            // Tính toán bằng các class đã có
                            double okRatio = CalculateClass.Calculate_OKRatio(totalOk, totalNg);
                            double activityRatio = CalculateClass.Calculate_ActivityRatio(operationTime, idwithPLC, day);
                            double outputRatio = CalculateClass.Calculate_OutputRatio(totalOk, totalNg, idwithPLC, day);
                            double oeeRatio = CalculateClass.Calculate_OEERatio(activityRatio, okRatio, outputRatio);

                            using (var updateCmd = new MySqlCommand(@"
UPDATE dayvalues
SET 
    OEERatio = @oee,
    OKProductRatio = @ok,
    OutputRatio = @output,
    ActivityRatio = @activity
WHERE Days = @day AND MachineID = @machineId", conn))
                            {
                                updateCmd.Parameters.AddWithValue("@oee", Math.Round(oeeRatio, 2));
                                updateCmd.Parameters.AddWithValue("@ok", Math.Round(okRatio, 2));
                                updateCmd.Parameters.AddWithValue("@output", Math.Round(outputRatio, 2));
                                updateCmd.Parameters.AddWithValue("@activity", Math.Round(activityRatio, 2));
                                updateCmd.Parameters.AddWithValue("@day", day.Date);
                                updateCmd.Parameters.AddWithValue("@machineId", machineId);

                                updateCmd.ExecuteNonQuery();
                            }
                        }
                    }

                    MessageBox.Show("Tính lại các tỷ lệ theo tháng thành công!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tính lại dữ liệu theo tháng: " + ex.Message);
            }
        }


        #endregion
        public ICommand PreviewTextCommand { get; set; }
        public ICommand ConnectPLCCommand { get; set; }
        public ICommand DisconnectPLCCommand { get; set; }
        public ICommand FindDayCommand { get; set; }
        public ICommand FindMonthCommand { get; set; }
        public ICommand UpdateDayPlanCommand { get; set; }
        public ICommand UpdateAllPlanCommand { get; set; }
        public ICommand UpdateAllMonthPlanCommand { get; set; }
        public ICommand UpdateChartDayCommand { get; set; }
        public ICommand UpdatePlanMonthCommand { get; set; }
        public ICommand UpdateChartMonthCommand { get; set; }
        public ICommand FindDayProductCommand { get; set; }
        public ICommand FindMonthProductCommand { get; set; }
        public ICommand UpdateDayProductCommand { get; set; }
        public ICommand UpdateMonthProductCommand { get; set; }
        #region Variable
        public Calculate_Class CalculateClass = new Calculate_Class();
        public TCPServerManager ServerManager { get; private set; }

        //IP PLC
        private string _IpPLC;
        public string IpPLC
        {
            get => _IpPLC;
            set
            {
                _IpPLC = value;
                OnPropertyChanged(nameof(IpPLC));
            }
        }
        //Port PLC
        private string _PortPLC;
        public string PortPLC
        {
            get => _PortPLC;
            set
            {
                _PortPLC = value;
                OnPropertyChanged(nameof(PortPLC));
            }
        }

        //Subnet PLC
        private string _SubnetPLC;
        public string SubnetPLC
        {
            get => _SubnetPLC;
            set
            {
                _SubnetPLC = value;
                OnPropertyChanged(nameof(SubnetPLC));
            }
        }

        //GateWay PLC
        private string _GatewayPLC;
        public string GatewayPLC
        {
            get => _GatewayPLC;
            set
            {
                _GatewayPLC = value;
                OnPropertyChanged(nameof(GatewayPLC));
            }
        }
        //Status PLC
        private string _ConnectPLCStatus;
        public string ConnectPLCStatus
        {
            get => _ConnectPLCStatus;
            set
            {
                _ConnectPLCStatus = value;
                OnPropertyChanged(nameof(ConnectPLCStatus));
            }
        }

        private Color _PLCStatusColor;
        public Color PLCStatusColor
        {
            get => _PLCStatusColor;
            set
            {
                _PLCStatusColor = value;
                OnPropertyChanged(nameof(PLCStatusColor));
            }
        }



        //IP DB
        private string _ServerDb;
        public string ServerDb
        {
            get => _ServerDb;
            set
            {
                _ServerDb = value;
                OnPropertyChanged(nameof(ServerDb));
            }
        }

        private string _PortDb;
        public string PortDb
        {
            get => _PortDb;
            set
            {
                _PortDb = value;
                OnPropertyChanged(nameof(PortDb));
            }
        }
        private string _Db;
        public string Db
        {
            get => _Db;
            set
            {
                _Db = value;
                OnPropertyChanged(nameof(Db));
            }
        }

        private string _ConnectDbStatus;
        public string ConnectDbStatus
        {
            get => _ConnectDbStatus;
            set
            {
                _ConnectDbStatus = value;
                OnPropertyChanged(nameof(ConnectDbStatus));
            }
        }
        private string _StatusSettingText;
        public string StatusSettingText
        {
            get => _StatusSettingText;
            set
            {
                _StatusSettingText = value;
                OnPropertyChanged(nameof(StatusSettingText));
            }
        }
        
        private Color _DbStatusColor;
        public Color DbStatusColor
        {
            get => _DbStatusColor;
            set
            {
                _DbStatusColor = value;
                OnPropertyChanged(nameof(DbStatusColor));
            }
        }
        public MysqlHelper MainMySql { get; private set; }
        private string SettingConfigPath = "";
        string appFolder = "";
        string settingFileName = "\\setting.json";
        public List<string> SettingData;
        private bool _IsStartes;
        public bool IsStartes
        {
            get => _IsStartes;
            set
            {
                _IsStartes = value;
                OnPropertyChanged(nameof(IsStartes));
            }
        }
        bool isConnectDB;

        //New Setting
        private string _DayPlan;
        public string DayPlan
        {
            get => _DayPlan;
            set
            {
                _DayPlan = value;
                OnPropertyChanged(nameof(DayPlan));
            }
        }
        private string _MachineID;
        public string MachineID
        {
            get => _MachineID;
            set
            {
                _MachineID = value;
                OnPropertyChanged(nameof(MachineID));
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
                LoadDayPlanForSelectedMachineAndDate();
            }
        }
       
        public ObservableCollection<ProductionLine> Lines { get; set; } = new ObservableCollection<ProductionLine>();
        public ObservableCollection<Machine> Machines { get; set; } = new ObservableCollection<Machine>();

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
            set { _selectedMachine = value; 
                OnPropertyChanged(nameof(SelectedMachine));
                LoadDayPlanForSelectedMachineAndDate();
            }
        }
        string connectionString = "";
        private string _newDayPlan;
        public string NewDayPlan
        {
            get => _newDayPlan;
            set { _newDayPlan = value; OnPropertyChanged(nameof(NewDayPlan)); }
        }
        public ObservableCollection<int> Years { get; set; } = new ObservableCollection<int>();
        public ObservableCollection<int> Months { get; set; } = new ObservableCollection<int>();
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
        public ObservableCollection<DayPlanModel> MonthlyPlans { get; set; } = new ObservableCollection<DayPlanModel>();
        public ObservableCollection<DayPlanModel> DayPlans { get; set; } = new ObservableCollection<DayPlanModel>();
        public ObservableCollection<ProductOutput> DayProduct { get; set; } = new ObservableCollection<ProductOutput>();
        public ObservableCollection<ProductOutput> MonthProduct { get; set; } = new ObservableCollection<ProductOutput>();

        #region Shift Header Inputs (NEW)

        // Mặc định tick
        private bool _isShift1Enabled = true;
        public bool IsShift1Enabled
        {
            get => _isShift1Enabled;
            set
            {
                _isShift1Enabled = value;
                OnPropertyChanged(nameof(IsShift1Enabled));

                // Nếu bỏ tick -> clear dữ liệu shift 1 (và XAML đã IsEnabled binding)
                if (!_isShift1Enabled)
                {
                    //ExceedShift1Minutes = null;
                    StartShift1Text = null;
                    EndShift1Text = null;
                    StartExceedOT1Text = null;
                    EndExceedOT1Text = null;
                    StartExceed1Text = null;
                    EndExceed1Text = null;
                    IsOT1Enabled = false;
                }
            }
        }

        private bool _isShift2Enabled = true;
        public bool IsShift2Enabled
        {
            get => _isShift2Enabled;
            set
            {
                _isShift2Enabled = value;
                OnPropertyChanged(nameof(IsShift2Enabled));

                if (!_isShift2Enabled)
                {
                    //ExceedShift2Minutes = null;
                    StartShift2Text = null;
                    EndShift2Text = null;
                    StartExceedOT2Text = null;
                    EndExceedOT2Text = null;
                    StartExceed2Text = null;
                    EndExceed2Text = null;
                    IsOT2Enabled = false;
                }
            }
        }

        // Mặc định tick
        private bool _isOT1Enabled = false;
        public bool IsOT1Enabled
        {
            get => _isOT1Enabled;
            set
            {
                _isOT1Enabled = value;
                OnPropertyChanged(nameof(IsOT1Enabled));

                // Nếu bỏ tick -> clear dữ liệu shift 1 (và XAML đã IsEnabled binding)
                if (_isOT1Enabled)
                {
                    StartExceedOT1Text = null;
                    EndExceedOT1Text = null;
                }
                else
                {
                    StartExceedOT1Text = null;
                    EndExceedOT1Text = null;
                }
            }
        }

        // Mặc định tick
        private bool _isOT2Enabled = false;
        public bool IsOT2Enabled
        {
            get => _isOT2Enabled;
            set
            {
                _isOT2Enabled = value;
                OnPropertyChanged(nameof(IsOT2Enabled));

                // Nếu bỏ tick -> clear dữ liệu shift 1 (và XAML đã IsEnabled binding)
                if (_isOT2Enabled)
                {
                    StartExceedOT2Text = null;
                    EndExceedOT2Text = null;
                }
                else
                {
                    StartExceedOT2Text = null;
                    EndExceedOT2Text = null;
                }    
            }
        }

        //private string _exceedShift1Minutes;
        //public string ExceedShift1Minutes
        //{
        //    get => _exceedShift1Minutes;
        //    set
        //    {
        //        _exceedShift1Minutes = value;
        //        OnPropertyChanged(nameof(ExceedShift1Minutes));
        //    }
        //}

        //private string _exceedShift2Minutes;
        //public string ExceedShift2Minutes
        //{
        //    get => _exceedShift2Minutes;
        //    set
        //    {
        //        _exceedShift2Minutes = value;
        //        OnPropertyChanged(nameof(ExceedShift2Minutes));
        //    }
        //}

        private string _startExceedOT1Text;
        public string StartExceedOT1Text
        {
            get => _startExceedOT1Text;
            set
            {
                _startExceedOT1Text = value;
                OnPropertyChanged(nameof(StartExceedOT1Text));
            }
        }

        private string _endExceedOT1Text;
        public string EndExceedOT1Text
        {
            get => _endExceedOT1Text;
            set
            {
                _endExceedOT1Text = value;
                OnPropertyChanged(nameof(EndExceedOT1Text));
            }
        }

        private string _startExceedOT2Text;
        public string StartExceedOT2Text
        {
            get => _startExceedOT2Text;
            set
            {
                _startExceedOT2Text = value;
                OnPropertyChanged(nameof(StartExceedOT2Text));
            }
        }

        private string _endExceedOT2Text;
        public string EndExceedOT2Text
        {
            get => _endExceedOT2Text;
            set
            {
                _endExceedOT2Text = value;
                OnPropertyChanged(nameof(EndExceedOT2Text));
            }
        }

        private string _startShift1Text;
        public string StartShift1Text
        {
            get => _startShift1Text;
            set
            {
                _startShift1Text = value;
                OnPropertyChanged(nameof(StartShift1Text));
            }
        }

        private string _endShift1Text;
        public string EndShift1Text
        {
            get => _endShift1Text;
            set
            {
                _endShift1Text = value;
                OnPropertyChanged(nameof(EndShift1Text));
            }
        }

        private string _startShift2Text;
        public string StartShift2Text
        {
            get => _startShift2Text;
            set
            {
                _startShift2Text = value;
                OnPropertyChanged(nameof(StartShift2Text));
            }
        }

        private string _endShift2Text;
        public string EndShift2Text
        {
            get => _endShift2Text;
            set
            {
                _endShift2Text = value;
                OnPropertyChanged(nameof(EndShift2Text));
            }
        }

        private string _startExceed1Text;
        public string StartExceed1Text
        {
            get => _startExceed1Text;
            set
            {
                _startExceed1Text = value;
                OnPropertyChanged(nameof(StartExceed1Text));
            }
        }

        private string _endExceed1Text;
        public string EndExceed1Text
        {
            get => _endExceed1Text;
            set
            {
                _endExceed1Text = value;
                OnPropertyChanged(nameof(EndExceed1Text));
            }
        }

        private string _startExceed2Text;
        public string StartExceed2Text
        {
            get => _startExceed2Text;
            set
            {
                _startExceed2Text = value;
                OnPropertyChanged(nameof(StartExceed2Text));
            }
        }

        private string _endExceed2Text;
        public string EndExceed2Text
        {
            get => _endExceed2Text;
            set
            {
                _endExceed2Text = value;
                OnPropertyChanged(nameof(EndExceed2Text));
            }
        }


        #endregion

        #endregion

    }
}
