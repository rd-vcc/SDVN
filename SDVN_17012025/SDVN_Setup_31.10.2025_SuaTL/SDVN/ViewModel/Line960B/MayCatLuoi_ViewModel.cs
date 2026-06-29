using LiveCharts;
using LiveCharts.Defaults;
using LiveCharts.Wpf;
using SDVN.Model;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace SDVN.ViewModel.Line960B
{
    public class MayCatLuoi_ViewModel : BaseViewModel
    {
        public MayCatLuoi_ViewModel()
        {
            Months = new ObservableCollection<int>();
            for (int i = 1; i <= 12; i++)
            {
                Months.Add(i);
            }
            PieDataCollection = new ObservableCollection<PieData>();
            // Danh sách năm từ 2000 đến năm hiện tại + 10
            Years = new ObservableCollection<int>();
            int currentYear = DateTime.Now.Year;
            for (int i = currentYear - 10; i <= currentYear + 10; i++)
            {
                Years.Add(i);
            }

            // Gán giá trị mặc định
            SelectedMonth = DateTime.Now.Month;
            SelectedYear = DateTime.Now.Year;
            selectedDate = DateTime.Today;
            ApplyCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
            {
                ApplyChanges();
            });
            var values1 = new ChartValues<ObservableValue>();
            var values2 = new ChartValues<ObservableValue>();
            var values3 = new ChartValues<ObservableValue>();
            var values4 = new ChartValues<ObservableValue>();
            var values5 = new ChartValues<ObservableValue>();
            var values6 = new ChartValues<ObservableValue>();
            var values7 = new ChartValues<ObservableValue>();
            var values8 = new ChartValues<ObservableValue>();
            values1.Add(new ObservableValue(300));
            values2.Add(new ObservableValue(100));
            values3.Add(new ObservableValue(50));
            values4.Add(new ObservableValue(20));
            values5.Add(new ObservableValue(20));
            values6.Add(new ObservableValue(10));
            values7.Add(new ObservableValue(30));
            values8.Add(new ObservableValue(50));
            ValueOperation = values1;
            ValueSmallStop = values2;
            ValueFault = values3;
            ValueEat = values4;
            ValueBreak = values5;
            ValueWaiting = values6;
            ValueCheckMachinery = values7;
            ValueOthers = values8;
            TimeSegments = new ObservableCollection<TimeSegment>
            {
                new TimeSegment { Name = "Other", Start = TimeSpan.FromHours(0), End = TimeSpan.FromHours(8), Color = Brushes.Black,Width = 240, Height = 20 },
                 new TimeSegment { Name = "Operation", Start = TimeSpan.FromHours(8), End = TimeSpan.FromHours(12), Color = Brushes.Green,Width = 120, Height = 20 },
                 new TimeSegment { Name = "Eat", Start = TimeSpan.FromHours(12), End = TimeSpan.FromHours(12.5), Color = Brushes.Coral,Width = 20, Height = 20 },
                 new TimeSegment { Name = "Break", Start = TimeSpan.FromHours(12.5), End = TimeSpan.FromHours(13), Color = Brushes.Gray, Width = 20, Height = 20 },
                 new TimeSegment { Name = "Operation", Start = TimeSpan.FromHours(13), End = TimeSpan.FromHours(17), Color = Brushes.Green,Width = 120, Height = 20 },
                  new TimeSegment { Name = "Other", Start = TimeSpan.FromHours(17), End = TimeSpan.FromHours(24), Color = Brushes.Black,Width = 240, Height = 20 }
            };
            PointLabel = chartpoint => string.Format("{0}({1:P})", chartpoint.Stroke, chartpoint.Participation);
            UpdatePercent();
            UpdateLineChartData();
            UpDateStackChartData();
        }
        public double GetTotalValue()
        {
            return ((ObservableValue)ValueOperation[0]).Value + ((ObservableValue)ValueSmallStop[0]).Value + ((ObservableValue)ValueFault[0]).Value + ((ObservableValue)ValueEat[0]).Value
               + ((ObservableValue)ValueBreak[0]).Value + ((ObservableValue)ValueWaiting[0]).Value + ((ObservableValue)ValueCheckMachinery[0]).Value + ((ObservableValue)ValueOthers[0]).Value;
        }
        public void UpdatePercent()
        {
            double total = GetTotalValue();
            double percent1 = total > 0 ? Math.Round(((ObservableValue)ValueOperation[0]).Value / total * 100, 2) : 0;
            double percent2 = total > 0 ? Math.Round(((ObservableValue)ValueSmallStop[0]).Value / total * 100, 2) : 0;
            double percent3 = total > 0 ? Math.Round(((ObservableValue)ValueFault[0]).Value / total * 100, 2) : 0;
            double percent4 = total > 0 ? Math.Round(((ObservableValue)ValueEat[0]).Value / total * 100, 2) : 0;
            double percent5 = total > 0 ? Math.Round(((ObservableValue)ValueBreak[0]).Value / total * 100, 2) : 0;
            double percent6 = total > 0 ? Math.Round(((ObservableValue)ValueWaiting[0]).Value / total * 100, 2) : 0;
            double percent7 = total > 0 ? Math.Round(((ObservableValue)ValueCheckMachinery[0]).Value / total * 100, 2) : 0;
            double percent8 = total > 0 ? Math.Round(((ObservableValue)ValueOthers[0]).Value / total * 100, 2) : 0;
            //double percent8 = total > 0 ? Math.Round(100 - (percent1 + percent2 + percent3 + percent4 + percent5 + percent6 + percent7), 2) : 0;
            OperationPercent = $"{percent1}%"; // Cập nhật giá trị phần trăm
            SmallStopPercent = $"{percent2}%";
            FaultPercent = $"{percent3}%";
            BreakPercent = $"{percent4}%";
            EatPercent = $"{percent5}%";
            WaitingPercent = $"{percent6}%";
            CheckMachineryPercent = $"{percent7}%";
            OthersPercent = $"{percent8}%";
        }
        private async void UpdatePieChartData()
        {
            var chartData = await Task.Run(() =>
            {
                var random = new Random();

                var values1 = new ChartValues<ObservableValue>();
                var values2 = new ChartValues<ObservableValue>();
                var values3 = new ChartValues<ObservableValue>();
                var values4 = new ChartValues<ObservableValue>();
                var values5 = new ChartValues<ObservableValue>();
                var values6 = new ChartValues<ObservableValue>();
                var values7 = new ChartValues<ObservableValue>();
                var values8 = new ChartValues<ObservableValue>();
                values1.Add(new ObservableValue(200));
                values2.Add(new ObservableValue(10));
                values3.Add(new ObservableValue(20));
                values4.Add(new ObservableValue(18));
                values5.Add(new ObservableValue(15));
                values6.Add(new ObservableValue(10));
                values7.Add(new ObservableValue(30));
                values8.Add(new ObservableValue(50));


                return (values1, values2, values3, values4, values5, values6, values7, values8);
            });

            ValuePie1 = chartData.Item1;
            ValuePie2 = chartData.Item2;
            ValuePie3 = chartData.Item3;
            ValuePie4 = chartData.Item4;
            ValuePie5 = chartData.Item5;
            ValuePie6 = chartData.Item6;
            ValuePie7 = chartData.Item7;
            ValuePie8 = chartData.Item8;
            await Task.Run(() =>
            {
                Application.Current.Dispatcher.Invoke(() =>
                {
                    pieSeries = new SeriesCollection
                    {
                        new PieSeries { Title = "Operating", DataLabels = true, Values = ValuePie1, Fill = new SolidColorBrush(Colors.Green)},
                        new PieSeries { Title = "Small Stop", DataLabels = true, Values = ValuePie2, Fill = new SolidColorBrush(Colors.DarkOrange) },
                        new PieSeries { Title = "Fault", DataLabels = true, Values = ValuePie3, Fill = new SolidColorBrush(Colors.Red) },
                        new PieSeries { Title = "Break", DataLabels = true, Values = ValuePie4, Fill = new SolidColorBrush(Colors.Gray) },
                        new PieSeries { Title = "Eat", DataLabels = true, Values = ValuePie5, Fill = new SolidColorBrush(Colors.Coral) },
                        new PieSeries { Title = "Waiting", DataLabels = true, Values = ValuePie6, Fill = new SolidColorBrush(Colors.Purple) },
                        new PieSeries { Title = "Check Machinery", DataLabels = true, Values = ValuePie7, Fill = new SolidColorBrush(Colors.DarkBlue) },
                        new PieSeries { Title = "Others", DataLabels = true, Values = ValuePie8, Fill = new SolidColorBrush(Colors.Black) }
                    };
                });
            });
            totalValue = _valuesPie1[0].Value + _valuesPie2[0].Value + _valuesPie3[0].Value + _valuesPie4[0].Value + _valuesPie5[0].Value
                + _valuesPie6[0].Value + _valuesPie7[0].Value + _valuesPie8[0].Value;
        }
        private async void UpdateLineChartData()
        {
            int daysInMonth = DateTime.DaysInMonth(SelectedYear, SelectedMonth);
            int today = DateTime.Today.Day;
            // Tạo danh sách nhãn trục X (1 đến số ngày trong tháng)
            LabelsLine = new ObservableCollection<string>();
            for (int i = 1; i <= daysInMonth; i++)
                LabelsLine.Add(i.ToString());

            var chartData = await Task.Run(() =>
            {
                var random = new Random();

                var values1 = new ChartValues<ObservableValue>();
                var values2 = new ChartValues<ObservableValue>();
                var values3 = new ChartValues<ObservableValue>();
                var values4 = new ChartValues<ObservableValue>();

                for (int i = 0; i < today; i++)
                {
                    values1.Add(new ObservableValue(random.Next(50, 100)));
                    values2.Add(new ObservableValue(random.Next(50, 100)));
                    values3.Add(new ObservableValue(random.Next(50, 100)));
                    values4.Add(new ObservableValue(random.Next(50, 100)));
                }
                for (int i = today; i < daysInMonth; i++)
                {
                    values1.Add(new ObservableValue(0));
                    values2.Add(new ObservableValue(0));
                    values3.Add(new ObservableValue(0));
                    values4.Add(new ObservableValue(0));
                }
                return new Tuple<ChartValues<ObservableValue>, ChartValues<ObservableValue>, ChartValues<ObservableValue>, ChartValues<ObservableValue>>(
                    values1, values2, values3, values4);
            });
            _values = chartData.Item1;
            _values2 = chartData.Item2;
            _values3 = chartData.Item3;
            _values4 = chartData.Item4;
            await Task.Run(() =>
            {
                Application.Current.Dispatcher.Invoke(() =>
                {
                    SeriesCollectionLine = new SeriesCollection
                    {
                        new LineSeries
                        {
                            Title = "Tỷ lệ OEE",
                            Values = _values,
                            PointGeometry = DefaultGeometries.Circle,
                            Stroke = System.Windows.Media.Brushes.Red,
                            PointGeometrySize = 8,
                            Fill = System.Windows.Media.Brushes.Transparent
                        },
                        new LineSeries
                        {
                            Title = "Tỷ lệ Sản phẩm OK",
                            Values = _values2,
                            PointGeometry = DefaultGeometries.Circle,
                            Stroke = System.Windows.Media.Brushes.DarkOrange,
                            PointGeometrySize = 8,
                            Fill = System.Windows.Media.Brushes.Transparent
                        },
                        new LineSeries
                        {
                            Title = "Tỷ lệ Output",
                            Values = _values3,
                            PointGeometry = DefaultGeometries.Circle,
                            Stroke = System.Windows.Media.Brushes.Green,
                            PointGeometrySize = 8,
                            Fill = System.Windows.Media.Brushes.Transparent
                        },
                        new LineSeries
                        {
                            Title = "Tỷ lệ Hoạt động",
                            Values = _values4,
                            PointGeometry = DefaultGeometries.Circle,
                            Stroke = System.Windows.Media.Brushes.Purple,
                            PointGeometrySize = 8,
                            Fill = System.Windows.Media.Brushes.Transparent
                        }
                    };
                });

            });

        }
        private async void UpDateStackChartData()
        {
            int daysInMonth = DateTime.DaysInMonth(SelectedYear, SelectedMonth);
            int today = DateTime.Today.Day;
            var chartData = await Task.Run(() =>
            {
                var random = new Random();

                var values1 = new ChartValues<ObservableValue>();
                var values2 = new ChartValues<ObservableValue>();
                var values3 = new ChartValues<ObservableValue>();
                var values4 = new ChartValues<ObservableValue>();
                var values5 = new ChartValues<ObservableValue>();
                var values6 = new ChartValues<ObservableValue>();
                var values7 = new ChartValues<ObservableValue>();
                var values8 = new ChartValues<ObservableValue>();
                for (int i = 0; i < today; i++)
                {
                    int v1 = random.Next(10, 15);
                    int v2 = random.Next(10, 15);
                    int v3 = random.Next(10, 15);
                    int v4 = random.Next(10, 15);
                    int v5 = random.Next(10, 15);
                    int v6 = random.Next(10, 15);
                    int v7 = random.Next(10, 15);

                    int sum = v1 + v2 + v3 + v4 + v5 + v6 + v7;
                    int v8 = Math.Max(0, 100 - sum); // Đảm bảo values8 không âm
                    values1.Add(new ObservableValue(v1));
                    values2.Add(new ObservableValue(v2));
                    values3.Add(new ObservableValue(v3));
                    values4.Add(new ObservableValue(v4));
                    values5.Add(new ObservableValue(v5));
                    values6.Add(new ObservableValue(v6));
                    values7.Add(new ObservableValue(v7));
                    values8.Add(new ObservableValue(v8));
                }
                for (int i = today; i < daysInMonth; i++)
                {
                    values1.Add(new ObservableValue(0));
                    values2.Add(new ObservableValue(0));
                    values3.Add(new ObservableValue(0));
                    values4.Add(new ObservableValue(0));
                    values5.Add(new ObservableValue(0));
                    values6.Add(new ObservableValue(0));
                    values7.Add(new ObservableValue(0));
                    values8.Add(new ObservableValue(0));
                }
                return (values1, values2, values3, values4, values5, values6, values7, values8);
            });
            _values = chartData.Item1;
            _values2 = chartData.Item2;
            _values3 = chartData.Item3;
            _values4 = chartData.Item4;
            _values5 = chartData.Item5;
            _values6 = chartData.Item6;
            _values7 = chartData.Item7;
            _values8 = chartData.Item8;
            await Task.Run(() =>
            {
                Application.Current.Dispatcher.Invoke(() =>
                {
                    SeriesCollectionStack = new SeriesCollection
                    {
                        new StackedColumnSeries
                        {
                            Title ="Operating",
                            Fill = new SolidColorBrush(Colors.Green),
                            Values = _values,
                            DataLabels = true,

                            StackMode = StackMode.Values, // this is not necessary, values is the default stack mode
                            LabelPoint = point => $"{point.Participation:P0}",
                            LabelsPosition = BarLabelPosition.Perpendicular
                        },
                        new StackedColumnSeries
                        {
                            Title = "Small Stop",
                            Fill = new SolidColorBrush(Colors.DarkOrange),
                            Values = _values2,
                            DataLabels = true,
                            StackMode = StackMode.Values,
                            LabelPoint = point => $"{point.Participation:P0}",
                            LabelsPosition = BarLabelPosition.Perpendicular
                        },
                        new StackedColumnSeries
                        {
                            Title = "Fault",
                            Fill = new SolidColorBrush(Colors.Red),
                            Values = _values3,
                            DataLabels = true,
                            StackMode = StackMode.Values,
                            LabelPoint = point => $"{point.Participation:P0}",
                            LabelsPosition = BarLabelPosition.Perpendicular
                        },
                        new StackedColumnSeries
                        {
                            Title = "Break",
                            Fill = new SolidColorBrush(Colors.Gray),
                            Values = _values4,
                            DataLabels = true,
                            StackMode = StackMode.Values,
                            LabelPoint = point => $"{point.Participation:P0}",
                            LabelsPosition = BarLabelPosition.Perpendicular
                        },
                        new StackedColumnSeries
                        {
                            Title = "Eat",
                            Fill = new SolidColorBrush(Colors.Coral),
                            Values = _values5,
                            DataLabels = true,
                            StackMode = StackMode.Values,
                            LabelPoint = point => $"{point.Participation:P0}",
                            LabelsPosition = BarLabelPosition.Perpendicular
                        },
                        new StackedColumnSeries
                        {
                            Title = "Waiting",
                            Fill = new SolidColorBrush(Colors.Purple),
                            Values = _values6,
                            DataLabels = true,
                            StackMode = StackMode.Values,
                            LabelPoint = point => $"{point.Participation:P0}",
                            LabelsPosition = BarLabelPosition.Perpendicular
                        },
                        new StackedColumnSeries
                        {
                            Title = "Check Machinery",
                            Fill = new SolidColorBrush(Colors.DarkBlue),
                            Values = _values7,
                            DataLabels = true,
                            StackMode = StackMode.Values,
                            LabelPoint = point => $"{point.Participation:P0}",
                            LabelsPosition = BarLabelPosition.Perpendicular
                        },
                        new StackedColumnSeries
                        {
                            Title = "Others",
                            Fill = new SolidColorBrush(Colors.Black),
                            Values = _values8,
                            DataLabels = true,
                            StackMode = StackMode.Values,
                            LabelPoint = point => $"{point.Participation:P0}",
                            LabelsPosition = BarLabelPosition.Perpendicular
                        }
                    };
                });
            });

        }
        private void ApplyChanges()
        {
            ((ObservableValue)ValueOperation[0]).Value = 250;
            UpdatePercent();
        }
        #region Variables

        public ICommand ApplyCommand { get; set; }
        public Func<ChartPoint, string> PointLabel { get; set; }
        public ObservableCollection<TimeSegment> TimeSegments { get; set; }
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
        private ChartValues<ObservableValue> _values2;
        private ChartValues<ObservableValue> _values3;
        private ChartValues<ObservableValue> _values4;
        private ChartValues<ObservableValue> _values5;
        private ChartValues<ObservableValue> _values6;
        private ChartValues<ObservableValue> _values7;
        private ChartValues<ObservableValue> _values8;

        #region PieValues
        private ChartValues<ObservableValue> _valuesPie1;
        public ChartValues<ObservableValue> ValuePie1
        {
            get => _valuesPie1;
            set
            {
                _valuesPie1 = value;
                OnPropertyChanged(nameof(ValuePie1));
            }
        }
        private ChartValues<ObservableValue> _valuesPie2;
        public ChartValues<ObservableValue> ValuePie2
        {
            get => _valuesPie2;
            set
            {
                _valuesPie2 = value;
                OnPropertyChanged(nameof(ValuePie2));
            }
        }
        private ChartValues<ObservableValue> _valuesPie3;
        public ChartValues<ObservableValue> ValuePie3
        {
            get => _valuesPie3;
            set
            {
                _valuesPie3 = value;
                OnPropertyChanged(nameof(ValuePie3));
            }
        }
        private ChartValues<ObservableValue> _valuesPie4;
        public ChartValues<ObservableValue> ValuePie4
        {
            get => _valuesPie4;
            set
            {
                _valuesPie4 = value;
                OnPropertyChanged(nameof(ValuePie4));
            }
        }
        private ChartValues<ObservableValue> _valuesPie5;
        public ChartValues<ObservableValue> ValuePie5
        {
            get => _valuesPie5;
            set
            {
                _valuesPie5 = value;
                OnPropertyChanged(nameof(ValuePie5));
            }
        }
        private ChartValues<ObservableValue> _valuesPie6;
        public ChartValues<ObservableValue> ValuePie6
        {
            get => _valuesPie6;
            set
            {
                _valuesPie6 = value;
                OnPropertyChanged(nameof(ValuePie6));
            }
        }
        private ChartValues<ObservableValue> _valuesPie7;
        public ChartValues<ObservableValue> ValuePie7
        {
            get => _valuesPie7;
            set
            {
                _valuesPie7 = value;
                OnPropertyChanged(nameof(ValuePie7));
            }
        }
        private ChartValues<ObservableValue> _valuesPie8;
        public ChartValues<ObservableValue> ValuePie8
        {
            get => _valuesPie8;
            set
            {
                _valuesPie8 = value;
                OnPropertyChanged(nameof(ValuePie8));
            }
        }

        public ObservableCollection<PieData> PieDataCollection { get; set; }

        public double totalValue { get; set; }
        #endregion

        #region DateTime
        private int _selectedMonth;
        private int _selectedYear;
        private DateTime _selectedDate;
        public ObservableCollection<int> Months { get; set; }
        public ObservableCollection<int> Years { get; set; }
        public DateTime selectedDate
        {
            get => _selectedDate;
            set
            {
                _selectedDate = value;
                OnPropertyChanged(nameof(selectedDate));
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
        #endregion

        #region SeriesCollection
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
        #endregion

        #endregion
        #endregion

        #endregion
    }
}
