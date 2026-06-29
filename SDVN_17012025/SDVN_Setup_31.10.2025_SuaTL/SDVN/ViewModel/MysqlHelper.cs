using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Office2016.Drawing.Command;
using MySql.Data;
using MySql.Data.MySqlClient;
using Org.BouncyCastle.Crypto.IO;
using SDVN.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace SDVN.ViewModel
{
    public class MysqlHelper
    {
        //string connectionString = $"server=172.17.109.87;port=3306;database=sdvn;uid=root;password=Root@1234;SslMode=Required;";
     //  string connectionString = $"server=127.0.0.1;port=3306;database=sdvn;uid=root;password=1234;SslMode=Required;";
        //string connectionString = $"server=127.0.0.1;port=3306;database=sdvn;uid=root;password=2804;SslMode=Required;";
      //  string connectionString = $"server=127.0.0.1;port=3306;database=sdvn;uid=root;password=210902;SslMode=Required;";
       string connectionString = $"server=10.73.132.85;port=3306;database=sdvn;uid=root;password=1234;SslMode=Required;";
        public MysqlHelper() {  }
        // 🔹 1️⃣ CREATE: Chèn dữ liệu (INSERT)
        public bool InsertData(string query, Dictionary<string, object> parameters)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    foreach (var param in parameters)
                        cmd.Parameters.AddWithValue(param.Key, param.Value);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        //Insert Loi
        public bool InsertErrorEvent(int MachineID, int ErrorTypeID, DateTime StartTime, DateTime EndTime)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string queryInsert = $"INSERT INTO ErrorEvent (MachineID, ErrorTypeID, StartTime, EndTime) VALUES (@MachineID, @ErrorTypeID, @StartTime, @EndTime)";
                using (MySqlCommand cmd = new MySqlCommand(queryInsert, conn))
                {
                    cmd.Parameters.AddWithValue("@MachineID", MachineID);
                    cmd.Parameters.AddWithValue("@ErrorTypeID", ErrorTypeID);
                    cmd.Parameters.AddWithValue("@StartTime", StartTime);
                    cmd.Parameters.AddWithValue("@EndTime", EndTime);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
        public bool InsertErrorEvent(int MachineID, int ErrorTypeID, DateTime StartTime, DateTime EndTime, string Note)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string queryInsert = $"INSERT INTO ErrorEvent (MachineID, ErrorTypeID, StartTime, EndTime, Notes) VALUES (@MachineID, @ErrorTypeID, @StartTime, @EndTime, @Notes)";
                using (MySqlCommand cmd = new MySqlCommand(queryInsert, conn))
                {
                    cmd.Parameters.AddWithValue("@MachineID", MachineID);
                    cmd.Parameters.AddWithValue("@ErrorTypeID", ErrorTypeID);
                    cmd.Parameters.AddWithValue("@StartTime", StartTime);
                    cmd.Parameters.AddWithValue("@EndTime", EndTime);
                    cmd.Parameters.AddWithValue("@Note", Note);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
        public bool InsertErrorType(int ErrorCode, string ErrorName)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string queryInsert = $"INSERT INTO ErrorType (ErrorCode, ErrorName) VALUES (@ErrorCode, @ErrorName)";
                using (MySqlCommand cmd = new MySqlCommand(queryInsert, conn))
                {
                    cmd.Parameters.AddWithValue("@ErrorCode", ErrorCode);
                    cmd.Parameters.AddWithValue("@ErrorName", ErrorName);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
        //Insert Trang thai hoat dong
        public bool InsertPerformanceLog(int MachineID, int PerformanceTypeID, DateTime StartTime, DateTime EndTime)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string queryInsert = $"INSERT INTO performancelog (MachineID, PerformanceTypeID, StartTime, EndTime) VALUES (@MachineID, @PerformanceTypeID, @StartTime, @EndTime)";
                using (MySqlCommand cmd = new MySqlCommand(queryInsert, conn))
                {
                    cmd.Parameters.AddWithValue("@MachineID", MachineID);
                    cmd.Parameters.AddWithValue("@PerformanceTypeID", PerformanceTypeID);
                    cmd.Parameters.AddWithValue("@StartTime", StartTime);
                    cmd.Parameters.AddWithValue("@EndTime", EndTime);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        //Insert Machine
        public bool InsertNewMachine(string MachineName, int LineID)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string queryInsert = $"INSERT INTO machine (MachineName, LineID) VALUES (@MachineName, @LineID)";
                using (MySqlCommand cmd = new MySqlCommand(queryInsert, conn))
                {
                    cmd.Parameters.AddWithValue("@MachineName", MachineName);
                    cmd.Parameters.AddWithValue("@LineID", LineID);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
        //Insert DayValue
        public bool InsertDayValue(string MachineID, DateTime Days, string Operation, string SmallStop, string Fault, string Break, string Maintenance, string Eat,
                                string Waiting, string CheckMachinery, string ChangeProductCode, string Glue_CleaningPaper, string Others, string TargetDayHours, 
                                string OEERatio, string OKProductRatio, string OutputRatio, string ActivityRatio, string Note)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string queryInsert = $"INSERT INTO dayvalues (MachineID, Days, Operation, SmallStop, Fault, Break, Maintenance, Eat, Waiting, CheckMachinery," +
                    $" ChangeProductCode, Glue_CleaningPaper, Others, TargetDayHours, OEERatio, OKProductRatio, OutputRatio, ActivityRatio, Note) VALUES (@MachineID, @Days, " +
                    $"@Operation, @SmallStop, @Fault, @Break, @Maintenance, @Eat, @Waiting, @CheckMachinery, @ChangeProductCode, @Glue_CleaningPaper, @Others, @TargetDayHours, @OEERatio, @OKProductRatio, @OutputRatio, @ActivityRatio, @Note)";
                using (MySqlCommand cmd = new MySqlCommand(queryInsert, conn))
                {
                    cmd.Parameters.AddWithValue("@MachineID", MachineID);
                    cmd.Parameters.AddWithValue("@Days", Days);
                    cmd.Parameters.AddWithValue("@Operation", Operation);
                    cmd.Parameters.AddWithValue("@SmallStop", SmallStop);
                    cmd.Parameters.AddWithValue("@Fault", Fault);
                    cmd.Parameters.AddWithValue("@Break", Break);
                    cmd.Parameters.AddWithValue("@Maintenance", Maintenance);
                    cmd.Parameters.AddWithValue("@Eat", Eat);
                    cmd.Parameters.AddWithValue("@Waiting", Waiting);
                    cmd.Parameters.AddWithValue("@CheckMachinery", CheckMachinery);
                    cmd.Parameters.AddWithValue("@ChangeProductCode", ChangeProductCode);
                    cmd.Parameters.AddWithValue("@Glue_CleaningPaper", Glue_CleaningPaper);
                    cmd.Parameters.AddWithValue("@Others", Others);
                    cmd.Parameters.AddWithValue("@TargetDayHours", TargetDayHours);
                    cmd.Parameters.AddWithValue("@OEERatio", OEERatio);
                    cmd.Parameters.AddWithValue("@OKProductRatio", OKProductRatio);
                    cmd.Parameters.AddWithValue("@OutputRatio", OutputRatio);
                    cmd.Parameters.AddWithValue("@ActivityRatio", ActivityRatio);
                    cmd.Parameters.AddWithValue("@Note", Note);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        //public void UpdateDayValue(string MachineID, DateTime Days, string PowerRun, string Operation, string SmallStop, string Fault, string Break, string Maintenance, string Eat,
        //                        string Waiting, string CheckMachinery, string ChangeProductCode, string Glue_CleaningPaper, string MachineryEdit, string Others,
        //                        string OEERatio, string OKProductRatio, string OutputRatio, string ActivityRatio, string Note)
        //{
        //    using (MySqlConnection conn = new MySqlConnection(connectionString))
        //    {
        //        conn.Open();
        //        string queryUpdate = @"UPDATE dayvalues SET PowerRun = @PowerRun, Operation = @Operation, SmallStop = @SmallStop, Fault = @Fault, Break = @Break, Maintenance = @Maintenance, 
        //                                                    Eat = @Eat, Waiting = @Waiting, CheckMachinery = @CheckMachinery, ChangeProductCode = @ChangeProductCode,
        //                                                    Glue_CleaningPaper = @Glue_CleaningPaper, MachineryEdit = @MachineryEdit, Others = @Others, OEERatio = @OEERatio,
        //                                                    OKProductRatio = @OKProductRatio, OutputRatio = @OutputRatio, ActivityRatio = @ActivityRatio , Note = @Note
        //                                                    WHERE Days = @Days AND MachineID = @MachineID";
        //        using (MySqlCommand cmd = new MySqlCommand(queryUpdate, conn))
        //        {
        //            cmd.Parameters.AddWithValue("@MachineID", MachineID);
        //            cmd.Parameters.AddWithValue("@Days", Days);
        //            cmd.Parameters.AddWithValue("@PowerRun", PowerRun);
        //            cmd.Parameters.AddWithValue("@Operation", Operation);
        //            cmd.Parameters.AddWithValue("@SmallStop", SmallStop);
        //            cmd.Parameters.AddWithValue("@Fault", Fault);
        //            cmd.Parameters.AddWithValue("@Break", Break);
        //            cmd.Parameters.AddWithValue("@Maintenance", Maintenance);
        //            cmd.Parameters.AddWithValue("@Eat", Eat);
        //            cmd.Parameters.AddWithValue("@Waiting", Waiting);
        //            cmd.Parameters.AddWithValue("@CheckMachinery", CheckMachinery);
        //            cmd.Parameters.AddWithValue("@ChangeProductCode", ChangeProductCode);
        //            cmd.Parameters.AddWithValue("@Glue_CleaningPaper", Glue_CleaningPaper);
        //            cmd.Parameters.AddWithValue("@MachineryEdit", Glue_CleaningPaper);
        //            cmd.Parameters.AddWithValue("@Others", Others);
        //            //cmd.Parameters.AddWithValue("@TargetDayHours", TargetDayHours);
        //            cmd.Parameters.AddWithValue("@OEERatio", OEERatio);
        //            cmd.Parameters.AddWithValue("@OKProductRatio", OKProductRatio);
        //            cmd.Parameters.AddWithValue("@OutputRatio", OutputRatio);
        //            cmd.Parameters.AddWithValue("@ActivityRatio", ActivityRatio);
        //            cmd.Parameters.AddWithValue("@Note", Note);
        //            cmd.ExecuteNonQuery();
        //        }
        //    }
        //}

        public string GetMachineIDFromIdWithPLC(string idwithPLC)
        {
            int machineId = -1;
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                // Lấy MachineID từ IDwithPLC
                
                using (var cmd = new MySqlCommand("SELECT MachineID FROM machine WHERE IDwithPLC = @idwithPLC", conn))
                {
                    cmd.Parameters.AddWithValue("@idwithPLC", idwithPLC);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                            machineId = reader.GetInt32("MachineID");
                    }
                }
                if (machineId == -1)
                    Console.WriteLine("Không tìm thấy MachineID với IDwithPLC: " + idwithPLC);
            }
            return machineId.ToString();
        }
        public string GetMachineIDFromAlarmRegister(string AlarmRegister)
          {
            int machineId = -1;
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                // Lấy MachineID từ IDwithPLC

                using (var cmd = new MySqlCommand("SELECT MachineID FROM machine WHERE AlarmRegister = @alarmRegister", conn))
                {
                    cmd.Parameters.AddWithValue("@alarmRegister", AlarmRegister);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                            machineId = reader.GetInt32("MachineID");
                    }
                }
                if (machineId == -1)
                    Console.WriteLine("Không tìm thấy MachineID với AlarmRegister: " + AlarmRegister);
            }
            return machineId.ToString();
        }
        public void UpdateDayValue(string idwithPLC, DateTime Days, string PowerRun, string Operation, string SmallStop, string Fault, string Break, string Maintenance, string Eat,
    string Waiting, string CheckMachinery, string ChangeProductCode, string Glue_CleaningPaper, string MachineryEdit, string Others,
    string OEERatio, string OKProductRatio, string OutputRatio, string ActivityRatio, string Note)
        {
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                // Lấy MachineID từ IDwithPLC
                int machineId = -1;
                using (var cmd = new MySqlCommand("SELECT MachineID FROM machine WHERE IDwithPLC = @idwithPLC", conn))
                {
                    cmd.Parameters.AddWithValue("@idwithPLC", idwithPLC);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                            machineId = reader.GetInt32("MachineID");
                    }
                }
                if (machineId == -1)
                    Console.WriteLine("Không tìm thấy MachineID với IDwithPLC: " + idwithPLC);

                // Update dữ liệu
                string query = @"UPDATE dayvalues SET 
            PowerRun = @PowerRun, Operation = @Operation, SmallStop = @SmallStop, Fault = @Fault, Break = @Break, 
            Maintenance = @Maintenance, Eat = @Eat, Waiting = @Waiting, CheckMachinery = @CheckMachinery, 
            ChangeProductCode = @ChangeProductCode, Glue_CleaningPaper = @Glue_CleaningPaper, MachineryEdit = @MachineryEdit, Others = @Others, 
            OEERatio = @OEERatio, OKProductRatio = @OKProductRatio, OutputRatio = @OutputRatio, ActivityRatio = @ActivityRatio, Note = @Note
            WHERE Days = @Days AND MachineID = @MachineID";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@PowerRun", PowerRun);
                    cmd.Parameters.AddWithValue("@Operation", Operation);
                    cmd.Parameters.AddWithValue("@SmallStop", SmallStop);
                    cmd.Parameters.AddWithValue("@Fault", Fault);
                    cmd.Parameters.AddWithValue("@Break", Break);
                    cmd.Parameters.AddWithValue("@Maintenance", Maintenance);
                    cmd.Parameters.AddWithValue("@Eat", Eat);
                    cmd.Parameters.AddWithValue("@Waiting", Waiting);
                    cmd.Parameters.AddWithValue("@CheckMachinery", CheckMachinery);
                    cmd.Parameters.AddWithValue("@ChangeProductCode", ChangeProductCode);
                    cmd.Parameters.AddWithValue("@Glue_CleaningPaper", Glue_CleaningPaper);
                    cmd.Parameters.AddWithValue("@MachineryEdit", MachineryEdit);
                    cmd.Parameters.AddWithValue("@Others", Others);
                    cmd.Parameters.AddWithValue("@OEERatio", OEERatio);
                    cmd.Parameters.AddWithValue("@OKProductRatio", OKProductRatio);
                    cmd.Parameters.AddWithValue("@OutputRatio", OutputRatio);
                    cmd.Parameters.AddWithValue("@ActivityRatio", ActivityRatio);
                    cmd.Parameters.AddWithValue("@Note", Note);
                    cmd.Parameters.AddWithValue("@Days", Days);
                    cmd.Parameters.AddWithValue("@MachineID", machineId);
                    cmd.ExecuteNonQuery();
                }
                Console.WriteLine("Cập nhật thành công dữ liệu cho MachineID: " + machineId + " vào ngày: " + Days.ToShortDateString());
            }
        }
        public void UpsertProductionOutput(int idwithPLC, DateTime day, int totalTarget, int totalActual, int totalOk, int totalNg)
        {
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                int machineId = -1;
                using (var cmd = new MySqlCommand("SELECT MachineID FROM machine WHERE IDwithPLC = @idwithPLC", conn))
                {
                    cmd.Parameters.AddWithValue("@idwithPLC", idwithPLC);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                            machineId = reader.GetInt32("MachineID");
                    }
                }
                if (machineId == -1)
                    Console.WriteLine("Không tìm thấy MachineID với IDwithPLC: " + idwithPLC);
                // Kiểm tra tồn tại
                string checkQuery = "SELECT COUNT(*) FROM production_output WHERE machineid = @machineId AND days = @day";
                using (var checkCmd = new MySqlCommand(checkQuery, conn))
                {
                    checkCmd.Parameters.AddWithValue("@machineId", machineId);
                    checkCmd.Parameters.AddWithValue("@day", day.Date);
                    int count = Convert.ToInt32(checkCmd.ExecuteScalar());
                    if (count == 0)
                    {
                        // Chưa có: Insert
                        string insertQuery = @"INSERT INTO production_output 
                    (machineid, days, totalproduct_target, totalproduct_actual, totalproduct_ok, totalproduct_ng)
                    VALUES (@machineId, @day, @target, @actual, @ok, @ng)";
                        using (var insertCmd = new MySqlCommand(insertQuery, conn))
                        {
                            insertCmd.Parameters.AddWithValue("@machineId", machineId);
                            insertCmd.Parameters.AddWithValue("@day", day.Date);
                            insertCmd.Parameters.AddWithValue("@target", totalTarget);
                            insertCmd.Parameters.AddWithValue("@actual", totalActual);
                            insertCmd.Parameters.AddWithValue("@ok", totalOk);
                            insertCmd.Parameters.AddWithValue("@ng", totalNg);
                            insertCmd.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        // Đã có: Update
                        string updateQuery = @"UPDATE production_output SET 
                    totalproduct_target = @target, 
                    totalproduct_actual = @actual, 
                    totalproduct_ok = @ok, 
                    totalproduct_ng = @ng
                    WHERE machineid = @machineId AND days = @day";
                        using (var updateCmd = new MySqlCommand(updateQuery, conn))
                        {
                            updateCmd.Parameters.AddWithValue("@machineId", machineId);
                            updateCmd.Parameters.AddWithValue("@day", day.Date);
                            updateCmd.Parameters.AddWithValue("@target", totalTarget);
                            updateCmd.Parameters.AddWithValue("@actual", totalActual);
                            updateCmd.Parameters.AddWithValue("@ok", totalOk);
                            updateCmd.Parameters.AddWithValue("@ng", totalNg);
                            updateCmd.ExecuteNonQuery();
                        }
                    }
                }
            }
        }
        public string LoadTotalProduct(int machineID)
        {
            string totalProduct = "0";
            try
            {
                
                using (var conn = new MySql.Data.MySqlClient.MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT SUM(totalproduct_actual) FROM production_output WHERE MachineID = @machineID";
                    using (var cmd = new MySql.Data.MySqlClient.MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@machineID", machineID);
                        var result = cmd.ExecuteScalar();
                        totalProduct = result != DBNull.Value ? result.ToString() : "0";
                        return totalProduct;
                    }
                }
            }
            catch (Exception ex)
            {
                totalProduct = "0";
                return totalProduct;
                //System.Windows.MessageBox.Show("Error loading total product: " + ex.Message, "ERROR");
            }
        }
        public string GetTotalProductByDay(int machineID, DateTime day)
        {
            string totalProduct = "0";
            try
            {
                using (var conn = new MySql.Data.MySqlClient.MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT totalproduct_actual, totalproduct_ok, totalproduct_ng FROM production_output WHERE MachineID = @machineID AND Days = @day";
                    using (var cmd = new MySql.Data.MySqlClient.MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@machineID", machineID);
                        cmd.Parameters.AddWithValue("@day", day.Date);
                        var result = cmd.ExecuteScalar();
                        totalProduct = result != null && result != DBNull.Value ? result.ToString() : "0";
                    }
                }
            }
            catch
            {
                totalProduct = "0";
            }
            return totalProduct;
        }
        public void UpdateProductionOutputvalue(string MachineID, DateTime Days, string ProductionOutput)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string queryUpdate = @"UPDATE dayvalues SET ProductionOutput = @ProductionOutput WHERE Days = @Days AND MachineID = @MachineID";
                using (MySqlCommand cmd = new MySqlCommand(queryUpdate, conn))
                {
                    cmd.Parameters.AddWithValue("@MachineID", MachineID);
                    cmd.Parameters.AddWithValue("@Days", Days);
                    cmd.Parameters.AddWithValue("@ProductionOutput", ProductionOutput);
                    cmd.ExecuteNonQuery();
                }
            }
        }
        // 🔹 2️⃣ READ: Lấy dữ liệu từ MySQL (SELECT)
        public DataTable GetDataTable(string query, Dictionary<string, object> parameters = null)
        {
            DataTable dt = new DataTable();
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    if (parameters != null)
                        foreach (var param in parameters)
                            cmd.Parameters.AddWithValue(param.Key, param.Value);

                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            return dt;
        }

        // 🔹 3️⃣ UPDATE: Cập nhật dữ liệu
        public bool UpdateData(string query, Dictionary<string, object> parameters)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    foreach (var param in parameters)
                        cmd.Parameters.AddWithValue(param.Key, param.Value);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        // 🔹 4️⃣ DELETE: Xóa dữ liệu
        public bool DeleteData(string query, Dictionary<string, object> parameters)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    foreach (var param in parameters)
                        cmd.Parameters.AddWithValue(param.Key, param.Value);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
        //Scan DB
        private async Task<bool> IsPortOpen(string host, int port, int timeout)
        {
            try
            {
                using (TcpClient tcpClient = new TcpClient())
                {
                    var task = tcpClient.ConnectAsync(host, port);
                    if (await Task.WhenAny(task, Task.Delay(timeout)) == task)
                    {
                        return tcpClient.Connected;
                    }
                }
            }
            catch
            {
                return false;
            }
            return false;
        }
        public async Task<List<string>> ScanMySQLServers(string subnet, int port = 3306, int timeout = 500)
        {
            List<string> foundServers = new List<string>();

            for (int i = 1; i <= 255; i++) // Quét từ subnet.1 -> subnet.255
            {
                string ip = $"{subnet}.{i}";
                if (await IsPortOpen(ip, port, timeout))
                {
                    foundServers.Add(ip);
                }
            }

            return foundServers;
        }
        //Lay DS Database
        public List<string> GetDatabases()
        {
            List<string> databases = new List<string>();
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "SHOW DATABASES;";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        databases.Add(reader.GetString(0));
                    }
                }
            }
            return databases;
        }
        public async Task<List<string>> GetDatabases(string server, string user, string password)
        {
            List<string> databases = new List<string>();

            string connString = $"Server={server};User ID={user};Password={password};";
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connString))
                {
                    await conn.OpenAsync();
                    using (MySqlCommand cmd = new MySqlCommand("SHOW DATABASES;", conn))
                    using (MySqlDataReader reader = (MySqlDataReader)await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            databases.Add(reader.GetString(0));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi: {ex.Message}");
            }
            return databases;
        }
        public bool TestConnection()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    Console.WriteLine("true");
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }
        public string ConnectionString()
        {
            return connectionString;
        }

        public string[] GetProductionOutputByDay(int machineID, DateTime day)
        {
            string totalActual = "0";
            string totalOk = "0";
            string totalNg = "0";
            string[] dataproduct = new string[3];
            try
            {
                using (var conn = new MySql.Data.MySqlClient.MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT totalproduct_actual, totalproduct_ok, totalproduct_ng FROM production_output WHERE MachineID = @machineID AND Days = @day";
                    using (var cmd = new MySql.Data.MySqlClient.MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@machineID", machineID);
                        cmd.Parameters.AddWithValue("@day", day.Date);
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                totalActual = reader["totalproduct_actual"] != DBNull.Value ? reader["totalproduct_actual"].ToString() : "0";
                                totalOk = reader["totalproduct_ok"] != DBNull.Value ? reader["totalproduct_ok"].ToString() : "0";
                                totalNg = reader["totalproduct_ng"] != DBNull.Value ? reader["totalproduct_ng"].ToString() : "0";
                                dataproduct[0] = totalActual;
                                dataproduct[1] = totalOk;
                                dataproduct[2] = totalNg;
                            }
                        }
                    }
                }
            }
            catch
            {
                totalActual = "E";
                totalOk = "E";
                totalNg = "E";
                
            }
            dataproduct[0] = totalActual;
            dataproduct[1] = totalOk;
            dataproduct[2] = totalNg;
            return dataproduct;
        }
        public string[] GetLineProductionOutputByDay(int lineId, DateTime day)
        {
            string totalActual = "0";
            string totalOk = "0";
            string totalNg = "0";
            string[] dataproduct = new string[3];

            try
            {
                using (var conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"
                SELECT 
                    SUM(IFNULL(po.totalproduct_actual, 0)) AS total_actual,
                    SUM(IFNULL(po.totalproduct_ok, 0)) AS total_ok,
                    SUM(IFNULL(po.totalproduct_ng, 0)) AS total_ng
                FROM production_output po
                JOIN machine m ON po.MachineID = m.MachineID
                WHERE m.LineID = @lineId AND po.Days = @day";

                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@lineId", lineId);
                        cmd.Parameters.AddWithValue("@day", day.Date);

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                totalActual = reader["total_actual"] != DBNull.Value ? reader["total_actual"].ToString() : "0";
                                totalOk = reader["total_ok"] != DBNull.Value ? reader["total_ok"].ToString() : "0";
                                totalNg = reader["total_ng"] != DBNull.Value ? reader["total_ng"].ToString() : "0";
                            }
                        }
                    }
                }
            }
            catch
            {
                totalActual = "E";
                totalOk = "E";
                totalNg = "E";
            }

            dataproduct[0] = totalActual;
            dataproduct[1] = totalOk;
            dataproduct[2] = totalNg;

            return dataproduct;
        }

        public string GetOkRatioByDay(int machineID, DateTime day)
        {
            string okRatio = "0";
            try
            {
                using (var conn = new MySql.Data.MySqlClient.MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT OKProductRatio FROM dayvalues WHERE MachineID = @machineID AND Days = @day";
                    using (var cmd = new MySql.Data.MySqlClient.MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@machineID", machineID);
                        cmd.Parameters.AddWithValue("@day", day.Date);
                        var result = cmd.ExecuteScalar();
                        okRatio = result != null && result != DBNull.Value ? result.ToString() : "0";
                    }
                }
            }
            catch
            {
                okRatio = "E";
            }
            return okRatio;
        }

        public double GetDayplan(int machineID, DateTime today) 
        {
            double dayplan = 0;
            using (var conn = new MySql.Data.MySqlClient.MySqlConnection(connectionString))
            {
                conn.Open();
                string query = $"SELECT DayPlan FROM plan_production Where MachineID = @MachineID AND Days=@Days";
                using (var cmd = new MySql.Data.MySqlClient.MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@MachineID", machineID);
                    cmd.Parameters.AddWithValue("@Days", today);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            dayplan = reader.IsDBNull(0) ? 0 : reader.GetDouble(0);
                        }
                    }
                }
            }
            return dayplan;
        }
        public void InsertStartupPlan(int machineID)
        {
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                DateTime day = DateTime.Today;
                double cycleTime = 0;
                // Lấy danh sách máy trong Line kèm CycleTime
                using (var cmd = new MySqlCommand("SELECT cycleTime FROM machine WHERE MachineID = @MachineID", conn))
                {
                    cmd.Parameters.AddWithValue("@MachineID", machineID);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            cycleTime = reader.IsDBNull(reader.GetOrdinal("cycleTime")) ? 0 : reader.GetDouble("cycleTime");
                        }
                    }
                }
                using (var checkCmd = new MySqlCommand(
                            "SELECT COUNT(*) FROM plan_production WHERE Days = @day AND MachineID = @machineID", conn))
                {
                    checkCmd.Parameters.AddWithValue("@day", day);
                    checkCmd.Parameters.AddWithValue("@machineID", machineID);
                    int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                    if (count == 0)
                    {
                        var startTime_1 = day.AddHours(6);
                        var endTime_1 = day.AddHours(14);
                        var startTime_2 = day.AddHours(14);
                        var endTime_2 = day.AddHours(22);

                        double hours1 = (endTime_1 - startTime_1).TotalHours;
                        double hours2 = (endTime_2 - startTime_2).TotalHours;
                        double totalHours = hours1 + hours2;
                        int targetProduct = (int)Math.Floor(totalHours * 60 * 60 / cycleTime);

                        using (var insertCmd = new MySqlCommand(
                            @"INSERT INTO plan_production 
                              (Days, MachineID, DayPlan, Target_Product, StartTime_1, EndTime_1, StartTime_2, EndTime_2)
                              VALUES 
                              (@day, @machineID, @DayPlan, @Target_Product, @StartTime_1, @EndTime_1, @StartTime_2, @EndTime_2)", conn))
                        {
                            insertCmd.Parameters.AddWithValue("@day", day);
                            insertCmd.Parameters.AddWithValue("@machineID", machineID);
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
        public ObservableCollection<int> LoadAvailableYears()
        {
            ObservableCollection<int> Years = new ObservableCollection<int>();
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
            //if (Years.Contains(DateTime.Now.Year))
            //    SelectedYear = DateTime.Now.Year;
            return Years;
        }
        private int GetErrorTypeId(MySqlConnection conn, int machineId, int bitIndex)
        {
            string query = @"SELECT ErrorTypeID 
                     FROM errortype 
                     WHERE MachineID = @machineId AND ErrorCode = @errorCode 
                     LIMIT 1";
            using (var cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@machineId", machineId);
                cmd.Parameters.AddWithValue("@errorCode", bitIndex);
                var result = cmd.ExecuteScalar();
                return result != null ? Convert.ToInt32(result) : -1;
            }
        }
    }
}
