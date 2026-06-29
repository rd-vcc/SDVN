using SDVN.ViewModel.Trouble;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace SDVN.Converter
{
    public class ParetoTitleConverter : IValueConverter
    {
        public object Convert(object value, Type t, object p, CultureInfo c)
            => (ParetoMetric)value == ParetoMetric.Count ? "Occurrences" : "Recovery Time [h]";
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => Binding.DoNothing;
    }
}
