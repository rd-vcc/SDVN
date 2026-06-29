using SDVN.ViewModel.LineSTL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace SDVN.View.LineSTL
{
    /// <summary>
    /// Interaction logic for MayKTDoKhi_2.xaml
    /// </summary>
    public partial class MayKTDoKhi_2 : UserControl
    {
        public MayKTDoKhi_2()
        {
            InitializeComponent();
            this.DataContext = new MayKTDoKhi_2ViewModel();
            this.Unloaded += (s, e) => (this.DataContext as MayKTDoKhi_2ViewModel)?.StopTimer();
        }
    }
}
