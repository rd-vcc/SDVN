using ClosedXML.Excel;
using Google.Protobuf.WellKnownTypes;
using LiveCharts;
using LiveCharts.Defaults;
using LiveCharts.Wpf;
using MySql.Data.MySqlClient;
using SDVN.Converter;
using SDVN.Model;
using SDVN.View;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace SDVN.ViewModel.Line550B
{
    public class TotalLine550BViewModel:BaseViewModel
    {
        

        public TotalLine550BViewModel()
        {
            try
            {
                StartupPieChart();
                StartStackChart();
                InitDay5Values();
                connectionString = mysqlHelper.ConnectionString();
                Months = new ObservableCollection<int>();
                for (int i = 1; i <= 12; i++)
                {
                    Months.Add(i);
                }
                PieDataCollection = new ObservableCollection<PieData>();
                // Danh sách năm từ 2000 đến năm hiện tại + 10
                Years = new ObservableCollection<int>();
                List<int> availableYears = GetAvailableYears();
                for (int i = availableYears[0]; i < availableYears[0] + availableYears.Count; i++)
                {
                    Years.Add(i);
                }

                // Gán giá trị mặc định
                SelectedMonth = DateTime.Now.Month;
                SelectedYear = DateTime.Now.Year;
                selectedDate = DateTime.Today;
                selectedFROMDate = DateTime.Today.Date;
                selectedTODate = DateTime.Today.Date;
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
                ApplyDaysCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    UpdatePieChartData();
                    //simulation();
                });
                ApplyDays5Command = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    UpdatePieChartData5s();
                });
                ApplyMonthCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    ApplyMonthChanges();
                });
                ApplyPeriodCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    LoadYearChart();
                    UpdateStackYearChartData();
                    //ApplyPeriodChanges();
                });
                ExportDayCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    //ExportExcelMonth(SelectedMonth, SelectedYear);
                });
                ExportMonthCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    ExportExcelMonth(SelectedMonth, SelectedYear);
                });
                ExportPeriodCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    if (selectedFROMDate != null && selectedTODate != null)
                    {
                        ExportExcelPeriod(selectedFROMDate, selectedTODate);
                    }
                    else
                    {
                        MessageBox.Show("Export Excel Fail: Please select the time to export data", "ERROR");
                    }
                });

                PointLabel = chartpoint => string.Format("{0}({1:P})", chartpoint.Stroke, chartpoint.Participation);
                SetupTimerReadData();
                Application.Current.Dispatcher.InvokeAsync(async () =>
                {
                    try
                    {
                        loadingView.Show();
                        await Task.Yield();
                        await Application.Current.Dispatcher.InvokeAsync(() => { }, DispatcherPriority.Render);
                        await UpdatePieChartData();
                        await UpdatePieChartData5s();
                        await UpdateLineChartData();
                        await UpDateStackChartData();
                        await Application.Current.Dispatcher.InvokeAsync(() => { }, DispatcherPriority.ApplicationIdle);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error initializing chart data: {ex.Message}");
                    }
                    finally
                    {
                        //await Task.Delay(500);
                        loadingView.Close();
                    }
                });

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }
        LoadingView loadingView = new LoadingView();
        void SetupTimerReadData()
        {
            timerData = new Timer(32000);
            timerData.Elapsed += TimerData_Elapsed;
            timerData.AutoReset = false;
            timerData.Start();
        }

        private void TimerData_Elapsed(object sender, ElapsedEventArgs e)
        {
            Application.Current.Dispatcher.InvokeAsync(async () =>
            {
                if (selectedDate == DateTime.Today)
                {
                    UpdatePieChartValuesOnly();
                    UpdatePieChartValuesOnly5();
                }
                if (SelectedMonth == DateTime.Now.Month)
                {
                    UpdateLineChartValuesOnly();
                    UpdateStackChartValuesOnly();
                }
            });
        }
        public void UpdatePercent5(double total)
        {
            //double total = GetTotalValue();
            double percent1 = total > 0 ? Math.Round(((ObservableValue)ValueOperation5[0]).Value * 100, 2) : 0;
            double percent2 = total > 0 ? Math.Round(((ObservableValue)ValueSmallStop5[0]).Value * 100, 2) : 0;
            double percent3 = total > 0 ? Math.Round(((ObservableValue)ValueFault5[0]).Value * 100, 2) : 0;
            double percent11 = total > 0 ? Math.Round(((ObservableValue)ValueOthers5[0]).Value * 100, 2) : 0;
            double percent12 = total > 0 ? Math.Round(((ObservableValue)ValueMachineryEdit5[0]).Value * 100, 2) : 0;
            //double percent8 = total > 0 ? Math.Round(100 - (percent1 + percent2 + percent3 + percent4 + percent5 + percent6 + percent7), 2) : 0;
            OperationPercent5 = $"{percent1}%"; // Cập nhật giá trị phần trăm
            SmallStopPercent5 = $"{percent2}%";
            FaultPercent5 = $"{percent3}%";
            MachineryEditPercent5 = $"{percent12}%";
            OthersPercent5 = $"{percent11}%";
        }///// new
        private async Task UpdatePieChartData5s()
        {
            try
            {
                //loadingView.Show();
               // await Task.Yield();            // nhường nhịp UI
                var calc = new SDVN.ViewModel.Calculate_Class();
                int machineId = machineID; // Sửa lại nếu cần
                var day = selectedDate.Date;
                string[] dataproduct = mysqlHelper.GetLineProductionOutputByDay(LineID, day);
                string OkRatio = mysqlHelper.GetOkRatioByDay(machineId, day);

                double powerRun = calc.GetLinePowerRunTime(day, LineID);
                var values = await Task.Run(() => calc.GetLineDaySummary(LineID, day));
                double oper = values.Operation;
                double fault = values.Fault;
                double small = values.SmallStop;
                double checkedit = values.MachineryEdit;
                double other = values.Others;
                double sum = oper + fault + small + other + checkedit;
                double per1;
                double per2;
                double per3;
                double per4;
                double per5;
                if (Convert.ToDouble(sum) == 0)
                {
                    per1 = 0.00;
                    per2 = 0.00;
                    per3 = 0.00;
                    per4 = 0.00;
                    per5 = 0.00;
                }
                else
                {
                    per1 = oper / sum;
                    per2 = small / sum;
                    per3 = fault / sum;
                    per4 = checkedit / sum;
                    per5 = other / sum;
                }
                Application.Current.Dispatcher.Invoke(() =>
                {
                    ValueOperation5[0].Value = per1;
                    ValueSmallStop5[0].Value = per2;
                   ValueFault5[0].Value = per3;
                   ValueMachineryEdit5[0].Value = per4;
                   ValueOthers5[0].Value = per5;

                    // Cập nhật giá trị phần trăm
                    ValuePieOperation5 = ValueOperation5;
                    ValuePieSmallStop5 = ValueSmallStop5;
                    ValuePieFault5 = ValueFault5;
                    ValuePieMachineryEdit5 = ValueMachineryEdit5;
                    ValuePieOthers5 = ValueOthers5;
                    
                    UpdatePercent5(sum);

                    totalProduct = dataproduct[0];
                    okProduct = dataproduct[1];
                    ngProduct = dataproduct[2];
                    okRatio = OkRatio + "%";
                    PowerRun = sum;

                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating pie chart data: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                //loadingView.Close();
            }
            //try
            //{

            //    var calc = new SDVN.ViewModel.Calculate_Class();
            //    int machineId = machineID; // Sửa lại nếu cần
            //    var day = selectedDate.Date;
            //    string[] dataproduct = mysqlHelper.GetLineProductionOutputByDay(LineID, day);
            //    string OkRatio = mysqlHelper.GetOkRatioByDay(machineId, day);

            //    double powerRun = calc.GetLinePowerRunTime(day, LineID);
            //    var values = await Task.Run(() => calc.GetLineDaySummary(LineID, day));

            //    Application.Current.Dispatcher.Invoke(() =>
            //    {
            //        ValuePieOperation[0].Value = values.Operation;
            //        ValuePieSmallStop[0].Value = values.SmallStop;
            //        ValuePieFault[0].Value = values.Fault;
            //        ValuePieBreak[0].Value = values.Break;
            //        ValuePieMaintenance[0].Value = values.Maintenance;
            //        ValuePieEat[0].Value = values.Eat;
            //        ValuePieWaiting[0].Value = values.Waiting;
            //        ValuePieCheckMachinery[0].Value = values.CheckMachinery;
            //        ValuePieChangeProductCode[0].Value = values.ChangeProductCode;
            //        ValuePieGlueCleaningPaper[0].Value = values.GlueCleaningPaper;
            //        ValuePieMachineryEdit[0].Value = values.MachineryEdit;
            //        ValuePieOthers[0].Value = values.Others;

            //        // Cập nhật giá trị phần trăm
            //        ValueOperation = ValuePieOperation;
            //        ValueSmallStop = ValuePieSmallStop;
            //        ValueFault = ValuePieFault;
            //        ValueBreak = ValuePieBreak;
            //        ValueMaintenance = ValuePieMaintenance;
            //        ValueEat = ValuePieEat;
            //        ValueWaiting = ValuePieWaiting;
            //        ValueCheckMachinery = ValuePieCheckMachinery;
            //        ValueChangeProductCode = ValuePieChangeProductCode;
            //        ValueGlueCleaningPaper = ValuePieGlueCleaningPaper;
            //        ValueMachineryEdit = ValuePieMachineryEdit;
            //        ValueOthers = ValuePieOthers;

            //        totalValue = values.Operation + values.SmallStop + values.Fault + values.Break + values.Maintenance + values.Eat + values.Waiting + values.CheckMachinery + values.ChangeProductCode + values.GlueCleaningPaper + values.Others;
            //        UpdatePercent(totalValue);

            //        totalProduct = dataproduct[0];
            //        okProduct = dataproduct[1];
            //        ngProduct = dataproduct[2];
            //        okRatio = OkRatio + "%";
            //        PowerRun = powerRun;
            //    });
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show($"Error updating pie chart data: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            //}
        }// new
        private void UpdatePieChartValuesOnly5()
        {
            //ClearDataPie();
            var calc = new SDVN.ViewModel.Calculate_Class();
            int machineId = machineID;
            var day = selectedDate.Date;
            var values = calc.GetMachineDayValues(day, machineId);
            string[] dataproduct = mysqlHelper.GetProductionOutputByDay(machineId, day);
            okRatio = mysqlHelper.GetOkRatioByDay(machineId, day) + "%";
            double oper = values.Operation;
            double fault = values.Fault;
            double small = values.SmallStop;
            double checkedit = values.MachineryEdit;
            double other = values.Others;
            double sum = oper + fault + small + other + checkedit;
            double per1;
            double per2;
            double per3;
            double per4;
            double per5;
            if (Convert.ToDouble(sum) == 0)
            {
                per1 = 0.00;
                per2 = 0.00;
                per3 = 0.00;
                per4 = 0.00;
                per5 = 0.00;
            }
            else
            {
                per1 = oper / sum;
                per2 = small / sum;
                per3 = fault / sum;
                per4 = checkedit / sum;
                per5 = other / sum;
            }
            PowerRun = calc.GetPowerRunTime(day, machineId);
            ValueOperation5[0] = new ObservableValue(per1);
            ValueSmallStop5[0] = new ObservableValue(per2);
            ValueFault5[0] = new ObservableValue(per3);
            ValueMachineryEdit5[0] = new ObservableValue(per4);
            ValueOthers5[0] = new ObservableValue(per5);
            totalProduct = dataproduct[0];
            okProduct = dataproduct[1];
            ngProduct = dataproduct[2];
            // totalValue = values.Operation + values.SmallStop + values.Fault + values.Break + values.Maintenance + values.Eat + values.Waiting + values.CheckMachinery + values.ChangeProductCode + values.GlueCleaningPaper + values.MachineryEdit + values.Others;
            UpdatePercent5(sum);
        }// new
        private void InitDay5Values()
        {

            ValueOperation5 = new ChartValues<ObservableValue> { new ObservableValue(0) };
            ValueSmallStop5 = new ChartValues<ObservableValue> { new ObservableValue(0) };
            ValueFault5 = new ChartValues<ObservableValue> { new ObservableValue(0) };
            ValueMachineryEdit5 = new ChartValues<ObservableValue> { new ObservableValue(0) };
            ValueOthers5 = new ChartValues<ObservableValue> { new ObservableValue(0) };
        }/// new
         /// 
        public double GetTotalValue()
        {
            return ((ObservableValue)ValueOperation[0]).Value + ((ObservableValue)ValueSmallStop[0]).Value + ((ObservableValue)ValueFault[0]).Value + ((ObservableValue)ValueEat[0]).Value
               + ((ObservableValue)ValueBreak[0]).Value + ((ObservableValue)ValueWaiting[0]).Value + ((ObservableValue)ValueCheckMachinery[0]).Value + ((ObservableValue)ValueOthers[0]).Value;
        }
        public void UpdatePercent(double total)
        {
            //double total = GetTotalValue();
            double percent1 = total > 0 ? Math.Round(((ObservableValue)ValueOperation[0]).Value / total * 100, 2) : 0;
            double percent2 = total > 0 ? Math.Round(((ObservableValue)ValueSmallStop[0]).Value / total * 100, 2) : 0;
            double percent3 = total > 0 ? Math.Round(((ObservableValue)ValueFault[0]).Value / total * 100, 2) : 0;
            double percent4 = total > 0 ? Math.Round(((ObservableValue)ValueEat[0]).Value / total * 100, 2) : 0;
            double percent5 = total > 0 ? Math.Round(((ObservableValue)ValueMaintenance[0]).Value / total * 100, 2) : 0;
            double percent6 = total > 0 ? Math.Round(((ObservableValue)ValueBreak[0]).Value / total * 100, 2) : 0;
            double percent7 = total > 0 ? Math.Round(((ObservableValue)ValueWaiting[0]).Value / total * 100, 2) : 0;
            double percent8 = total > 0 ? Math.Round(((ObservableValue)ValueCheckMachinery[0]).Value / total * 100, 2) : 0;
            double percent9 = total > 0 ? Math.Round(((ObservableValue)ValueChangeProductCode[0]).Value / total * 100, 2) : 0;
            double percent10 = total > 0 ? Math.Round(((ObservableValue)ValueGlueCleaningPaper[0]).Value / total * 100, 2) : 0;
            double percent11 = total > 0 ? Math.Round(((ObservableValue)ValueOthers[0]).Value / total * 100, 2) : 0;
            double percent12 = total > 0 ? Math.Round(((ObservableValue)ValueMachineryEdit[0]).Value / total * 100, 2) : 0;
            //double percent8 = total > 0 ? Math.Round(100 - (percent1 + percent2 + percent3 + percent4 + percent5 + percent6 + percent7), 2) : 0;
            OperationPercent = $"{percent1}%"; // Cập nhật giá trị phần trăm
            SmallStopPercent = $"{percent2}%";
            FaultPercent = $"{percent3}%";
            EatPercent = $"{percent4}%";
            MaintenancePercent = $"{percent5}%";
            BreakPercent = $"{percent6}%";
            WaitingPercent = $"{percent7}%";
            CheckMachineryPercent = $"{percent8}%";
            ChangeProductCodePercent = $"{percent9}%";
            CleaningPercent = $"{percent10}%";
            MachineryEditPercent = $"{percent12}%";
            OthersPercent = $"{percent11}%";
        }
        public List<int> GetAvailableYears()
        {
            var years = new List<int>();
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT DISTINCT YEAR(Days) AS Year FROM dayvalues ORDER BY Year";
                using (var cmd = new MySqlCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        years.Add(reader.GetInt32("Year"));
                    }
                }
            }
            return years;
        }
        //private async Task UpdateLineChartData()
        //{
        //    try
        //    {
        //        int daysInMonth = DateTime.DaysInMonth(SelectedYear, SelectedMonth);
        //        int today = DateTime.Now.Day;
        //        int dayInMonthSelected = SelectedMonth == DateTime.Now.Month ? today : daysInMonth;
        //        int machine = machineID;
        //        var chartData = await Task.Run(() =>
        //        {
        //            var values1 = new ChartValues<ObservableValue>();
        //            var values2 = new ChartValues<ObservableValue>();
        //            var values3 = new ChartValues<ObservableValue>();
        //            var values4 = new ChartValues<ObservableValue>();

        //            for (int i = 1; i <= daysInMonth; i++)
        //            {
        //                if (i == 0)
        //                {
        //                    values1.Add(new ObservableValue(0));
        //                    values2.Add(new ObservableValue(0));
        //                    values3.Add(new ObservableValue(0));
        //                    values4.Add(new ObservableValue(0));
        //                }
        //                else
        //                {
        //                    DateTime dateTime = new DateTime(SelectedYear, SelectedMonth, i);
        //                    // Giả sử bạn có class Calculate_Class như HomeViewModel
        //                    values1.Add(new ObservableValue(new Calculate_Class().CalculateOEEMachine(dateTime, machine))); // 2 là Line960B
        //                    values2.Add(new ObservableValue(new Calculate_Class().CalculateOKProductMachine(dateTime, machine))); // OK Product Ratio nếu có hàm riêng thì thay đổi
        //                    values3.Add(new ObservableValue(new Calculate_Class().CalculateOutputMachine(dateTime, machine)));
        //                    values4.Add(new ObservableValue(new Calculate_Class().CalculateActivityMachine(dateTime, machine))); // Activity Ratio nếu có hàm riêng thì thay đổi
        //                }
        //            }

        //            return new Tuple<ChartValues<ObservableValue>, ChartValues<ObservableValue>, ChartValues<ObservableValue>, ChartValues<ObservableValue>>(
        //                values1, values2, values3, values4);
        //        });

        //        ValueLine1 = chartData.Item1;
        //        ValueLine2 = chartData.Item2;
        //        ValueLine3 = chartData.Item3;
        //        ValueLine4 = chartData.Item4;

        //        await Task.Run(() =>
        //        {
        //            Application.Current.Dispatcher.Invoke(() =>
        //            {
        //                SeriesCollectionLine = new SeriesCollection
        //    {
        //        new LineSeries
        //        {
        //            Title = "Tỷ lệ OEE",
        //            Values = ValueLine1,
        //            PointGeometry = DefaultGeometries.Circle,
        //            Stroke = System.Windows.Media.Brushes.Red,
        //            PointGeometrySize = 8,
        //            LineSmoothness = 0, // Độ mượt của đường
        //            Fill = System.Windows.Media.Brushes.Transparent
        //        },
        //        new LineSeries
        //        {
        //            Title = "Tỷ lệ Sản phẩm OK",
        //            Values = ValueLine2,
        //            PointGeometry = DefaultGeometries.Circle,
        //            Stroke = System.Windows.Media.Brushes.DarkOrange,
        //            PointGeometrySize = 8,
        //            LineSmoothness = 0, // Độ mượt của đường
        //            Fill = System.Windows.Media.Brushes.Transparent
        //        },
        //        new LineSeries
        //        {
        //            Title = "Tỷ lệ Output",
        //            Values = ValueLine3,
        //            PointGeometry = DefaultGeometries.Circle,
        //            Stroke = System.Windows.Media.Brushes.Green,
        //            PointGeometrySize = 8,
        //            LineSmoothness = 0, // Độ mượt của đường
        //            Fill = System.Windows.Media.Brushes.Transparent
        //        },
        //        new LineSeries
        //        {
        //            Title = "Tỷ lệ Hoạt động",
        //            Values = ValueLine4,
        //            PointGeometry = DefaultGeometries.Circle,
        //            Stroke = System.Windows.Media.Brushes.Purple,
        //            PointGeometrySize = 8,
        //            LineSmoothness = 0, // Độ mượt của đường
        //            Fill = System.Windows.Media.Brushes.Transparent
        //        }
        //    };
        //            });
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show($"Error updating line chart data: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        //    }
        //}
        string GetDayofWeek(DayOfWeek day)
        {
            string dayString = "";
            switch (day)
            {
                case DayOfWeek.Monday:
                    dayString = "Mo";
                    break;
                case DayOfWeek.Tuesday:
                    dayString = "Tu";
                    break;
                case DayOfWeek.Wednesday:
                    dayString = "We";
                    break;
                case DayOfWeek.Thursday:
                    dayString = "Th";
                    break;
                case DayOfWeek.Friday:
                    dayString = "Fr";
                    break;
                case DayOfWeek.Saturday:
                    dayString = "Sa";
                    break;
                case DayOfWeek.Sunday:
                    dayString = "Su";
                    break;
            }
            return dayString;
        }
        private async Task UpdateLineChartData()
        {
            try
            {

                int selectedMonth = SelectedMonth;
                int selectedYear = SelectedYear;

                int currentMonth = DateTime.Now.Month;
                int currentYear = DateTime.Now.Year;
                int currentDay = DateTime.Now.Day;
                var labels = new List<string>();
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
                int machine = machineID;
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
                            labels.Add($"0");
                        }
                        else
                        {
                            DateTime dateTime = new DateTime(SelectedYear, SelectedMonth, i);
                            // Giả sử bạn có class Calculate_Class như HomeViewModel
                            values1.Add(new ObservableValue(new Calculate_Class().CalculateOEEByLine(dateTime, LineID))); // 2 là Line960B
                            values2.Add(new ObservableValue(new Calculate_Class().CalculateOKProductRatioByLine(dateTime, LineID))); // OK Product Ratio nếu có hàm riêng thì thay đổi
                            values3.Add(new ObservableValue(new Calculate_Class().CalculateOutputRatioByLine(dateTime, LineID)));
                            values4.Add(new ObservableValue(new Calculate_Class().CalculateActivityRatioByLine(dateTime, LineID))); // Activity Ratio nếu có hàm riêng thì thay đổi
                            DateTime date = new DateTime(selectedYear, selectedMonth, i);
                            string dayOfWeek = GetDayofWeek(date.DayOfWeek); // Monday, Tuesday, ...
                            labels.Add($"{i}\r{dayOfWeek}");
                        }
                    }

                    return new Tuple<ChartValues<ObservableValue>, ChartValues<ObservableValue>, ChartValues<ObservableValue>, ChartValues<ObservableValue>>(
                        values1, values2, values3, values4);
                });

                ValueLine1 = chartData.Item1;
                ValueLine2 = chartData.Item2;
                ValueLine3 = chartData.Item3;
                ValueLine4 = chartData.Item4;
                Labels = labels.ToArray();
                XFormatter = value =>
                {
                    int index = (int)value;
                    if (index >= 0 && index < Labels.Length)
                        return Labels[index];
                    return string.Empty;
                };
                await Task.Run(() =>
                {
                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        SeriesCollectionLine = new SeriesCollection
            {
                new LineSeries
                {
                    Title = "OEE Ratio",
                    Values = ValueLine1,
                    PointGeometry = DefaultGeometries.Circle,
                    Stroke = System.Windows.Media.Brushes.Red,
                    PointGeometrySize = 8,
                    LineSmoothness = 0.2, // Độ mượt của đường
                    Fill = System.Windows.Media.Brushes.Transparent,
                    DataLabels = false
                },
                new LineSeries
                {
                    Title = "OK Product Ratio",
                    Values = ValueLine2,
                    PointGeometry = DefaultGeometries.Circle,
                    Stroke = System.Windows.Media.Brushes.DarkOrange,
                    PointGeometrySize = 8,
                    LineSmoothness = 0.2, // Độ mượt của đường
                    Fill = System.Windows.Media.Brushes.Transparent,
                    DataLabels = false
                },
                new LineSeries
                {
                    Title = "Output Ratio",
                    Values = ValueLine3,
                    PointGeometry = DefaultGeometries.Circle,
                    Stroke = System.Windows.Media.Brushes.Green,
                    PointGeometrySize = 8,
                    LineSmoothness = 0.2, // Độ mượt của đường
                    Fill = System.Windows.Media.Brushes.Transparent,
                    DataLabels = false
                },
                new LineSeries
                {
                    Title = "Activity Ratio",
                    Values = ValueLine4,
                    PointGeometry = DefaultGeometries.Circle,
                    Stroke = System.Windows.Media.Brushes.Purple,
                    PointGeometrySize = 8,
                    LineSmoothness = 0.2, // Độ mượt của đường
                    Fill = System.Windows.Media.Brushes.Transparent,
                    DataLabels = false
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
        private string[] _Labels;
        public string[] Labels
        {
            get => _Labels;
            set
            {
                _Labels = value;
                OnPropertyChanged(nameof(Labels));
            }
        }
        public Func<double, string> XFormatter { get; set; }
        public void StartupPieChart()
        {
            ValuePieOperation = new ChartValues<ObservableValue> { new ObservableValue(0) };
            ValuePieSmallStop = new ChartValues<ObservableValue> { new ObservableValue(0) };
            ValuePieFault = new ChartValues<ObservableValue> { new ObservableValue(0) };
            ValuePieBreak = new ChartValues<ObservableValue> { new ObservableValue(0) };
            ValuePieMaintenance = new ChartValues<ObservableValue> { new ObservableValue(0) };
            ValuePieEat = new ChartValues<ObservableValue> { new ObservableValue(0) };
            ValuePieWaiting = new ChartValues<ObservableValue> { new ObservableValue(0) };
            ValuePieCheckMachinery = new ChartValues<ObservableValue> { new ObservableValue(0) };
            ValuePieChangeProductCode = new ChartValues<ObservableValue> { new ObservableValue(0) };
            ValuePieGlueCleaningPaper = new ChartValues<ObservableValue> { new ObservableValue(0) };
            ValuePieMachineryEdit = new ChartValues<ObservableValue> { new ObservableValue(0) }; // thêm nếu bạn có series này
            ValuePieOthers = new ChartValues<ObservableValue> { new ObservableValue(0) };
        }
        private async Task UpdatePieChartData()
        {
            try
            {

                var calc = new SDVN.ViewModel.Calculate_Class();
                int machineId = machineID; // Sửa lại nếu cần
                var day = selectedDate.Date;
                string[] dataproduct = mysqlHelper.GetLineProductionOutputByDay(LineID, day);
                string OkRatio = mysqlHelper.GetOkRatioByDay(machineId, day);

                double powerRun = calc.GetLinePowerRunTime(day, LineID);
                var values = await Task.Run(() => calc.GetLineDaySummary(LineID, day));

                Application.Current.Dispatcher.Invoke(() =>
                {
                    ValuePieOperation[0].Value = values.Operation;
                    ValuePieSmallStop[0].Value = values.SmallStop;
                    ValuePieFault[0].Value = values.Fault;
                    ValuePieBreak[0].Value = values.Break;
                    ValuePieMaintenance[0].Value = values.Maintenance;
                    ValuePieEat[0].Value = values.Eat;
                    ValuePieWaiting[0].Value = values.Waiting;
                    ValuePieCheckMachinery[0].Value = values.CheckMachinery;
                    ValuePieChangeProductCode[0].Value = values.ChangeProductCode;
                    ValuePieGlueCleaningPaper[0].Value = values.GlueCleaningPaper;
                    ValuePieMachineryEdit[0].Value = values.MachineryEdit;
                    ValuePieOthers[0].Value = values.Others;

                    // Cập nhật giá trị phần trăm
                    ValueOperation = ValuePieOperation;
                    ValueSmallStop = ValuePieSmallStop;
                    ValueFault = ValuePieFault;
                    ValueBreak = ValuePieBreak;
                    ValueMaintenance = ValuePieMaintenance;
                    ValueEat = ValuePieEat;
                    ValueWaiting = ValuePieWaiting;
                    ValueCheckMachinery = ValuePieCheckMachinery;
                    ValueChangeProductCode = ValuePieChangeProductCode;
                    ValueGlueCleaningPaper = ValuePieGlueCleaningPaper;
                    ValueMachineryEdit = ValuePieMachineryEdit;
                    ValueOthers = ValuePieOthers;

                    totalValue = values.Operation + values.SmallStop + values.Fault + values.Break + values.Maintenance + values.Eat + values.Waiting + values.CheckMachinery + values.ChangeProductCode + values.GlueCleaningPaper + values.Others;
                    UpdatePercent(totalValue);

                    totalProduct = dataproduct[0];
                    okProduct = dataproduct[1];
                    ngProduct = dataproduct[2];
                    okRatio = OkRatio + "%";
                    PowerRun = powerRun;
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating pie chart data: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private async Task UpDateStackChartData()
        {
            try
            {
                int currentMonth = DateTime.Now.Month;
                int currentYear = DateTime.Now.Year;
                int currentDay = DateTime.Now.Day;

                int selectedMonth = SelectedMonth;
                int selectedYear = SelectedYear;

                // Nếu chọn tháng tương lai thì thoát
                if (selectedYear > currentYear || (selectedYear == currentYear && selectedMonth > currentMonth))
                {
                    //MessageBox.Show("Không có dữ liệu cho tháng tương lai.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                int daysInMonth = DateTime.DaysInMonth(selectedYear, selectedMonth);
                int daysToLoad = (selectedYear == currentYear && selectedMonth == currentMonth)
                    ? currentDay
                    : daysInMonth;

                int machineId = machineID;

                var values1 = new ChartValues<ObservableValue>();
                var values2 = new ChartValues<ObservableValue>();
                var values3 = new ChartValues<ObservableValue>();
                var values4 = new ChartValues<ObservableValue>();
                var values5 = new ChartValues<ObservableValue>();
              

                await Task.Run(() =>
                {
                    var calc = new SDVN.ViewModel.Calculate_Class();

                    for (int day = 0; day <= daysToLoad; day++)
                    {
                        if (day == 0)
                        {
                            values1.Add(new ObservableValue(0));
                            values2.Add(new ObservableValue(0));
                            values3.Add(new ObservableValue(0));
                            values4.Add(new ObservableValue(0));
                            values5.Add(new ObservableValue(0));
                           
                        }
                        else
                        {
                            DateTime dateTime = new DateTime(selectedYear, selectedMonth, day);
                            //DateTime dateTime = calculate_Class.GetCurrentShiftDate();
                            var dayValues = calc.GetLineDaySummary(LineID, dateTime);

                            double total = dayValues.Operation + dayValues.SmallStop + dayValues.Fault + dayValues.MachineryEdit + dayValues.Others;

                            if (total > 0)
                            {
                                values1.Add(new ObservableValue(Math.Round(dayValues.Operation / total * 100, 2)));
                                values2.Add(new ObservableValue(Math.Round(dayValues.SmallStop / total * 100, 2)));
                                values3.Add(new ObservableValue(Math.Round(dayValues.Fault / total * 100, 2)));
                                values4.Add(new ObservableValue(Math.Round(dayValues.MachineryEdit / total * 100, 2)));
                                values5.Add(new ObservableValue(Math.Round(dayValues.Others / total * 100, 2)));
                                
                            }
                            else
                            {
                                values1.Add(new ObservableValue(0));
                                values2.Add(new ObservableValue(0));
                                values3.Add(new ObservableValue(0));
                                values4.Add(new ObservableValue(0));
                                values5.Add(new ObservableValue(0));
                                
                            }
                        }
                    }
                });

                // Cập nhật UI
                Application.Current.Dispatcher.Invoke(() =>
                {
                    ValueStack1 = values1;
                    ValueStack2 = values2;
                    ValueStack3 = values3;
                    ValueStack4 = values4;
                    ValueStack5 = values5;
                    
                    ((StackedColumnSeries)SeriesCollectionStack[0]).Values = ValueStack1;
                    ((StackedColumnSeries)SeriesCollectionStack[1]).Values = ValueStack2;
                    ((StackedColumnSeries)SeriesCollectionStack[2]).Values = ValueStack3;
                    ((StackedColumnSeries)SeriesCollectionStack[3]).Values = ValueStack4;
                    ((StackedColumnSeries)SeriesCollectionStack[4]).Values = ValueStack5;
                   
                    // (Có thể giữ nguyên phần SeriesCollectionStack nếu không cần thay đổi cấu trúc chart)
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi cập nhật biểu đồ Stack Chart: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        public void StartStackChart()
        {
            ValueStack1 = new ChartValues<ObservableValue>();
            ValueStack2 = new ChartValues<ObservableValue>();
            ValueStack3 = new ChartValues<ObservableValue>();
            ValueStack4 = new ChartValues<ObservableValue>();
            ValueStack5 = new ChartValues<ObservableValue>();
            
            SeriesCollectionStack = new SeriesCollection
            {
                new StackedColumnSeries
                {
                    Title ="Operating",
                    Fill = new SolidColorBrush(Colors.Green),
                    Values = ValueStack1,
                    DataLabels = true,
                    StackMode = StackMode.Values,
                    LabelPoint = point => $"{point.Participation:P0}",
                    LabelsPosition = BarLabelPosition.Perpendicular
                },
                new StackedColumnSeries
                {
                    Title = "Small Stop",
                    Fill = new SolidColorBrush(Colors.DarkOrange),
                    Values = ValueStack2,
                    DataLabels = true,
                    StackMode = StackMode.Values,
                    LabelPoint = point => $"{point.Participation:P0}",
                    LabelsPosition = BarLabelPosition.Perpendicular
                },
                new StackedColumnSeries
                {
                    Title = "Fault",
                    Fill = new SolidColorBrush(Colors.Red),
                    Values = ValueStack3,
                    DataLabels = true,
                    StackMode = StackMode.Values,
                    LabelPoint = point => $"{point.Participation:P0}",
                    LabelsPosition = BarLabelPosition.Perpendicular
                },
                
                 new StackedColumnSeries
                {
                    Title = "MachineryEdit",
                    Fill = new SolidColorBrush(Colors.RoyalBlue),
                    Values = ValueStack11,
                    DataLabels = true,
                    StackMode = StackMode.Values,
                    LabelPoint = point => $"{point.Participation:P0}",
                    LabelsPosition = BarLabelPosition.Perpendicular
                },
                new StackedColumnSeries
                {
                    Title = "Others",
                    Fill = new SolidColorBrush(Colors.Black),
                    Values = ValueStack12,
                    DataLabels = true,
                    StackMode = StackMode.Values,
                    LabelPoint = point => $"{point.Participation:P0}",
                    LabelsPosition = BarLabelPosition.Perpendicular
                }
            };
        }
        private void ApplyMonthChanges()
        {
            switch (SelectedOption)
            {
                case "All":
                    UpdateLineChartData();
                    UpDateStackChartData();
                    break;
                case "OEE Ratio":
                    SeriesCollectionLine = new SeriesCollection
                    {
                        new LineSeries
                        {
                            Title = "OEE Ratio",
                            Values = ValueLine1,
                            PointGeometry = DefaultGeometries.Circle,
                            Stroke = System.Windows.Media.Brushes.Red,
                            PointGeometrySize = 8,
                            LineSmoothness = 0.2,
                            Fill = System.Windows.Media.Brushes.Transparent
                        }
                    };
                    break;

                case "OK Product Ratio":
                    SeriesCollectionLine = new SeriesCollection
                    {
                        new LineSeries
                        {
                            Title = "OK Product Ratio",
                            Values = ValueLine2,
                            PointGeometry = DefaultGeometries.Circle,
                            Stroke = System.Windows.Media.Brushes.DarkOrange,
                            PointGeometrySize = 8,
                            LineSmoothness = 0.2,
                            Fill = System.Windows.Media.Brushes.Transparent
                        }
                    };
                    break;

                case "Output Ratio":
                    SeriesCollectionLine = new SeriesCollection
                    {
                        new LineSeries
                        {
                            Title = "Output Ratio",
                            Values = ValueLine3,
                            PointGeometry = DefaultGeometries.Circle,
                            Stroke = System.Windows.Media.Brushes.Green,
                            PointGeometrySize = 8,
                            LineSmoothness = 0.2,
                            Fill = System.Windows.Media.Brushes.Transparent
                        }
                    };
                    break;

                case "Activity Ratio":
                    SeriesCollectionLine = new SeriesCollection
                    {
                        new LineSeries
                        {
                            Title = "Activity Ratio",
                            Values = ValueLine4,
                            PointGeometry = DefaultGeometries.Circle,
                            Stroke = System.Windows.Media.Brushes.Purple,
                            PointGeometrySize = 8,
                            LineSmoothness = 0.2,
                            Fill = System.Windows.Media.Brushes.Transparent
                        }
                    };
                    break;
                default:
                    break;
            }
        }

        private void ExportExcelMonth(int month, int year)
        {
            //string connectionString = "Server=localhost;Database=your_database;Uid=your_user;Pwd=your_password;";
            //            var query = @"
            //SELECT 
            //    dv.Days,
            //    dv.MachineID,
            //    dv.PowerRun,
            //    dv.Operation,
            //    dv.SmallStop,
            //    dv.Fault,
            //    dv.Break,
            //    dv.Maintenance,
            //    dv.Eat,
            //    dv.Waiting,
            //    dv.CheckMachinery,
            //    dv.ChangeProductCode,
            //    dv.Glue_CleaningPaper,
            //    dv.MachineryEdit,
            //    dv.Others,
            //    IFNULL(pp.DayPlan, 0) AS TargetDayHours,
            //    dv.OEERatio,
            //    dv.OKProductRatio,
            //    dv.OutputRatio,
            //    dv.ActivityRatio
            //FROM dayvalues dv
            //JOIN machine m ON dv.MachineID = m.MachineID
            //LEFT JOIN plan_production pp ON dv.MachineID = pp.MachineID AND dv.Days = pp.Days
            //WHERE MONTH(dv.Days) = @month AND YEAR(dv.Days) = @year AND m.MachineName = @machineName";
            //            string exportFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "ExportedReports");
            //            string exportPath = Path.Combine(exportFolder, $"DailyData_Thang{month}_MayCatDay960B_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
            //            string templatePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "FormProductionData.xlsx");
            //            try
            //            {
            //                if (!Directory.Exists(exportFolder))
            //                    Directory.CreateDirectory(exportFolder);

            //                File.Copy(templatePath, exportPath, true);

            //                // Đọc dữ liệu từ MySQL
            //                var dt = new DataTable();
            //                using (var conn = new MySqlConnection(connectionString))
            //                using (var cmd = new MySqlCommand(query, conn))
            //                using (var adapter = new MySqlDataAdapter(cmd))
            //                {
            //                    cmd.Parameters.AddWithValue("@month", month);
            //                    cmd.Parameters.AddWithValue("@year", year);
            //                    cmd.Parameters.AddWithValue("@machineName", machineID);

            //                    adapter.Fill(dt);
            //                }

            //                using (var workbook = new XLWorkbook(exportPath))
            //                {
            //                    var worksheet = workbook.Worksheet(1);
            //                    int startRow = 3;

            //                    // Ghi dòng 1: merge A1 đến R1 (18 cột)
            //                    worksheet.Cell("A1").Value = $"Data Production Máy Cắt Dây - 960B {month}/{year}";
            //                    worksheet.Cell("A1").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            //                    worksheet.Cell("A1").Style.Font.Bold = true;
            //                    worksheet.Cell("A1").Style.Font.FontSize = 18;

            //                    // Dòng 2: đã có sẵn header trong template, giữ nguyên

            //                    // Ghi dữ liệu từ dòng 3
            //                    for (int i = 0; i < dt.Rows.Count; i++)
            //                    {
            //                        for (int j = 1; j < dt.Columns.Count && j < 22; j++) // giới hạn 21 cột
            //                        {
            //                            worksheet.Cell(startRow + i, j).Value = dt.Rows[i][j].ToString();
            //                        }
            //                    }

            //                    workbook.Save();
            //                }

            //                MessageBox.Show($"Export Excel Success in {exportPath}!", "Notification");
            //            }
            //            catch (Exception ex)
            //            {
            //                MessageBox.Show("Export Excel Fail: " + ex.Message, "ERROR");
            //            }
            var query = @"
SELECT 
    dv.Days,
    dv.MachineID,
    m.MachineName,
    dv.PowerRun,
    dv.Operation,
    dv.SmallStop,
    dv.Fault,
    dv.Break,
    dv.Maintenance,
    dv.Eat,
    dv.Waiting,
    dv.CheckMachinery,
    dv.ChangeProductCode,
    dv.Glue_CleaningPaper,
    dv.MachineryEdit,
    dv.Others,
    IFNULL(pp.DayPlan, 0) AS TargetDayHours,
    dv.OEERatio,
    dv.OKProductRatio,
    dv.OutputRatio,
    dv.ActivityRatio
FROM dayvalues dv
JOIN machine m ON dv.MachineID = m.MachineID
LEFT JOIN plan_production pp 
    ON dv.MachineID = pp.MachineID 
   AND dv.Days = pp.Days
WHERE MONTH(dv.Days) = @month 
  AND YEAR(dv.Days) = @year
  AND m.LineID = @lineId
  AND m.MachineName <> 'Spare'
ORDER BY dv.Days, m.MachineName;";

            string exportFolder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                "ExportedReports"
            );

            string exportPath = Path.Combine(
                exportFolder,
                $"DailyData_Thang{month}_Line550B_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"
            );

            try
            {
                if (!Directory.Exists(exportFolder))
                    Directory.CreateDirectory(exportFolder);

                // 1) Read data from MySQL
                var dt = new DataTable();
                using (var conn = new MySqlConnection(connectionString))
                using (var cmd = new MySqlCommand(query, conn))
                using (var adapter = new MySqlDataAdapter(cmd))
                {
                    cmd.Parameters.AddWithValue("@month", month);
                    cmd.Parameters.AddWithValue("@year", year);
                    cmd.Parameters.AddWithValue("@lineId", 1);

                    adapter.Fill(dt);
                }

                // 2) Create new Excel (NO template needed)
                using (var wb = new XLWorkbook())
                {
                    var ws = wb.Worksheets.Add("DailyData");

                    int titleRow = 1;
                    int headerRow = 2;
                    int startRow = 3;

                    int colCount = dt.Columns.Count;
                    int rowCount = dt.Rows.Count;

                    // ===== Title =====
                    ws.Range(titleRow, 1, titleRow, colCount).Merge();
                    ws.Cell(titleRow, 1).Value = $"Data Production Line 550B - Month {month}/{year}";
                    ws.Cell(titleRow, 1).Style.Font.Bold = true;
                    ws.Cell(titleRow, 1).Style.Font.FontSize = 16;
                    ws.Cell(titleRow, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Row(titleRow).Height = 24;

                    // ===== Header =====
                    for (int j = 0; j < colCount; j++)
                    {
                        ws.Cell(headerRow, j + 1).Value = dt.Columns[j].ColumnName;
                    }

                    var headerRange = ws.Range(headerRow, 1, headerRow, colCount);
                    headerRange.Style.Font.Bold = true;
                    headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    headerRange.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    headerRange.Style.Fill.BackgroundColor = XLColor.LightGray;
                    headerRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    headerRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                    ws.Row(headerRow).Height = 20;

                    // ===== Data =====
                    for (int i = 0; i < rowCount; i++)
                    {
                        for (int j = 0; j < colCount; j++)
                        {
                            ws.Cell(startRow + i, j + 1).Value = dt.Rows[i][j].ToString();
                        }
                    }

                    if (rowCount > 0)
                    {
                        var dataRange = ws.Range(startRow, 1, startRow + rowCount - 1, colCount);
                        dataRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                        dataRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                        // Format gợi ý (nếu cột Days là Date)
                        // Cột 1 là dv.Days theo query
                        ws.Column(1).Style.DateFormat.Format = "yyyy-MM-dd";

                        // Nếu ratio là số thập phân 0..1 thì format %
                        // (Nếu DB đã là % 0..100 thì comment 4 dòng này)
                        ws.Column(18).Style.NumberFormat.Format = "0.00%"; // OEERatio
                        ws.Column(19).Style.NumberFormat.Format = "0.00%"; // OKProductRatio
                        ws.Column(20).Style.NumberFormat.Format = "0.00%"; // OutputRatio
                        ws.Column(21).Style.NumberFormat.Format = "0.00%"; // ActivityRatio
                    }

                    // Freeze title+header
                    ws.SheetView.FreezeRows(2);

                    // Auto fit
                    ws.Columns(1, colCount).AdjustToContents();

                    wb.SaveAs(exportPath);
                }

                MessageBox.Show($"Export Excel Success!\n{exportPath}", "Notification");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Export Excel Fail: " + ex.Message, "ERROR");
            }
        }

        private void ExportExcelPeriod(DateTime FromDate, DateTime ToDate)
        {
            string query = $"SELECT * FROM dayvalues WHERE Days BETWEEN @fromDate AND @toDate AND MachineID = {machineID} ORDER BY Days";
            string exportFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "ExportedReports");
            string exportPath = Path.Combine(exportFolder, $"DailyData_{FromDate:yyyyMMdd}_to_{FromDate:yyyyMMdd}.xlsx");
            string templatePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "FormProductionData.xlsx");
            try
            {
                if (!Directory.Exists(exportFolder))
                    Directory.CreateDirectory(exportFolder);

                File.Copy(templatePath, exportPath, true);

                // Đọc dữ liệu từ MySQL
                var dt = new DataTable();
                using (var conn = new MySqlConnection(connectionString))
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@fromDate", FromDate.Date);
                    cmd.Parameters.AddWithValue("@toDate", ToDate.Date);
                    using (var adapter = new MySqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
                using (var workbook = new XLWorkbook(exportPath))
                {
                    var worksheet = workbook.Worksheet(1);
                    int startRow = 3;

                    // Ghi dòng 1: merge A1 đến R1 (18 cột)
                    worksheet.Cell("A1").Value = $"Data Production Máy Cắt Dây - 550B FROM {FromDate} TO {ToDate}";
                    worksheet.Cell("A1").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell("A1").Style.Font.Bold = true;
                    worksheet.Cell("A1").Style.Font.FontSize = 18;

                    // Dòng 2: đã có sẵn header trong template, giữ nguyên

                    // Ghi dữ liệu từ dòng 3
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        for (int j = 1; j < dt.Columns.Count && j < 20; j++) // giới hạn 19 cột
                        {
                            worksheet.Cell(startRow + i, j).Value = dt.Rows[i][j].ToString();
                        }
                    }

                    workbook.Save();
                }

                MessageBox.Show($"Export Excel Success!", "Notification");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Export Excel Fail: " + ex.Message, "ERROR");
                Console.WriteLine(ex.Message);
            }
        }


        private async void LoadYearChart()
        {
            SeriesCollectionLinePeriod = new SeriesCollection();
            LabelsLine = new ObservableCollection<string>();

            int fromYear = SelectedYear;
            int toYear = SelectedYearEnd;
            int machineId = machineID; // Adjust if needed

            var valuesOEE = new ChartValues<ObservableValue>();
            var valuesOKProduct = new ChartValues<ObservableValue>();
            var valuesOutput = new ChartValues<ObservableValue>();
            var valuesActivity = new ChartValues<ObservableValue>();

            await Task.Run(() =>
            {
                if (fromYear == toYear)
                {
                    int lastMonth = (fromYear == DateTime.Now.Year) ? DateTime.Now.Month : 12;
                    for (int month = 1; month <= lastMonth; month++)
                    {
                        // Calculate averages for each metric
                        double avgOEE = new Calculate_Class().CalculateOEEMachineMonth(fromYear, month, machineId);
                        double avgOKProduct = new Calculate_Class().CalculateOKProductMachineMonth(fromYear, month, machineId);
                        double avgOutput = new Calculate_Class().CalculateOutputMachineMonth(fromYear, month, machineId);
                        double avgActivity = new Calculate_Class().CalculateActivityMachineMonth(fromYear, month, machineId);

                        valuesOEE.Add(new ObservableValue(avgOEE));
                        valuesOKProduct.Add(new ObservableValue(avgOKProduct));
                        valuesOutput.Add(new ObservableValue(avgOutput));
                        valuesActivity.Add(new ObservableValue(avgActivity));

                        LabelsLine.Add($"Tháng {month}");
                    }
                }
                else
                {
                    for (int year = fromYear; year <= toYear; year++)
                    {
                        double avgOEE = new Calculate_Class().CalculateOEEMachineYear(year, machineId);
                        double avgOKProduct = new Calculate_Class().CalculateOKProductMachineYear(year, machineId);
                        double avgOutput = new Calculate_Class().CalculateOutputMachineYear(year, machineId);
                        double avgActivity = new Calculate_Class().CalculateActivityMachineYear(year, machineId);

                        valuesOEE.Add(new ObservableValue(avgOEE));
                        valuesOKProduct.Add(new ObservableValue(avgOKProduct));
                        valuesOutput.Add(new ObservableValue(avgOutput));
                        valuesActivity.Add(new ObservableValue(avgActivity));

                        LabelsLine.Add(year.ToString());
                    }
                }
            });

            Application.Current.Dispatcher.Invoke(() =>
            {
                SeriesCollectionLinePeriod = new SeriesCollection
                {
                    new LineSeries
                    {
                        Title = "OEE Ratio",
                        Values = valuesOEE,
                        PointGeometry = DefaultGeometries.Circle,
                        Stroke = Brushes.Red,
                        PointGeometrySize = 8,
                        LineSmoothness = 0.2, // Độ mượt của đường
                        Fill = Brushes.Transparent
                    },
                    new LineSeries
                    {
                        Title = "OK Product Ratio",
                        Values = valuesOKProduct,
                        PointGeometry = DefaultGeometries.Circle,
                        Stroke = Brushes.DarkOrange,
                        PointGeometrySize = 8,
                        LineSmoothness = 0.2,
                        Fill = Brushes.Transparent
                    },
                    new LineSeries
                    {
                        Title = "Output Ratio",
                        Values = valuesOutput,
                        PointGeometry = DefaultGeometries.Circle,
                        Stroke = Brushes.Green,
                        PointGeometrySize = 8,
                        LineSmoothness = 0.2,
                        Fill = Brushes.Transparent
                    },
                    new LineSeries
                    {
                        Title = "Activity Ratio",
                        Values = valuesActivity,
                        PointGeometry = DefaultGeometries.Circle,
                        Stroke = Brushes.Purple,
                        PointGeometrySize = 8,
                        LineSmoothness = 0.2,
                        Fill = Brushes.Transparent
                    }
                };
            });
        }
        //private async void UpdateLineChartValuesOnly()
        //{
        //    try
        //    {
        //        int daysInMonth = DateTime.DaysInMonth(SelectedYear, SelectedMonth);
        //        int today = DateTime.Now.Day;
        //        int machineId = machineID; // Adjust if needed
        //        var values1 = new ChartValues<ObservableValue>();
        //        var values2 = new ChartValues<ObservableValue>();
        //        var values3 = new ChartValues<ObservableValue>();
        //        var values4 = new ChartValues<ObservableValue>();

        //        await Task.Run(() =>
        //        {
        //            for (int i = 0; i < today + 1; i++)
        //            {
        //                if (i == 0)
        //                {
        //                    values1.Add(new ObservableValue(0));
        //                    values2.Add(new ObservableValue(0));
        //                    values3.Add(new ObservableValue(0));
        //                    values4.Add(new ObservableValue(0));
        //                }
        //                else
        //                {
        //                    DateTime dateTime = new DateTime(SelectedYear, SelectedMonth, i);
        //                    values1.Add(new ObservableValue(new Calculate_Class().CalculateOEEMachine(dateTime, machineId)));
        //                    values2.Add(new ObservableValue(new Calculate_Class().CalculateOKProductMachine(dateTime, machineId)));
        //                    values3.Add(new ObservableValue(new Calculate_Class().CalculateOutputMachine(dateTime, machineId)));
        //                    values4.Add(new ObservableValue(new Calculate_Class().CalculateActivityMachine(dateTime, machineId)));
        //                }
        //            }
        //        });

        //        Application.Current.Dispatcher.Invoke(() =>
        //        {
        //            // Chỉ thay đổi values của từng LineSeries trong SeriesCollectionLine
        //            if (SeriesCollectionLine != null && SeriesCollectionLine.Count >= 4)
        //            {
        //                ((LineSeries)SeriesCollectionLine[0]).Values = values1;
        //                ((LineSeries)SeriesCollectionLine[1]).Values = values2;
        //                ((LineSeries)SeriesCollectionLine[2]).Values = values3;
        //                ((LineSeries)SeriesCollectionLine[3]).Values = values4;
        //            }
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show($"Error updating line chart values: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        //    }
        //}
        private async void UpdateLineChartValuesOnly()
        {
            try
            {
                int currentMonth = DateTime.Now.Month;
                int currentYear = DateTime.Now.Year;
                int currentDay = DateTime.Now.Day;

                int selectedMonth = SelectedMonth;
                int selectedYear = SelectedYear;

                // Tương lai thì không xử lý
                if (selectedYear > currentYear || (selectedYear == currentYear && selectedMonth > currentMonth))
                {
                    MessageBox.Show($"No data for {selectedMonth}/{selectedYear}", "Notifycation", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                int daysInMonth = DateTime.DaysInMonth(selectedYear, selectedMonth);
                int daysToLoad = (selectedYear == currentYear && selectedMonth == currentMonth)
                    ? currentDay
                    : daysInMonth;

                var values1 = new ChartValues<ObservableValue>();
                var values2 = new ChartValues<ObservableValue>();
                var values3 = new ChartValues<ObservableValue>();
                var values4 = new ChartValues<ObservableValue>();

                int machineId = machineID;

                await Task.Run(() =>
                {
                    for (int day = 0; day <= daysToLoad; day++)
                    {
                        if (day == 0)
                        {
                            values1.Add(new ObservableValue(0));
                            values2.Add(new ObservableValue(0));
                            values3.Add(new ObservableValue(0));
                            values4.Add(new ObservableValue(0));
                        }
                        else
                        {
                            DateTime dateTime = new DateTime(selectedYear, selectedMonth, day);
                            values1.Add(new ObservableValue(new Calculate_Class().CalculateOEEByLine(dateTime, LineID))); // 2 là Li
                            values2.Add(new ObservableValue(new Calculate_Class().CalculateOKProductRatioByLine(dateTime, LineID)));
                            values3.Add(new ObservableValue(new Calculate_Class().CalculateOutputRatioByLine(dateTime, LineID)));
                            values4.Add(new ObservableValue(new Calculate_Class().CalculateActivityRatioByLine(dateTime, LineID)));
                        }
                    }
                });

                // Cập nhật dữ liệu trên UI thread
                Application.Current.Dispatcher.Invoke(() =>
                {
                    if (SeriesCollectionLine != null && SeriesCollectionLine.Count >= 4)
                    {
                        ((LineSeries)SeriesCollectionLine[0]).Values = values1;
                        ((LineSeries)SeriesCollectionLine[1]).Values = values2;
                        ((LineSeries)SeriesCollectionLine[2]).Values = values3;
                        ((LineSeries)SeriesCollectionLine[3]).Values = values4;
                    }
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi cập nhật dữ liệu biểu đồ: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private async void UpdateStackChartValuesOnly()
        {
            int currentMonth = DateTime.Now.Month;
            int currentYear = DateTime.Now.Year;
            int today = DateTime.Now.Day;

            int selectedMonth = SelectedMonth;
            int selectedYear = SelectedYear;

            // Kiểm tra nếu là tháng tương lai
            if (selectedYear > currentYear || (selectedYear == currentYear && selectedMonth > currentMonth))
            {
                //MessageBox.Show("Không có dữ liệu cho tháng tương lai.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            int daysInMonth = DateTime.DaysInMonth(selectedYear, selectedMonth);
            int daysToLoad = (selectedYear == currentYear && selectedMonth == currentMonth)
                ? today
                : daysInMonth;

            int machineId = machineID;

            var values1 = new ChartValues<ObservableValue>();
            var values2 = new ChartValues<ObservableValue>();
            var values3 = new ChartValues<ObservableValue>();
            var values4 = new ChartValues<ObservableValue>();
            var values5 = new ChartValues<ObservableValue>();
            

            await Task.Run(() =>
            {
                var calc = new SDVN.ViewModel.Calculate_Class();

                for (int i = 0; i <= daysToLoad; i++)
                {
                    if (i == 0)
                    {
                        values1.Add(new ObservableValue(0));
                        values2.Add(new ObservableValue(0));
                        values3.Add(new ObservableValue(0));
                        values4.Add(new ObservableValue(0));
                        values5.Add(new ObservableValue(0));
                        
                    }
                    else
                    {
                        DateTime dateTime = new DateTime(selectedYear, selectedMonth, i);
                        var dayValues = calc.GetLineDaySummary(LineID, dateTime);

                        double total = dayValues.Operation + dayValues.SmallStop + dayValues.Fault + dayValues.MachineryEdit + dayValues.Others;

                        if (total > 0)
                        {
                            values1.Add(new ObservableValue(Math.Round(dayValues.Operation / total * 100, 2)));
                            values2.Add(new ObservableValue(Math.Round(dayValues.SmallStop / total * 100, 2)));
                            values3.Add(new ObservableValue(Math.Round(dayValues.Fault / total * 100, 2)));
                            values4.Add(new ObservableValue(Math.Round(dayValues.MachineryEdit / total * 100, 2)));
                            values5.Add(new ObservableValue(Math.Round(dayValues.Others / total * 100, 2)));
                         
                        }
                        else
                        {
                            values1.Add(new ObservableValue(0));
                            values2.Add(new ObservableValue(0));
                            values3.Add(new ObservableValue(0));
                            values4.Add(new ObservableValue(0));
                            values5.Add(new ObservableValue(0));
                           
                        }
                    }

                }
            });

            Application.Current.Dispatcher.Invoke(() =>
            {
                ValueStack1 = values1;
                ValueStack2 = values2;
                ValueStack3 = values3;
                ValueStack4 = values4;
                ValueStack5 = values5;
              
                ((StackedColumnSeries)SeriesCollectionStack[0]).Values = ValueStack1;
                ((StackedColumnSeries)SeriesCollectionStack[1]).Values = ValueStack2;
                ((StackedColumnSeries)SeriesCollectionStack[2]).Values = ValueStack3;
                ((StackedColumnSeries)SeriesCollectionStack[3]).Values = ValueStack4;
                ((StackedColumnSeries)SeriesCollectionStack[4]).Values = ValueStack5;
              
            });
        }

        private void UpdatePieChartValuesOnly()
        {
            var calc = new SDVN.ViewModel.Calculate_Class();
            int machineId = machineID;
            var day = selectedDate.Date;
            var values = calc.GetLineDaySummary(LineID, day);

            string[] dataproduct = mysqlHelper.GetLineProductionOutputByDay(LineID, day);
            string OkRatio = mysqlHelper.GetOkRatioByDay(machineId, day);


            okRatio = mysqlHelper.GetOkRatioByDay(machineId, day) + "%";
            PowerRun = calc.GetLinePowerRunTime(day, LineID);
            ValueOperation[0] = new ObservableValue(values.Operation);
            ValueSmallStop[0] = new ObservableValue(values.SmallStop);
            ValueFault[0] = new ObservableValue(values.Fault);
            ValueBreak[0] = new ObservableValue(values.Break);
            ValueMaintenance[0] = new ObservableValue(values.Maintenance);
            ValueEat[0] = new ObservableValue(values.Eat);
            ValueWaiting[0] = new ObservableValue(values.Waiting);
            ValueCheckMachinery[0] = new ObservableValue(values.CheckMachinery);
            ValueChangeProductCode[0] = new ObservableValue(values.ChangeProductCode);
            ValueGlueCleaningPaper[0] = new ObservableValue(values.GlueCleaningPaper);
            ValueMachineryEdit[0] = new ObservableValue(values.MachineryEdit);
            ValueOthers[0] = new ObservableValue(values.Others);
            totalProduct = dataproduct[0];
            okProduct = dataproduct[1];
            ngProduct = dataproduct[2];
            totalValue = values.Operation + values.SmallStop + values.Fault + values.Break + values.Maintenance + values.Eat + values.Waiting + values.CheckMachinery + values.ChangeProductCode + values.GlueCleaningPaper + values.MachineryEdit + values.Others;
            UpdatePercent(totalValue);
        }
        void simulation()
        {
            ValueOperation[0] = new ObservableValue(15);
            ValueSmallStop[0] = new ObservableValue(5);
            ValueFault[0] = new ObservableValue(0.1);
            ValueBreak[0] = new ObservableValue(3);
        }
        //private async void UpdateStackChartValuesOnly()
        //{
        //    int daysInMonth = DateTime.DaysInMonth(SelectedYear, SelectedMonth);
        //    int today = DateTime.Now.Day;
        //    int machineId = machineID;

        //    var values1 = new ChartValues<ObservableValue>();
        //    var values2 = new ChartValues<ObservableValue>();
        //    var values3 = new ChartValues<ObservableValue>();
        //    var values4 = new ChartValues<ObservableValue>();
        //    var values5 = new ChartValues<ObservableValue>();
        //    var values6 = new ChartValues<ObservableValue>();
        //    var values7 = new ChartValues<ObservableValue>();
        //    var values8 = new ChartValues<ObservableValue>();
        //    var values9 = new ChartValues<ObservableValue>();
        //    var values10 = new ChartValues<ObservableValue>();
        //    var values11 = new ChartValues<ObservableValue>();
        //    var values12 = new ChartValues<ObservableValue>();
        //    await Task.Run(() =>
        //    {
        //        var calc = new SDVN.ViewModel.Calculate_Class();

        //        for (int i = 1; i <= today; i++)
        //        {
        //            DateTime dateTime = new DateTime(SelectedYear, SelectedMonth, i);
        //            var dayValues = calc.GetMachineDayValues(dateTime, machineId);

        //            double total = dayValues.Operation + dayValues.SmallStop + dayValues.Fault + dayValues.Break +
        //                           dayValues.Maintenance + dayValues.Eat + dayValues.Waiting + dayValues.CheckMachinery +
        //                           dayValues.ChangeProductCode + dayValues.GlueCleaningPaper + dayValues.MachineryEdit + dayValues.Others;

        //            if (total > 0)
        //            {
        //                values1.Add(new ObservableValue(Math.Round(dayValues.Operation / total * 100, 2)));
        //                values2.Add(new ObservableValue(Math.Round(dayValues.SmallStop / total * 100, 2)));
        //                values3.Add(new ObservableValue(Math.Round(dayValues.Fault / total * 100, 2)));
        //                values4.Add(new ObservableValue(Math.Round(dayValues.Break / total * 100, 2)));
        //                values5.Add(new ObservableValue(Math.Round(dayValues.Maintenance / total * 100, 2)));
        //                values6.Add(new ObservableValue(Math.Round(dayValues.Eat / total * 100, 2)));
        //                values7.Add(new ObservableValue(Math.Round(dayValues.Waiting / total * 100, 2)));
        //                values8.Add(new ObservableValue(Math.Round(dayValues.CheckMachinery / total * 100, 2)));
        //                values9.Add(new ObservableValue(Math.Round(dayValues.ChangeProductCode / total * 100, 2)));
        //                values10.Add(new ObservableValue(Math.Round(dayValues.GlueCleaningPaper / total * 100, 2)));
        //                values11.Add(new ObservableValue(Math.Round(dayValues.MachineryEdit / total * 100, 2)));
        //                values12.Add(new ObservableValue(Math.Round(dayValues.Others / total * 100, 2)));
        //            }
        //            else
        //            {
        //                values1.Add(new ObservableValue(0));
        //                values2.Add(new ObservableValue(0));
        //                values3.Add(new ObservableValue(0));
        //                values4.Add(new ObservableValue(0));
        //                values5.Add(new ObservableValue(0));
        //                values6.Add(new ObservableValue(0));
        //                values7.Add(new ObservableValue(0));
        //                values8.Add(new ObservableValue(0));
        //                values9.Add(new ObservableValue(0));
        //                values10.Add(new ObservableValue(0));
        //                values11.Add(new ObservableValue(0));
        //                values12.Add(new ObservableValue(0));
        //            }
        //        }
        //    });

        //    Application.Current.Dispatcher.Invoke(() =>
        //    {
        //        ValueStack1 = values1;
        //        ValueStack2 = values2;
        //        ValueStack3 = values3;
        //        ValueStack4 = values4;
        //        ValueStack5 = values5;
        //        ValueStack6 = values6;
        //        ValueStack7 = values7;
        //        ValueStack8 = values8;
        //        ValueStack9 = values9;
        //        ValueStack10 = values10;
        //        ValueStack11 = values11;
        //        ValueStack12 = values12;
        //    });
        //}


        private async void UpdateStackYearChartData()
        {
            try
            {
                int fromYear = SelectedYear;
                int toYear = SelectedYearEnd;
                int machineId = machineID; // Sửa lại nếu cần

                var values1 = new ChartValues<ObservableValue>();
                var values2 = new ChartValues<ObservableValue>();
                var values3 = new ChartValues<ObservableValue>();
                var values4 = new ChartValues<ObservableValue>();
                var values5 = new ChartValues<ObservableValue>();
                var values6 = new ChartValues<ObservableValue>();
                var values7 = new ChartValues<ObservableValue>();
                var values8 = new ChartValues<ObservableValue>();
                var values9 = new ChartValues<ObservableValue>();
                var values10 = new ChartValues<ObservableValue>();
                var values11 = new ChartValues<ObservableValue>();
                var values12 = new ChartValues<ObservableValue>();
                LabelsStack = new ObservableCollection<string>();

                await Task.Run(() =>
                {
                    var calc = new SDVN.ViewModel.Calculate_Class();

                    if (fromYear == toYear)
                    {
                        int lastMonth = (fromYear == DateTime.Now.Year) ? DateTime.Now.Month : 12;
                        for (int month = 1; month <= lastMonth; month++)
                        {
                            // Lấy tổng từng trạng thái trong tháng
                            double operation = calc.CalculateOperationMonth(fromYear, month, machineId);
                            double smallStop = calc.CalculateSmallStopMonth(fromYear, month, machineId);
                            double fault = calc.CalculateFaultMonth(fromYear, month, machineId);
                            double breakVal = calc.CalculateBreakMonth(fromYear, month, machineId);
                            double maintenance = calc.CalculateMaintenanceMonth(fromYear, month, machineId);
                            double eat = calc.CalculateEatMonth(fromYear, month, machineId);
                            double waiting = calc.CalculateWaitingMonth(fromYear, month, machineId);
                            double checkMachinery = calc.CalculateCheckMachineryMonth(fromYear, month, machineId);
                            double changeProductCode = calc.CalculateChangeProductCodeMonth(fromYear, month, machineId);
                            double glueCleaningPaper = calc.CalculateGlueCleaningPaperMonth(fromYear, month, machineId);
                            double machineryEdit = calc.CalculateMachineryEditMonth(fromYear, month, machineId);
                            double others = calc.CalculateOthersMonth(fromYear, month, machineId);

                            double total = operation + smallStop + fault + breakVal + maintenance + eat + waiting + checkMachinery + changeProductCode + glueCleaningPaper + machineryEdit + others;

                            if (total > 0)
                            {
                                values1.Add(new ObservableValue(Math.Round(operation / total * 100, 2)));
                                values2.Add(new ObservableValue(Math.Round(smallStop / total * 100, 2)));
                                values3.Add(new ObservableValue(Math.Round(fault / total * 100, 2)));
                                values4.Add(new ObservableValue(Math.Round(breakVal / total * 100, 2)));
                                values5.Add(new ObservableValue(Math.Round(maintenance / total * 100, 2)));
                                values6.Add(new ObservableValue(Math.Round(eat / total * 100, 2)));
                                values7.Add(new ObservableValue(Math.Round(waiting / total * 100, 2)));
                                values8.Add(new ObservableValue(Math.Round(checkMachinery / total * 100, 2)));
                                values9.Add(new ObservableValue(Math.Round(changeProductCode / total * 100, 2)));
                                values10.Add(new ObservableValue(Math.Round(glueCleaningPaper / total * 100, 2)));
                                values11.Add(new ObservableValue(Math.Round(machineryEdit / total * 100, 2)));
                                values12.Add(new ObservableValue(Math.Round(others / total * 100, 2)));
                            }
                            else
                            {
                                values1.Add(new ObservableValue(0));
                                values2.Add(new ObservableValue(0));
                                values3.Add(new ObservableValue(0));
                                values4.Add(new ObservableValue(0));
                                values5.Add(new ObservableValue(0));
                                values6.Add(new ObservableValue(0));
                                values7.Add(new ObservableValue(0));
                                values8.Add(new ObservableValue(0));
                                values9.Add(new ObservableValue(0));
                                values10.Add(new ObservableValue(0));
                                values11.Add(new ObservableValue(0));
                                values12.Add(new ObservableValue(0));
                            }

                            LabelsStack.Add($"Tháng {month}");
                        }
                    }
                    else
                    {
                        for (int year = fromYear; year <= toYear; year++)
                        {
                            // Lấy tổng từng trạng thái trong năm
                            double operation = calc.CalculateOperationYear(year, machineId);
                            double smallStop = calc.CalculateSmallStopYear(year, machineId);
                            double fault = calc.CalculateFaultYear(year, machineId);
                            double breakVal = calc.CalculateBreakYear(year, machineId);
                            double maintenance = calc.CalculateMaintenanceYear(year, machineId);
                            double eat = calc.CalculateEatYear(year, machineId);
                            double waiting = calc.CalculateWaitingYear(year, machineId);
                            double checkMachinery = calc.CalculateCheckMachineryYear(year, machineId);
                            double changeProductCode = calc.CalculateChangeProductCodeYear(year, machineId);
                            double glueCleaningPaper = calc.CalculateGlueCleaningPaperYear(year, machineId);
                            double machineryEdit = calc.CalculateMachineryEditYear(year, machineId);
                            double others = calc.CalculateOthersYear(year, machineId);

                            double total = operation + smallStop + fault + breakVal + maintenance + eat + waiting + checkMachinery + changeProductCode + glueCleaningPaper + machineryEdit + others;

                            if (total > 0)
                            {
                                values1.Add(new ObservableValue(Math.Round(operation / total * 100, 2)));
                                values2.Add(new ObservableValue(Math.Round(smallStop / total * 100, 2)));
                                values3.Add(new ObservableValue(Math.Round(fault / total * 100, 2)));
                                values4.Add(new ObservableValue(Math.Round(breakVal / total * 100, 2)));
                                values5.Add(new ObservableValue(Math.Round(maintenance / total * 100, 2)));
                                values6.Add(new ObservableValue(Math.Round(eat / total * 100, 2)));
                                values7.Add(new ObservableValue(Math.Round(waiting / total * 100, 2)));
                                values8.Add(new ObservableValue(Math.Round(checkMachinery / total * 100, 2)));
                                values9.Add(new ObservableValue(Math.Round(changeProductCode / total * 100, 2)));
                                values10.Add(new ObservableValue(Math.Round(glueCleaningPaper / total * 100, 2)));
                                values11.Add(new ObservableValue(Math.Round(machineryEdit / total * 100, 2)));
                                values12.Add(new ObservableValue(Math.Round(others / total * 100, 2)));
                            }
                            else
                            {
                                values1.Add(new ObservableValue(0));
                                values2.Add(new ObservableValue(0));
                                values3.Add(new ObservableValue(0));
                                values4.Add(new ObservableValue(0));
                                values5.Add(new ObservableValue(0));
                                values6.Add(new ObservableValue(0));
                                values7.Add(new ObservableValue(0));
                                values8.Add(new ObservableValue(0));
                                values9.Add(new ObservableValue(0));
                                values10.Add(new ObservableValue(0));
                                values11.Add(new ObservableValue(0));
                                values12.Add(new ObservableValue(0));
                            }

                            LabelsStack.Add(year.ToString());
                        }
                    }
                });

                Application.Current.Dispatcher.Invoke(() =>
                {
                    ValueStack1 = values1;
                    ValueStack2 = values2;
                    ValueStack3 = values3;
                    ValueStack4 = values4;
                    ValueStack5 = values5;
                    ValueStack6 = values6;
                    ValueStack7 = values7;
                    ValueStack8 = values8;
                    ValueStack9 = values9;
                    ValueStack10 = values10;
                    ValueStack11 = values11;
                    ValueStack12 = values12;
                    SeriesCollectionStackPeriod = new SeriesCollection
            {
                new StackedColumnSeries
                {
                    Title ="Operating",
                    Fill = new SolidColorBrush(Colors.Green),
                    Values = ValueStack1,
                    DataLabels = true,
                    StackMode = StackMode.Values,
                    LabelPoint = point => $"{point.Participation:P0}",
                    LabelsPosition = BarLabelPosition.Perpendicular
                },
                new StackedColumnSeries
                {
                    Title = "Small Stop",
                    Fill = new SolidColorBrush(Colors.DarkOrange),
                    Values = ValueStack2,
                    DataLabels = true,
                    StackMode = StackMode.Values,
                    LabelPoint = point => $"{point.Participation:P0}",
                    LabelsPosition = BarLabelPosition.Perpendicular
                },
                new StackedColumnSeries
                {
                    Title = "Fault",
                    Fill = new SolidColorBrush(Colors.Red),
                    Values = ValueStack3,
                    DataLabels = true,
                    StackMode = StackMode.Values,
                    LabelPoint = point => $"{point.Participation:P0}",
                    LabelsPosition = BarLabelPosition.Perpendicular
                },
                new StackedColumnSeries
                {
                    Title = "Break",
                    Fill = new SolidColorBrush(Colors.Gray),
                    Values = ValueStack4,
                    DataLabels = true,
                    StackMode = StackMode.Values,
                    LabelPoint = point => $"{point.Participation:P0}",
                    LabelsPosition = BarLabelPosition.Perpendicular
                },
                new StackedColumnSeries
                {
                    Title = "Maintenance",
                    Fill = new SolidColorBrush(Colors.DarkRed),
                    Values = ValueStack5,
                    DataLabels = true,
                    StackMode = StackMode.Values,
                    LabelPoint = point => $"{point.Participation:P0}",
                    LabelsPosition = BarLabelPosition.Perpendicular
                },
                new StackedColumnSeries
                {
                    Title = "Eat",
                    Fill = (SolidColorBrush)(new BrushConverter().ConvertFrom("#B39000")),
                    Values = ValueStack6,
                    DataLabels = true,
                    StackMode = StackMode.Values,
                    LabelPoint = point => $"{point.Participation:P0}",
                    LabelsPosition = BarLabelPosition.Perpendicular
                },
                new StackedColumnSeries
                {
                    Title = "Waiting",
                    Fill = new SolidColorBrush(Colors.Purple),
                    Values = ValueStack7,
                    DataLabels = true,
                    StackMode = StackMode.Values,
                    LabelPoint = point => $"{point.Participation:P0}",
                    LabelsPosition = BarLabelPosition.Perpendicular
                },
                        new StackedColumnSeries
                {
                    Title = "Check Machinery",
                    Fill = (SolidColorBrush)(new BrushConverter().ConvertFrom("#0046A9")),
                    Values = ValueStack8,
                    DataLabels = true,
                    StackMode = StackMode.Values,
                    LabelPoint = point => $"{point.Participation:P0}",
                    LabelsPosition = BarLabelPosition.Perpendicular
                },
                new StackedColumnSeries
                {
                    Title = "Change Product Code",
                    Fill = (SolidColorBrush)(new BrushConverter().ConvertFrom("#AF5000")),
                    Values = ValueStack9,
                    DataLabels = true,
                    StackMode = StackMode.Values,
                    LabelPoint = point => $"{point.Participation:P0}",
                    LabelsPosition = BarLabelPosition.Perpendicular
                },
                new StackedColumnSeries
                {
                    Title = "Glue Cleaning Paper",
                    Fill = new SolidColorBrush(Colors.Lime),
                    Values = ValueStack10,
                    DataLabels = true,
                    StackMode = StackMode.Values,
                    LabelPoint = point => $"{point.Participation:P0}",
                    LabelsPosition = BarLabelPosition.Perpendicular
                },
                 new StackedColumnSeries
                {
                    Title = "MachineryEdit",
                    Fill = new SolidColorBrush(Colors.RoyalBlue),
                    Values = ValueStack11,
                    DataLabels = true,
                    StackMode = StackMode.Values,
                    LabelPoint = point => $"{point.Participation:P0}",
                    LabelsPosition = BarLabelPosition.Perpendicular
                },
                new StackedColumnSeries
                {
                    Title = "Others",
                    Fill = new SolidColorBrush(Colors.Black),
                    Values = ValueStack12,
                    DataLabels = true,
                    StackMode = StackMode.Values,
                    LabelPoint = point => $"{point.Participation:P0}",
                    LabelsPosition = BarLabelPosition.Perpendicular
                }
            };
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating stack year chart data: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        public void StopTimer()
        {
            if (timerData == null) return;
            try { timerData.Stop(); } catch { }
            try { timerData.Elapsed -= TimerData_Elapsed; } catch { }
            // KHÔNG dispose nếu bạn còn muốn quay lại màn này và dùng lại cùng VM
            // Nếu mỗi lần mở tạo VM mới thì có thể Dispose() & = null:
            try { timerData.Dispose(); } catch { }
            try
            {
                timerData = null;
                ValueOperation.Clear();
                ValueSmallStop.Clear();
                ValueFault.Clear();
                ValueBreak.Clear();
                ValueMaintenance.Clear();
                ValueEat.Clear();
                ValueWaiting.Clear();
                ValueCheckMachinery.Clear();
                ValueChangeProductCode.Clear();
                ValueGlueCleaningPaper.Clear();
                ValueOthers.Clear();
                ValueMachineryEdit.Clear();
                SeriesCollectionLine.Clear();
                SeriesCollectionStack.Clear();
                if (SeriesCollectionStackPeriod != null)
                {
                    SeriesCollectionStackPeriod.Clear();
                }
                //LabelsStack.Clear();
                //PointLabel = null;
                ValueLine1.Clear();
                ValueLine2.Clear();
                ValueLine3.Clear();
                ValueLine4.Clear();
                ValueStack1.Clear();
                ValueStack2.Clear();
                ValueStack3.Clear();
                ValueStack4.Clear();
                ValueStack5.Clear();
              
            }
            catch { }

        }
        Calculate_Class calculate_Class = new Calculate_Class();

        #region Variables

        public ICommand ApplyDaysCommand { get; set; }
        public ICommand ApplyMonthCommand { get; set; }
        public ICommand ApplyPeriodCommand { get; set; }
        public ICommand ExportDayCommand { get; set; }
        public ICommand ExportMonthCommand { get; set; }
        public ICommand ExportPeriodCommand { get; set; }
        public ICommand ApplyDays5Command { get; set; }  ///// Mới
        public Func<ChartPoint, string> PointLabel { get; set; }
        public ObservableCollection<TimeSegment> TimeSegments { get; set; }
        //string connectionString = $"server=127.0.0.1;port=3306;database=sdvn;uid=root;password=1234;SslMode=None;";
        string connectionString = "";
        /// <summary>
        ///  /// <summary>/// New
        private ChartValues<ObservableValue> _valuesPieOperation5;
        public ChartValues<ObservableValue> ValuePieOperation5
        {
            get => _valuesPieOperation5;
            set
            {
                _valuesPieOperation5 = value;
                OnPropertyChanged(nameof(ValuePieOperation5));
            }
        }
        private ChartValues<ObservableValue> _valuesPieSmallStop5;
        public ChartValues<ObservableValue> ValuePieSmallStop5
        {
            get => _valuesPieSmallStop5;
            set
            {
                _valuesPieSmallStop5 = value;
                OnPropertyChanged(nameof(ValuePieSmallStop5));
            }
        }
        private ChartValues<ObservableValue> _valuesPieFault5;
        public ChartValues<ObservableValue> ValuePieFault5
        {
            get => _valuesPieFault5;
            set
            {
                _valuesPieFault5 = value;
                OnPropertyChanged(nameof(ValuePieFault5));
            }
        }
        private ChartValues<ObservableValue> _valuesMachineryEdit5;
        public ChartValues<ObservableValue> ValuePieMachineryEdit5
        {
            get => _valuesMachineryEdit5;
            set
            {
                _valuesMachineryEdit5 = value;
                OnPropertyChanged(nameof(ValuePieMachineryEdit5));
            }
        }
        private ChartValues<ObservableValue> _valuesOthers5;
        public ChartValues<ObservableValue> ValuePieOthers5
        {
            get => _valuesOthers5;
            set
            {
                _valuesOthers5 = value;
                OnPropertyChanged(nameof(ValuePieOthers5));
            }
        }
        /// <summary>
        /// <summary>
        private string _operationPercent5;
        public string OperationPercent5
        {
            get => _operationPercent5;
            set
            {
                if (_operationPercent5 != value)
                {
                    _operationPercent5 = value;
                    OnPropertyChanged(nameof(OperationPercent5)); // Gọi PropertyChanged khi cập nhật
                }
            }
        }
        private string _SmallStopPercent5;
        public string SmallStopPercent5
        {
            get => _SmallStopPercent5;
            set
            {
                if (_SmallStopPercent5 != value)
                {
                    _SmallStopPercent5 = value;
                    OnPropertyChanged(nameof(SmallStopPercent5)); // Gọi PropertyChanged khi cập nhật
                }
            }
        }
        private string _FaultPercent5;
        public string FaultPercent5
        {
            get => _FaultPercent5;
            set
            {
                if (_FaultPercent5 != value)
                {
                    _FaultPercent5 = value;
                    OnPropertyChanged(nameof(FaultPercent5)); // Gọi PropertyChanged khi cập nhật
                }
            }
        }
        private string _MachineryEditPercent5;
        public string MachineryEditPercent5
        {
            get => _MachineryEditPercent5;
            set
            {
                if (_MachineryEditPercent5 != value)
                {
                    _MachineryEditPercent5 = value;
                    OnPropertyChanged(nameof(MachineryEditPercent5)); // Gọi PropertyChanged khi cập nhật
                }
            }
        }
        private string _OthersPercent5;
        public string OthersPercent5
        {
            get => _OthersPercent5;
            set
            {
                if (_OthersPercent5 != value)
                {
                    _OthersPercent5 = value;
                    OnPropertyChanged(nameof(OthersPercent5)); // Gọi PropertyChanged khi cập nhật
                }
            }
        }
        /// </summary>
        /// <summary>///////////////// PIE mới
        private ChartValues<ObservableValue> _ValueOperation5;

        public ChartValues<ObservableValue> ValueOperation5
        {
            get => _ValueOperation5;
            set
            {
                _ValueOperation5 = value;
                OnPropertyChanged(nameof(ValueOperation5));
                OnPropertyChanged(nameof(OperationPercent));
            }
        }
        private ChartValues<ObservableValue> _ValueSmallStop5;

        public ChartValues<ObservableValue> ValueSmallStop5
        {
            get => _ValueSmallStop5;
            set
            {
                _ValueSmallStop5 = value;
                OnPropertyChanged(nameof(ValueSmallStop5));
                OnPropertyChanged(nameof(SmallStopPercent));
            }
        }
        private ChartValues<ObservableValue> _ValueFault5;
        public ChartValues<ObservableValue> ValueFault5
        {
            get => _ValueFault5;
            set
            {
                _ValueFault5 = value;
                OnPropertyChanged(nameof(ValueFault5));
                OnPropertyChanged(nameof(FaultPercent));
            }
        }

        private ChartValues<ObservableValue> _ValueOthers5;
        public ChartValues<ObservableValue> ValueOthers5
        {
            get => _ValueOthers5;
            set
            {
                _ValueOthers5 = value;
                OnPropertyChanged(nameof(ValueOthers5));
                OnPropertyChanged(nameof(OthersPercent));
            }
        }

        private ChartValues<ObservableValue> _ValueMachineryEdit5;
        public ChartValues<ObservableValue> ValueMachineryEdit5
        {
            get => _ValueMachineryEdit5;
            set
            {
                _ValueMachineryEdit5 = value;
                OnPropertyChanged(nameof(ValueMachineryEdit5));
                OnPropertyChanged(nameof(OthersPercent));
            }
        }
        /// </summary>
        /// </summary>
        /// </summary>
        #region ValuePie
        private ChartValues<ObservableValue> _ValueOperation;

        public ChartValues<ObservableValue> ValueOperation
        {
            get => _ValueOperation;
            set
            {
                _ValueOperation = value;
                OnPropertyChanged(nameof(ValueOperation));
                OnPropertyChanged(nameof(OperationPercent));
            }
        }
        private ChartValues<ObservableValue> _ValueSmallStop;

        public ChartValues<ObservableValue> ValueSmallStop
        {
            get => _ValueSmallStop;
            set
            {
                _ValueSmallStop = value;
                OnPropertyChanged(nameof(ValueSmallStop));
                OnPropertyChanged(nameof(SmallStopPercent));
            }
        }
        private ChartValues<ObservableValue> _ValueFault;
        public ChartValues<ObservableValue> ValueFault
        {
            get => _ValueFault;
            set
            {
                _ValueFault = value;
                OnPropertyChanged(nameof(ValueFault));
                OnPropertyChanged(nameof(FaultPercent));
            }
        }
        private ChartValues<ObservableValue> _ValueBreak;
        public ChartValues<ObservableValue> ValueBreak
        {
            get => _ValueBreak;
            set
            {
                _ValueBreak = value;
                OnPropertyChanged(nameof(ValueBreak));
                OnPropertyChanged(nameof(BreakPercent));
            }
        }
        private ChartValues<ObservableValue> _ValueMaintenance;
        public ChartValues<ObservableValue> ValueMaintenance
        {
            get => _ValueMaintenance;
            set
            {
                _ValueMaintenance = value;
                OnPropertyChanged(nameof(ValueMaintenance));
                //OnPropertyChanged(nameof(EatPercent));
            }
        }
        private ChartValues<ObservableValue> _ValueEat;
        public ChartValues<ObservableValue> ValueEat
        {
            get => _ValueEat;
            set
            {
                _ValueEat = value;
                OnPropertyChanged(nameof(ValueEat));
                OnPropertyChanged(nameof(EatPercent));
            }
        }
        private ChartValues<ObservableValue> _ValueWaiting;
        public ChartValues<ObservableValue> ValueWaiting
        {
            get => _ValueWaiting;
            set
            {
                _ValueWaiting = value;
                OnPropertyChanged(nameof(ValueWaiting));
                OnPropertyChanged(nameof(WaitingPercent));
            }
        }
        private ChartValues<ObservableValue> _ValueCheckMachinery;
        public ChartValues<ObservableValue> ValueCheckMachinery
        {
            get => _ValueCheckMachinery;
            set
            {
                _ValueCheckMachinery = value;
                OnPropertyChanged(nameof(ValueCheckMachinery));
                OnPropertyChanged(nameof(CheckMachineryPercent));
            }
        }
        private ChartValues<ObservableValue> _ValueChangeProductCode;
        public ChartValues<ObservableValue> ValueChangeProductCode
        {
            get => _ValueChangeProductCode;
            set
            {
                _ValueChangeProductCode = value;
                OnPropertyChanged(nameof(ValueChangeProductCode));
                //OnPropertyChanged(nameof(CheckMachineryPercent));
            }
        }
        private ChartValues<ObservableValue> _ValueGlueCleaningPaper;
        public ChartValues<ObservableValue> ValueGlueCleaningPaper
        {
            get => _ValueGlueCleaningPaper;
            set
            {
                _ValueGlueCleaningPaper = value;
                OnPropertyChanged(nameof(ValueGlueCleaningPaper));
                //OnPropertyChanged(nameof(CheckMachineryPercent));
            }
        }

        private ChartValues<ObservableValue> _ValueOthers;
        public ChartValues<ObservableValue> ValueOthers
        {
            get => _ValueOthers;
            set
            {
                _ValueOthers = value;
                OnPropertyChanged(nameof(ValueOthers));
                OnPropertyChanged(nameof(OthersPercent));
            }
        }

        private ChartValues<ObservableValue> _ValueMachineryEdit;
        public ChartValues<ObservableValue> ValueMachineryEdit
        {
            get => _ValueMachineryEdit;
            set
            {
                _ValueMachineryEdit = value;
                OnPropertyChanged(nameof(ValueMachineryEdit));
                OnPropertyChanged(nameof(OthersPercent));
            }
        }
        #endregion

        #region ValuePiePercent
        private string _operationPercent;
        public string OperationPercent
        {
            get => _operationPercent;
            set
            {
                if (_operationPercent != value)
                {
                    _operationPercent = value;
                    OnPropertyChanged(nameof(OperationPercent)); // Gọi PropertyChanged khi cập nhật
                }
            }
        }
        private string _SmallStopPercent;
        public string SmallStopPercent
        {
            get => _SmallStopPercent;
            set
            {
                if (_SmallStopPercent != value)
                {
                    _SmallStopPercent = value;
                    OnPropertyChanged(nameof(SmallStopPercent)); // Gọi PropertyChanged khi cập nhật
                }
            }
        }
        private string _FaultPercent;
        public string FaultPercent
        {
            get => _FaultPercent;
            set
            {
                if (_FaultPercent != value)
                {
                    _FaultPercent = value;
                    OnPropertyChanged(nameof(FaultPercent)); // Gọi PropertyChanged khi cập nhật
                }
            }
        }
        private string _BreakPercent;
        public string BreakPercent
        {
            get => _BreakPercent;
            set
            {
                if (_BreakPercent != value)
                {
                    _BreakPercent = value;
                    OnPropertyChanged(nameof(BreakPercent)); // Gọi PropertyChanged khi cập nhật
                }
            }
        }
        private string _MaintenancePercent;
        public string MaintenancePercent
        {
            get => _MaintenancePercent;
            set
            {
                if (_MaintenancePercent != value)
                {
                    _MaintenancePercent = value;
                    OnPropertyChanged(nameof(MaintenancePercent)); // Gọi PropertyChanged khi cập nhật
                }
            }
        }
        private string _EatPercent;
        public string EatPercent
        {
            get => _EatPercent;
            set
            {
                if (_EatPercent != value)
                {
                    _EatPercent = value;
                    OnPropertyChanged(nameof(EatPercent)); // Gọi PropertyChanged khi cập nhật
                }
            }
        }
        private string _WaitingPercent;
        public string WaitingPercent
        {
            get => _WaitingPercent;
            set
            {
                if (_WaitingPercent != value)
                {
                    _WaitingPercent = value;
                    OnPropertyChanged(nameof(WaitingPercent)); // Gọi PropertyChanged khi cập nhật
                }
            }
        }
        private string _CheckMachineryPercent;
        public string CheckMachineryPercent
        {
            get => _CheckMachineryPercent;
            set
            {
                if (_CheckMachineryPercent != value)
                {
                    _CheckMachineryPercent = value;
                    OnPropertyChanged(nameof(CheckMachineryPercent)); // Gọi PropertyChanged khi cập nhật
                }
            }
        }
        private string _ChangeProductCodePercent;
        public string ChangeProductCodePercent
        {
            get => _ChangeProductCodePercent;
            set
            {
                if (_ChangeProductCodePercent != value)
                {
                    _ChangeProductCodePercent = value;
                    OnPropertyChanged(nameof(ChangeProductCodePercent)); // Gọi PropertyChanged khi cập nhật
                }
            }
        }
        private string _CleaningPercent;
        public string CleaningPercent
        {
            get => _CleaningPercent;
            set
            {
                if (_CleaningPercent != value)
                {
                    _CleaningPercent = value;
                    OnPropertyChanged(nameof(CleaningPercent)); // Gọi PropertyChanged khi cập nhật
                }
            }
        }
        private string _MachineryEditPercent;
        public string MachineryEditPercent
        {
            get => _MachineryEditPercent;
            set
            {
                if (_MachineryEditPercent != value)
                {
                    _MachineryEditPercent = value;
                    OnPropertyChanged(nameof(MachineryEditPercent)); // Gọi PropertyChanged khi cập nhật
                }
            }
        }
        private string _OthersPercent;
        public string OthersPercent
        {
            get => _OthersPercent;
            set
            {
                if (_OthersPercent != value)
                {
                    _OthersPercent = value;
                    OnPropertyChanged(nameof(OthersPercent)); // Gọi PropertyChanged khi cập nhật
                }
            }
        }
        #region Variable
        private ChartValues<ObservableValue> _values;
        public ChartValues<ObservableValue> ValueStack1
        {
            get => _values;
            set
            {
                _values = value;
                OnPropertyChanged(nameof(ValueStack1));
            }
        }
        private ChartValues<ObservableValue> _values2;
        public ChartValues<ObservableValue> ValueStack2
        {
            get => _values2;
            set
            {
                _values2 = value;
                OnPropertyChanged(nameof(ValueStack2));
            }
        }
        private ChartValues<ObservableValue> _values3;
        public ChartValues<ObservableValue> ValueStack3
        {
            get => _values3;
            set
            {
                _values3 = value;
                OnPropertyChanged(nameof(ValueStack3));
            }
        }
        private ChartValues<ObservableValue> _values4;
        public ChartValues<ObservableValue> ValueStack4
        {
            get => _values4;
            set
            {
                _values4 = value;
                OnPropertyChanged(nameof(ValueStack4));
            }
        }
        private ChartValues<ObservableValue> _values5;
        public ChartValues<ObservableValue> ValueStack5
        {
            get => _values5;
            set
            {
                _values5 = value;
                OnPropertyChanged(nameof(ValueStack5));
            }
        }
        private ChartValues<ObservableValue> _values6;
        public ChartValues<ObservableValue> ValueStack6
        {
            get => _values6;
            set
            {
                _values6 = value;
                OnPropertyChanged(nameof(ValueStack6));
            }
        }
        private ChartValues<ObservableValue> _values7;
        public ChartValues<ObservableValue> ValueStack7
        {
            get => _values7;
            set
            {
                _values7 = value;
                OnPropertyChanged(nameof(ValueStack7));
            }
        }
        private ChartValues<ObservableValue> _values8;
        public ChartValues<ObservableValue> ValueStack8
        {
            get => _values8;
            set
            {
                _values8 = value;
                OnPropertyChanged(nameof(ValueStack8));
            }
        }
        private ChartValues<ObservableValue> _values9;
        public ChartValues<ObservableValue> ValueStack9
        {
            get => _values9;
            set
            {
                _values9 = value;
                OnPropertyChanged(nameof(ValueStack9));
            }
        }
        private ChartValues<ObservableValue> _values10;
        public ChartValues<ObservableValue> ValueStack10
        {
            get => _values10;
            set
            {
                _values10 = value;
                OnPropertyChanged(nameof(ValueStack10));
            }
        }
        private ChartValues<ObservableValue> _values12;
        public ChartValues<ObservableValue> ValueStack12
        {
            get => _values12;
            set
            {
                _values12 = value;
                OnPropertyChanged(nameof(ValueStack12));
            }
        }
        private ChartValues<ObservableValue> _values11;
        public ChartValues<ObservableValue> ValueStack11
        {
            get => _values11;
            set
            {
                _values11 = value;
                OnPropertyChanged(nameof(ValueStack11));
            }
        }
        #region ValueLineChart
        private ChartValues<ObservableValue> _valuesLine1;
        public ChartValues<ObservableValue> ValueLine1
        {
            get => _valuesLine1;
            set
            {
                _valuesLine1 = value;
                OnPropertyChanged(nameof(ValueLine1));
            }
        }
        private ChartValues<ObservableValue> _valuesLine2;
        public ChartValues<ObservableValue> ValueLine2
        {
            get => _valuesLine2;
            set
            {
                _valuesLine2 = value;
                OnPropertyChanged(nameof(ValueLine2));
            }
        }
        private ChartValues<ObservableValue> _valuesLine3;
        public ChartValues<ObservableValue> ValueLine3
        {
            get => _valuesLine3;
            set
            {
                _valuesLine3 = value;
                OnPropertyChanged(nameof(ValueLine3));
            }
        }
        private ChartValues<ObservableValue> _valuesLine4;
        public ChartValues<ObservableValue> ValueLine4
        {
            get => _valuesLine4;
            set
            {
                _valuesLine4 = value;
                OnPropertyChanged(nameof(ValueLine4));
            }
        }
        #endregion
        #region PieValues
        private ChartValues<ObservableValue> _valuesPieOperation;
        public ChartValues<ObservableValue> ValuePieOperation
        {
            get => _valuesPieOperation;
            set
            {
                _valuesPieOperation = value;
                OnPropertyChanged(nameof(ValuePieOperation));
            }
        }
        private ChartValues<ObservableValue> _valuesPieSmallStop;
        public ChartValues<ObservableValue> ValuePieSmallStop
        {
            get => _valuesPieSmallStop;
            set
            {
                _valuesPieSmallStop = value;
                OnPropertyChanged(nameof(ValuePieSmallStop));
            }
        }
        private ChartValues<ObservableValue> _valuesPieFault;
        public ChartValues<ObservableValue> ValuePieFault
        {
            get => _valuesPieFault;
            set
            {
                _valuesPieFault = value;
                OnPropertyChanged(nameof(ValuePieFault));
            }
        }
        private ChartValues<ObservableValue> _valuesPieBreak;
        public ChartValues<ObservableValue> ValuePieBreak
        {
            get => _valuesPieBreak;
            set
            {
                _valuesPieBreak = value;
                OnPropertyChanged(nameof(ValuePieBreak));
            }
        }
        private ChartValues<ObservableValue> _valuesPieMaintenance;
        public ChartValues<ObservableValue> ValuePieMaintenance
        {
            get => _valuesPieMaintenance;
            set
            {
                _valuesPieMaintenance = value;
                OnPropertyChanged(nameof(ValuePieMaintenance));
            }
        }
        private ChartValues<ObservableValue> _valuesPieEat;
        public ChartValues<ObservableValue> ValuePieEat
        {
            get => _valuesPieEat;
            set
            {
                _valuesPieEat = value;
                OnPropertyChanged(nameof(ValuePieEat));
            }
        }
        private ChartValues<ObservableValue> _valuesPieWaiting;
        public ChartValues<ObservableValue> ValuePieWaiting
        {
            get => _valuesPieWaiting;
            set
            {
                _valuesPieWaiting = value;
                OnPropertyChanged(nameof(ValuePieWaiting));
            }
        }
        private ChartValues<ObservableValue> _valuesPieCheckMachinery;
        public ChartValues<ObservableValue> ValuePieCheckMachinery
        {
            get => _valuesPieCheckMachinery;
            set
            {
                _valuesPieCheckMachinery = value;
                OnPropertyChanged(nameof(ValuePieCheckMachinery));
            }
        }
        private ChartValues<ObservableValue> _valuesPieChangeProductCode;
        public ChartValues<ObservableValue> ValuePieChangeProductCode
        {
            get => _valuesPieChangeProductCode;
            set
            {
                _valuesPieChangeProductCode = value;
                OnPropertyChanged(nameof(ValuePieChangeProductCode));
            }
        }
        private ChartValues<ObservableValue> _valuesGlueCleaningPaper;
        public ChartValues<ObservableValue> ValuePieGlueCleaningPaper
        {
            get => _valuesGlueCleaningPaper;
            set
            {
                _valuesGlueCleaningPaper = value;
                OnPropertyChanged(nameof(ValuePieGlueCleaningPaper));
            }
        }
        private ChartValues<ObservableValue> _valuesMachineryEdit;
        public ChartValues<ObservableValue> ValuePieMachineryEdit
        {
            get => _valuesMachineryEdit;
            set
            {
                _valuesMachineryEdit = value;
                OnPropertyChanged(nameof(ValuePieMachineryEdit));
            }
        }
        private ChartValues<ObservableValue> _valuesOthers;
        public ChartValues<ObservableValue> ValuePieOthers
        {
            get => _valuesOthers;
            set
            {
                _valuesOthers = value;
                OnPropertyChanged(nameof(ValuePieOthers));
            }
        }
        public ObservableCollection<PieData> PieDataCollection { get; set; }

        public double totalValue { get; set; }


        #endregion

        #region Gantt Chart Data

        public ChartValues<double> OperationValues { get; set; } = new ChartValues<double>();
        public ChartValues<double> SmallStopValues { get; set; } = new ChartValues<double>();
        public ChartValues<double> FaultValues { get; set; } = new ChartValues<double>();
        public ChartValues<double> BreakValues { get; set; } = new ChartValues<double>();
        public ChartValues<double> MaintenanceValues { get; set; } = new ChartValues<double>();
        public ChartValues<double> EatValues { get; set; } = new ChartValues<double>();
        public ChartValues<double> WaitingValues { get; set; } = new ChartValues<double>();
        public ChartValues<double> CheckMachineryValues { get; set; } = new ChartValues<double>();
        public ChartValues<double> ChangeProductCodeValues { get; set; } = new ChartValues<double>();
        public ChartValues<double> GlueCleaningPaperValues { get; set; } = new ChartValues<double>();
        public ChartValues<double> OtherValues { get; set; } = new ChartValues<double>();
        #endregion
        #region DateTime
        private int _selectedMonth;
        private int _selectedYear;
        private int _selectedMonthStart;
        private int _selectedYearStart;
        private int _selectedMonthEnd;
        private int _selectedYearEnd;

        public ObservableCollection<int> Months { get; set; }
        public ObservableCollection<int> Years { get; set; }

        private DateTime _selectedDate;
        public DateTime selectedDate
        {
            get => _selectedDate;
            set
            {
                _selectedDate = value;
                OnPropertyChanged(nameof(selectedDate));
            }
        }

        private DateTime _selectedFROMDate;
        public DateTime selectedFROMDate
        {
            get => _selectedFROMDate;
            set
            {
                _selectedFROMDate = value;
                OnPropertyChanged(nameof(selectedFROMDate));
            }
        }

        private DateTime _selectedTODate;
        public DateTime selectedTODate
        {
            get => _selectedTODate;
            set
            {
                _selectedTODate = value;
                OnPropertyChanged(nameof(selectedTODate));
            }
        }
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
        #endregion

        #region SeriesCollection
        public SeriesCollection SeriesCollection { get; set; }
        public SeriesCollection _PieSeries { get; set; }
        public SeriesCollection pieSeries
        {
            get => _PieSeries;
            set
            {
                _PieSeries = value;
                OnPropertyChanged(nameof(pieSeries));
            }
        }
        public SeriesCollection _SeriesCollectionLine { get; set; }
        public SeriesCollection SeriesCollectionLine
        {
            get => _SeriesCollectionLine;
            set
            {
                _SeriesCollectionLine = value;
                OnPropertyChanged(nameof(SeriesCollectionLine));
            }
        }
        public SeriesCollection _SeriesCollectionLinePeriod { get; set; }
        public SeriesCollection SeriesCollectionLinePeriod
        {
            get => _SeriesCollectionLinePeriod;
            set
            {
                _SeriesCollectionLinePeriod = value;
                OnPropertyChanged(nameof(SeriesCollectionLinePeriod));
            }
        }
        public SeriesCollection _SeriesCollectionStack { get; set; }
        public SeriesCollection SeriesCollectionStack
        {
            get => _SeriesCollectionStack;
            set
            {
                _SeriesCollectionStack = value;
                OnPropertyChanged(nameof(SeriesCollectionStack));
            }
        }
        public SeriesCollection _SeriesCollectionStackPeriod { get; set; }
        public SeriesCollection SeriesCollectionStackPeriod
        {
            get => _SeriesCollectionStackPeriod;
            set
            {
                _SeriesCollectionStackPeriod = value;
                OnPropertyChanged(nameof(SeriesCollectionStackPeriod));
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
        private ObservableCollection<string> _LabelsStack;
        public ObservableCollection<string> LabelsStack
        {
            get => _LabelsStack;
            set
            {
                _LabelsStack = value;
                OnPropertyChanged(nameof(LabelsStack));
            }
        }
        public double TotalValue { get; set; }
        //public double TotalValue => PieData.Sum();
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

        private string _totalProduct;
        public string totalProduct
        {
            get => _totalProduct;
            set
            {
                if (_totalProduct != value)
                {
                    _totalProduct = value;
                    OnPropertyChanged(nameof(totalProduct));
                }
            }
        }
        private string _okProduct;
        public string okProduct
        {
            get => _okProduct;
            set
            {
                if (_okProduct != value)
                {
                    _okProduct = value;
                    OnPropertyChanged(nameof(okProduct));
                }
            }
        }
        private string _ngProduct;
        public string ngProduct
        {
            get => _ngProduct;
            set
            {
                if (_ngProduct != value)
                {
                    _ngProduct = value;
                    OnPropertyChanged(nameof(ngProduct));
                }
            }
        }
        private string _okRatio;
        public string okRatio
        {
            get => _okRatio;
            set
            {
                if (_okRatio != value)
                {
                    _okRatio = value;
                    OnPropertyChanged(nameof(okRatio));
                }
            }
        }
        private double _PowerRun;
        public double PowerRun
        {
            get => _PowerRun;
            set
            {
                if (_PowerRun != value)
                {
                    _PowerRun = value;
                    OnPropertyChanged(nameof(PowerRun));
                }
            }
        }
        public ObservableCollection<string> Options { get; set; }
        Timer timerData;
        int machineID = 49;
        int LineID = 1;
        MysqlHelper mysqlHelper = new MysqlHelper();
        #endregion

        #endregion
        #endregion

        #endregion
    }
}
