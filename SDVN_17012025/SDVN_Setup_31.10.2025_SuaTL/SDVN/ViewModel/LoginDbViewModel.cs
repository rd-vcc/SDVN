using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Configuration;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace SDVN.ViewModel
{
    public class LoginDbViewModel : BaseViewModel
    {
        public LoginDbViewModel() 
        {
            subnet = new ObservableCollection<string> { "", "", "", "" };
            //LoadConnectionInfo();
            
            LoadedWindowCommand = new RelayCommand<Window>((p) => { return true; }, (p) =>
            {
                //AutoConnectToDatabase(FullSubnet, Port, Database, Username, Password, p);

            });
            TextChangedCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
            {
                OnTextChanged(p);
            });
            PreviewTextCommand = new RelayCommand<TextCompositionEventArgs>((p) => { return true; }, (p) =>
            {
                OnPreviewTextInput(p);
            });
            KeyDownCommand = new RelayCommand<KeyEventArgs>((p) => { return true; }, (p) => { OnKeyDown(p); });
            ConnectDBCommand = new RelayCommand<PasswordBox>((p) => { return true; }, (pb) => {
                if (pb == null) return;
                OnLogin(pb);
            });
            EnterKeyCommand = new RelayCommand<KeyEventArgs>((p) => { return true; }, (p) =>
            {
                EnterCommand(p);
            });
            //ConnectDBCommand = new RelayCommand<PasswordBox>(OnLogin);
            //ConnectDBCommand = new RelayCommand<object>((pb) =>
            //{

            //});
        }
        #region Events
        private void OnLogin(PasswordBox pb)
        {
            if (pb.Password == "2804")
            {
                // Lấy window cha của PasswordBox và đóng với DialogResult = true
                var window = Window.GetWindow(pb);
                if (window != null)
                {
                    window.DialogResult = true;
                    window.Close();
                }
            }
            else
            {
                //MessageBox.Show("Sai mật khẩu!");
                notification = "Wrong Password!";
            }
        }
        private void EnterCommand(KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                ConnectDBCommand.Execute(null);
            }
        }
        private void OnTextChanged(object parameter)
        {
            if (parameter is TextBox textBox)
            {
                int index = int.Parse(textBox.Tag.ToString()); // Lấy chỉ mục TextBox
                if (subnet[index].Length == 3 && index < subnet.Count - 1)
                {
                    textBox.MoveFocus(new System.Windows.Input.TraversalRequest(System.Windows.Input.FocusNavigationDirection.Next));
                }
            }
        }

        private void OnPreviewTextInput(object parameter)
        {
            if (parameter is TextCompositionEventArgs e)
            {
                e.Handled = !Regex.IsMatch(e.Text, "^[0-9]$"); // Chặn ký tự không phải số
            }
        }
        private void SaveConnectionString()
        {
            string connString = $"Server={FullSubnet};Port={Port};Database={Database};User ID={Username};Password={Password};";

            Configuration config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);

            if (config.ConnectionStrings.ConnectionStrings["MySqlConnection"] != null)
            {
                config.ConnectionStrings.ConnectionStrings["MySqlConnection"].ConnectionString = connString;
            }
            else
            {
                config.ConnectionStrings.ConnectionStrings.Add(new ConnectionStringSettings("MySqlConnection", connString));
            }

            config.Save(ConfigurationSaveMode.Modified);
            ConfigurationManager.RefreshSection("connectionStrings");
        }
        private async Task LoadData()
        {
            IsLoading = true;  // Bật vòng tròn loading
            await Task.Delay(3000);  // Giả lập tải dữ liệu 3 giây
            IsLoading = false; // Tắt vòng tròn loading
        }

        private void OnKeyDown(KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                ConnectDBCommand.Execute(null);
            }
        }
        private void AutoConnectToDatabase(string IP, int port, string database, string user, string pass, Window p)
        {
            //IsConnected = _dbHelper.TestConnection(IP, port, database, user, pass);
            //if (IsConnected)
            //{
            //    SaveConnectionInfo(); // Lưu vào App.config
            //    SaveConnectionString();
            //    //MessageBox.Show("Kết nối thành công!");
            //    // Đóng cửa sổ SettingDatabase và trả về true
            //    p.Close();
            //    //CloseAction?.Invoke();
            //}
            //else
            //{
            //    SaveConnectionString();
            //    SaveConnectionInfo();
            //    MessageBox.Show("Kết nối thất bại!");
            //}

        }
        private void ConnectToDatabase(string IP, int port, string database, string user, string pass)
        {
            //IsConnected = _dbHelper.TestConnection(IP,port, database, user, pass);
            //if (IsConnected)
            //{
            //    SaveConnectionInfo(); // Lưu vào App.config
            //    SaveConnectionString();
            //    //MessageBox.Show("Kết nối thành công!");
            //    // Đóng cửa sổ SettingDatabase và trả về true
            //    CloseAction?.Invoke();
            //}
            //else
            //{
            //    SaveConnectionString();
            //    SaveConnectionInfo();
            //    MessageBox.Show("Kết nối thất bại!");
            //}
            
        }
        private void SaveConnectionInfo()
        {
            //Configuration config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            //config.AppSettings.Settings["LastServer"].Value = FullSubnet;
            //config.AppSettings.Settings["LastPort"].Value = Port.ToString();
            //config.AppSettings.Settings["LastUser"].Value = Username;
            //config.AppSettings.Settings["LastPass"].Value = Password;
            //config.AppSettings.Settings["LastDatabase"].Value = Database;
            //config.Save(ConfigurationSaveMode.Modified);
            Configuration config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);

            config.AppSettings.Settings["Subnet0"].Value = subnet[0];
            config.AppSettings.Settings["Subnet1"].Value = subnet[1];
            config.AppSettings.Settings["Subnet2"].Value = subnet[2];
            config.AppSettings.Settings["Subnet3"].Value = subnet[3];
            config.AppSettings.Settings["Port"].Value = Port.ToString();
            config.AppSettings.Settings["Username"].Value = Username;
            config.AppSettings.Settings["Password"].Value = Password;
            config.AppSettings.Settings["Database"].Value = Database;
            
            config.Save(ConfigurationSaveMode.Modified);
            ConfigurationManager.RefreshSection("appSettings");
        }
        private void LoadConnectionInfo()
        {
            subnet[0] = ConfigurationManager.AppSettings["Subnet0"] ?? "192";
            subnet[1] = ConfigurationManager.AppSettings["Subnet1"] ?? "168";
            subnet[2] = ConfigurationManager.AppSettings["Subnet2"] ?? "1";
            subnet[3] = ConfigurationManager.AppSettings["Subnet3"] ?? "1";
            Port = int.TryParse(ConfigurationManager.AppSettings["Port"], out int port) ? port : 3306;
            Username = ConfigurationManager.AppSettings["Username"] ?? "";
            Password = ConfigurationManager.AppSettings["Password"] ?? "";
            Database = ConfigurationManager.AppSettings["Database"] ?? "";
            string connString = ConfigurationManager.ConnectionStrings["MySqlConnection"]?.ConnectionString;
        }
        #endregion
        #region Variable
        public Action CloseAction { get; set; }
        public ICommand LoadedWindowCommand { get; set; }
        public ICommand TextChangedCommand { get; set; }
        public ICommand PreviewTextCommand { get; set; }
        public ICommand KeyDownCommand { get; set; }
        public ICommand ConnectDBCommand { get; set; }
        public ICommand EnterKeyCommand { get; set; }
        
        private readonly MysqlHelper _dbHelper = new MysqlHelper();
        private bool _isLoading;
        public bool IsLoading
        {
            get => _isLoading;
            set
            {
                _isLoading = value;
                OnPropertyChanged(nameof(IsLoading));
            }
        }
        private ObservableCollection<string> _subnet;
        public ObservableCollection<string> subnet
        {
            get => _subnet;
            set
            {
                _subnet = value;
                OnPropertyChanged(nameof(subnet));
            }
        }
        public string FullSubnet => $"{subnet[0]}.{subnet[1]}.{subnet[2]}.{subnet[3]}";
        private int _port = 3306;
        private string _username;
        private string _password;
        private string _database;
        private string _notification;
        private bool _isConnected;
        public int Port
        {
            get => _port;
            set { _port = value; OnPropertyChanged(); }
        }

        public string Database
        {
            get => _database;
            set { _database = value; OnPropertyChanged(); }
        }

        public string Username
        {
            get => _username;
            set { _username = value; OnPropertyChanged(); }
        }

        public string Password
        {
            get => _password;
            set { _password = value; OnPropertyChanged(); }
        }

        public bool IsConnected
        {
            get => _isConnected;
            set { _isConnected = value; OnPropertyChanged(); }
        }
        
        public string notification
        {
            get => _notification;
            set { _notification = value; OnPropertyChanged(); }
        }
        #endregion
    }
}
