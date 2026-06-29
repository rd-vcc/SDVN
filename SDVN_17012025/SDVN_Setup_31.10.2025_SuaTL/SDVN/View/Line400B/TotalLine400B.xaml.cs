using SDVN.ViewModel.Line400B;
using System.Windows.Controls;

namespace SDVN.View.Line400B
{
    /// <summary>
    /// Interaction logic for TotalLine400B.xaml
    /// </summary>
    public partial class TotalLine400B : UserControl
    {
        public TotalLine400B()
        {
            InitializeComponent();
            this.DataContext = new TotalLine400BViewModel();
            this.Unloaded += (s, e) => (this.DataContext as TotalLine400BViewModel)?.StopTimer();
        }
    }
}
