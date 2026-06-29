using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace SDVN.Converter
{
    public class IndexConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return 0;

            // Lấy DataGrid của UserControl đang chứa item này
            var rowData = value;
            DependencyObject obj = Application.Current.MainWindow;

            while (obj != null && !(obj is DataGrid))
            {
                obj = VisualTreeHelper.GetParent(obj);
            }

            var dataGrid = obj as DataGrid;
            if (dataGrid != null)
            {
                int index = dataGrid.Items.IndexOf(rowData);
                return index >= 0 ? index + 1 : 0;
            }

            return 0;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
