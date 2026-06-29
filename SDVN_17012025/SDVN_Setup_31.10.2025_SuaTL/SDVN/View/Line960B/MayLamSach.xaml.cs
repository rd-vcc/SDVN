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
    /// Interaction logic for MayLamSach.xaml
    /// </summary>
    public partial class MayLamSach : UserControl
    {
        public MayLamSach()
        {
            InitializeComponent();
            this.DataContext = new MayLamSach_ViewModel();
            this.Unloaded += (s, e) => (this.DataContext as MayLamSach_ViewModel)?.StopTimer();
        }
    }
}
