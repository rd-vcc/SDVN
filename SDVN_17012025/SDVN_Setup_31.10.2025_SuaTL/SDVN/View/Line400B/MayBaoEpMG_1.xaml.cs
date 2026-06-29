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
    /// Interaction logic for MayBaoEpMG_1.xaml
    /// </summary>
    public partial class MayBaoEpMG_1 : UserControl
    {
        public MayBaoEpMG_1()
        {
            InitializeComponent();
            this.DataContext = new MayBaoEpMG_1ViewModel();
            this.Unloaded += (s, e) => (this.DataContext as MayBaoEpMG_1ViewModel)?.StopTimer();
        }
    }
}
