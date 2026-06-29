using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Math;
using MySql.Data.MySqlClient;
using MySqlX.XDevAPI.Common;
using Org.BouncyCastle.Bcpg.OpenPgp;
using SDVN.Model;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SDVN.ViewModel
{
    public class Calculate_Class
    {
        MysqlHelper Calc_MySqlHleper = new MysqlHelper();
        private string connectionString = "";
        
        public double OEERatioPercent(DateTime day, int machineId)
        {
            connectionString = Calc_MySqlHleper.ConnectionString();
            double totalOperationSeconds = 0;
            double targetDayHours = 0;

            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                // Lấy tổng số giây operation và TargetDayHours trong ngày cho máy
                using (var cmd = new MySqlCommand(
                    "SELECT IFNULL(SUM(operation),0) AS TotalOperation, IFNULL(TargetDayHours,0) AS TargetDayHours " +
                    "FROM dayvalues WHERE Days = @day AND MachineID = @machineId", conn))
                {
                    cmd.Parameters.AddWithValue("@day", day.Date);
                    cmd.Parameters.AddWithValue("@machineId", machineId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            totalOperationSeconds = reader.GetDouble("TotalOperation");
                            targetDayHours = reader.GetDouble("TargetDayHours");
                        }
                    }
                }
            }

            if (targetDayHours <= 0) return 0;
            // Tính hiệu suất: (số giây vận hành / tổng số giây kế hoạch) * 100
            return (totalOperationSeconds / (targetDayHours * 3600)) * 100;
        }

        public double CalculateOEELine(DateTime day, int lineId)
        {
            connectionString = Calc_MySqlHleper.ConnectionString();
            double totalOperationSeconds = 0;
            double totalTargetDayHours = 0;

            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                // Gộp truy vấn: JOIN dayvalues với machine để lọc theo LineID
                string query = @"
            SELECT 
                IFNULL(SUM(dv.Operation),0) AS TotalOperation, 
                IFNULL(SUM(dv.TargetDayHours),0) AS TotalTargetDayHours
            FROM dayvalues dv
            INNER JOIN machine m ON dv.MachineID = m.MachineID
            WHERE dv.Days = @day AND m.LineID = @lineId";

                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@day", day.Date);
                    cmd.Parameters.AddWithValue("@lineId", lineId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            totalOperationSeconds = reader.GetDouble("TotalOperation");
                            totalTargetDayHours = reader.GetDouble("TotalTargetDayHours");
                        }
                    }
                }
            }

            if (totalTargetDayHours <= 0) return 0;
            // Tính hiệu suất: (tổng số giây vận hành / tổng số giây kế hoạch) * 100
            return (totalOperationSeconds / (totalTargetDayHours * 3600)) * 100;
        }
        public double CalculateOEEMachine(DateTime day, int machineId)
        {
            connectionString = Calc_MySqlHleper.ConnectionString();
            double oeeRatio = 0;

            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                // Lấy OeeRatio từ dayvalues cho máy cụ thể
                string query = @"
            SELECT IFNULL(OeeRatio, 0) AS OeeRatio
            FROM dayvalues
            WHERE Days = @day AND MachineID = @machineId
            LIMIT 1";

                using (var cmd = new MySqlCommand(query, conn))
                {
                    //day.Date
                    cmd.Parameters.AddWithValue("@day", day.Date);
                    cmd.Parameters.AddWithValue("@machineId", machineId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        
                        if (reader.Read())
                        {
                          //  var OEE = reader["OeeRatio"].ToString();
                            oeeRatio = double.Parse(
                            reader["OeeRatio"].ToString().Replace(",", "."),
                            CultureInfo.InvariantCulture
                        );   
                        }
                    }
                }
            }

            return Math.Round(oeeRatio, 2);
        }
        

        public double CalculateOKProductMachine(DateTime day, int machineId)
        {
            connectionString = Calc_MySqlHleper.ConnectionString();
            double okRatio = 0;

            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                // Lấy OeeRatio từ dayvalues cho máy cụ thể
                string query = @"
            SELECT IFNULL(OKProductRatio, 0) AS OKProductRatio
            FROM dayvalues
            WHERE Days = @day AND MachineID = @machineId
            LIMIT 1";

                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@day", day.Date);
                    cmd.Parameters.AddWithValue("@machineId", machineId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                           // okRatio = reader.GetDouble("OKProductRatio");
                            okRatio = double.Parse(
                                      reader["OKProductRatio"].ToString().Replace(",", "."),
                                      CultureInfo.InvariantCulture);
                        }
                    }
                }
            }

            return Math.Round(okRatio, 2);
        }
        public double CalculateOutputMachine(DateTime day, int machineId)
        {
            connectionString = Calc_MySqlHleper.ConnectionString();
            double outputRatio = 0;

            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                // Lấy OeeRatio từ dayvalues cho máy cụ thể
                string query = @"
            SELECT IFNULL(OutputRatio, 0) AS OutputRatio
            FROM dayvalues
            WHERE Days = @day AND MachineID = @machineId
            LIMIT 1";

                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@day", day.Date);
                    cmd.Parameters.AddWithValue("@machineId", machineId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            outputRatio = double.Parse(
                                        reader["OutputRatio"].ToString().Replace(",", "."),
                                        CultureInfo.InvariantCulture);

                            //outputRatio = reader.GetDouble("OutputRatio");
                        }
                    }
                }
            }

            return Math.Round(outputRatio, 2);
        }
        public double CalculateActivityMachine(DateTime day, int machineId)
        {
            connectionString = Calc_MySqlHleper.ConnectionString();
            double ActivityRatio = 0;

            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                // Lấy OeeRatio từ dayvalues cho máy cụ thể
                string query = @"
            SELECT IFNULL(ActivityRatio, 0) AS ActivityRatio
            FROM dayvalues
            WHERE Days = @day AND MachineID = @machineId
            LIMIT 1";

                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@day", day.Date);
                    cmd.Parameters.AddWithValue("@machineId", machineId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            ActivityRatio = double.Parse(
                                       reader["ActivityRatio"].ToString().Replace(",", "."),
                                       CultureInfo.InvariantCulture);
                          //  ActivityRatio = reader.GetDouble("ActivityRatio");
                        }
                    }
                }
            }

            return Math.Round(ActivityRatio, 2);
        }

        #region Lấy Ratio theo Line
        public double CalculateOEEByLine(DateTime day, int lineId)
        {
            connectionString = Calc_MySqlHleper.ConnectionString();
            double oeeRatio = 0;

            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string query = @"
            SELECT AVG(IFNULL(dv.OeeRatio, 0)) AS AvgOee
            FROM dayvalues dv
            JOIN machine m ON dv.MachineID = m.MachineID
            WHERE m.LineID = @lineId AND dv.Days = @day AND m.IsActive = 1";

                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@lineId", lineId);
                    cmd.Parameters.AddWithValue("@day", day.Date);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read() && !reader.IsDBNull(reader.GetOrdinal("AvgOee")))
                        {
                            oeeRatio = reader.GetDouble("AvgOee");
                        }
                    }
                }
            }

            return Math.Round(oeeRatio, 2);
        }
        public double CalculateOKProductRatioByLine(DateTime day, int lineId)
        {
            connectionString = Calc_MySqlHleper.ConnectionString();
            double okRatio = 0;

            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string query = @"
            SELECT AVG(IFNULL(dv.OKProductRatio, 0)) AS AvgOKRatio
            FROM dayvalues dv
            JOIN machine m ON dv.MachineID = m.MachineID
            WHERE m.LineID = @lineId AND dv.Days = @day AND m.IsActive = 1";

                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@lineId", lineId);
                    cmd.Parameters.AddWithValue("@day", day.Date);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read() && !reader.IsDBNull(reader.GetOrdinal("AvgOKRatio")))
                        {
                            okRatio = reader.GetDouble("AvgOKRatio");
                        }
                    }
                }
            }

            return Math.Round(okRatio, 2);
        }
        public double CalculateOutputRatioByLine(DateTime day, int lineId)
        {
            connectionString = Calc_MySqlHleper.ConnectionString();
            double outputRatio = 0;

            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string query = @"
            SELECT AVG(IFNULL(dv.OutputRatio, 0)) AS AvgOutputRatio
            FROM dayvalues dv
            JOIN machine m ON dv.MachineID = m.MachineID
            WHERE m.LineID = @lineId AND dv.Days = @day AND m.IsActive = 1";

                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@lineId", lineId);
                    cmd.Parameters.AddWithValue("@day", day.Date);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read() && !reader.IsDBNull(reader.GetOrdinal("AvgOutputRatio")))
                        {
                            outputRatio = reader.GetDouble("AvgOutputRatio");
                        }
                    }
                }
            }

            return Math.Round(outputRatio, 2);
        }
        public double CalculateActivityRatioByLine(DateTime day, int lineId)
        {
            connectionString = Calc_MySqlHleper.ConnectionString();
            double activityRatio = 0;

            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string query = @"
            SELECT AVG(IFNULL(dv.ActivityRatio, 0)) AS AvgActivityRatio
            FROM dayvalues dv
            JOIN machine m ON dv.MachineID = m.MachineID
            WHERE m.LineID = @lineId AND dv.Days = @day AND m.IsActive = 1";

                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@lineId", lineId);
                    cmd.Parameters.AddWithValue("@day", day.Date);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read() && !reader.IsDBNull(reader.GetOrdinal("AvgActivityRatio")))
                        {
                            activityRatio = reader.GetDouble("AvgActivityRatio");
                        }
                    }
                }
            }

            return Math.Round(activityRatio, 2);
        }

        #endregion


        public double CalculatorOutputLine(DateTime day, int lineId)
        {
            connectionString = Calc_MySqlHleper.ConnectionString();
            double totalActual = 0;
            double totalTarget = 0;
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                // Lấy tổng sản lượng thực tế và tổng sản lượng kế hoạch từ production_output theo line
                string query = @"
            SELECT 
                IFNULL(SUM(po.TotalProduct_Actual),0) AS TotalActual, 
                IFNULL(SUM(po.TotalProduct_Target),0) AS TotalTarget
            FROM production_output po
            INNER JOIN machine m ON po.machineid = m.MachineID
            WHERE po.days = @day AND m.LineID = @lineId AND m.IsActive = 1";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@day", day.Date);
                    cmd.Parameters.AddWithValue("@lineId", lineId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            totalActual = reader.GetDouble("TotalActual");
                            totalTarget = reader.GetDouble("TotalTarget");
                        }
                    }
                }
            }
            if (totalTarget <= 0) return 0;
            // Tính tỷ lệ: (tổng sản lượng thực tế / tổng sản lượng kế hoạch) * 100
            return (totalActual / totalTarget) * 100;
        }
        public class MachineDayValues
        {
            
            public double Operation { get; set; }
            public double SmallStop { get; set; }
            public double Fault { get; set; }
            public double Break { get; set; }
            public double Maintenance { get; set; }
            public double Eat { get; set; }
            public double Waiting { get; set; }
            public double CheckMachinery { get; set; }
            public double ChangeProductCode { get; set; }
            public double GlueCleaningPaper { get; set; }
            public double MachineryEdit { get; set; }
            public double Others { get; set; }
        }
        public double GetPowerRunTime(DateTime day, int machineId)
        {
            connectionString = Calc_MySqlHleper.ConnectionString();
            double PowerRunTime = 0;
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT 
                            IFNULL(PowerRun,0) AS PowerRun
                        FROM dayvalues
                        WHERE Days = @day AND MachineID = @machineId
                        LIMIT 1";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@day", day.Date);
                    cmd.Parameters.AddWithValue("@machineId", machineId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            PowerRunTime = double.Parse(reader["PowerRun"].ToString().Replace(",", "."),  CultureInfo.InvariantCulture);
                           // PowerRunTime = reader.GetDouble("PowerRun");
                        }
                    }
                }
            }
            return Math.Round(PowerRunTime, 2);
        }
        public MachineDayValues GetMachineDayValues(DateTime day, int machineId)
        {
            connectionString = Calc_MySqlHleper.ConnectionString();
            var result = new MachineDayValues();

            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT 
                            IFNULL(Operation,0) AS Operation,
                            IFNULL(SmallStop,0) AS SmallStop,
                            IFNULL(Fault,0) AS Fault,
                            IFNULL(Break,0) AS Break,
                            IFNULL(Maintenance,0) AS Maintenance,
                            IFNULL(Eat,0) AS Eat,
                            IFNULL(Waiting,0) AS Waiting,
                            IFNULL(CheckMachinery,0) AS CheckMachinery,
                            IFNULL(ChangeProductCode,0) AS ChangeProductCode,
                            IFNULL(Glue_CleaningPaper,0) AS Glue_CleaningPaper,
                            IFNULL(MachineryEdit,0) AS MachineryEdit,
                            IFNULL(Others,0) AS Others
                        FROM dayvalues
                        WHERE Days = @day AND MachineID = @machineId
                        LIMIT 1";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@day", day.Date);
                    cmd.Parameters.AddWithValue("@machineId", machineId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            result.Operation = double.Parse(reader["Operation"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                            result.SmallStop = double.Parse(reader["SmallStop"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                            result.Fault = double.Parse(reader["Fault"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                            result.Break = double.Parse(reader["Break"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                            result.Maintenance = double.Parse(reader["Maintenance"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                            result.Eat = double.Parse(reader["Eat"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                            result.Waiting = double.Parse(reader["Waiting"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                            result.CheckMachinery = double.Parse(reader["CheckMachinery"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                            result.ChangeProductCode = double.Parse(reader["ChangeProductCode"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                            result.GlueCleaningPaper = double.Parse(reader["Glue_CleaningPaper"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                            result.MachineryEdit = double.Parse(reader["MachineryEdit"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                            result.Others = double.Parse(reader["Others"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                            //result.Operation = reader.GetDouble("Operation");
                            //result.SmallStop = reader.GetDouble("SmallStop");
                            //result.Fault = reader.GetDouble("Fault");
                            //result.Break = reader.GetDouble("Break");
                            //result.Maintenance = reader.GetDouble("Maintenance");
                            //result.Eat = reader.GetDouble("Eat");
                            //result.Waiting = reader.GetDouble("Waiting");
                            //result.CheckMachinery = reader.GetDouble("CheckMachinery"); 
                            //result.ChangeProductCode = reader.GetDouble("ChangeProductCode");
                            //result.GlueCleaningPaper = reader.GetDouble("Glue_CleaningPaper");
                            //result.MachineryEdit = reader.GetDouble("MachineryEdit");
                            //result.Others = reader.GetDouble("Others");
                        }
                    }
                }
            }
            return result;
        }
        public MachineDayValues GetLineDaySummary(int lineId, DateTime day)
        {
            connectionString = Calc_MySqlHleper.ConnectionString();
            var result = new MachineDayValues();

            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = @"
            SELECT 
                COALESCE(SUM(IFNULL(dv.Operation, 0)), 0)       AS Operation,
                COALESCE(SUM(IFNULL(dv.SmallStop, 0)), 0)       AS SmallStop,
                COALESCE(SUM(IFNULL(dv.Fault, 0)), 0)           AS Fault,
                COALESCE(SUM(IFNULL(dv.Break, 0)), 0)           AS Break,
                COALESCE(SUM(IFNULL(dv.Maintenance, 0)), 0)     AS Maintenance,
                COALESCE(SUM(IFNULL(dv.Eat, 0)), 0)             AS Eat,
                COALESCE(SUM(IFNULL(dv.Waiting, 0)), 0)         AS Waiting,
                COALESCE(SUM(IFNULL(dv.CheckMachinery, 0)), 0)  AS CheckMachinery,
                COALESCE(SUM(IFNULL(dv.ChangeProductCode, 0)), 0) AS ChangeProductCode,
                COALESCE(SUM(IFNULL(dv.Glue_CleaningPaper, 0)), 0) AS Glue_CleaningPaper,
                COALESCE(SUM(IFNULL(dv.MachineryEdit, 0)), 0)   AS MachineryEdit,
                COALESCE(SUM(IFNULL(dv.Others, 0)), 0)          AS Others
            FROM dayvalues dv
            JOIN machine m ON dv.MachineID = m.MachineID
            WHERE m.LineID = @lineId AND dv.Days = @day";

                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@lineId", lineId);
                    cmd.Parameters.AddWithValue("@day", day.Date);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            //result.Operation = reader.GetDouble("Operation");
                            //result.SmallStop = reader.GetDouble("SmallStop");
                            //result.Fault = reader.GetDouble("Fault");
                            //result.Break = reader.GetDouble("Break");
                            //result.Maintenance = reader.GetDouble("Maintenance");
                            //result.Eat = reader.GetDouble("Eat");
                            //result.Waiting = reader.GetDouble("Waiting");
                            //result.CheckMachinery = reader.GetDouble("CheckMachinery");
                            //result.ChangeProductCode = reader.GetDouble("ChangeProductCode");
                            //result.GlueCleaningPaper = reader.GetDouble("Glue_CleaningPaper");
                            //result.MachineryEdit = reader.GetDouble("MachineryEdit");
                            //result.Others = reader.GetDouble("Others");
                            result.Operation = double.Parse(reader["Operation"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                            result.SmallStop = double.Parse(reader["SmallStop"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                            result.Fault = double.Parse(reader["Fault"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                            result.Break = double.Parse(reader["Break"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                            result.Maintenance = double.Parse(reader["Maintenance"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                            result.Eat = double.Parse(reader["Eat"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                            result.Waiting = double.Parse(reader["Waiting"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                            result.CheckMachinery = double.Parse(reader["CheckMachinery"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                            result.ChangeProductCode = double.Parse(reader["ChangeProductCode"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                            result.GlueCleaningPaper = double.Parse(reader["Glue_CleaningPaper"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                            result.MachineryEdit = double.Parse(reader["MachineryEdit"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                            result.Others = double.Parse(reader["Others"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                        }
                    }
                }
            }

            return result;
        }
        public double GetLinePowerRunTime(DateTime day, int lineId)
        {
            connectionString = Calc_MySqlHleper.ConnectionString();
            double powerRunTime = 0;

            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string query = @"
            SELECT SUM(IFNULL(dv.PowerRun, 0)) AS TotalPowerRun
            FROM dayvalues dv
            JOIN machine m ON dv.MachineID = m.MachineID
            WHERE m.LineID = @lineId AND dv.Days = @day";

                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@lineId", lineId);
                    cmd.Parameters.AddWithValue("@day", day.Date);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read() && !reader.IsDBNull(reader.GetOrdinal("TotalPowerRun")))
                        {
                            //  powerRunTime = reader.GetDouble("TotalPowerRun");
                            powerRunTime = double.Parse(reader["TotalPowerRun"].ToString().Replace(",", "."), CultureInfo.InvariantCulture);
                        }
                    }
                }
            }

            return Math.Round(powerRunTime, 2);
        }



        #region Calculate Ratio of Month
        public double CalculateOEEMachineMonth(int year, int month, int machineId)
        {
            double total = 0;
            int count = 0;
            using (var conn = new MySql.Data.MySqlClient.MySqlConnection(Calc_MySqlHleper.ConnectionString()))
            {
                conn.Open();
                string query = @"SELECT OEERatio FROM dayvalues WHERE YEAR(Days) = @year AND MONTH(Days) = @month AND MachineID = @machineId";
                using (var cmd = new MySql.Data.MySqlClient.MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@year", year);
                    cmd.Parameters.AddWithValue("@month", month);
                    cmd.Parameters.AddWithValue("@machineId", machineId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            double value = reader.IsDBNull(0) ? 0 : reader.GetDouble(0);
                            total += value;
                            count++;
                        }
                    }
                }
            }
            return count > 0 ? Math.Round(total / count, 2) : 0;
        }

        public double CalculateOKProductMachineMonth(int year, int month, int machineId)
        {
            double total = 0;
            int count = 0;
            using (var conn = new MySql.Data.MySqlClient.MySqlConnection(Calc_MySqlHleper.ConnectionString()))
            {
                conn.Open();
                string query = @"SELECT OKProductRatio FROM dayvalues WHERE YEAR(Days) = @year AND MONTH(Days) = @month AND MachineID = @machineId";
                using (var cmd = new MySql.Data.MySqlClient.MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@year", year);
                    cmd.Parameters.AddWithValue("@month", month);
                    cmd.Parameters.AddWithValue("@machineId", machineId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            double value = reader.IsDBNull(0) ? 0 : reader.GetDouble(0);
                            total += value;
                            count++;
                        }
                    }
                }
            }
            return count > 0 ? Math.Round(total / count, 2) : 0;
        }

        public double CalculateOutputMachineMonth(int year, int month, int machineId)
        {
            double total = 0;
            int count = 0;
            using (var conn = new MySql.Data.MySqlClient.MySqlConnection(Calc_MySqlHleper.ConnectionString()))
            {
                conn.Open();
                string query = @"SELECT OutputRatio FROM dayvalues WHERE YEAR(Days) = @year AND MONTH(Days) = @month AND MachineID = @machineId";
                using (var cmd = new MySql.Data.MySqlClient.MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@year", year);
                    cmd.Parameters.AddWithValue("@month", month);
                    cmd.Parameters.AddWithValue("@machineId", machineId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            double value = reader.IsDBNull(0) ? 0 : reader.GetDouble(0);
                            total += value;
                            count++;
                        }
                    }
                }
            }
            return count > 0 ? Math.Round(total / count, 2) : 0;
        }

        public double CalculateActivityMachineMonth(int year, int month, int machineId)
        {
            double total = 0;
            int count = 0;
            using (var conn = new MySql.Data.MySqlClient.MySqlConnection(Calc_MySqlHleper.ConnectionString()))
            {
                conn.Open();
                string query = @"SELECT ActivityRatio FROM dayvalues WHERE YEAR(Days) = @year AND MONTH(Days) = @month AND MachineID = @machineId";
                using (var cmd = new MySql.Data.MySqlClient.MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@year", year);
                    cmd.Parameters.AddWithValue("@month", month);
                    cmd.Parameters.AddWithValue("@machineId", machineId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            double value = reader.IsDBNull(0) ? 0 : reader.GetDouble(0);
                            total += value;
                            count++;
                        }
                    }
                }
            }
            return count > 0 ? Math.Round(total / count, 2) : 0;
        }
        #endregion

        #region Calculate Ratio of Year
        public double CalculateOEEMachineYear(int year, int machineId)
        {
            double total = 0;
            int count = 0;
            using (var conn = new MySql.Data.MySqlClient.MySqlConnection(Calc_MySqlHleper.ConnectionString()))
            {
                conn.Open();
                string query = @"SELECT OEERatio FROM dayvalues WHERE YEAR(Days) = @year AND MachineID = @machineId";
                using (var cmd = new MySql.Data.MySqlClient.MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@year", year);
                    cmd.Parameters.AddWithValue("@machineId", machineId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            double value = reader.IsDBNull(0) ? 0 : reader.GetDouble(0);
                            total += value;
                            count++;
                        }
                    }
                }
            }
            return count > 0 ? Math.Round(total / count, 2) : 0;
        }

        public double CalculateOKProductMachineYear(int year, int machineId)
        {
            double total = 0;
            int count = 0;
            using (var conn = new MySql.Data.MySqlClient.MySqlConnection(Calc_MySqlHleper.ConnectionString()))
            {
                conn.Open();
                string query = @"SELECT OKProductRatio FROM dayvalues WHERE YEAR(Days) = @year AND MachineID = @machineId";
                using (var cmd = new MySql.Data.MySqlClient.MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@year", year);
                    cmd.Parameters.AddWithValue("@machineId", machineId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            double value = reader.IsDBNull(0) ? 0 : reader.GetDouble(0);
                            total += value;
                            count++;
                        }
                    }
                }
            }
            return count > 0 ? Math.Round(total / count, 2) : 0;
        }

        public double CalculateOutputMachineYear(int year, int machineId)
        {
            double total = 0;
            int count = 0;
            using (var conn = new MySql.Data.MySqlClient.MySqlConnection(Calc_MySqlHleper.ConnectionString()))
            {
                conn.Open();
                string query = @"SELECT OutputRatio FROM dayvalues WHERE YEAR(Days) = @year AND MachineID = @machineId";
                using (var cmd = new MySql.Data.MySqlClient.MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@year", year);
                    cmd.Parameters.AddWithValue("@machineId", machineId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            double value = reader.IsDBNull(0) ? 0 : reader.GetDouble(0);
                            total += value;
                            count++;
                        }
                    }
                }
            }
            return count > 0 ? Math.Round(total / count, 2) : 0;
        }

        public double CalculateActivityMachineYear(int year, int machineId)
        {
            double total = 0;
            int count = 0;
            using (var conn = new MySql.Data.MySqlClient.MySqlConnection(Calc_MySqlHleper.ConnectionString()))
            {
                conn.Open();
                string query = @"SELECT ActivityRatio FROM dayvalues WHERE YEAR(Days) = @year AND MachineID = @machineId";
                using (var cmd = new MySql.Data.MySqlClient.MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@year", year);
                    cmd.Parameters.AddWithValue("@machineId", machineId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            double value = reader.IsDBNull(0) ? 0 : reader.GetDouble(0);
                            total += value;
                            count++;
                        }
                    }
                }
            }
            return count > 0 ? Math.Round(total / count, 2) : 0;
        }
        #endregion

        #region Calculate Operation, Fauls,... of Year
        public double CalculateOperationYear(int year, int machineId)
        {
            connectionString = Calc_MySqlHleper.ConnectionString();
            double total = 0;
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT IFNULL(SUM(Operation),0) AS Total FROM dayvalues WHERE YEAR(Days) = @year AND MachineID = @machineId";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@year", year);
                    cmd.Parameters.AddWithValue("@machineId", machineId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                            total = reader.GetDouble("Total");
                    }
                }
            }
            return total;
        }

        public double CalculateSmallStopYear(int year, int machineId)
        {
            connectionString = Calc_MySqlHleper.ConnectionString();
            double total = 0;
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT IFNULL(SUM(SmallStop),0) AS Total FROM dayvalues WHERE YEAR(Days) = @year AND MachineID = @machineId";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@year", year);
                    cmd.Parameters.AddWithValue("@machineId", machineId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                            total = reader.GetDouble("Total");
                    }
                }
            }
            return total;
        }

        public double CalculateFaultYear(int year, int machineId)
        {
            connectionString = Calc_MySqlHleper.ConnectionString();
            double total = 0;
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT IFNULL(SUM(Fault),0) AS Total FROM dayvalues WHERE YEAR(Days) = @year AND MachineID = @machineId";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@year", year);
                    cmd.Parameters.AddWithValue("@machineId", machineId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                            total = reader.GetDouble("Total");
                    }
                }
            }
            return total;
        }

        public double CalculateBreakYear(int year, int machineId)
        {
            connectionString = Calc_MySqlHleper.ConnectionString();
            double total = 0;
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT IFNULL(SUM(Break),0) AS Total FROM dayvalues WHERE YEAR(Days) = @year AND MachineID = @machineId";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@year", year);
                    cmd.Parameters.AddWithValue("@machineId", machineId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                            total = reader.GetDouble("Total");
                    }
                }
            }
            return total;
        }

        public double CalculateMaintenanceYear(int year, int machineId)
        {
            connectionString = Calc_MySqlHleper.ConnectionString();
            double total = 0;
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT IFNULL(SUM(Maintenance),0) AS Total FROM dayvalues WHERE YEAR(Days) = @year AND MachineID = @machineId";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@year", year);
                    cmd.Parameters.AddWithValue("@machineId", machineId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                            total = reader.GetDouble("Total");
                    }
                }
            }
            return total;
        }

        public double CalculateEatYear(int year, int machineId)
        {
            connectionString = Calc_MySqlHleper.ConnectionString();
            double total = 0;
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT IFNULL(SUM(Eat),0) AS Total FROM dayvalues WHERE YEAR(Days) = @year AND MachineID = @machineId";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@year", year);
                    cmd.Parameters.AddWithValue("@machineId", machineId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                            total = reader.GetDouble("Total");
                    }
                }
            }
            return total;
        }

        public double CalculateWaitingYear(int year, int machineId)
        {
            connectionString = Calc_MySqlHleper.ConnectionString();
            double total = 0;
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT IFNULL(SUM(Waiting),0) AS Total FROM dayvalues WHERE YEAR(Days) = @year AND MachineID = @machineId";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@year", year);
                    cmd.Parameters.AddWithValue("@machineId", machineId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                            total = reader.GetDouble("Total");
                    }
                }
            }
            return total;
        }

        public double CalculateCheckMachineryYear(int year, int machineId)
        {
            connectionString = Calc_MySqlHleper.ConnectionString();
            double total = 0;
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT IFNULL(SUM(CheckMachinery),0) AS Total FROM dayvalues WHERE YEAR(Days) = @year AND MachineID = @machineId";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@year", year);
                    cmd.Parameters.AddWithValue("@machineId", machineId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                            total = reader.GetDouble("Total");
                    }
                }
            }
            return total;
        }

        public double CalculateChangeProductCodeYear(int year, int machineId)
        {
            connectionString = Calc_MySqlHleper.ConnectionString();
            double total = 0;
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT IFNULL(SUM(ChangeProductCode),0) AS Total FROM dayvalues WHERE YEAR(Days) = @year AND MachineID = @machineId";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@year", year);
                    cmd.Parameters.AddWithValue("@machineId", machineId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                            total = reader.GetDouble("Total");
                    }
                }
            }
            return total;
        }

        public double CalculateGlueCleaningPaperYear(int year, int machineId)
        {
            connectionString = Calc_MySqlHleper.ConnectionString();
            double total = 0;
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT IFNULL(SUM(Glue_CleaningPaper),0) AS Total FROM dayvalues WHERE YEAR(Days) = @year AND MachineID = @machineId";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@year", year);
                    cmd.Parameters.AddWithValue("@machineId", machineId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                            total = reader.GetDouble("Total");
                    }
                }
            }
            return total;
        }
        public double CalculateMachineryEditYear(int year, int machineId)
        {
            connectionString = Calc_MySqlHleper.ConnectionString();
            double total = 0;
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT IFNULL(SUM(MachineryEdit),0) AS Total FROM dayvalues WHERE YEAR(Days) = @year AND MachineID = @machineId";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@year", year);
                    cmd.Parameters.AddWithValue("@machineId", machineId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                            total = reader.GetDouble("Total");
                    }
                }
            }
            return total;
        }

        public double CalculateMachineryEditMonth(int year, int month, int machineId)
        {
            connectionString = Calc_MySqlHleper.ConnectionString();
            double total = 0;
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT IFNULL(SUM(MachineryEdit),0) AS Total FROM dayvalues WHERE YEAR(Days) = @year AND MONTH(Days) = @month AND MachineID = @machineId";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@year", year);
                    cmd.Parameters.AddWithValue("@month", month);
                    cmd.Parameters.AddWithValue("@machineId", machineId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                            total = reader.GetDouble("Total");
                    }
                }
            }
            return total;
        }
        public double CalculateOthersYear(int year, int machineId)
        {
            connectionString = Calc_MySqlHleper.ConnectionString();
            double total = 0;
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT IFNULL(SUM(Others),0) AS Total FROM dayvalues WHERE YEAR(Days) = @year AND MachineID = @machineId";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@year", year);
                    cmd.Parameters.AddWithValue("@machineId", machineId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                            total = reader.GetDouble("Total");
                    }
                }
            }
            return total;
        }
        #endregion

        #region Calculate Operation, Fauls,... of MonthS
        public double CalculateOperationMonth(int year, int month, int machineId)
        {
            connectionString = Calc_MySqlHleper.ConnectionString();
            double total = 0;
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT IFNULL(SUM(Operation),0) AS Total FROM dayvalues WHERE YEAR(Days) = @year AND MONTH(Days) = @month AND MachineID = @machineId";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@year", year);
                    cmd.Parameters.AddWithValue("@month", month);
                    cmd.Parameters.AddWithValue("@machineId", machineId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                            total = reader.GetDouble("Total");
                    }
                }
            }
            return total;
        }

        public double CalculateSmallStopMonth(int year, int month, int machineId)
        {
            connectionString = Calc_MySqlHleper.ConnectionString();
            double total = 0;
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT IFNULL(SUM(SmallStop),0) AS Total FROM dayvalues WHERE YEAR(Days) = @year AND MONTH(Days) = @month AND MachineID = @machineId";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@year", year);
                    cmd.Parameters.AddWithValue("@month", month);
                    cmd.Parameters.AddWithValue("@machineId", machineId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                            total = reader.GetDouble("Total");
                    }
                }
            }
            return total;
        }

        public double CalculateFaultMonth(int year, int month, int machineId)
        {
            connectionString = Calc_MySqlHleper.ConnectionString();
            double total = 0;
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT IFNULL(SUM(Fault),0) AS Total FROM dayvalues WHERE YEAR(Days) = @year AND MONTH(Days) = @month AND MachineID = @machineId";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@year", year);
                    cmd.Parameters.AddWithValue("@month", month);
                    cmd.Parameters.AddWithValue("@machineId", machineId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                            total = reader.GetDouble("Total");
                    }
                }
            }
            return total;
        }

        public double CalculateBreakMonth(int year, int month, int machineId)
        {
            connectionString = Calc_MySqlHleper.ConnectionString();
            double total = 0;
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT IFNULL(SUM(Break),0) AS Total FROM dayvalues WHERE YEAR(Days) = @year AND MONTH(Days) = @month AND MachineID = @machineId";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@year", year);
                    cmd.Parameters.AddWithValue("@month", month);
                    cmd.Parameters.AddWithValue("@machineId", machineId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                            total = reader.GetDouble("Total");
                    }
                }
            }
            return total;
        }

        public double CalculateMaintenanceMonth(int year, int month, int machineId)
        {
            connectionString = Calc_MySqlHleper.ConnectionString();
            double total = 0;
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT IFNULL(SUM(Maintenance),0) AS Total FROM dayvalues WHERE YEAR(Days) = @year AND MONTH(Days) = @month AND MachineID = @machineId";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@year", year);
                    cmd.Parameters.AddWithValue("@month", month);
                    cmd.Parameters.AddWithValue("@machineId", machineId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                            total = reader.GetDouble("Total");
                    }
                }
            }
            return total;
        }

        public double CalculateEatMonth(int year, int month, int machineId)
        {
            connectionString = Calc_MySqlHleper.ConnectionString();
            double total = 0;
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT IFNULL(SUM(Eat),0) AS Total FROM dayvalues WHERE YEAR(Days) = @year AND MONTH(Days) = @month AND MachineID = @machineId";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@year", year);
                    cmd.Parameters.AddWithValue("@month", month);
                    cmd.Parameters.AddWithValue("@machineId", machineId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                            total = reader.GetDouble("Total");
                    }
                }
            }
            return total;
        }

        public double CalculateWaitingMonth(int year, int month, int machineId)
        {
            connectionString = Calc_MySqlHleper.ConnectionString();
            double total = 0;
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT IFNULL(SUM(Waiting),0) AS Total FROM dayvalues WHERE YEAR(Days) = @year AND MONTH(Days) = @month AND MachineID = @machineId";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@year", year);
                    cmd.Parameters.AddWithValue("@month", month);
                    cmd.Parameters.AddWithValue("@machineId", machineId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                            total = reader.GetDouble("Total");
                    }
                }
            }
            return total;
        }

        public double CalculateCheckMachineryMonth(int year, int month, int machineId)
        {
            connectionString = Calc_MySqlHleper.ConnectionString();
            double total = 0;
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT IFNULL(SUM(CheckMachinery),0) AS Total FROM dayvalues WHERE YEAR(Days) = @year AND MONTH(Days) = @month AND MachineID = @machineId";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@year", year);
                    cmd.Parameters.AddWithValue("@month", month);
                    cmd.Parameters.AddWithValue("@machineId", machineId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                            total = reader.GetDouble("Total");
                    }
                }
            }
            return total;
        }

        public double CalculateChangeProductCodeMonth(int year, int month, int machineId)
        {
            connectionString = Calc_MySqlHleper.ConnectionString();
            double total = 0;
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT IFNULL(SUM(ChangeProductCode),0) AS Total FROM dayvalues WHERE YEAR(Days) = @year AND MONTH(Days) = @month AND MachineID = @machineId";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@year", year);
                    cmd.Parameters.AddWithValue("@month", month);
                    cmd.Parameters.AddWithValue("@machineId", machineId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                            total = reader.GetDouble("Total");
                    }
                }
            }
            return total;
        }

        public double CalculateGlueCleaningPaperMonth(int year, int month, int machineId)
        {
            connectionString = Calc_MySqlHleper.ConnectionString();
            double total = 0;
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT IFNULL(SUM(Glue_CleaningPaper),0) AS Total FROM dayvalues WHERE YEAR(Days) = @year AND MONTH(Days) = @month AND MachineID = @machineId";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@year", year);
                    cmd.Parameters.AddWithValue("@month", month);
                    cmd.Parameters.AddWithValue("@machineId", machineId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                            total = reader.GetDouble("Total");
                    }
                }
            }
            return total;
        }

        public double CalculateOthersMonth(int year, int month, int machineId)
        {
            connectionString = Calc_MySqlHleper.ConnectionString();
            double total = 0;
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT IFNULL(SUM(Others),0) AS Total FROM dayvalues WHERE YEAR(Days) = @year AND MONTH(Days) = @month AND MachineID = @machineId";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@year", year);
                    cmd.Parameters.AddWithValue("@month", month);
                    cmd.Parameters.AddWithValue("@machineId", machineId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                            total = reader.GetDouble("Total");
                    }
                }
            }
            return total;
        }
        #endregion

        #region Calculate ratio Days
        public double Calculate_ActivityRatio(double Operation, int idwithPLC, DateTime today)
        {
            double ActivityRatio = 0;
            using (var conn = new MySql.Data.MySqlClient.MySqlConnection(Calc_MySqlHleper.ConnectionString()))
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
                string query = $"SELECT DayPlan FROM plan_production Where MachineID = @MachineID AND Days=@Days";
                using (var cmd = new MySql.Data.MySqlClient.MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@MachineID", machineId);
                    cmd.Parameters.AddWithValue("@Days", today);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            double dayplan = reader.IsDBNull(0) ? 0 : reader.GetDouble(0);
                            if(dayplan == 0)
                            {
                                return 0; // Avoid division by zero
                            }
                            ActivityRatio = Operation / dayplan * 100;
                        }
                    }
                }
            }
            
            return ActivityRatio;
        }

        //Chi co ca 1
        //        public double Calculate_ActivityRatioRealtime(double operation, int idwithPLC, DateTime today)
        //        {
        //            double activityRatio = 0;

        //            using (var conn = new MySql.Data.MySqlClient.MySqlConnection(Calc_MySqlHleper.ConnectionString()))
        //            {
        //                conn.Open();

        //                // 1) Map IDwithPLC -> MachineID
        //                int machineId = -1;
        //                using (var cmd = new MySql.Data.MySqlClient.MySqlCommand(
        //                    "SELECT MachineID FROM machine WHERE IDwithPLC = @idwithPLC", conn))
        //                {
        //                    cmd.Parameters.AddWithValue("@idwithPLC", idwithPLC);
        //                    var obj = cmd.ExecuteScalar();
        //                    if (obj != null && obj != DBNull.Value)
        //                        machineId = Convert.ToInt32(obj);
        //                }

        //                if (machineId == -1)
        //                {
        //                    Console.WriteLine("Không tìm thấy MachineID với IDwithPLC: " + idwithPLC);
        //                    return 0;
        //                }

        //                // 2) Lấy dữ liệu time plan trong ngày (lưu ý DATE(Days) để tránh lệch time)
        //                string query = @"
        //SELECT 
        //    StartTime_1, EndTime_1, StartTime_2, EndTime_2,
        //    StartExceedTime_1, EndExceedTime_1,
        //    StartExceedTime_OT1, EndExceedTime_OT1,
        //    StartExceedTime_2, EndExceedTime_2,
        //    StartExceedTime_OT2, EndExceedTime_OT2
        //FROM plan_production
        //WHERE MachineID = @MachineID AND DATE(Days) = @Days
        //LIMIT 1;";

        //                DateTime? ss1 = null, es1 = null, ss2 = null, es2 = null;
        //                DateTime? se1 = null, ee1 = null, seOT1 = null, eeOT1 = null;
        //                DateTime? se2 = null, ee2 = null, seOT2 = null, eeOT2 = null;

        //                using (var cmd = new MySql.Data.MySqlClient.MySqlCommand(query, conn))
        //                {
        //                    cmd.Parameters.AddWithValue("@MachineID", machineId);
        //                    cmd.Parameters.AddWithValue("@Days", today.Date.ToString("yyyy-MM-dd"));

        //                    using (var r = cmd.ExecuteReader())
        //                    {
        //                        if (!r.Read()) return 0;

        //                        DateTime? GetDt(string col)
        //                        {
        //                            int idx = r.GetOrdinal(col);
        //                            return r.IsDBNull(idx) ? (DateTime?)null : r.GetDateTime(idx);
        //                        }

        //                        ss1 = GetDt("StartTime_1");
        //                        es1 = GetDt("EndTime_1");
        //                        ss2 = GetDt("StartTime_2");
        //                        es2 = GetDt("EndTime_2");

        //                        se1 = GetDt("StartExceedTime_1");
        //                        ee1 = GetDt("EndExceedTime_1");
        //                        seOT1 = GetDt("StartExceedTime_OT1");
        //                        eeOT1 = GetDt("EndExceedTime_OT1");

        //                        se2 = GetDt("StartExceedTime_2");
        //                        ee2 = GetDt("EndExceedTime_2");
        //                        seOT2 = GetDt("StartExceedTime_OT2");
        //                        eeOT2 = GetDt("EndExceedTime_OT2");
        //                    }
        //                }

        //                // 3) Tính h realtime theo thời gian hiện tại
        //                DateTime tNow = DateTime.Now;

        //                // helper: overlap hours của [a,b] với [windowStart, windowEnd]
        //                double OverlapHours(DateTime windowStart, DateTime windowEnd, DateTime? a, DateTime? b)
        //                {
        //                    if (!a.HasValue || !b.HasValue) return 0;
        //                    var start = a.Value;
        //                    var end = b.Value;

        //                    // nếu interval bị nhập ngược hoặc rỗng
        //                    if (end <= start) return 0;

        //                    var left = (start > windowStart) ? start : windowStart;
        //                    var right = (end < windowEnd) ? end : windowEnd;

        //                    if (right <= left) return 0;
        //                    return (right - left).TotalHours;
        //                }

        //                // helper: tính h cho 1 ca (ss..es) trừ exceed + OT
        //                double CalcShiftH(DateTime? ss, DateTime? es, DateTime? se, DateTime? ee, DateTime? seOT, DateTime? eeOT)
        //                {
        //                    if (!ss.HasValue || !es.HasValue) return 0;

        //                    // chỉ tính realtime trong khoảng ca: ss < t < es
        //                    if (!(ss.Value < tNow && tNow < es.Value))
        //                        return 0;

        //                    // tEffective = min(tNow, es) (thực tế đang < es nên giữ cho chặt)
        //                    var t = tNow < es.Value ? tNow : es.Value;

        //                    // base hours elapsed since shift start
        //                    double baseHours = (t - ss.Value).TotalHours;
        //                    if (baseHours <= 0) return 0;

        //                    // trừ phần overlap exceed trong đoạn [ss, t]
        //                    double minusEx = OverlapHours(ss.Value, t, se, ee);
        //                    double minusOt = OverlapHours(ss.Value, t, seOT, eeOT);

        //                    double h = baseHours - minusEx - minusOt;
        //                    if (h < 0) h = 0;
        //                    return h;
        //                }

        //                double hRealtime =
        //                    CalcShiftH(ss1, es1, se1, ee1, seOT1, eeOT1);

        //                // nếu không nằm trong ca 1 thì thử ca 2
        //                if (hRealtime <= 0)
        //                    hRealtime = CalcShiftH(ss2, es2, se2, ee2, seOT2, eeOT2);

        //                if (hRealtime <= 0)
        //                    return 0; // ngoài giờ ca hoặc chưa có thời gian kế hoạch hợp lệ

        //                // 4) ActivityRatio = operation / h * 100
        //                activityRatio = (operation / hRealtime) * 100.0;
        //            }

        //            return activityRatio;
        //        }
        public double Calculate_ActivityRatioRealtime(double operation, int idwithPLC, DateTime today)
        {
            using (var conn = new MySql.Data.MySqlClient.MySqlConnection(Calc_MySqlHleper.ConnectionString()))
            {
                conn.Open();

                // 1) Map IDwithPLC -> MachineID
                int machineId = -1;
                using (var cmd = new MySql.Data.MySqlClient.MySqlCommand(
                    "SELECT MachineID FROM machine WHERE IDwithPLC = @idwithPLC", conn))
                {
                    cmd.Parameters.AddWithValue("@idwithPLC", idwithPLC);
                    var obj = cmd.ExecuteScalar();
                    if (obj != null && obj != DBNull.Value)
                        machineId = Convert.ToInt32(obj);
                }

                if (machineId == -1)
                    return 0;

                // time now (realtime)
                var tNow = DateTime.Now;
                //const string query = @"
                //SELECT 
                //    Days,
                //    StartTime_1, EndTime_1, StartTime_2, EndTime_2,
                //    StartExceedTime_1, EndExceedTime_1,
                //    StartExceedTime_OT1, EndExceedTime_OT1,
                //    StartExceedTime_2, EndExceedTime_2,
                //    StartExceedTime_OT2, EndExceedTime_OT2
                //FROM plan_production
                //WHERE MachineID = @MachineID
                //  AND (
                //        (@Now BETWEEN StartTime_1 AND EndTime_1)
                //     OR (@Now BETWEEN StartTime_2 AND EndTime_2)
                //      )
                //ORDER BY 
                //  CASE
                //    WHEN (@Now BETWEEN StartTime_2 AND EndTime_2) THEN StartTime_2
                //    ELSE StartTime_1
                //  END DESC
                //LIMIT 1;";
                const string query = @"
                SELECT 
                    Days,
                    StartTime_1, EndTime_1, StartTime_2, EndTime_2,
                    StartExceedTime_1, EndExceedTime_1,
                    StartExceedTime_OT1, EndExceedTime_OT1,
                    StartExceedTime_2, EndExceedTime_2,
                    StartExceedTime_OT2, EndExceedTime_OT2
                FROM plan_production
                WHERE MachineID = @MachineID
                  AND (
                        -- Trong ca 1
                        (@Now BETWEEN StartTime_1 AND EndTime_1)

                        -- Trong ca 2 (kể cả qua ngày)
                     OR (@Now BETWEEN StartTime_2 AND EndTime_2)

                        -- Giữa ca 1 và ca 2 (muốn lấy full1)
                     OR (@Now > EndTime_1 AND @Now < StartTime_2)
                      )
                ORDER BY StartTime_1 DESC
                LIMIT 1;";


                DateTime? ss1 = null, es1 = null, ss2 = null, es2 = null;
                DateTime? se1 = null, ee1 = null, seOT1 = null, eeOT1 = null;
                DateTime? se2 = null, ee2 = null, seOT2 = null, eeOT2 = null;

                using (var cmd = new MySql.Data.MySqlClient.MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@MachineID", machineId);
                    cmd.Parameters.AddWithValue("@Now", tNow);

                    using (var r = cmd.ExecuteReader())
                    {
                        if (!r.Read())
                        {
                            // Không nằm trong giờ ca nào (hoặc chưa có plan) => 0
                            return 0;
                        }

                        DateTime? GetDt(string col)
                        {
                            int idx = r.GetOrdinal(col);
                            return r.IsDBNull(idx) ? (DateTime?)null : r.GetDateTime(idx);
                        }

                        ss1 = GetDt("StartTime_1");
                        es1 = GetDt("EndTime_1");
                        ss2 = GetDt("StartTime_2");
                        es2 = GetDt("EndTime_2");

                        se1 = GetDt("StartExceedTime_1");
                        ee1 = GetDt("EndExceedTime_1");
                        seOT1 = GetDt("StartExceedTime_OT1");
                        eeOT1 = GetDt("EndExceedTime_OT1");

                        se2 = GetDt("StartExceedTime_2");
                        ee2 = GetDt("EndExceedTime_2");
                        seOT2 = GetDt("StartExceedTime_OT2");
                        eeOT2 = GetDt("EndExceedTime_OT2");
                    }
                }

                // --- helpers ---
                double OverlapHours(DateTime windowStart, DateTime windowEnd, DateTime? a, DateTime? b)
                {
                    if (!a.HasValue || !b.HasValue) return 0;

                    var start = a.Value;
                    var end = b.Value;
                    if (end <= start) return 0;

                    var left = start > windowStart ? start : windowStart;
                    var right = end < windowEnd ? end : windowEnd;
                    if (right <= left) return 0;

                    return (right - left).TotalHours;
                }

                double EffectiveElapsed(
                    DateTime? ss, DateTime? es,
                    DateTime? se, DateTime? ee,
                    DateTime? seOT, DateTime? eeOT,
                    DateTime t)
                {
                    if (!ss.HasValue || !es.HasValue) return 0;

                    // clamp t into [ss, es]
                    if (t <= ss.Value) return 0;
                    if (t > es.Value) t = es.Value;

                    var baseHours = (t - ss.Value).TotalHours;
                    if (baseHours <= 0) return 0;

                    var minusEx = OverlapHours(ss.Value, t, se, ee);
                    var minusOt = OverlapHours(ss.Value, t, seOT, eeOT);

                    var effectiveHours = baseHours - minusEx - minusOt;
                    return effectiveHours < 0 ? 0 : effectiveHours;
                }

                double EffectiveFullShift(
                    DateTime? ss, DateTime? es,
                    DateTime? se, DateTime? ee,
                    DateTime? seOT, DateTime? eeOT)
                {
                    if (!ss.HasValue || !es.HasValue) return 0;
                    if (es.Value <= ss.Value) return 0;

                    // full effective = elapsed at t = es
                    return EffectiveElapsed(ss, es, se, ee, seOT, eeOT, es.Value);
                }

                // --- compute h realtime ---
                double hTotal = 0;

                bool hasShift1 = ss1.HasValue && es1.HasValue;
                bool hasShift2 = ss2.HasValue && es2.HasValue;

                double full1All = EffectiveFullShift(ss1, es1, se1, ee1, seOT1, eeOT1);
                double full2All = EffectiveFullShift(ss2, es2, se2, ee2, seOT2, eeOT2);
                DateTime? endMax = null;
                if (es1.HasValue) endMax = es1.Value;
                if (es2.HasValue && (!endMax.HasValue || es2.Value > endMax.Value)) endMax = es2.Value;

                // ✅ Nếu đã qua thời điểm kết thúc ca cuối => lấy đủ full1 + full2
                if (endMax.HasValue && tNow >= endMax.Value)
                {
                    hTotal = full1All + full2All;
                }
                else
                {
                    // Case A: đang trong ca 1
                    if (hasShift1 && ss1.Value < tNow && tNow <= es1.Value)
                    {
                        hTotal = EffectiveElapsed(ss1, es1, se1, ee1, seOT1, eeOT1, tNow);
                    }
                    // Case B: giữa ca 1 và ca 2
                    else if (hasShift1 && tNow > es1.Value && (!hasShift2 || tNow < ss2.Value))
                    {
                        hTotal = full1All;
                    }
                    // Case C: đang trong ca 2 => FULL ca 1 + realtime ca 2
                    else if (hasShift2 && ss2.Value < tNow && tNow <= es2.Value)
                    {
                        double part2 = EffectiveElapsed(ss2, es2, se2, ee2, seOT2, eeOT2, tNow);
                        hTotal = full1All + part2;
                    }
                    else
                    {
                        // fallback
                        if (hasShift1)
                            hTotal = EffectiveElapsed(ss1, es1, se1, ee1, seOT1, eeOT1, tNow);

                        if (hTotal <= 0 && hasShift2)
                            hTotal = EffectiveElapsed(ss2, es2, se2, ee2, seOT2, eeOT2, tNow);
                    }
                }
                //// Case A: đang trong ca 1
                //if (hasShift1 && ss1.Value < tNow && tNow <= es1.Value)
                //{
                //    hTotal = EffectiveElapsed(ss1, es1, se1, ee1, seOT1, eeOT1, tNow);
                //}
                //// Case B: đang trong khoảng giữa ca 1 và ca 2
                //else if (hasShift1 && hasShift2 && tNow > es1.Value && tNow < ss2.Value)
                //{
                //    hTotal = EffectiveFullShift(ss1, es1, se1, ee1, seOT1, eeOT1);
                //}
                //// Case C: đang trong ca 2 => FULL ca 1 + realtime ca 2
                //else if (hasShift2 && ss2.Value < tNow && tNow <= es2.Value)
                //{
                //    double full1 = EffectiveFullShift(ss1, es1, se1, ee1, seOT1, eeOT1);
                //    double part2 = EffectiveElapsed(ss2, es2, se2, ee2, seOT2, eeOT2, tNow);
                //    hTotal = full1 + part2;
                //}
                //// Case D: sau khi kết thúc ca 2 => FULL ca 1 + FULL ca 2
                //else if (hasShift2 && tNow > es2.Value)
                //{
                //    double full1 = EffectiveFullShift(ss1, es1, se1, ee1, seOT1, eeOT1);
                //    double full2 = EffectiveFullShift(ss2, es2, se2, ee2, seOT2, eeOT2);
                //    hTotal = full1 + full2;
                //}
                //else
                //{
                //    // fallback
                //    if (hasShift1)
                //        hTotal = EffectiveElapsed(ss1, es1, se1, ee1, seOT1, eeOT1, tNow);

                //    if (hTotal <= 0 && hasShift2)
                //        hTotal = EffectiveElapsed(ss2, es2, se2, ee2, seOT2, eeOT2, tNow);
                //}

                if (hTotal <= 0)
                    return 0;
                Console.WriteLine("h:" + hTotal);
                // ActivityRatio = operation / h * 100
                return (operation / hTotal) * 100.0;
            }
        }




        public double Calculate_OKRatio(double OKProduct, double NGProduct) 
        {
            if (OKProduct + NGProduct == 0)
            {
                return 0; // Avoid division by zero
            }
            double OKRatio = Math.Round( (OKProduct / (OKProduct + NGProduct)) * 100, 2);
            return OKRatio;
        }
        
        public double Calculate_OutputRatio(double OKProduct, double NGProduct, int idwithPLC, DateTime today)
        {
            double OutputRatio = 0;
            using (var conn = new MySql.Data.MySqlClient.MySqlConnection(Calc_MySqlHleper.ConnectionString()))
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
                string query = $"SELECT Target_Product FROM plan_production Where MachineID = @MachineID AND Days=@Days";
                using (var cmd = new MySql.Data.MySqlClient.MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@MachineID", machineId);
                    cmd.Parameters.AddWithValue("@Days", today);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            double targetProduct = reader.IsDBNull(0) ? 0 : reader.GetDouble(0);
                            Console.WriteLine(targetProduct);
                            if (targetProduct > 0)
                            {
                                OutputRatio = Math.Round(((OKProduct + NGProduct) / targetProduct) * 100, 2);
                            }
                            else
                            {
                                OutputRatio = 0; // Avoid division by zero
                            }
                        }
                    }
                }
            }
            return OutputRatio;
        }

        public double Calculate_OEERatio(double ActivityRatio, double OKRatio, double OutputRatio)
        {
            double OEERatio = 0;
            OEERatio = Math.Round(((ActivityRatio/100) * (OKRatio/100) * (OutputRatio/100) *100), 2);
            return OEERatio;
        }

        public DateTime GetCurrentShiftDate()
        {
            DateTime now = DateTime.Now;
            DateTime currentShiftDate = (now.Hour >= 6) ? now.Date : now.Date.AddDays(-1);
            return currentShiftDate;
        }
        //public double Calculate_TargetProduct(double )
        #endregion
    }
}
