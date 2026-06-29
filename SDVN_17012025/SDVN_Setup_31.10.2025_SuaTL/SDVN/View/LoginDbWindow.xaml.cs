using SDVN.ViewModel;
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
using System.Windows.Shapes;

namespace SDVN.View
{
    /// <summary>
    /// Interaction logic for TestWindow.xaml
    /// </summary>
    public partial class LoginDbWindow : Window
    {
        public LoginDbWindow()
        {
            InitializeComponent();
            PasswordInput.Focus();
            if (DataContext is LoginDbViewModel viewModel)
            {
                viewModel.CloseAction = () =>
                {
                    this.DialogResult = true; // ✅ Đặt DialogResult = true khi đóng cửa sổ
                    this.Close();
                };
            }
        }

        private void PasswordInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                var viewModel = DataContext as LoginDbViewModel;
                if (viewModel?.ConnectDBCommand != null && viewModel.ConnectDBCommand.CanExecute(PasswordInput))
                {
                    viewModel.ConnectDBCommand.Execute(PasswordInput);
                }
            }
        }
    }
}
