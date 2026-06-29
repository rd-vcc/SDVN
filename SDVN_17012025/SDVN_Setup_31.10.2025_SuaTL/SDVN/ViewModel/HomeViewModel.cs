using ClosedXML.Excel;
using Google.Protobuf.WellKnownTypes;
using LiveCharts;
using LiveCharts.Defaults;
using LiveCharts.Wpf;
using MySql.Data.MySqlClient;
using SDVN.Model;
using SDVN.View;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;

namespace SDVN.ViewModel
{
    public class HomeViewModel : BaseViewModel
    {
        public HomeViewModel() 
        {
            ServerManager = TCPServerManager.Instance;
            ServerManager.DataReceived += ServerManager_DataReceived;
            ServerManager.ClientConnected += ServerManager_ClientConnected;
            ServerManager.ClientDisconnected += ServerManager_ClientDisconnected;
            connectionString = homeMysql.ConnectionString();
            YFormatter = value => value.ToString("N1") + "%";
            SetupTimerReadData();
            ApplyCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
            {
                 ApplyChanges();
            });
            ApplyPeriodCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
            {
                ApplyPeriodChanges();
            });
            LoadedWindowCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
            {
                //StartServer();
            });
            ExcelExportCommand = new RelayCommand<object>((p) => { return true; }, async (p) =>
            {
                // CalculateAllLine();
                await ExportExcelByMonthYear();
                CalculateAllLine();
            });
            ExportPeriodCommand = new RelayCommand<object>((p) => { return true; }, async (p) =>
            {
                ExportExcelPeriodData();
            });
          
            Months = new ObservableCollection<int>();
            for (int i = 1; i <= 12; i++)
            {
                Months.Add(i);
            }
            Options = new ObservableCollection<string>
            {
                "All",
                "OEE Ratio",
                "OK Product Ratio",
                "Output Ratio",
                "Activity Ratio"
            };

            SelectedOption = "All";
            SelectedOptionPeriod = "All";
            // Danh sách năm từ 2000 đến năm hiện tại + 10
            Years = new ObservableCollection<int>();
            int currentYear = DateTime.Now.Year;
            for (int i = currentYear - 3; i <= currentYear + 3; i++)
            {
                Years.Add(i);
            }

            // Gán giá trị mặc định
            SelectedMonth = DateTime.Now.Month;
            SelectedYear = DateTime.Now.Year;
            
            //UpdateChartData();
            Application.Current.Dispatcher.InvokeAsync(async () =>
            {
                try
                {
                    loadingView.Show();
                    await Task.Yield();
                    await Application.Current.Dispatcher.InvokeAsync(() => { }, DispatcherPriority.Render);
                    await UpdateLineChartData550B();
                    await UpdateLineChartData960B();
                    await UpdateLineChartData400B();
                    await UpdateLineChartDataSTL();
                    await Application.Current.Dispatcher.InvokeAsync(() => { }, DispatcherPriority.ApplicationIdle);
                }
                catch (Exception ex) { }
                finally
                {
                    //await Task.Delay(500);
                    loadingView.Close();
                }
            });
        }
        LoadingView loadingView = new LoadingView();
        void SetupTimerReadData()
        {
            timerData = new Timer(10000);
            timerData.Elapsed += TimerData_Elapsed;
            timerData.AutoReset = true;
            timerData.Start();
        }
        private void ServerManager_ClientDisconnected(string obj)
        {
            Console.WriteLine("Disconnected");
        }

        private void ServerManager_ClientConnected(string obj)
        {
            Console.WriteLine("Connected");
        }

        private void ServerManager_DataReceived(string data)
        {
            Console.WriteLine("HomeVM: " + data);
        }
        private async Task ExportExcelByMonthYear()
        {
            try
            {
                int selectedMonth = SelectedMonth;
                int selectedYear = SelectedYear;

                int currentMonth = DateTime.Now.Month;
                int currentYear = DateTime.Now.Year;

                if (selectedYear > currentYear || (selectedYear == currentYear && selectedMonth > currentMonth))
                {
                    MessageBox.Show($"No data for {selectedMonth}/{selectedYear}", "Notification",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                string exportFolder = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                    "ExportedReports"
                );

                if (!Directory.Exists(exportFolder))
                    Directory.CreateDirectory(exportFolder);

                string exportPath = Path.Combine(
                    exportFolder,
                    $"ProductionReport_{selectedMonth:00}_{selectedYear}.xlsx"
                );

                using (var workbook = new XLWorkbook())
                {
                    await ExportLineSheet(workbook, "550B", LineID550B, selectedMonth, selectedYear);
                    await ExportLineSheet(workbook, "960B", LineID960B, selectedMonth, selectedYear);
                    await ExportLineSheet(workbook, "400B", LineID400B, selectedMonth, selectedYear);
                    await ExportLineSheet(workbook, "STL", LineIDSTL, selectedMonth, selectedYear);

                    workbook.SaveAs(exportPath);
                }

                MessageBox.Show($"Export Excel Success in {exportPath}!", "Notification",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Export Excel Fail: " + ex.Message, "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private async Task ExportLineSheet(XLWorkbook workbook, string sheetName, int lineId, int selectedMonth, int selectedYear)
        {
            var worksheet = workbook.Worksheets.Add(sheetName);

            int currentMonth = DateTime.Now.Month;
            int currentYear = DateTime.Now.Year;
            int currentDay = DateTime.Now.Day;

            int daysInSelectedMonth = DateTime.DaysInMonth(selectedYear, selectedMonth);

            int daysToLoad = (selectedYear == currentYear && selectedMonth == currentMonth)
                ? currentDay
                : daysInSelectedMonth;

            worksheet.Cell("A1").Value = $"Data Production {sheetName} - {selectedMonth:00}/{selectedYear}";
            worksheet.Range("A1:E1").Merge();
            worksheet.Cell("A1").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            worksheet.Cell("A1").Style.Font.Bold = true;
            worksheet.Cell("A1").Style.Font.FontSize = 16;

            worksheet.Cell("A2").Value = "Day";
            worksheet.Cell("B2").Value = "OEE Ratio";
            worksheet.Cell("C2").Value = "OK Product Ratio";
            worksheet.Cell("D2").Value = "Output Ratio";
            worksheet.Cell("E2").Value = "Activity Ratio";

            var headerRange = worksheet.Range("A2:E2");
            headerRange.Style.Font.Bold = true;
            headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            headerRange.Style.Fill.BackgroundColor = XLColor.LightGray;

            await Task.Run(() =>
            {
                var calculate = new Calculate_Class();

                for (int day = 1; day <= daysToLoad; day++)
                {
                    DateTime dateTime = new DateTime(selectedYear, selectedMonth, day);

                    double oee = calculate.CalculateOEEByLine(dateTime, lineId);
                    double ok = calculate.CalculateOKProductRatioByLine(dateTime, lineId);
                    double output = calculate.CalculateOutputRatioByLine(dateTime, lineId);
                    double activity = calculate.CalculateActivityRatioByLine(dateTime, lineId);

                    int row = day + 2;

                    worksheet.Cell(row, 1).Value = dateTime.ToString("dd/MM/yyyy");
                    worksheet.Cell(row, 2).Value = oee;
                    worksheet.Cell(row, 3).Value = ok;
                    worksheet.Cell(row, 4).Value = output;
                    worksheet.Cell(row, 5).Value = activity;
                }
            });

            worksheet.Columns("B:E").Style.NumberFormat.Format = "0.00";
            worksheet.Column(1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            worksheet.Columns().AdjustToContents();
            worksheet.SheetView.FreezeRows(2);
        }
        private void ExportExcelPeriodData()
        {
            var query = @"SELECT 
            YEAR(dv.Days) AS YearValue,
            p.LineName AS LineName,
            ROUND(AVG(dv.OEERatio), 2) AS OEERatio,
            ROUND(AVG(dv.OKProductRatio), 2) AS OKProductRatio,
            ROUND(AVG(dv.OutputRatio), 2) AS OutputRatio,
            ROUND(AVG(dv.ActivityRatio), 2) AS ActivityRatio
        FROM DayValues dv
        INNER JOIN machine m ON dv.MachineID = m.MachineID
        INNER JOIN productionline p ON m.LineID = p.LineID
        WHERE YEAR(dv.Days) BETWEEN @yearStart AND @yearEnd
          AND p.LineName IN ('Line550B', 'Line400B', 'Line960B', 'LineSTL')
        GROUP BY YEAR(dv.Days), p.LineName
        ORDER BY YEAR(dv.Days),
                 CASE p.LineName
                     WHEN 'Line550B' THEN 1
                     WHEN 'Line400B' THEN 2
                     WHEN 'Line960B' THEN 3
                     WHEN 'LineSTL'  THEN 4
                     ELSE 99
                 END;";

            string exportFolder = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
        "ExportedReports");

            string exportPath = Path.Combine(
                exportFolder,
                $"Data_Report_{SelectedYearStart}_{SelectedYearEnd}.xlsx");

            try
            {
                if (!Directory.Exists(exportFolder))
                    Directory.CreateDirectory(exportFolder);

                var dt = new DataTable();
                using (var conn = new MySqlConnection(connectionString))
                using (var cmd = new MySqlCommand(query, conn))
                using (var adapter = new MySqlDataAdapter(cmd))
                {
                    cmd.Parameters.AddWithValue("@yearStart", SelectedYearStart);
                    cmd.Parameters.AddWithValue("@yearEnd", SelectedYearEnd);
                    adapter.Fill(dt);
                }

                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("Data");
                    int startRow = 3;

                    // Title
                    worksheet.Cell("A1").Value = $"Data Report {SelectedYearStart} - {SelectedYearEnd}";
                    worksheet.Range("A1:F1").Merge();
                    worksheet.Cell("A1").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell("A1").Style.Font.Bold = true;
                    worksheet.Cell("A1").Style.Font.FontSize = 18;

                    // Header
                    worksheet.Cell("A2").Value = "Year";
                    worksheet.Cell("B2").Value = "Line";
                    worksheet.Cell("C2").Value = "OEE Ratio";
                    worksheet.Cell("D2").Value = "OK Product Ratio";
                    worksheet.Cell("E2").Value = "Output Ratio";
                    worksheet.Cell("F2").Value = "Activity Ratio";

                    var headerRange = worksheet.Range("A2:F2");
                    headerRange.Style.Font.Bold = true;
                    headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    headerRange.Style.Fill.BackgroundColor = XLColor.LightGray;
                    headerRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    headerRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        worksheet.Cell(startRow + i, 1).Value = Convert.ToInt32(dt.Rows[i]["YearValue"]);
                        worksheet.Cell(startRow + i, 2).Value = dt.Rows[i]["LineName"]?.ToString();
                        worksheet.Cell(startRow + i, 3).Value = dt.Rows[i]["OEERatio"] == DBNull.Value ? 0 : Convert.ToDouble(dt.Rows[i]["OEERatio"]);
                        worksheet.Cell(startRow + i, 4).Value = dt.Rows[i]["OKProductRatio"] == DBNull.Value ? 0 : Convert.ToDouble(dt.Rows[i]["OKProductRatio"]);
                        worksheet.Cell(startRow + i, 5).Value = dt.Rows[i]["OutputRatio"] == DBNull.Value ? 0 : Convert.ToDouble(dt.Rows[i]["OutputRatio"]);
                        worksheet.Cell(startRow + i, 6).Value = dt.Rows[i]["ActivityRatio"] == DBNull.Value ? 0 : Convert.ToDouble(dt.Rows[i]["ActivityRatio"]);
                    }

                    if (dt.Rows.Count > 0)
                    {
                        var dataRange = worksheet.Range(startRow, 1, startRow + dt.Rows.Count - 1, 6);
                        dataRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                        dataRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                        worksheet.Range(startRow, 3, startRow + dt.Rows.Count - 1, 6)
                            .Style.NumberFormat.Format = "0.00";
                    }

                    worksheet.Columns("A:F").AdjustToContents();
                    workbook.SaveAs(exportPath);
                }

                MessageBox.Show($"Export Excel Success in {exportPath}!", "Notification");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Export Excel Fail: " + ex.Message, "ERROR");
            }
        }
        #region Events
        private async Task UpdateLineChartData550B()
        {
            try
            {

                int selectedMonth = SelectedMonth;
                int selectedYear = SelectedYear;

                int currentMonth = DateTime.Now.Month;
                int currentYear = DateTime.Now.Year;
                int currentDay = DateTime.Now.Day;

                int daysInSelectedMonth = DateTime.DaysInMonth(selectedYear, selectedMonth);

                // Check tương lai
                if (selectedYear > currentYear || (selectedYear == currentYear && selectedMonth > currentMonth))
                {
                    MessageBox.Show($"No data for {selectedMonth}/{selectedYear}", "Notifycation", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
                int daysToLoad = (selectedYear == currentYear && selectedMonth == currentMonth)
    ? currentDay
    : daysInSelectedMonth;
                var chartData = await Task.Run(() =>
                {
                    var values1 = new ChartValues<ObservableValue>();
                    var values2 = new ChartValues<ObservableValue>();
                    var values3 = new ChartValues<ObservableValue>();
                    var values4 = new ChartValues<ObservableValue>();

                    for (int i = 0; i <= daysToLoad; i++)
                    {
                        if (i == 0)
                        {
                            values1.Add(new ObservableValue(0));
                            values2.Add(new ObservableValue(0));
                            values3.Add(new ObservableValue(0));
                            values4.Add(new ObservableValue(0));
                        }
                        else
                        {
                            DateTime dateTime = new DateTime(SelectedYear, SelectedMonth, i);
                            // Giả sử bạn có class Calculate_Class như HomeViewModel
                            values1.Add(new ObservableValue(new Calculate_Class().CalculateOEEByLine(dateTime, LineID550B))); // 2 là Line960B
                            values2.Add(new ObservableValue(new Calculate_Class().CalculateOKProductRatioByLine(dateTime, LineID550B))); // OK Product Ratio nếu có hàm riêng thì thay đổi
                            values3.Add(new ObservableValue(new Calculate_Class().CalculateOutputRatioByLine(dateTime, LineID550B)));
                            values4.Add(new ObservableValue(new Calculate_Class().CalculateActivityRatioByLine(dateTime, LineID550B))); // Activity Ratio nếu có hàm riêng thì thay đổi
                        }
                    }

                    return new Tuple<ChartValues<ObservableValue>, ChartValues<ObservableValue>, ChartValues<ObservableValue>, ChartValues<ObservableValue>>(
                        values1, values2, values3, values4);
                });

                ValuesOEE550B = chartData.Item1;
                ValuesOK550B = chartData.Item2;
                ValuesOutput550B = chartData.Item3;
                ValuesActive550B = chartData.Item4;

                await Task.Run(() =>
                {
                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        SeriesCollection1 = new SeriesCollection
                        {
                            new LineSeries
                            {
                                Title = "OEE Ratio",
                                Values = ValuesOEE550B,
                                PointGeometry = DefaultGeometries.Circle,
                                Stroke = System.Windows.Media.Brushes.Red,
                                PointGeometrySize = 8,
                                LineSmoothness = 0.2, // Độ mượt của đường
                                Fill = System.Windows.Media.Brushes.Transparent
                            },
                            new LineSeries
                            {
                                Title = "OK Product Ratio",
                                Values = ValuesOK550B,
                                PointGeometry = DefaultGeometries.Circle,
                                Stroke = System.Windows.Media.Brushes.DarkOrange,
                                PointGeometrySize = 8,
                                LineSmoothness = 0.2, // Độ mượt của đường
                                Fill = System.Windows.Media.Brushes.Transparent
                            },
                            new LineSeries
                            {
                                Title = "Output Ratio",
                                Values = ValuesOutput550B,
                                PointGeometry = DefaultGeometries.Circle,
                                Stroke = System.Windows.Media.Brushes.Green,
                                PointGeometrySize = 8,
                                LineSmoothness = 0.2, // Độ mượt của đường
                                Fill = System.Windows.Media.Brushes.Transparent
                            },
                            new LineSeries
                            {
                                Title = "Activity Ratio",
                                Values = ValuesActive550B,
                                PointGeometry = DefaultGeometries.Circle,
                                Stroke = System.Windows.Media.Brushes.Purple,
                                PointGeometrySize = 8,
                                LineSmoothness = 0.2, // Độ mượt của đường
                                Fill = System.Windows.Media.Brushes.Transparent
                            }
                        };
                    });
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating line chart data: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private async Task UpdateLineChartData960B()
        {
            try
            {

                int selectedMonth = SelectedMonth;
                int selectedYear = SelectedYear;

                int currentMonth = DateTime.Now.Month;
                int currentYear = DateTime.Now.Year;
                int currentDay = DateTime.Now.Day;

                int daysInSelectedMonth = DateTime.DaysInMonth(selectedYear, selectedMonth);

                // Check tương lai
                if (selectedYear > currentYear || (selectedYear == currentYear && selectedMonth > currentMonth))
                {
                    MessageBox.Show($"No data for {selectedMonth}/{selectedYear}", "Notifycation", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
                int daysToLoad = (selectedYear == currentYear && selectedMonth == currentMonth)
    ? currentDay
    : daysInSelectedMonth;
                var chartData = await Task.Run(() =>
                {
                    var values1 = new ChartValues<ObservableValue>();
                    var values2 = new ChartValues<ObservableValue>();
                    var values3 = new ChartValues<ObservableValue>();
                    var values4 = new ChartValues<ObservableValue>();

                    for (int i = 0; i <= daysToLoad; i++)
                    {
                        if (i == 0)
                        {
                            values1.Add(new ObservableValue(0));
                            values2.Add(new ObservableValue(0));
                            values3.Add(new ObservableValue(0));
                            values4.Add(new ObservableValue(0));
                        }
                        else
                        {
                            DateTime dateTime = new DateTime(SelectedYear, SelectedMonth, i);
                            // Giả sử bạn có class Calculate_Class như HomeViewModel
                            values1.Add(new ObservableValue(new Calculate_Class().CalculateOEEByLine(dateTime, LineID960B))); // 2 là Line960B
                            values2.Add(new ObservableValue(new Calculate_Class().CalculateOKProductRatioByLine(dateTime, LineID960B))); // OK Product Ratio nếu có hàm riêng thì thay đổi
                            values3.Add(new ObservableValue(new Calculate_Class().CalculateOutputRatioByLine(dateTime, LineID960B)));
                            values4.Add(new ObservableValue(new Calculate_Class().CalculateActivityRatioByLine(dateTime, LineID960B))); // Activity Ratio nếu có hàm riêng thì thay đổi
                        }
                    }

                    return new Tuple<ChartValues<ObservableValue>, ChartValues<ObservableValue>, ChartValues<ObservableValue>, ChartValues<ObservableValue>>(
                        values1, values2, values3, values4);
                });

                ValuesOEE960B = chartData.Item1;
                ValuesOK960B = chartData.Item2;
                ValuesOutput960B = chartData.Item3;
                ValuesActive960B = chartData.Item4;

                await Task.Run(() =>
                {
                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        SeriesCollection2 = new SeriesCollection
                        {
                            new LineSeries
                            {
                                Title = "OEE Ratio",
                                Values = ValuesOEE960B,
                                PointGeometry = DefaultGeometries.Circle,
                                Stroke = System.Windows.Media.Brushes.Red,
                                PointGeometrySize = 8,
                                LineSmoothness = 0.2, // Độ mượt của đường
                                Fill = System.Windows.Media.Brushes.Transparent
                            },
                            new LineSeries
                            {
                                Title = "OK Product Ratio",
                                Values = ValuesOK960B,
                                PointGeometry = DefaultGeometries.Circle,
                                Stroke = System.Windows.Media.Brushes.DarkOrange,
                                PointGeometrySize = 8,
                                LineSmoothness = 0.2, // Độ mượt của đường
                                Fill = System.Windows.Media.Brushes.Transparent
                            },
                            new LineSeries
                            {
                                Title = "Output Ratio",
                                Values = ValuesOutput960B,
                                PointGeometry = DefaultGeometries.Circle,
                                Stroke = System.Windows.Media.Brushes.Green,
                                PointGeometrySize = 8,
                                LineSmoothness = 0.2, // Độ mượt của đường
                                Fill = System.Windows.Media.Brushes.Transparent
                            },
                            new LineSeries
                            {
                                Title = "Activity Ratio",
                                Values = ValuesActive960B,
                                PointGeometry = DefaultGeometries.Circle,
                                Stroke = System.Windows.Media.Brushes.Purple,
                                PointGeometrySize = 8,
                                LineSmoothness = 0.2, // Độ mượt của đường
                                Fill = System.Windows.Media.Brushes.Transparent
                            }
                        };
                    });
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating line chart data: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private async Task UpdateLineChartData400B()
        {
            try
            {

                int selectedMonth = SelectedMonth;
                int selectedYear = SelectedYear;

                int currentMonth = DateTime.Now.Month;
                int currentYear = DateTime.Now.Year;
                int currentDay = DateTime.Now.Day;

                int daysInSelectedMonth = DateTime.DaysInMonth(selectedYear, selectedMonth);

                // Check tương lai
                if (selectedYear > currentYear || (selectedYear == currentYear && selectedMonth > currentMonth))
                {
                    MessageBox.Show($"No data for {selectedMonth}/{selectedYear}", "Notifycation", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
                int daysToLoad = (selectedYear == currentYear && selectedMonth == currentMonth)
    ? currentDay
    : daysInSelectedMonth;
                var chartData = await Task.Run(() =>
                {
                    var values1 = new ChartValues<ObservableValue>();
                    var values2 = new ChartValues<ObservableValue>();
                    var values3 = new ChartValues<ObservableValue>();
                    var values4 = new ChartValues<ObservableValue>();

                    for (int i = 0; i <= daysToLoad; i++)
                    {
                        if (i == 0)
                        {
                            values1.Add(new ObservableValue(0));
                            values2.Add(new ObservableValue(0));
                            values3.Add(new ObservableValue(0));
                            values4.Add(new ObservableValue(0));
                        }
                        else
                        {
                            DateTime dateTime = new DateTime(SelectedYear, SelectedMonth, i);
                            // Giả sử bạn có class Calculate_Class như HomeViewModel
                            values1.Add(new ObservableValue(new Calculate_Class().CalculateOEEByLine(dateTime, LineID400B))); // 2 là Line960B
                            values2.Add(new ObservableValue(new Calculate_Class().CalculateOKProductRatioByLine(dateTime, LineID400B))); // OK Product Ratio nếu có hàm riêng thì thay đổi
                            values3.Add(new ObservableValue(new Calculate_Class().CalculateOutputRatioByLine(dateTime, LineID400B)));
                            values4.Add(new ObservableValue(new Calculate_Class().CalculateActivityRatioByLine(dateTime, LineID400B))); // Activity Ratio nếu có hàm riêng thì thay đổi
                        }
                    }

                    return new Tuple<ChartValues<ObservableValue>, ChartValues<ObservableValue>, ChartValues<ObservableValue>, ChartValues<ObservableValue>>(
                        values1, values2, values3, values4);
                });

                ValuesOEE400B = chartData.Item1;
                ValuesOK400B = chartData.Item2;
                ValuesOutput400B = chartData.Item3;
                ValuesActive400B = chartData.Item4;

                await Task.Run(() =>
                {
                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        SeriesCollection3 = new SeriesCollection
                        {
                            new LineSeries
                            {
                                Title = "OEE Ratio",
                                Values = ValuesOEE400B,
                                PointGeometry = DefaultGeometries.Circle,
                                Stroke = System.Windows.Media.Brushes.Red,
                                PointGeometrySize = 8,
                                LineSmoothness = 0.2, // Độ mượt của đường
                                Fill = System.Windows.Media.Brushes.Transparent
                            },
                            new LineSeries
                            {
                                Title = "OK Product Ratio",
                                Values = ValuesOK400B,
                                PointGeometry = DefaultGeometries.Circle,
                                Stroke = System.Windows.Media.Brushes.DarkOrange,
                                PointGeometrySize = 8,
                                LineSmoothness = 0.2, // Độ mượt của đường
                                Fill = System.Windows.Media.Brushes.Transparent
                            },
                            new LineSeries
                            {
                                Title = "Output Ratio",
                                Values = ValuesOutput400B,
                                PointGeometry = DefaultGeometries.Circle,
                                Stroke = System.Windows.Media.Brushes.Green,
                                PointGeometrySize = 8,
                                LineSmoothness = 0.2, // Độ mượt của đường
                                Fill = System.Windows.Media.Brushes.Transparent
                            },
                            new LineSeries
                            {
                                Title = "Activity Ratio",
                                Values = ValuesActive400B,
                                PointGeometry = DefaultGeometries.Circle,
                                Stroke = System.Windows.Media.Brushes.Purple,
                                PointGeometrySize = 8,
                                LineSmoothness = 0.2, // Độ mượt của đường
                                Fill = System.Windows.Media.Brushes.Transparent
                            }
                        };
                    });
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating line chart data: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private async Task UpdateLineChartDataSTL()
        {
            try
            {

                int selectedMonth = SelectedMonth;
                int selectedYear = SelectedYear;

                int currentMonth = DateTime.Now.Month;
                int currentYear = DateTime.Now.Year;
                int currentDay = DateTime.Now.Day;

                int daysInSelectedMonth = DateTime.DaysInMonth(selectedYear, selectedMonth);

                // Check tương lai
                if (selectedYear > currentYear || (selectedYear == currentYear && selectedMonth > currentMonth))
                {
                    MessageBox.Show($"No data for {selectedMonth}/{selectedYear}", "Notifycation", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
                int daysToLoad = (selectedYear == currentYear && selectedMonth == currentMonth)
    ? currentDay
    : daysInSelectedMonth;
                var chartData = await Task.Run(() =>
                {
                    var values1 = new ChartValues<ObservableValue>();
                    var values2 = new ChartValues<ObservableValue>();
                    var values3 = new ChartValues<ObservableValue>();
                    var values4 = new ChartValues<ObservableValue>();

                    for (int i = 0; i <= daysToLoad; i++)
                    {
                        if (i == 0)
                        {
                            values1.Add(new ObservableValue(0));
                            values2.Add(new ObservableValue(0));
                            values3.Add(new ObservableValue(0));
                            values4.Add(new ObservableValue(0));
                        }
                        else
                        {
                            DateTime dateTime = new DateTime(SelectedYear, SelectedMonth, i);
                            // Giả sử bạn có class Calculate_Class như HomeViewModel
                            values1.Add(new ObservableValue(new Calculate_Class().CalculateOEEByLine(dateTime, LineIDSTL))); // 2 là Line960B
                            values2.Add(new ObservableValue(new Calculate_Class().CalculateOKProductRatioByLine(dateTime, LineIDSTL))); // OK Product Ratio nếu có hàm riêng thì thay đổi
                            values3.Add(new ObservableValue(new Calculate_Class().CalculateOutputRatioByLine(dateTime, LineIDSTL)));
                            values4.Add(new ObservableValue(new Calculate_Class().CalculateActivityRatioByLine(dateTime, LineIDSTL))); // Activity Ratio nếu có hàm riêng thì thay đổi
                        }
                    }

                    return new Tuple<ChartValues<ObservableValue>, ChartValues<ObservableValue>, ChartValues<ObservableValue>, ChartValues<ObservableValue>>(
                        values1, values2, values3, values4);
                });

                ValuesOEESTL = chartData.Item1;
                ValuesOKSTL = chartData.Item2;
                ValuesOutputSTL = chartData.Item3;
                ValuesActiveSTL = chartData.Item4;

                await Task.Run(() =>
                {
                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        SeriesCollection4 = new SeriesCollection
                        {
                            new LineSeries
                            {
                                Title = "OEE Ratio",
                                Values = ValuesOEESTL,
                                PointGeometry = DefaultGeometries.Circle,
                                Stroke = System.Windows.Media.Brushes.Red,
                                PointGeometrySize = 8,
                                LineSmoothness = 0.2, // Độ mượt của đường
                                Fill = System.Windows.Media.Brushes.Transparent
                            },
                            new LineSeries
                            {
                                Title = "OK Product Ratio",
                                Values = ValuesOKSTL,
                                PointGeometry = DefaultGeometries.Circle,
                                Stroke = System.Windows.Media.Brushes.DarkOrange,
                                PointGeometrySize = 8,
                                LineSmoothness = 0.2, // Độ mượt của đường
                                Fill = System.Windows.Media.Brushes.Transparent
                            },
                            new LineSeries
                            {
                                Title = "Output Ratio",
                                Values = ValuesOutputSTL,
                                PointGeometry = DefaultGeometries.Circle,
                                Stroke = System.Windows.Media.Brushes.Green,
                                PointGeometrySize = 8,
                                LineSmoothness = 0.2, // Độ mượt của đường
                                Fill = System.Windows.Media.Brushes.Transparent
                            },
                            new LineSeries
                            {
                                Title = "Activity Ratio",
                                Values = ValuesActiveSTL,
                                PointGeometry = DefaultGeometries.Circle,
                                Stroke = System.Windows.Media.Brushes.Purple,
                                PointGeometrySize = 8,
                                LineSmoothness = 0.2, // Độ mượt của đường
                                Fill = System.Windows.Media.Brushes.Transparent
                            }
                        };
                    });
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating line chart data: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private async void UpdateChartData()
        {
            int daysInMonth = DateTime.DaysInMonth(SelectedYear, SelectedMonth);
            int today = DateTime.Now.Day;
            //// Cập nhật biểu đồ
            var chartData = await Task.Run(() =>
            {
                var random = new Random();

                var values1 = new ChartValues<ObservableValue>();
                var values2 = new ChartValues<ObservableValue>();
                var values3 = new ChartValues<ObservableValue>();
                var values4 = new ChartValues<ObservableValue>();

                for (int i = 0; i < today + 1; i++)
                {
                    if(i == 0)
                    {
                        values1.Add(new ObservableValue(0));
                        values2.Add(new ObservableValue(0));
                        values3.Add(new ObservableValue(0));
                        values4.Add(new ObservableValue(0));
                    }
                    else
                    {
                        DateTime dateTime = new DateTime(SelectedYear, SelectedMonth, i);
                        values1.Add(new ObservableValue(calculateClass.CalculateOEELine(dateTime, 1)));
                        values2.Add(new ObservableValue(calculateClass.CalculateOEELine(dateTime, 2)));
                        values3.Add(new ObservableValue(calculateClass.CalculateOEELine(dateTime, 3)));
                        values4.Add(new ObservableValue(calculateClass.CalculateOEELine(dateTime, 4)));
                    }
                    
                }

                return new Tuple<ChartValues<ObservableValue>, ChartValues<ObservableValue>, ChartValues<ObservableValue>, ChartValues<ObservableValue>>(
                    values1, values2, values3, values4);
            });
            //OEE
            ValuesOEE550B = chartData.Item1;
            ValuesOEE960B = chartData.Item2;
            ValuesOEE400B = chartData.Item3;
            ValuesOEESTL = chartData.Item4;


            ValuesOK550B = chartData.Item2;
            ValuesOutput550B = chartData.Item3;
            ValuesActive550B = chartData.Item4;
            SeriesCollection1 = new SeriesCollection
            {
                new LineSeries
                {
                    Title = "Tỷ lệ OEE",
                    Values = ValuesOEE550B,
                    PointGeometry = DefaultGeometries.Circle,
                    Stroke = System.Windows.Media.Brushes.Red,
                    PointGeometrySize = 8,
                    Fill = System.Windows.Media.Brushes.Transparent
                },
                new LineSeries
                {
                    Title = "Tỷ lệ Sản phẩm OK",
                    Values = ValuesOK550B,
                    PointGeometry = DefaultGeometries.Circle,
                    Stroke = System.Windows.Media.Brushes.DarkOrange,
                    PointGeometrySize = 8,
                    Fill = System.Windows.Media.Brushes.Transparent
                },
                new LineSeries
                {
                    Title = "Tỷ lệ Output",
                    Values = ValuesOutput550B,
                    PointGeometry = DefaultGeometries.Circle,
                    Stroke = System.Windows.Media.Brushes.Green,
                    PointGeometrySize = 8,
                    Fill = System.Windows.Media.Brushes.Transparent
                },
                new LineSeries
                {
                    Title = "Tỷ lệ Hoạt động",
                    Values = ValuesActive550B,
                    PointGeometry = DefaultGeometries.Circle,
                    Stroke = System.Windows.Media.Brushes.Purple,
                    PointGeometrySize = 8,
                    Fill = System.Windows.Media.Brushes.Transparent
                }
            };
            SeriesCollection2 = new SeriesCollection
            {
                new LineSeries
                {
                    Title = "Tỷ lệ OEE",
                    Values = ValuesOEE960B,
                    PointGeometry = DefaultGeometries.Circle,
                    Stroke = System.Windows.Media.Brushes.Red,
                    PointGeometrySize = 8,
                    Fill = System.Windows.Media.Brushes.Transparent
                },
                new LineSeries
                {
                    Title = "Tỷ lệ Sản phẩm OK",
                    Values = ValuesOK550B,
                    PointGeometry = DefaultGeometries.Circle,
                    Stroke = System.Windows.Media.Brushes.DarkOrange,
                    PointGeometrySize = 8,
                    Fill = System.Windows.Media.Brushes.Transparent
                },
                new LineSeries
                {
                    Title = "Tỷ lệ Output",
                    Values = ValuesOutput550B,
                    PointGeometry = DefaultGeometries.Circle,
                    Stroke = System.Windows.Media.Brushes.Green,
                    PointGeometrySize = 8,
                    Fill = System.Windows.Media.Brushes.Transparent
                },
                new LineSeries
                {
                    Title = "Tỷ lệ Hoạt động",
                    Values = ValuesActive550B,
                    PointGeometry = DefaultGeometries.Circle,
                    Stroke = System.Windows.Media.Brushes.Purple,
                    PointGeometrySize = 8,
                    Fill = System.Windows.Media.Brushes.Transparent
                }
            };
            SeriesCollection3 = new SeriesCollection
            {
                new LineSeries
                {
                    Title = "Tỷ lệ OEE",
                    Values = ValuesOEE400B,
                    PointGeometry = DefaultGeometries.Circle,
                    Stroke = System.Windows.Media.Brushes.Red,
                    PointGeometrySize = 8,
                    Fill = System.Windows.Media.Brushes.Transparent
                },
                new LineSeries
                {
                    Title = "Tỷ lệ Sản phẩm OK",
                    Values = ValuesOK550B,
                    PointGeometry = DefaultGeometries.Circle,
                    Stroke = System.Windows.Media.Brushes.DarkOrange,
                    PointGeometrySize = 8,
                    Fill = System.Windows.Media.Brushes.Transparent
                },
                new LineSeries
                {
                    Title = "Tỷ lệ Output",
                    Values = ValuesOutput550B,
                    PointGeometry = DefaultGeometries.Circle,
                    Stroke = System.Windows.Media.Brushes.Green,
                    PointGeometrySize = 8,
                    Fill = System.Windows.Media.Brushes.Transparent
                },
                new LineSeries
                {
                    Title = "Tỷ lệ Hoạt động",
                    Values = ValuesActive550B,
                    PointGeometry = DefaultGeometries.Circle,
                    Stroke = System.Windows.Media.Brushes.Purple,
                    PointGeometrySize = 8,
                    Fill = System.Windows.Media.Brushes.Transparent
                }
            };
            SeriesCollection4 = new SeriesCollection
            {
                new LineSeries
                {
                    Title = "Tỷ lệ OEE",
                    Values = ValuesOEESTL,
                    PointGeometry = DefaultGeometries.Circle,
                    Stroke = System.Windows.Media.Brushes.Red,
                    PointGeometrySize = 8,
                    Fill = System.Windows.Media.Brushes.Transparent
                },
                new LineSeries
                {
                    Title = "Tỷ lệ Sản phẩm OK",
                    Values = ValuesOK550B,
                    PointGeometry = DefaultGeometries.Circle,
                    Stroke = System.Windows.Media.Brushes.DarkOrange,
                    PointGeometrySize = 8,
                    Fill = System.Windows.Media.Brushes.Transparent
                },
                new LineSeries
                {
                    Title = "Tỷ lệ Output",
                    Values = ValuesOutput550B,
                    PointGeometry = DefaultGeometries.Circle,
                    Stroke = System.Windows.Media.Brushes.Green,
                    PointGeometrySize = 8,
                    Fill = System.Windows.Media.Brushes.Transparent
                },
                new LineSeries
                {
                    Title = "Tỷ lệ Hoạt động",
                    Values = ValuesActive550B,
                    PointGeometry = DefaultGeometries.Circle,
                    Stroke = System.Windows.Media.Brushes.Purple,
                    PointGeometrySize = 8,
                    Fill = System.Windows.Media.Brushes.Transparent
                }
            };
        }

        private async Task UpdateChartOEE550BDataAsync()
        {
            int daysInMonth = DateTime.DaysInMonth(SelectedYear, SelectedMonth);
            int today = DateTime.Now.Day;
            var value = await Task.Run(() =>
            {
                var values = new ChartValues<ObservableValue>();
                for (int i = 0; i < today + 1; i++)
                {
                    if (i == 0)
                    {
                        values.Add(new ObservableValue(0));
                    }
                    else
                    {
                        DateTime dateTime = new DateTime(SelectedYear, SelectedMonth, i);
                        values.Add(new ObservableValue(calculateClass.CalculateOEELine(dateTime, 1)));
                    }
                }
                return values;
            });
            ValuesOEE550B = value;
        }

        public void UpdateTodayOEE550B()
        {
            int today = DateTime.Now.Day;
            double newValue = calculateClass.CalculateOEELine(DateTime.Today, 1);

            // Đảm bảo ValuesOEE550B đã có đủ phần tử
            if (ValuesOEE550B != null && ValuesOEE550B.Count > today)
            {
                ValuesOEE550B[today].Value = newValue;
            }
            else
            {
                // Nếu chưa có, có thể cần khởi tạo lại hoặc thêm phần tử cho đủ
                while (ValuesOEE550B.Count <= today)
                    ValuesOEE550B.Add(new ObservableValue(0));
                ValuesOEE550B[today].Value = newValue;
            }
        }
        public void UpdateTodayOEE960B()
        {
            int today = DateTime.Now.Day;
            double newValue = calculateClass.CalculateOEELine(DateTime.Today, 2);

            // Đảm bảo ValuesOEE550B đã có đủ phần tử
            if (ValuesOEE960B != null && ValuesOEE960B.Count > today)
            {
                ValuesOEE960B[today].Value = newValue;
            }
            else
            {
                // Nếu chưa có, có thể cần khởi tạo lại hoặc thêm phần tử cho đủ
                while (ValuesOEE960B.Count <= today)
                    ValuesOEE960B.Add(new ObservableValue(0));
                ValuesOEE960B[today].Value = newValue;
            }
        }
        public void UpdateTodayOEE400B()
        {
            int today = DateTime.Now.Day;
            double newValue = calculateClass.CalculateOEELine(DateTime.Today, 3);

            // Đảm bảo ValuesOEE550B đã có đủ phần tử
            if (ValuesOEE400B != null && ValuesOEE400B.Count > today)
            {
                ValuesOEE400B[today].Value = newValue;
            }
            else
            {
                // Nếu chưa có, có thể cần khởi tạo lại hoặc thêm phần tử cho đủ
                while (ValuesOEE400B.Count <= today)
                    ValuesOEE400B.Add(new ObservableValue(0));
                ValuesOEE400B[today].Value = newValue;
            }
        }
        public void UpdateTodayOEESTL()
        {
            int today = DateTime.Now.Day;
            double newValue = calculateClass.CalculateOEELine(DateTime.Today, 4);

            // Đảm bảo ValuesOEE550B đã có đủ phần tử
            if (ValuesOEESTL != null && ValuesOEESTL.Count > today)
            {
                ValuesOEESTL[today].Value = newValue;
            }
            else
            {
                // Nếu chưa có, có thể cần khởi tạo lại hoặc thêm phần tử cho đủ
                while (ValuesOEESTL.Count <= today)
                    ValuesOEESTL.Add(new ObservableValue(0));
                ValuesOEESTL[today].Value = newValue;
            }
        }
        public void UpdateTodayOutput_550B()
        {
            int today = DateTime.Now.Day;
            double newValue = calculateClass.CalculatorOutputLine(DateTime.Today, 1);

            // Đảm bảo ValuesOEE550B đã có đủ phần tử
            if (ValuesOutput550B != null && ValuesOutput550B.Count > today)
            {
                ValuesOutput550B[today].Value = newValue;
            }
            else
            {
                // Nếu chưa có, có thể cần khởi tạo lại hoặc thêm phần tử cho đủ
                while (ValuesOutput550B.Count <= today)
                    ValuesOutput550B.Add(new ObservableValue(0));
                ValuesOutput550B[today].Value = newValue;
            }
        }
        public void UpdateTodayOutput_960B()
        {
            int today = DateTime.Now.Day;
            double newValue = calculateClass.CalculatorOutputLine(DateTime.Today, 2);

            // Đảm bảo ValuesOEE550B đã có đủ phần tử
            if (ValuesOutput960B != null && ValuesOutput960B.Count > today)
            {
                ValuesOutput960B[today].Value = newValue;
            }
            else
            {
                // Nếu chưa có, có thể cần khởi tạo lại hoặc thêm phần tử cho đủ
                while (ValuesOutput960B.Count <= today)
                    ValuesOutput960B.Add(new ObservableValue(0));
                ValuesOutput960B[today].Value = newValue;
            }
        }
        private async Task TodayUpdateChartOEE550BDataAsync()
        {
            int daysInMonth = DateTime.DaysInMonth(SelectedYear, SelectedMonth);
            //int today = DateTime.Now.Day;
            DateTime today = DateTime.Today;
            var value = await Task.Run(() =>
            {
                return new ObservableValue(calculateClass.CalculateOEELine(today,1));
            });
            ValuesOEE550B = new ChartValues<ObservableValue> { value };
        }

        private async Task TodayUpdateChartOEE960BDataAsync()
        {
            int daysInMonth = DateTime.DaysInMonth(SelectedYear, SelectedMonth);
            //int today = DateTime.Now.Day;
            DateTime today = DateTime.Today;
            var value = await Task.Run(() =>
            {
                return new ObservableValue(calculateClass.CalculateOEELine(today, 2));
            });
            ValuesOEE960B = new ChartValues<ObservableValue> { value };
        }
        private async Task TodayUpdateChartOEE400BDataAsync()
        {
            int daysInMonth = DateTime.DaysInMonth(SelectedYear, SelectedMonth);
            //int today = DateTime.Now.Day;
            DateTime today = DateTime.Today;
            var value = await Task.Run(() =>
            {
                return new ObservableValue(calculateClass.CalculateOEELine(today, 3));
            });
            ValuesOEE400B = new ChartValues<ObservableValue> { value };
        }
        private async Task TodayUpdateChartOEESTLDataAsync()
        {
            int daysInMonth = DateTime.DaysInMonth(SelectedYear, SelectedMonth);
            //int today = DateTime.Now.Day;
            DateTime today = DateTime.Today;
            var value = await Task.Run(() =>
            {
                return new ObservableValue(calculateClass.CalculateOEELine(today, 2));
            });
            ValuesOEESTL = new ChartValues<ObservableValue> { value };
        }
        private async void UpdateChartPeriodData()
        {
            var data550B = await Task.Run(() => GetChartDataByLineName("Line550B"));
            var data400B = await Task.Run(() => GetChartDataByLineName("Line400B"));
            var data960B = await Task.Run(() => GetChartDataByLineName("Line960B"));
            var dataSTL = await Task.Run(() => GetChartDataByLineName("LineSTL"));

            ValuesOEE550B = data550B.Item1;
            ValuesOK550B = data550B.Item2;
            ValuesOutput550B = data550B.Item3;
            ValuesActive550B = data550B.Item4;

            ValuesOEE400B = data400B.Item1;
            ValuesOK400B = data400B.Item2;
            ValuesOutput400B = data400B.Item3;
            ValuesActive400B = data400B.Item4;

            ValuesOEE960B = data960B.Item1;
            ValuesOK960B = data960B.Item2;
            ValuesOutput960B = data960B.Item3;
            ValuesActive960B = data960B.Item4;

            ValuesOEESTL = dataSTL.Item1;
            ValuesOKSTL = dataSTL.Item2;
            ValuesOutputSTL = dataSTL.Item3;
            ValuesActiveSTL = dataSTL.Item4;

            SeriesCollection550BPeriod = new SeriesCollection
    {
        new LineSeries
        {
            Title = "Tỷ lệ OEE",
            Values = ValuesOEE550B,
            PointGeometry = DefaultGeometries.Circle,
            Stroke = System.Windows.Media.Brushes.Red,
            PointGeometrySize = 8,
            Fill = System.Windows.Media.Brushes.Transparent
        },
        new LineSeries
        {
            Title = "Tỷ lệ Sản phẩm OK",
            Values = ValuesOK550B,
            PointGeometry = DefaultGeometries.Circle,
            Stroke = System.Windows.Media.Brushes.DarkOrange,
            PointGeometrySize = 8,
            Fill = System.Windows.Media.Brushes.Transparent
        },
        new LineSeries
        {
            Title = "Tỷ lệ Output",
            Values = ValuesOutput550B,
            PointGeometry = DefaultGeometries.Circle,
            Stroke = System.Windows.Media.Brushes.Green,
            PointGeometrySize = 8,
            Fill = System.Windows.Media.Brushes.Transparent
        },
        new LineSeries
        {
            Title = "Tỷ lệ Hoạt động",
            Values = ValuesActive550B,
            PointGeometry = DefaultGeometries.Circle,
            Stroke = System.Windows.Media.Brushes.Purple,
            PointGeometrySize = 8,
            Fill = System.Windows.Media.Brushes.Transparent
        }
    };

            SeriesCollection400BPeriod = new SeriesCollection
    {
        new LineSeries
        {
            Title = "Tỷ lệ OEE",
            Values = ValuesOEE400B,
            PointGeometry = DefaultGeometries.Circle,
            Stroke = System.Windows.Media.Brushes.Red,
            PointGeometrySize = 8,
            Fill = System.Windows.Media.Brushes.Transparent
        },
        new LineSeries
        {
            Title = "Tỷ lệ Sản phẩm OK",
            Values = ValuesOK400B,
            PointGeometry = DefaultGeometries.Circle,
            Stroke = System.Windows.Media.Brushes.DarkOrange,
            PointGeometrySize = 8,
            Fill = System.Windows.Media.Brushes.Transparent
        },
        new LineSeries
        {
            Title = "Tỷ lệ Output",
            Values = ValuesOutput400B,
            PointGeometry = DefaultGeometries.Circle,
            Stroke = System.Windows.Media.Brushes.Green,
            PointGeometrySize = 8,
            Fill = System.Windows.Media.Brushes.Transparent
        },
        new LineSeries
        {
            Title = "Tỷ lệ Hoạt động",
            Values = ValuesActive400B,
            PointGeometry = DefaultGeometries.Circle,
            Stroke = System.Windows.Media.Brushes.Purple,
            PointGeometrySize = 8,
            Fill = System.Windows.Media.Brushes.Transparent
        }
    };

            SeriesCollection960BPeriod = new SeriesCollection
    {
        new LineSeries
        {
            Title = "Tỷ lệ OEE",
            Values = ValuesOEE960B,
            PointGeometry = DefaultGeometries.Circle,
            Stroke = System.Windows.Media.Brushes.Red,
            PointGeometrySize = 8,
            Fill = System.Windows.Media.Brushes.Transparent
        },
        new LineSeries
        {
            Title = "Tỷ lệ Sản phẩm OK",
            Values = ValuesOK960B,
            PointGeometry = DefaultGeometries.Circle,
            Stroke = System.Windows.Media.Brushes.DarkOrange,
            PointGeometrySize = 8,
            Fill = System.Windows.Media.Brushes.Transparent
        },
        new LineSeries
        {
            Title = "Tỷ lệ Output",
            Values = ValuesOutput960B,
            PointGeometry = DefaultGeometries.Circle,
            Stroke = System.Windows.Media.Brushes.Green,
            PointGeometrySize = 8,
            Fill = System.Windows.Media.Brushes.Transparent
        },
        new LineSeries
        {
            Title = "Tỷ lệ Hoạt động",
            Values = ValuesActive960B,
            PointGeometry = DefaultGeometries.Circle,
            Stroke = System.Windows.Media.Brushes.Purple,
            PointGeometrySize = 8,
            Fill = System.Windows.Media.Brushes.Transparent
        }
    };

            SeriesCollectionSTLPeriod = new SeriesCollection
    {
        new LineSeries
        {
            Title = "Tỷ lệ OEE",
            Values = ValuesOEESTL,
            PointGeometry = DefaultGeometries.Circle,
            Stroke = System.Windows.Media.Brushes.Red,
            PointGeometrySize = 8,
            Fill = System.Windows.Media.Brushes.Transparent
        },
        new LineSeries
        {
            Title = "Tỷ lệ Sản phẩm OK",
            Values = ValuesOKSTL,
            PointGeometry = DefaultGeometries.Circle,
            Stroke = System.Windows.Media.Brushes.DarkOrange,
            PointGeometrySize = 8,
            Fill = System.Windows.Media.Brushes.Transparent
        },
        new LineSeries
        {
            Title = "Tỷ lệ Output",
            Values = ValuesOutputSTL,
            PointGeometry = DefaultGeometries.Circle,
            Stroke = System.Windows.Media.Brushes.Green,
            PointGeometrySize = 8,
            Fill = System.Windows.Media.Brushes.Transparent
        },
        new LineSeries
        {
            Title = "Tỷ lệ Hoạt động",
            Values = ValuesActiveSTL,
            PointGeometry = DefaultGeometries.Circle,
            Stroke = System.Windows.Media.Brushes.Purple,
            PointGeometrySize = 8,
            Fill = System.Windows.Media.Brushes.Transparent
        }
    };
        }
        private Tuple<
     ChartValues<ObservableValue>,
     ChartValues<ObservableValue>,
     ChartValues<ObservableValue>,
     ChartValues<ObservableValue>>
 GetChartDataByLineName(string lineName)
        {
            var values1 = new ChartValues<ObservableValue>();
            var values2 = new ChartValues<ObservableValue>();
            var values3 = new ChartValues<ObservableValue>();
            var values4 = new ChartValues<ObservableValue>();

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string query = @"
           SELECT 
                YEAR(d.Days) AS Year,
                AVG(CAST(d.OEERatio AS FLOAT)) AS OEERatio,
                AVG(CAST(d.OKProductRatio AS FLOAT)) AS OKProductRatio,
                AVG(CAST(d.OutputRatio AS FLOAT)) AS OutputRatio,
                AVG(CAST(d.ActivityRatio AS FLOAT)) AS ActivityRatio
            FROM DayValues d
            INNER JOIN machine m ON d.MachineID = m.MachineID
            INNER JOIN productionline p ON m.LineID = p.LineID
            WHERE YEAR(d.Days) BETWEEN @yearStart AND @yearEnd
              AND p.LineName = @lineName
            GROUP BY YEAR(d.Days)
            ORDER BY Year";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@yearStart", SelectedYearStart);
                    cmd.Parameters.AddWithValue("@yearEnd", SelectedYearEnd);
                    cmd.Parameters.AddWithValue("@lineName", lineName);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            values1.Add(new ObservableValue(reader["OEERatio"] == DBNull.Value ? 0 : Math.Round(Convert.ToDouble(reader["OEERatio"]), 2)));
                            values2.Add(new ObservableValue(reader["OKProductRatio"] == DBNull.Value ? 0 : Math.Round(Convert.ToDouble(reader["OKProductRatio"]), 2)));
                            values3.Add(new ObservableValue(reader["OutputRatio"] == DBNull.Value ? 0 : Math.Round(Convert.ToDouble(reader["OutputRatio"]), 2)));
                            values4.Add(new ObservableValue(reader["ActivityRatio"] == DBNull.Value ? 0 : Math.Round(Convert.ToDouble(reader["ActivityRatio"]), 2)));
                        }
                    }
                }
            }

            return new Tuple<
                ChartValues<ObservableValue>,
                ChartValues<ObservableValue>,
                ChartValues<ObservableValue>,
                ChartValues<ObservableValue>
            >(values1, values2, values3, values4);
        }
        //private string connectionString = "server=localhost;port=3306;database=sdvn;uid=root;password=1234;SslMode=None;";
        string connectionString = "";
        public MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }
        public void InsertLineName(string LineName)
        {
            using (MySqlConnection con = GetConnection())
            {
                con.Open();
                string query = "INSERT INTO productionline(LineName) Values (@LineName)";
                using (MySqlCommand cmd = new MySqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@LineName", LineName);
                    cmd.ExecuteNonQuery();
                } 
            }
        }
        private void ApplyChanges()
        {  
            switch (SelectedOption)
            {
                case "All":
                    Application.Current.Dispatcher.InvokeAsync(async () =>
                    {
                        try
                        {
                            
                           // loadingView.Show();
                            await Task.Yield();
                            await Application.Current.Dispatcher.InvokeAsync(() => { }, DispatcherPriority.Render);
                            await UpdateLineChartData550B();
                            await UpdateLineChartData960B();
                            await UpdateLineChartData400B();
                            await UpdateLineChartDataSTL();
                            await Application.Current.Dispatcher.InvokeAsync(() => { }, DispatcherPriority.ApplicationIdle);
                        }
                        catch (Exception ex) { }
                        finally
                        {
                            //await Task.Delay(500);
                            loadingView.Close();
                        }
                    });
                    break;
                case "OEE Ratio":
                        SeriesCollection1 = new SeriesCollection
                        {
                            new LineSeries
                            {
                                Title = "Tỷ lệ OEE",
                                Values = ValuesOEE550B,
                                PointGeometry = DefaultGeometries.Circle,
                                Stroke = System.Windows.Media.Brushes.Red,
                                PointGeometrySize = 8,
                                Fill = System.Windows.Media.Brushes.Transparent
                            }
                        };
                        SeriesCollection2 = new SeriesCollection
                        {
                            new LineSeries
                            {
                                Title = "Tỷ lệ OEE",
                                Values = ValuesOEE550B,
                                PointGeometry = DefaultGeometries.Circle,
                                Stroke = System.Windows.Media.Brushes.Red,
                                PointGeometrySize = 8,
                                Fill = System.Windows.Media.Brushes.Transparent
                            }
                        };
                        SeriesCollection3 = new SeriesCollection
                        {
                            new LineSeries
                            {
                                Title = "Tỷ lệ OEE",
                                Values = ValuesOEE550B,
                                PointGeometry = DefaultGeometries.Circle,
                                Stroke = System.Windows.Media.Brushes.Red,
                                PointGeometrySize = 8,
                                Fill = System.Windows.Media.Brushes.Transparent
                            }
                        };
                        SeriesCollection4 = new SeriesCollection
                        {
                            new LineSeries
                            {
                                Title = "Tỷ lệ OEE",
                                Values = ValuesOEE550B,
                                PointGeometry = DefaultGeometries.Circle,
                                Stroke = System.Windows.Media.Brushes.Red,
                                PointGeometrySize = 8,
                                Fill = System.Windows.Media.Brushes.Transparent
                            }
                        };
                        break;

                case "OK Product Ratio":
                        SeriesCollection1 = new SeriesCollection
                        {
                            new LineSeries
                            {
                                Title = "Tỷ lệ Sản phẩm OK",
                                Values = ValuesOK550B,
                                PointGeometry = DefaultGeometries.Circle,
                                Stroke = System.Windows.Media.Brushes.DarkOrange,
                                PointGeometrySize = 8,
                                Fill = System.Windows.Media.Brushes.Transparent
                            }
                        };
                        SeriesCollection2 = new SeriesCollection
                        {
                            new LineSeries
                            {
                                Title = "Tỷ lệ Sản phẩm OK",
                                Values = ValuesOK550B,
                                PointGeometry = DefaultGeometries.Circle,
                                Stroke = System.Windows.Media.Brushes.DarkOrange,
                                PointGeometrySize = 8,
                                Fill = System.Windows.Media.Brushes.Transparent
                            }
                        };
                        SeriesCollection3 = new SeriesCollection
                        {
                            new LineSeries
                            {
                                Title = "Tỷ lệ Sản phẩm OK",
                                Values = ValuesOK550B,
                                PointGeometry = DefaultGeometries.Circle,
                                Stroke = System.Windows.Media.Brushes.DarkOrange,
                                PointGeometrySize = 8,
                                Fill = System.Windows.Media.Brushes.Transparent
                            }
                        };
                        SeriesCollection4 = new SeriesCollection
                        {
                            new LineSeries
                            {
                                Title = "Tỷ lệ Sản phẩm OK",
                                Values = ValuesOK550B,
                                PointGeometry = DefaultGeometries.Circle,
                                Stroke = System.Windows.Media.Brushes.DarkOrange,
                                PointGeometrySize = 8,
                                Fill = System.Windows.Media.Brushes.Transparent
                            }
                        };
                        break;

                case "Output Ratio":
                        SeriesCollection1 = new SeriesCollection
                        {
                            new LineSeries
                            {
                                Title = "Tỷ lệ Output",
                                Values = ValuesOutput550B,
                                PointGeometry = DefaultGeometries.Circle,
                                Stroke = System.Windows.Media.Brushes.Green,
                                PointGeometrySize = 8,
                                Fill = System.Windows.Media.Brushes.Transparent
                            }
                        };
                        SeriesCollection2 = new SeriesCollection
                        {
                            new LineSeries
                            {
                                Title = "Tỷ lệ Output",
                                Values = ValuesOutput550B,
                                PointGeometry = DefaultGeometries.Circle,
                                Stroke = System.Windows.Media.Brushes.Green,
                                PointGeometrySize = 8,
                                Fill = System.Windows.Media.Brushes.Transparent
                            }
                        };
                        SeriesCollection3 = new SeriesCollection
                        {
                            new LineSeries
                            {
                                Title = "Tỷ lệ Output",
                                Values = ValuesOutput550B,
                                PointGeometry = DefaultGeometries.Circle,
                                Stroke = System.Windows.Media.Brushes.Green,
                                PointGeometrySize = 8,
                                Fill = System.Windows.Media.Brushes.Transparent
                            }
                        };
                        SeriesCollection4 = new SeriesCollection
                        {
                            new LineSeries
                            {
                                Title = "Tỷ lệ Output",
                                Values = ValuesOutput550B,
                                PointGeometry = DefaultGeometries.Circle,
                                Stroke = System.Windows.Media.Brushes.Green,
                                PointGeometrySize = 8,
                                Fill = System.Windows.Media.Brushes.Transparent
                            }
                        };
                        break;

                case "Activity Ratio":
                        SeriesCollection1 = new SeriesCollection
                        {
                            new LineSeries
                            {
                                Title = "Tỷ lệ Hoạt động",
                                Values = ValuesActive550B,
                                PointGeometry = DefaultGeometries.Circle,
                                Stroke = System.Windows.Media.Brushes.Purple,
                                PointGeometrySize = 8,
                                Fill = System.Windows.Media.Brushes.Transparent
                            }
                        };
                        SeriesCollection2 = new SeriesCollection
                        {
                            new LineSeries
                            {
                                Title = "Tỷ lệ Hoạt động",
                                Values = ValuesActive550B,
                                PointGeometry = DefaultGeometries.Circle,
                                Stroke = System.Windows.Media.Brushes.Purple,
                                PointGeometrySize = 8,
                                Fill = System.Windows.Media.Brushes.Transparent
                            }
                        };
                        SeriesCollection3 = new SeriesCollection
                        {
                            new LineSeries
                            {
                                Title = "Tỷ lệ Hoạt động",
                                Values = ValuesActive550B,
                                PointGeometry = DefaultGeometries.Circle,
                                Stroke = System.Windows.Media.Brushes.Purple,
                                PointGeometrySize = 8,
                                Fill = System.Windows.Media.Brushes.Transparent
                            }
                        };
                        SeriesCollection4 = new SeriesCollection
                        {
                            new LineSeries
                            {
                                Title = "Tỷ lệ Hoạt động",
                                Values = ValuesActive550B,
                                PointGeometry = DefaultGeometries.Circle,
                                Stroke = System.Windows.Media.Brushes.Purple,
                                PointGeometrySize = 8,
                                Fill = System.Windows.Media.Brushes.Transparent
                            }
                        };
                        break;
                default:
                    break;
            }
        }
        private void ApplyPeriodChanges()
        {
            
            if (SelectedYearEnd >= SelectedYearStart)
            {
                LabelsLine = new ObservableCollection<string>();

                for (int year = SelectedYearStart; year <= SelectedYearEnd; year++)
                {
                    LabelsLine.Add(year.ToString());
                }

                switch (SelectedOptionPeriod)
                {
                    case "All":
                        //UpdateChartData();
                        UpdateChartPeriodData();
                        break;

                    case "OEE Ratio":
                        SeriesCollection550BPeriod = new SeriesCollection
            {
                new LineSeries
                {
                    Title = "Tỷ lệ OEE",
                    Values = ValuesOEE550B,
                    PointGeometry = DefaultGeometries.Circle,
                    Stroke = System.Windows.Media.Brushes.Red,
                    PointGeometrySize = 8,
                    Fill = System.Windows.Media.Brushes.Transparent
                }
            };
                        SeriesCollection960BPeriod = new SeriesCollection
            {
                new LineSeries
                {
                    Title = "Tỷ lệ OEE",
                    Values = ValuesOEE550B,
                    PointGeometry = DefaultGeometries.Circle,
                    Stroke = System.Windows.Media.Brushes.Red,
                    PointGeometrySize = 8,
                    Fill = System.Windows.Media.Brushes.Transparent
                }
            };
                        SeriesCollection400BPeriod = new SeriesCollection
            {
                new LineSeries
                {
                    Title = "Tỷ lệ OEE",
                    Values = ValuesOEE550B,
                    PointGeometry = DefaultGeometries.Circle,
                    Stroke = System.Windows.Media.Brushes.Red,
                    PointGeometrySize = 8,
                    Fill = System.Windows.Media.Brushes.Transparent
                }
            };
                        SeriesCollectionSTLPeriod = new SeriesCollection
            {
                new LineSeries
                {
                    Title = "Tỷ lệ OEE",
                    Values = ValuesOEE550B,
                    PointGeometry = DefaultGeometries.Circle,
                    Stroke = System.Windows.Media.Brushes.Red,
                    PointGeometrySize = 8,
                    Fill = System.Windows.Media.Brushes.Transparent
                }
            };
                        break;

                    case "OK Product Ratio":
                        SeriesCollection550BPeriod = new SeriesCollection
            {
                new LineSeries
                {
                    Title = "Tỷ lệ Sản phẩm OK",
                    Values = ValuesOK550B,
                    PointGeometry = DefaultGeometries.Circle,
                    Stroke = System.Windows.Media.Brushes.DarkOrange,
                    PointGeometrySize = 8,
                    Fill = System.Windows.Media.Brushes.Transparent
                }
            };
                        SeriesCollection960BPeriod = new SeriesCollection
            {
                new LineSeries
                {
                    Title = "Tỷ lệ Sản phẩm OK",
                    Values = ValuesOK550B,
                    PointGeometry = DefaultGeometries.Circle,
                    Stroke = System.Windows.Media.Brushes.DarkOrange,
                    PointGeometrySize = 8,
                    Fill = System.Windows.Media.Brushes.Transparent
                }
            };
                        SeriesCollection400BPeriod = new SeriesCollection
            {
                new LineSeries
                {
                    Title = "Tỷ lệ Sản phẩm OK",
                    Values = ValuesOK550B,
                    PointGeometry = DefaultGeometries.Circle,
                    Stroke = System.Windows.Media.Brushes.DarkOrange,
                    PointGeometrySize = 8,
                    Fill = System.Windows.Media.Brushes.Transparent
                }
            };
                        SeriesCollectionSTLPeriod = new SeriesCollection
            {
                new LineSeries
                {
                    Title = "Tỷ lệ Sản phẩm OK",
                    Values = ValuesOK550B,
                    PointGeometry = DefaultGeometries.Circle,
                    Stroke = System.Windows.Media.Brushes.DarkOrange,
                    PointGeometrySize = 8,
                    Fill = System.Windows.Media.Brushes.Transparent
                }
            };
                        break;

                    case "Output Ratio":
                        SeriesCollection550BPeriod = new SeriesCollection
            {
                new LineSeries
                {
                    Title = "Tỷ lệ Output",
                    Values = ValuesOutput550B,
                    PointGeometry = DefaultGeometries.Circle,
                    Stroke = System.Windows.Media.Brushes.Green,
                    PointGeometrySize = 8,
                    Fill = System.Windows.Media.Brushes.Transparent
                }
            };
                        SeriesCollection960BPeriod = new SeriesCollection
            {
                new LineSeries
                {
                    Title = "Tỷ lệ Output",
                    Values = ValuesOutput550B,
                    PointGeometry = DefaultGeometries.Circle,
                    Stroke = System.Windows.Media.Brushes.Green,
                    PointGeometrySize = 8,
                    Fill = System.Windows.Media.Brushes.Transparent
                }
            };
                        SeriesCollection400BPeriod = new SeriesCollection
            {
                new LineSeries
                {
                    Title = "Tỷ lệ Output",
                    Values = ValuesOutput550B,
                    PointGeometry = DefaultGeometries.Circle,
                    Stroke = System.Windows.Media.Brushes.Green,
                    PointGeometrySize = 8,
                    Fill = System.Windows.Media.Brushes.Transparent
                }
            };
                        SeriesCollectionSTLPeriod = new SeriesCollection
            {
                new LineSeries
                {
                    Title = "Tỷ lệ Output",
                    Values = ValuesOutput550B,
                    PointGeometry = DefaultGeometries.Circle,
                    Stroke = System.Windows.Media.Brushes.Green,
                    PointGeometrySize = 8,
                    Fill = System.Windows.Media.Brushes.Transparent
                }
            };
                        break;

                    case "Activity Ratio":
                        SeriesCollection550BPeriod = new SeriesCollection
            {
                new LineSeries
                {
                    Title = "Tỷ lệ Hoạt động",
                    Values = ValuesActive550B,
                    PointGeometry = DefaultGeometries.Circle,
                    Stroke = System.Windows.Media.Brushes.Purple,
                    PointGeometrySize = 8,
                    Fill = System.Windows.Media.Brushes.Transparent
                }
            };
                        SeriesCollection960BPeriod = new SeriesCollection
            {
                new LineSeries
                {
                    Title = "Tỷ lệ Hoạt động",
                    Values = ValuesActive550B,
                    PointGeometry = DefaultGeometries.Circle,
                    Stroke = System.Windows.Media.Brushes.Purple,
                    PointGeometrySize = 8,
                    Fill = System.Windows.Media.Brushes.Transparent
                }
            };
                        SeriesCollection400BPeriod = new SeriesCollection
            {
                new LineSeries
                {
                    Title = "Tỷ lệ Hoạt động",
                    Values = ValuesActive550B,
                    PointGeometry = DefaultGeometries.Circle,
                    Stroke = System.Windows.Media.Brushes.Purple,
                    PointGeometrySize = 8,
                    Fill = System.Windows.Media.Brushes.Transparent
                }
            };
                        SeriesCollectionSTLPeriod = new SeriesCollection
            {
                new LineSeries
                {
                    Title = "Tỷ lệ Hoạt động",
                    Values = ValuesActive550B,
                    PointGeometry = DefaultGeometries.Circle,
                    Stroke = System.Windows.Media.Brushes.Purple,
                    PointGeometrySize = 8,
                    Fill = System.Windows.Media.Brushes.Transparent
                }
            };
                        break;

                    default:
                        break;
                }
            }
        }

        public void Select550BData()
        {
            using (MySqlConnection con = GetConnection())
            {
                con.Open();
                string query = @"
                                SELECT SUM(d.temperature) AS total_temperature
                                FROM dayvalues d
                                JOIN machine m ON d.machine_id = m.machine_id
                                WHERE m.line_id = @line_id AND d.record_date = @record_date";
                using (MySqlCommand cmd = new MySqlCommand(query, con))
                {
                    //cmd.Parameters.AddWithValue("@LineName");
                    cmd.ExecuteNonQuery();
                }
            }
        }

        //Calculate OEE for each line
        
        double OEE550B, OEE400B, OEE960B, OEESTL;
        private void TimerData_Elapsed(object sender, ElapsedEventArgs e)
        {
            CalculateAllLine();
            Application.Current.Dispatcher.Invoke(() =>
            {
                UpdateTodayOEE550B();
                UpdateTodayOEE960B();
                UpdateTodayOEE400B();
                UpdateTodayOEESTL();
                //UpdateTodayOutput_550B();
                //UpdateChartData();
            });
            //UpdateChartData();
            //OEE550B = calculateClass.OEERatioPercent(DateTime.Now, 1); // Assuming 1 is the MachineID for 550B
        }
        public  void CalculateAllLine()
        {
            OEE550B = calculateClass.CalculateOEELine(DateTime.Now, 1);
            OEE960B = calculateClass.CalculateOEELine(DateTime.Now, 2);
            OEE400B = calculateClass.CalculateOEELine(DateTime.Now, 3);
            OEESTL = calculateClass.CalculateOEELine(DateTime.Now, 4);
            Console.WriteLine($"OEE 550B: {OEE550B}, OEE 960B: {OEE960B}, OEE 400B: {OEE400B}, OEE STL: {OEESTL}");
        }
        #endregion
        #region Commands
        public ICommand ApplyCommand { get; set; }
        public ICommand ApplyPeriodCommand { get; set; }
        public ICommand LoadedWindowCommand { get; set; }
        public ICommand ExcelExportCommand { get; set; }
        public ICommand ExportPeriodCommand { get; set; }
        
        #endregion

        #region Variable
        public TCPServerManager ServerManager { get; private set; }
        Timer timerData;
        Calculate_Class calculateClass = new Calculate_Class();
        MysqlHelper homeMysql = new MysqlHelper();
        #region Line 550B
        private ChartValues<ObservableValue> _valuesOEE550B;
        public ChartValues<ObservableValue> ValuesOEE550B
        {
            get => _valuesOEE550B;
            set
            {
                _valuesOEE550B = value;
                OnPropertyChanged(nameof(ValuesOEE550B));
            }
        }
        private ChartValues<ObservableValue> _valuesOK550B;
        public ChartValues<ObservableValue> ValuesOK550B
        {
            get => _valuesOK550B;
            set
            {
                _valuesOK550B = value;
                OnPropertyChanged(nameof(ValuesOK550B));
            }
        }
        private ChartValues<ObservableValue> _valuesOutput550B;
        public ChartValues<ObservableValue> ValuesOutput550B
        {
            get => _valuesOutput550B;
            set
            {
                _valuesOutput550B = value;
                OnPropertyChanged(nameof(ValuesOutput550B));
            }
        }
        private ChartValues<ObservableValue> _valuesActive550B;
        public ChartValues<ObservableValue> ValuesActive550B
        {
            get => _valuesActive550B;
            set
            {
                _valuesActive550B = value;
                OnPropertyChanged(nameof(ValuesActive550B));
            }
        }
        #endregion
        #region Line 960B
        private ChartValues<ObservableValue> _valuesOEE960B;
        public ChartValues<ObservableValue> ValuesOEE960B
        {
            get => _valuesOEE960B;
            set
            {
                _valuesOEE960B = value;
                OnPropertyChanged(nameof(ValuesOEE960B));
            }
        }
        private ChartValues<ObservableValue> _valuesOK960B;
        public ChartValues<ObservableValue> ValuesOK960B
        {
            get => _valuesOK960B;
            set
            {
                _valuesOK960B = value;
                OnPropertyChanged(nameof(ValuesOK960B));
            }
        }
        private ChartValues<ObservableValue> _valuesOutput960B;
        public ChartValues<ObservableValue> ValuesOutput960B
        {
            get => _valuesOutput960B;
            set
            {
                _valuesOutput960B = value;
                OnPropertyChanged(nameof(ValuesOutput960B));
            }
        }
        private ChartValues<ObservableValue> _valuesActive960B;
        public ChartValues<ObservableValue> ValuesActive960B
        {
            get => _valuesActive960B;
            set
            {
                _valuesActive960B = value;
                OnPropertyChanged(nameof(ValuesActive960B));
            }
        }
        #endregion
        #region Line 400B
        private ChartValues<ObservableValue> _valuesOEE400B;
        public ChartValues<ObservableValue> ValuesOEE400B
        {
            get => _valuesOEE400B;
            set
            {
                _valuesOEE400B = value;
                OnPropertyChanged(nameof(ValuesOEE400B));
            }
        }
        private ChartValues<ObservableValue> _valuesOK400B;
        public ChartValues<ObservableValue> ValuesOK400B
        {
            get => _valuesOK400B;
            set
            {
                _valuesOK400B = value;
                OnPropertyChanged(nameof(ValuesOK400B));
            }
        }
        private ChartValues<ObservableValue> _valuesOutput400B;
        public ChartValues<ObservableValue> ValuesOutput400B
        {
            get => _valuesOutput400B;
            set
            {
                _valuesOutput400B = value;
                OnPropertyChanged(nameof(ValuesOutput400B));
            }
        }
        private ChartValues<ObservableValue> _valuesActive400B;
        public ChartValues<ObservableValue> ValuesActive400B
        {
            get => _valuesActive400B;
            set
            {
                _valuesActive400B = value;
                OnPropertyChanged(nameof(ValuesActive400B));
            }
        }
        #endregion
        #region Line STL
        private ChartValues<ObservableValue> _valuesOEESTL;
        public ChartValues<ObservableValue> ValuesOEESTL
        {
            get => _valuesOEESTL;
            set
            {
                _valuesOEESTL = value;
                OnPropertyChanged(nameof(ValuesOEESTL));
            }
        }
        private ChartValues<ObservableValue> _valuesOKSTL;
        public ChartValues<ObservableValue> ValuesOKSTL
        {
            get => _valuesOKSTL;
            set
            {
                _valuesOKSTL = value;
                OnPropertyChanged(nameof(ValuesOKSTL));
            }
        }
        private ChartValues<ObservableValue> _valuesOutputSTL;
        public ChartValues<ObservableValue> ValuesOutputSTL
        {
            get => _valuesOutputSTL;
            set
            {
                _valuesOutputSTL = value;
                OnPropertyChanged(nameof(ValuesOutputSTL));
            }
        }
        private ChartValues<ObservableValue> _valuesActiveSTL;
        public ChartValues<ObservableValue> ValuesActiveSTL
        {
            get => _valuesActiveSTL;
            set
            {
                _valuesActiveSTL = value;
                OnPropertyChanged(nameof(ValuesActiveSTL));
            }
        }
        #endregion
        int LineID550B = 1;
        int LineID960B = 3;
        int LineID400B = 2;
        int LineIDSTL = 4;
        private ChartValues<ObservableValue> _values;
        private ChartValues<ObservableValue> _values2;
        private ChartValues<ObservableValue> _values3;
        private ChartValues<ObservableValue> _values4;
        private string _popupText;
        public string PopupText
        {
            get => _popupText;
            set
            {
                _popupText = value;
                OnPropertyChanged(nameof(PopupText));
            }
        }
        private int _selectedMonth;
        private int _selectedYear;

        public ObservableCollection<int> Months { get; set; }
        public ObservableCollection<int> Years { get; set; }

        public int SelectedMonth
        {
            get => _selectedMonth;
            set
            {
                _selectedMonth = value;
                OnPropertyChanged(nameof(SelectedMonth));
            }
        }

        public int SelectedYear
        {
            get => _selectedYear;
            set
            {
                _selectedYear = value;
                OnPropertyChanged(nameof(SelectedYear));
            }
        }
        private ObservableCollection<string> _labels;
        private SeriesCollection _seriesCollection1;
        

        public SeriesCollection SeriesCollection1
        {
            get => _seriesCollection1;
            set
            {
                _seriesCollection1 = value;
                OnPropertyChanged(nameof(SeriesCollection1));
            }
        }
        private SeriesCollection _seriesCollection2;


        public SeriesCollection SeriesCollection2
        {
            get => _seriesCollection2;
            set
            {
                _seriesCollection2 = value;
                OnPropertyChanged(nameof(SeriesCollection2));
            }
        }
        private SeriesCollection _seriesCollection3;


        public SeriesCollection SeriesCollection3
        {
            get => _seriesCollection3;
            set
            {
                _seriesCollection3 = value;
                OnPropertyChanged(nameof(SeriesCollection3));
            }
        }
        private SeriesCollection _seriesCollection4;


        public SeriesCollection SeriesCollection4
        {
            get => _seriesCollection4;
            set
            {
                _seriesCollection4 = value;
                OnPropertyChanged(nameof(SeriesCollection4));
            }
        }
        
        private SeriesCollection _SeriesCollection550BPeriod;
        public SeriesCollection SeriesCollection550BPeriod
        {
            get => _SeriesCollection550BPeriod;
            set
            {
                _SeriesCollection550BPeriod = value;
                OnPropertyChanged(nameof(SeriesCollection550BPeriod));
            }
        }
        private SeriesCollection _SeriesCollection960BPeriod;
        public SeriesCollection SeriesCollection960BPeriod
        {
            get => _SeriesCollection960BPeriod;
            set
            {
                _SeriesCollection960BPeriod = value;
                OnPropertyChanged(nameof(SeriesCollection960BPeriod));
            }
        }
        private SeriesCollection _SeriesCollection400BPeriod;
        public SeriesCollection SeriesCollection400BPeriod
        {
            get => _SeriesCollection400BPeriod;
            set
            {
                _SeriesCollection400BPeriod = value;
                OnPropertyChanged(nameof(SeriesCollection400BPeriod));
            }
        }
        private SeriesCollection _SeriesCollectionSTLPeriod;
        public SeriesCollection SeriesCollectionSTLPeriod
        {
            get => _SeriesCollectionSTLPeriod;
            set
            {
                _SeriesCollectionSTLPeriod = value;
                OnPropertyChanged(nameof(SeriesCollectionSTLPeriod));
            }
        }

        public ObservableCollection<string> Labels
        {
            get => _labels;
            set
            {
                _labels = value;
                OnPropertyChanged(nameof(Labels));
            }
        }

        public Func<double, string> YFormatter { get; set; }
        private string _selectedOption;
        public string SelectedOption
        {
            get => _selectedOption;
            set
            {
                if (_selectedOption != value)
                {
                    _selectedOption = value;
                    OnPropertyChanged(nameof(SelectedOption));
                }
            }
        }
        private string _selectedOptionPeriod;
        public string SelectedOptionPeriod
        {
            get => _selectedOptionPeriod;
            set
            {
                if (_selectedOptionPeriod != value)
                {
                    _selectedOptionPeriod = value;
                    OnPropertyChanged(nameof(SelectedOptionPeriod));
                }
            }
        }
        private ObservableCollection<string> _LabelsLine;
        public ObservableCollection<string> LabelsLine
        {
            get => _LabelsLine;
            set
            {
                _LabelsLine = value;
                OnPropertyChanged(nameof(LabelsLine));
            }
        }
        private int _selectedMonthStart;
        private int _selectedYearStart;
        private int _selectedMonthEnd;
        private int _selectedYearEnd;
        public int SelectedMonthStart
        {
            get => _selectedMonthStart;
            set
            {
                _selectedMonthStart = value;
                OnPropertyChanged(nameof(SelectedMonthStart));
            }
        }

        public int SelectedYearStart
        {
            get => _selectedYearStart;
            set
            {
                _selectedYearStart = value;
                OnPropertyChanged(nameof(SelectedYearStart));
            }
        }
        public int SelectedMonthEnd
        {
            get => _selectedMonthEnd;
            set
            {
                _selectedMonthEnd = value;
                OnPropertyChanged(nameof(SelectedMonthEnd));
            }
        }

        public int SelectedYearEnd
        {
            get => _selectedYearEnd;
            set
            {
                _selectedYearEnd = value;
                OnPropertyChanged(nameof(SelectedYearEnd));
            }
        }
        public ObservableCollection<string> Options { get; set; }
        #endregion
    }
}
