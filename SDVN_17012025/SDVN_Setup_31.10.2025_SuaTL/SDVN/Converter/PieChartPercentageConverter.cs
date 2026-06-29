using LiveCharts.Wpf;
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
    internal class PieChartPercentageConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values.Length < 2) return string.Empty;

            var series = values[0] as PieSeries;
            var seriesCollection = values[1] as SeriesCollection;

            if (series == null || seriesCollection == null)
                return string.Empty;

            double total = seriesCollection.Cast<PieSeries>()
                .Sum(s => s.Values.Cast<double>().Sum());

            double seriesValue = series.Values.Cast<double>().Sum();
            double percent = (seriesValue / total) * 100;
            return $"{percent:F1}%";
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
