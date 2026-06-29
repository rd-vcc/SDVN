using SDVN.ViewModel.Line960B;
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

namespace SDVN.View.Line960B
{
    /// <summary>
    /// Interaction logic for MayBoiKeo_1.xaml
    /// </summary>
    public partial class MayBoiKeo_1 : UserControl
    {
        public MayBoiKeo_1()
        {
            InitializeComponent();
            this.DataContext = new MayBoiKeo_1ViewModel();
            this.Unloaded += (s, e) => (this.DataContext as MayBoiKeo_1ViewModel)?.StopTimer();
        }
    }
}
