using SDVN.ViewModel.Line400B;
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

namespace SDVN.View.Line400B
{
    /// <summary>
    /// Interaction logic for MayChonTuyp_2.xaml
    /// </summary>
    public partial class MayChonTuyp_2 : UserControl
    {
        public MayChonTuyp_2()
        {
            InitializeComponent();
            this.DataContext = new MayChonTuyp_2ViewModel();
            this.Unloaded += (s, e) => (this.DataContext as MayChonTuyp_2ViewModel)?.StopTimer();
        }
    }
}
