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
    /// Interaction logic for MayLotVo.xaml
    /// </summary>
    public partial class MayLotVo : UserControl
    {
        public MayLotVo()
        {
            InitializeComponent();
            this.DataContext = new MayLotVo_ViewModel();
            this.Unloaded += (s, e) => (this.DataContext as MayLotVo_ViewModel)?.StopTimer();
        }
    }
}
