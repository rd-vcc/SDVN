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
    /// Interaction logic for MayBaoEpINV_1.xaml
    /// </summary>
    public partial class MayInLazer : UserControl
    {
        public MayInLazer()
        {
            InitializeComponent();
            this.DataContext = new MayInLazer_ViewModel();
            this.Unloaded += (s, e) => (this.DataContext as MayInLazer_ViewModel)?.StopTimer();
        }
    }
}
