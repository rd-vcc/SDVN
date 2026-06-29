using LiveCharts;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace SDVN.Converter
{
    public class PieChartConverter : IValueConverter
    {
        public Func<double, string> YFormatter { get; set; }
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is double number)
            {
                string param = parameter as string;
                if (param == "time")
                {
                    int totalSeconds = (int)Math.Round(number * 3600);
                    int hours = totalSeconds / 3600;
                    int minutes = (totalSeconds % 3600) / 60;
                    int seconds = totalSeconds % 60;

                    return $"{hours}h {minutes}m {seconds}s";
                }
                else if (param == "percent")
                {
                    double total = 100; // Thay thế bằng tổng thực tế nếu có
                    return $"{(number / total * 100):0.0}%";
                }
            }
            return "N/A";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
