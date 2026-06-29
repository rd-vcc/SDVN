using SDVN.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace SDVN.ViewModel
{
    public class Plan_ViewModel : BaseViewModel
    {
        private ObservableCollection<Plan> _Plan;
        public ObservableCollection<Plan> Plan
        {
            get => _Plan;
            set
            {
                _Plan = value;
                OnPropertyChanged(nameof(Plan));
            }
        }
        public Plan_ViewModel() 
        {
            Months = new ObservableCollection<int>();
            for (int i = 1; i <= 12; i++)
            {
                Months.Add(i);
            }
            // Danh sách năm từ 2000 đến năm hiện tại + 10
            Years = new ObservableCollection<int>();
            int currentYear = DateTime.Now.Year;
            for (int i = currentYear - 2; i <= currentYear + 2; i++)
            {
                Years.Add(i);
            }

            // Gán giá trị mặc định
            SelectedMonth = DateTime.Now.Month;
            SelectedYear = DateTime.Now.Year;
            selectedDate = DateTime.Today;
            LoadPlan();
        }
        void LoadPlan()
        {
            Plan = new ObservableCollection<Plan>();
            Random random = new Random();
            for (int i =1; i<32; i++)
            {
                
                int a = random.Next(20, 24);
                int p = random.Next(80, 90);
                Plan.Add(new Plan { Day = i , DayPlan = a.ToString(), Performance = p.ToString() + "%"});
            }
        }

        #region DateTime
        private int _selectedMonth;
        private int _selectedYear;
        private int _selectedMonthStart;
        private int _selectedYearStart;
        private int _selectedMonthEnd;
        private int _selectedYearEnd;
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
    }
}
