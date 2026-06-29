using LiveCharts;
using LiveCharts.Defaults;
using SDVN.ViewModel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace SDVN.Model
{
    public class PieData :  INotifyPropertyChanged
    {
        private ObservableValue _value;
        private ObservableValue _percentage;

        public string Title { get; set; }
        public Brush Fill { get; set; }

        public ObservableValue Value
        {
            get => _value;
            set
            {
                if (_value != value)
                {
                    _value = value;
                    OnPropertyChanged(nameof(Value));
                    OnPropertyChanged(nameof(Percentage)); // Cập nhật luôn tỷ lệ khi giá trị thay đổi
                }
            }
        }

        public ObservableValue Percentage
        {
            get => _percentage;
            set
            {
                if (_percentage != value)
                {
                    _percentage = value;
                    OnPropertyChanged(nameof(Percentage));
                }
            }
        }
        public event PropertyChangedEventHandler PropertyChanged;
        public void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
