
using CommunityToolkit.Mvvm.Input;
using MySql.Data.MySqlClient;
using MySqlX.XDevAPI.Common;
using Org.BouncyCastle.Crypto.IO;
using SDVN.Controls;
using SDVN.Model;
using SDVN.View;
using SDVN.ViewModel.Line960B;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using System.Timers;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Threading;

namespace SDVN.ViewModel
{
    public class MainViewModel : BaseViewModel
    {
        public MainViewModel() 
        {
            try
            {
                ServerManager = TCPServerManager.Instance;
                MainMySql = new MysqlHelper();
                connectionString = MainMySql.ConnectionString();
                StartServer();
                StartHostLinkKeyence();
                SetupTimerCheckConnection();
                SetupTimerReadData();
                SetupTimerDayCheck();
                SetupTimerCheckAlarm();
                ServerManager.CommandSent += ServerManager_CommandSent;

                ServerManager.ClientConnected += ServerManager_ClientConnected;
                ServerManager.ClientDisconnected += ServerManager_ClientDisconnected;
                //Server nhận dữ liệu hostlink đọc thanh ghi
                ServerManager.ClientDataReceived += ServerManager_ClientDataReceived;

                //Server để đọc alarm
                ServerManager.DataReceived += ServerManager_DataReceived;
                ServerManager.STLDataReceived += ServerManager_STLDataReceived;
                ServerManager._400BDataReceived += ServerManager__400BDataReceived;
                ServerManager._550BDataReceived += ServerManager__550BDataReceived;

                //Quy
                //ActivityRatio_Double = Calculate_Class.Calculate_ActivityRatioRealtime(19, 101, calculate_Class.GetCurrentShiftDate());
                TestClientDataReceived();
                SetupTimerTest();

                ServerManager.ConnectionStatusChanged += connected =>
                Application.Current.Dispatcher.Invoke(() =>
                    PLCStatusColor = connected ? Colors.LimeGreen : Colors.Red
                );
                //ServerManager.SendCommand(keyenceCommand.ReadDeviceDataSpecial("DM", $"1999", ".U", 9));
                StartUpDayValue();
                //StartUpDayValueManual();
                //CurrentView = HomeControl;
                LoadedWindowCommand = new RelayCommand<Window>((p) => { return true; }, (p) =>
                {
                    //Console.WriteLine(calculate_Class.Calculate_ActivityRatio(15, 49, DateTime.Today));
                });
                HomeWindowCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    CurrentView = HomeControl;
                });
                SettingWindowCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    //CurrentView = SettingControl;
                    var loginWindow = new SDVN.View.LoginDbWindow();
                    var result = loginWindow.ShowDialog();
                    if (result == true)
                    {
                        //Application.Current.Shutdown();
                        Window window = new Setting_Window();
                        window.Show();
                    }
                    
                });
                Line550BWindowCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    
                    CurrentView = _Total550BControl;
                    //Window w = new LoginDbWindow();
                    //w.Show();
                });
                PlanWindowCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    CurrentView = PlanControl;
                });
                #region MouseLeave Command
                MouseEnterHomeCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    OnMouseEnter("Home", p);
                });

                MouseEnterLine550BCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    OnMouseEnter("Line 550B", p);
                    On550BSubNav();
                });

                MouseEnterLine960BCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    OnMouseEnter("Line 960B", p);
                    On960BSubNav();
                });

                MouseEnterLine400BCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    OnMouseEnter("Line 400B", p);
                    On400BSubNav();
                });

                MouseEnterLineSTLCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    OnMouseEnter("LineSTL", p);
                    OnSTLSubNav();
                });

                MouseEnterPlanCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    OnMouseEnter("Plan and Product", p);
                });

                MouseEnterTroubleCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    OnMouseEnter("Trouble", p);
                    OnTroubleSubNav();
                });
                MouseEnterSettingCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    OnMouseEnter("Setting", p);
                });

                MouseLeaveCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    OnMouseLeave();
                });
                ShowSubNavBarCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    On550BSubNav();
                });
                HideSubNavBarCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    Off550BSubNav();
                });
                ShowSubLine960BNavBarCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    On960BSubNav();
                });
                HideSubLine960BNavBarCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    Off960BSubNav();
                });
                ShowSubLine400BNavBarCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    On400BSubNav();
                });
                HideSubLine400BNavBarCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    Off400BSubNav();
                });
                ShowSubLineSTLNavBarCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    OnSTLSubNav();
                });
                HideSubLineSTLNavBarCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    OffSTLSubNav();
                });
                ShowSubTroubleNavBarCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    OnTroubleSubNav();
                });
                HideSubTroubleNavBarCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    OffTroubleSubNav();
                });
                #endregion

                //Line 550B
                #region Line 500B Command
                AsyncLine550BWindowCommand = new AsyncRelayCommand(() =>
                    SwapViewNoCacheAsync(() => new View.Line550B.TotalLine550B())
                );
                AsyncbtnMayCatDay_550BCommand = new AsyncRelayCommand(() =>
                    SwapViewNoCacheAsync(() => new View.Line550B.MayCatDay())
                );
                AsyncbtnMayLuonOng1_550BCommand = new AsyncRelayCommand(() =>
                    SwapViewNoCacheAsync(() => new View.Line550B.MayLuonOng1())
                );
                AsyncbtnMayLuonOng2_550BCommand = new AsyncRelayCommand(() =>
                    SwapViewNoCacheAsync(() => new View.Line550B.MayLuonOng2())
                );
                AsyncbtnMayBaoEpINV1_550BCommand = new AsyncRelayCommand(() =>
                    SwapViewNoCacheAsync(() => new View.Line550B.MayBaoEpINV_1())
                );
                /////
                //AsyncbtnMayluonong550 = new AsyncRelayCommand(() =>
                //    SwapViewNoCacheAsync(() => new View.Line550B.MayBaoEpINV_1())
                //);
                ///
                AsyncbtnMayBaoEpINV2_550BCommand = new AsyncRelayCommand(() =>
                    SwapViewNoCacheAsync(() => new View.Line550B.MayBaoEpINV_2())
                );
                AsyncbtnMayBaoEpMG1_550BCommand = new AsyncRelayCommand(() =>
                    SwapViewNoCacheAsync(() => new View.Line550B.MayBaoEpMG_1())
                );
                AsyncbtnMayBaoEpMG2_550BCommand = new AsyncRelayCommand(() =>
                    SwapViewNoCacheAsync(() => new View.Line550B.MayBaoEpMG_2())
                );
                AsyncbtnMayChonTuyp1_550BCommand = new AsyncRelayCommand(() =>
                    SwapViewNoCacheAsync(() => new View.Line550B.MayChonTuyp_1())
                );
                AsyncbtnMayChonTuyp2_550BCommand = new AsyncRelayCommand(() =>
                    SwapViewNoCacheAsync(() => new View.Line550B.MayChonTuyp_2())
                );
                AsyncbtnMayCoOng1_550BCommand = new AsyncRelayCommand(() =>
                    SwapViewNoCacheAsync(() => new View.Line550B.MayCoOng_1())
                );
                AsyncbtnMayCoOng2_550BCommand = new AsyncRelayCommand(() =>
                    SwapViewNoCacheAsync(() => new View.Line550B.MayCoOng_2())
                );
                AsyncbtnMayBoiKeo1_550BCommand = new AsyncRelayCommand(() =>
                    SwapViewNoCacheAsync(() => new View.Line550B.MayBoiKeo_1())
                );
                AsyncbtnMayBoiKeo2_550BCommand = new AsyncRelayCommand(() =>
                    SwapViewNoCacheAsync(() => new View.Line550B.MayBoiKeo_2())
                );
                AsyncbtnMayCatLuoi_550BCommand = new AsyncRelayCommand(() =>
                    SwapViewNoCacheAsync(() => new View.Line550B.MayCatLuoi())
                );
                AsyncbtnDapBRK_550BCommand = new AsyncRelayCommand(() =>
                    SwapViewNoCacheAsync(() => new View.Line550B.MayDapBRK())
                );
                AsyncbtnMaySietOc_550BCommand = new AsyncRelayCommand(() =>
                    SwapViewNoCacheAsync(() => new View.Line550B.MaySietOc())
                );
                AsyncbtnMayGanGioang_550BCommand = new AsyncRelayCommand(() =>
                    SwapViewNoCacheAsync(() => new View.Line550B.MayGanGioang())
                );
                AsyncbtnMayKTAuto_550BCommand = new AsyncRelayCommand(() =>
                    SwapViewNoCacheAsync(() => new View.Line550B.MayKTAuto())
                );
                btnMayCatDay_550BCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    CurrentView = _550BMayCatDayControl;
                });
                btnMayBaoEpINV1_550BCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    CurrentView = _550BMayBaoEpINV1Control;
                });
                btnMayBaoEpINV2_550BCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    CurrentView = _550BMayBaoEpINV2Control;
                });
                btnMayBaoEpMG1_550BCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    CurrentView = _550BMayBaoEpMG1Control;
                });
                btnMayBaoEpMG2_550BCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    CurrentView = _550BMayBaoEpMG2Control;
                });
                btnMayChonTuyp1_550BCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    CurrentView = _550BMayChonTuyp1Control;
                });
                btnMayChonTuyp2_550BCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    CurrentView = _550BMayChonTuyp2Control;
                });
                btnMayCoOng1_550BCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    CurrentView = _550BMayCoOng1Control;
                });
                btnMayCoOng2_550BCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    CurrentView = _550BMayCoOng2Control;
                });
                btnMayBoiKeo1_550BCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    CurrentView = _550BMayBoiKeo1Control;
                });
                btnMayBoiKeo2_550BCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    CurrentView = _550BMayBoiKeo2Control;
                });
                btnMayCatLuoi_550BCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    CurrentView = _550BMayCatLuoiControl;
                });
                btnDapBRK_550BCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    CurrentView = _550BMayDapBRKControl;
                });
                btnMaySietOc_550BCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    CurrentView = _550BMaySietOcControl;
                });
                btnMayGanGioang_550BCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    CurrentView = _550BMayGanGioangControl;
                });
                btnMayKTAuto_550BCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    CurrentView = _550BMayKTAutoControl;
                });
                #endregion

                //Line 960B
                #region Line 960B Command

                AsyncLine960BWindowCommand = new AsyncRelayCommand(() =>
                    SwapViewNoCacheAsync(() => new View.Line960B.TotalLine960B())
                );
                AsyncbtnMayCatDay_960BCommand = new AsyncRelayCommand(() =>
                    SwapViewNoCacheAsync(() => new View.Line960B.MayCatDay())
                );
                AsyncbtnMayBaoEpINV1_960BCommand = new AsyncRelayCommand(() =>
                    SwapViewNoCacheAsync(() => new View.Line960B.MayBaoEpINV_1()
                    )
                );
                AsyncbtnMayBaoEpINV2_960BCommand = new AsyncRelayCommand(() =>
                    SwapViewNoCacheAsync(() => new View.Line960B.MayBaoEpINV_2()
                    )
                );
                AsyncbtnMayBaoEpMG1_960BCommand = new AsyncRelayCommand(() =>
                    SwapViewNoCacheAsync(() => new View.Line960B.MayBaoEpMG_1()
                    )
                );
                AsyncbtnMayBaoEpMG2_960BCommand = new AsyncRelayCommand(() =>
                    SwapViewNoCacheAsync(() => new View.Line960B.MayBaoEpMG_2()
                    )
                );
                AsyncbtnMayChonTuyp1_960BCommand = new AsyncRelayCommand(() =>
                    SwapViewNoCacheAsync(() => new View.Line960B.MayChonTuyp_1()
                    )
                );
                AsyncbtnMayChonTuyp2_960BCommand = new AsyncRelayCommand(() =>
                    SwapViewNoCacheAsync(() => new View.Line960B.MayKiemTraDoKhi_1()
                    )
                );
                AsyncbtnMayCoOng1_960BCommand = new AsyncRelayCommand(() =>
                    SwapViewNoCacheAsync(() => new View.Line960B.MayCoOng_1()
                    )
                );
                AsyncbtnMayCoOng2_960BCommand = new AsyncRelayCommand(() =>
                    SwapViewNoCacheAsync(() => new View.Line960B.MayCoOng_2()
                    )
                );
                AsyncbtnMayBoiKeo1_960BCommand = new AsyncRelayCommand(() =>
                    SwapViewNoCacheAsync(() => new View.Line960B.MayBoiKeo_1()
                    )
                );
                AsyncbtnMayBoiKeo2_960BCommand = new AsyncRelayCommand(() =>
                    SwapViewNoCacheAsync(() => new View.Line960B.MayBoiKeo_2()
                    )
                );
                AsyncbtnMayCatLuoi_960BCommand = new AsyncRelayCommand(() =>
                    SwapViewNoCacheAsync(() => new View.Line960B.MayCatLuoi()
                    )
                );
                AsyncbtnDapBRK_960BCommand = new AsyncRelayCommand(() =>
                    SwapViewNoCacheAsync(() => new View.Line960B.MayDapBRK()
                    )
                );
                AsyncbtnMaySietOc_960BCommand = new AsyncRelayCommand(() =>
                    SwapViewNoCacheAsync(() => new View.Line960B.MaySietOc()
                    )
                );
                AsyncbtnMayGanGioang_960BCommand = new AsyncRelayCommand(() =>
                    SwapViewNoCacheAsync(() => new View.Line960B.MayGanGioang()
                    )
                );
                AsyncbtnMayKTAuto_960BCommand = new AsyncRelayCommand(() =>
                    SwapViewNoCacheAsync(() => new View.Line960B.MayKTAuto()
                    )
                );
                AsyncbtnMayLotVo_960BCommand = new AsyncRelayCommand(() =>
                    SwapViewNoCacheAsync(() => new View.Line960B.MayLotVo()
                    )
                );
                AsyncbtnMayLamSach_960BCommand = new AsyncRelayCommand(() =>
                    SwapViewNoCacheAsync(() => new View.Line960B.MayLamSach()
                    )
                );
                #endregion

                //Line 400B
                #region Line 400B Command
                AsyncLine400BWindowCommand = new AsyncRelayCommand(() =>
                    SwapViewNoCacheAsync(() => new View.Line400B.TotalLine400B()
                    )
                );
                AsyncbtnMayCatDay_400BCommand = new AsyncRelayCommand(() =>
                    SwapViewNoCacheAsync(() => new View.Line400B.MayCatDay()
                    )
                );
                AsyncbtnMayBaoEpINV1_400BCommand = new AsyncRelayCommand(() =>
                    SwapViewNoCacheAsync(() => new View.Line400B.MayBaoEpINV_1()
                    )
                );
                AsyncbtnMayBaoEpINV2_400BCommand = new AsyncRelayCommand(() =>
                    SwapViewNoCacheAsync(() => new View.Line400B.MayBaoEpINV_2()
                    )
                );
                AsyncbtnMayBaoEpMG1_400BCommand = new AsyncRelayCommand(() =>
                    SwapViewNoCacheAsync(() => new View.Line400B.MayBaoEpMG_1()
                    )
                );
                AsyncbtnMayBaoEpMG2_400BCommand = new AsyncRelayCommand(() =>
                    SwapViewNoCacheAsync(() => new View.Line400B.MayBaoEpMG_2()
                    )
                );
                AsyncbtnMayChonTuyp1_400BCommand = new AsyncRelayCommand(() =>
                    SwapViewNoCacheAsync(() => new View.Line400B.MayChonTuyp_1()
                    )
                );
                AsyncbtnMayChonTuyp2_400BCommand = new AsyncRelayCommand(() =>
                    SwapViewNoCacheAsync(() => new View.Line400B.MayChonTuyp_2()
                    )
                );
                AsyncbtnMayCoOng1_400BCommand = new AsyncRelayCommand(() =>
                    SwapViewNoCacheAsync(() => new View.Line400B.MayCoOng_1()
                    )
                );
                AsyncbtnMayCoOng2_400BCommand = new AsyncRelayCommand(() =>
                    SwapViewNoCacheAsync(() => new View.Line400B.MayCoOng_2()
                    )
                );
                AsyncbtnMayBoiKeo1_400BCommand = new AsyncRelayCommand(() =>
                    SwapViewNoCacheAsync(() => new View.Line400B.MayBoiKeo_1()
                    )
                );
                AsyncbtnMayBoiKeo2_400BCommand = new AsyncRelayCommand(() =>
                    SwapViewNoCacheAsync(() => new View.Line400B.MayBoiKeo_2()
                    )
                );
                AsyncbtnMayCatLuoi_400BCommand = new AsyncRelayCommand(() =>
                    SwapViewNoCacheAsync(() => new View.Line400B.MayCatLuoi()
                    )
                );
                AsyncbtnDapBRK_400BCommand = new AsyncRelayCommand(() =>
                    SwapViewNoCacheAsync(() => new View.Line400B.MayDapBRK()
                    )
                );
                AsyncbtnMaySietOc_400BCommand = new AsyncRelayCommand(() =>
                    SwapViewNoCacheAsync(() => new View.Line400B.MaySietOc()
                    )
                );
                AsyncbtnMayGanGioang_400BCommand = new AsyncRelayCommand(() =>
                    SwapViewNoCacheAsync(() => new View.Line400B.MayGanGioang()
                    )
                );
                AsyncbtnMayKTDoKhi1_400BCommand = new AsyncRelayCommand(() =>
                    SwapViewNoCacheAsync(() => new View.Line400B.MayKTDoKhi_1()
                    )
                );
                AsyncbtnMayKTAuto_400BCommand = new AsyncRelayCommand(() =>
                    SwapViewNoCacheAsync(() => new View.Line400B.MayKTAuto()
                    )
                );
                AsyncbtnMayLuonOng1_400BCommand = new AsyncRelayCommand(() =>
                    SwapViewNoCacheAsync(() => new View.Line400B.MayLuonOng1()
                    )
                );
                AsyncbtnMayLuonOng2_400BCommand = new AsyncRelayCommand(() =>
                    SwapViewNoCacheAsync(() => new View.Line400B.MayLuonOng2()
                    )
                );
                Line400BWindowCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    CurrentView = _Total400BControl;
                });
                btnMayCatDay_400BCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    CurrentView = _400BMayCatDayControl;
                });
                btnMayBaoEpINV1_400BCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    CurrentView = _400BMayBaoEpINV1Control;
                });
                btnMayBaoEpINV2_400BCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    CurrentView = _400BMayBaoEpINV2Control;
                });
                btnMayBaoEpMG1_400BCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    CurrentView = _400BMayBaoEpMG1Control;
                });
                btnMayBaoEpMG2_400BCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    CurrentView = _400BMayBaoEpMG2Control;
                });
                btnMayChonTuyp1_400BCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    CurrentView = _400BMayChonTuyp1Control;
                });
                btnMayChonTuyp2_400BCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    CurrentView = _400BMayChonTuyp2Control;
                });
                btnMayCoOng1_400BCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    CurrentView = _400BMayCoOng1Control;
                });
                btnMayCoOng2_400BCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    CurrentView = _400BMayCoOng2Control;
                });
                btnMayBoiKeo1_400BCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    CurrentView = _400BMayBoiKeo1Control;
                });
                btnMayBoiKeo2_400BCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    CurrentView = _400BMayBoiKeo2Control;
                });
                btnMayCatLuoi_400BCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    CurrentView = _400BMayCatLuoiControl;
                });
                btnDapBRK_400BCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    CurrentView = _400BMayDapBRKControl;
                });
                btnMaySietOc_400BCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    CurrentView = _400BMaySietOcControl;
                });
                btnMayGanGioang_400BCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    CurrentView = _400BMayGanGioangControl;
                });
                btnMayKTDoKhi1_400BCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    CurrentView = _400BMayKTDoKhi1Control;
                });
                btnMayKTAuto_400BCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    CurrentView = _400BMayKTAutoControl;
                });
                btnMayLuonOng1_400BCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    CurrentView = _400BMayLotVoControl;
                });
                btnMayLuonOng2_400BCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    CurrentView = _400BMayLamSachControl;
                });
                #endregion

                //LineSTL
                #region LineSTL Command
                AsyncLineSTLWindowCommand = new AsyncRelayCommand(() =>
                    SwapViewNoCacheAsync(() => new View.LineSTL.TotalLineSTL())
                );
                AsyncbtnMayCatDay_STLCommand = new AsyncRelayCommand(() =>
                    SwapViewNoCacheAsync(() => new View.LineSTL.MayCatDay()
                    )
                );
                AsyncbtnMayLuonOng1_STLCommand = new AsyncRelayCommand(() =>
                    SwapViewNoCacheAsync(() => new View.LineSTL.MayLuonOng_1()
                    )
                );
                AsyncbtnMayLuonOng2_STLCommand = new AsyncRelayCommand(() =>
                    SwapViewNoCacheAsync(() => new View.LineSTL.MayLuonOng_2()
                    )
                );
                AsyncbtnMayInLazer_STLCommand = new AsyncRelayCommand(() =>
                    SwapViewNoCacheAsync(() => new View.LineSTL.MayInLazer()
                    )
                );
                AsyncbtnMayBaoEpINV2_STLCommand = new AsyncRelayCommand(() =>
                    SwapViewNoCacheAsync(() => new View.LineSTL.MayBaoEpINV_2()
                    )
                );
                AsyncbtnMayBaoEpMG1_STLCommand = new AsyncRelayCommand(() =>
                    SwapViewNoCacheAsync(() => new View.LineSTL.MayBaoEpMG_1()
                    )
                );
                AsyncbtnMayBaoEpMG2_STLCommand = new AsyncRelayCommand(() =>
                    SwapViewNoCacheAsync(() => new View.LineSTL.MayBaoEpMG_2()
                    )
                );
                AsyncbtnMayChonTuyp1_STLCommand = new AsyncRelayCommand(() =>
                    SwapViewNoCacheAsync(() => new View.LineSTL.MayChonTuyp_1()
                    )
                );
                AsyncbtnMayChonTuyp2_STLCommand = new AsyncRelayCommand(() =>
                    SwapViewNoCacheAsync(() => new View.LineSTL.MayChonTuyp_2()
                    )
                );
                AsyncbtnMayCoOng1_STLCommand = new AsyncRelayCommand(() =>
                    SwapViewNoCacheAsync(() => new View.LineSTL.MayCoOng_1()
                    )
                );
                AsyncbtnMayCoOng2_STLCommand = new AsyncRelayCommand(() =>
                    SwapViewNoCacheAsync(() => new View.LineSTL.MayCoOng_2()
                    )
                );
                AsyncbtnMayBoiKeo1_STLCommand = new AsyncRelayCommand(() =>
                    SwapViewNoCacheAsync(() => new View.LineSTL.MayBoiKeo_1()
                    )
                );
                AsyncbtnMayBoiKeo2_STLCommand = new AsyncRelayCommand(() =>
                    SwapViewNoCacheAsync(() => new View.LineSTL.MayBoiKeo_2()
                    )
                );
                AsyncbtnMayCatLuoi_STLCommand = new AsyncRelayCommand(() =>
                    SwapViewNoCacheAsync(() => new View.LineSTL.MayCatLuoi()
                    )
                );
                AsyncbtnDapBRK_STLCommand = new AsyncRelayCommand(() =>
                    SwapViewNoCacheAsync(() => new View.LineSTL.MayDapBRK()
                    )
                );
                AsyncbtnMaySietOc_STLCommand = new AsyncRelayCommand(() =>
                    SwapViewNoCacheAsync(() => new View.LineSTL.MaySietOc()
                    )
                );
                AsyncbtnMayGanGioang_STLCommand = new AsyncRelayCommand(() =>
                    SwapViewNoCacheAsync(() => new View.LineSTL.MayGanGioang()
                    )
                );
                AsyncbtnMayKTDoKhi1_STLCommand = new AsyncRelayCommand(() =>
                    SwapViewNoCacheAsync(() => new View.LineSTL.MayKTDoKhi_1()
                    )
                );
                AsyncbtnMayKTDoKhi2_STLCommand = new AsyncRelayCommand(() =>
                    SwapViewNoCacheAsync(() => new View.LineSTL.MayKTDoKhi_2()
                    )
                );
                AsyncbtnMayKTDien_STLCommand = new AsyncRelayCommand(() =>
                    SwapViewNoCacheAsync(() => new View.LineSTL.MayKTDien()
                    )
                );
                AsyncbtnMayKTAuto_STLCommand = new AsyncRelayCommand(() =>
                    SwapViewNoCacheAsync(() => new View.LineSTL.MayKTAuto()
                    )
                );
                btnMayCatDay_STLCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    CurrentView = _STLMayCatDayControl;
                });
                btnMayLuonOng1_STLCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    CurrentView = _STLMayLuonOng1Control;
                });
                btnMayLuonOng2_STLCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    CurrentView = _STLMayLuonOng2Control;
                });
                btnMayBaoEpINV1_STLCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    CurrentView = _STLMayBaoEpINV1Control;
                });
                btnMayBaoEpINV2_STLCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    CurrentView = _STLMayBaoEpINV2Control;
                });
                btnMayBaoEpMG1_STLCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    CurrentView = _STLMayBaoEpMG1Control;
                });
                btnMayBaoEpMG2_STLCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    CurrentView = _STLMayBaoEpMG2Control;
                });
                btnMayChonTuyp1_STLCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    CurrentView = _STLMayChonTuyp1Control;
                });
                btnMayChonTuyp2_STLCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    CurrentView = _STLMayChonTuyp2Control;
                });
                btnMayCoOng1_STLCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    CurrentView = _STLMayCoOng1Control;
                });
                btnMayCoOng2_STLCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    CurrentView = _STLMayCoOng2Control;
                });
                btnMayBoiKeo1_STLCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    CurrentView = _STLMayBoiKeo1Control;
                });
                btnMayBoiKeo2_STLCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    CurrentView = _STLMayBoiKeo2Control;
                });
                btnMayCatLuoi_STLCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    CurrentView = _STLMayCatLuoiControl;
                });
                btnDapBRK_STLCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    CurrentView = _STLMayDapBRKControl;
                });
                btnMaySietOc_STLCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    CurrentView = _STLMaySietOcControl;
                });
                btnMayGanGioang_STLCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    CurrentView = _STLMayGanGioangControl;
                });
                btnMayKTDoKhi1_STLCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    CurrentView = _STLMayKTDoKhi1Control;
                });
                btnMayKTDoKhi2_STLCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    CurrentView = _STLMayKTDoKhi2Control;
                });
                btnMayKTDien_STLCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    CurrentView = _STLMayKTDienControl;
                });
                btnMayKTAuto_STLCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    CurrentView = _STLMayKTAutoControl;
                });
                #endregion
                //Trouble
                TroubleWindowCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    CurrentView = MainTrouble;
                });
                TroubleListWindowCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
                {
                    CurrentView = TroubleList;
                });
                MainMySql.TestConnection();
                string exePath = System.Reflection.Assembly.GetExecutingAssembly().Location;
                appFolder = System.IO.Path.GetDirectoryName(exePath);
                SettingConfigPath = appFolder + settingFileName;
                LoadSettingConfig();
                _bitToAction = new Dictionary<string, Action<Color>>
                {
                    // 960B
                    ["DM2000.0"] = c => Light_960BMayCatDay = c,
                    ["DM2000.1"] = c => Light_960BMayLotVo = c,
                    ["DM2000.2"] = c => Light_960BMayChonTuyp = c,
                    ["DM2000.3"] = c => Light_960BMayCoOng = c,
                    ["DM2000.4"] = c => Light_960BMayLamSach = c,
                    ["DM2000.5"] = c => Light_960BMayBoiKeo = c,
                    ["DM2000.6"] = c => Light_960BMayGanGioang = c,
                    ["DM2000.7"] = c => Light_960BMayKTDoKhi1 = c,
                    ["DM2000.8"] = c => Light_960BMayKTDoKhi2 = c,
                    ["DM2000.9"] = c => Light_960BMayKTDien = c,
                    ["DM2000.10"] = c =>
                    {
                        Light_960BMayKTAssy = c;
                        Light_960BMayKhacLazer = c;
                    },

                    //STL
                    ["DM2003.1"] = c => Light_STLMayCatDay = c,
                    ["DM2002.0"] = c => Light_STLMayLuonOng1 = c,
                    ["DM2002.1"] = c => Light_STLMayLuonOng2 = c,
                    ["DM2002.2"] = c => Light_STLMayChonTuyp1 = c,
                    //["DM2002.4"] = c => Light_STLMayBaoEpINV1 = c,
                    //["DM2002.5"] = c => Light_STLMayBaoEpMG1 = c,
                    ["DM2002.3"] = c => Light_STLMayChonTuyp2 = c,
                    //["DM2002.7"] = c => Light_STLMayBaoEpINV2 = c,
                    //["DM2002.8"] = c => Light_STLMayBaoEpMG2 = c,
                    ["DM2002.4"] = c => Light_STLMayCoOng1 = c,
                    ["DM2002.5"] = c => Light_STLMayCoOng2 = c,
                    ["DM2002.6"] = c => Light_STLMayBoiKeo1 = c,
                    ["DM2002.7"] = c => Light_STLMayBoiKeo2 = c,
                    ["DM2002.8"] = c => Light_STLMayCatLuoi = c,
                    ["DM2002.9"] = c => Light_STLMayDapBRK = c,
                    ["DM2002.10"] = c => Light_STLMaySietOc = c,

                    ["DM2002.11"] = c => Light_STLMayGanGioang = c,
                    ["DM2002.12"] = c => Light_STLMayKTDoKhi1 = c,
                    ["DM2002.13"] = c => Light_STLMayKTDoKhi2 = c,
                    ["DM2002.14"] = c => Light_STLMayKTDien = c,
                    ["DM2002.15"] = c => Light_STLMayKTAssy = c,
                    ["DM2003.0"] = c => Light_STLMayInLazer = c,
                    //["DM2003.5"] = c => Light_STLMayBaoEpMG1 = c,
                    //["DM2003.6"] = c => Light_STLMayChonTuyp2 = c,
                    //["DM2003.7"] = c => Light_STLMayBaoEpINV2 = c,
                    //["DM2003.8"] = c => Light_STLMayBaoEpMG2 = c,
                    //["DM2003.9"] = c => Light_STLMayCoOng1 = c,
                    //["DM2003.10"] = c => Light_STLMayGanGioang = c,
                    //["DM2003.11"] = c => Light_STLMayKTDoKhi1 = c,
                    //["DM2003.12"] = c => Light_STLMayKTDoKhi2 = c,
                    //["DM2003.13"] = c => Light_STLMayKTDien = c,
                    //["DM2003.14"] = c => Light_STLMayGanGioang = c,
                    //["DM2003.15"] = c => Light_STLMayKTDoKhi1 = c,

                    //400B
                    ["DM2004.0"] = c => Light_400BMayCatDay = c,
                    //["DM2004.1"] = c => Light_400BMayLuonOng1 = c,
                    //["DM2004.2"] = c => Light_400BMayLuonOng2 = c,
                    ["DM2004.1"] = c => Light_400BMayChonTuyp1 = c,
                    //["DM2004.4"] = c => Light_400BMayBaoEpINV1 = c,
                    //["DM2004.5"] = c => Light_400BMayBaoEpMG1 = c,
                    ["DM2004.2"] = c => Light_400BMayChonTuyp2 = c,
                    //["DM2004.7"] = c => Light_400BMayBaoEpINV2 = c,
                    //["DM2004.8"] = c => Light_400BMayBaoEpMG2 = c,
                    ["DM2004.3"] = c => Light_400BMayCoOng1 = c,
                    ["DM2004.4"] = c => Light_400BMayCoOng2 = c,
                    ["DM2004.5"] = c => Light_400BMayBoiKeo1 = c,
                    ["DM2004.6"] = c => Light_400BMayBoiKeo2 = c,
                    ["DM2004.7"] = c => Light_400BMayCatLuoi = c,
                    ["DM2004.8"] = c => Light_400BMayDapBRK = c,
                    ["DM2004.9"] = c => Light_400BMaySietOc = c,

                    ["DM2004.10"] = c => Light_400BMayGanGioang = c,
                    ["DM2004.11"] = c => Light_400BMayKTDoKhi1 = c,
                    ["DM2004.12"] = c => Light_400BMayKTAuto = c,
                    //["DM2005.3"] = c => Light_400BMayKTDien = c,
                    //["DM2005.4"] = c => Light_400BMayKTAssy = c,
                           
                    //["DM2005.5"] = c => Light_40BMayBaoEpMG1 = c,
                    //["DM2005.6"] = c => Light_40BMayChonTuyp2 = c,
                    //["DM2005.7"] = c => Light_40BMayBaoEpINV2 = c,
                    //["DM2005.8"] = c => Light_40BMayBaoEpMG2 = c,
                    //["DM2005.9"] = c => Light_40BMayCoOng1 = c,
                    //["DM2005.10"] = c => Light_400BMayGanGioang = c,
                    //["DM2005.11"] = c => Light_400BMayKTDoKhi1 = c,
                    //["DM2005.12"] = c => Light_400BMayKTDoKhi2 = c,
                    //["DM2005.13"] = c => Light_400BMayKTDien = c,
                    //["DM2005.14"] = c => Light_400BMayGanGioang = c,
                    //["DM2005.15"] = c => Light_400BMayKTDoKhi1 = c,

                    //550B
                    ["DM2006.0"] = c => Light_550BMayCatDay = c,
                    ["DM2006.1"] = c => Light_550BMayLuonOng1 = c,
                    ["DM2006.2"] = c => Light_550BMayLuonOng2 = c,
                    ["DM2006.3"] = c => Light_550BMayChonTuyp1 = c,
                    ["DM2006.4"] = c => Light_550BMayChonTuyp2 = c,
                    ["DM2006.5"] = c => Light_550BMayCoOng1 = c,
                    ["DM2006.6"] = c => Light_550BMayCoOng2 = c,
                    ["DM2006.7"] = c => Light_550BMayBoiKeo1 = c,
                    ["DM2006.8"] = c => Light_550BMayBoiKeo2 = c,
                    ["DM2006.9"] = c => Light_550BMaySietOc = c,
                    ["DM2006.10"] = c => Light_550BMayKTAuto = c,
                    ["DM2006.11"] = c => Light_550BMayCatLuoi = c,
                    ["DM2006.12"] = c => Light_550BMayDapBRK = c,     
                    ["DM2006.13"] = c => Light_550BMayGanGioang = c,//
                    //  ["DM2007.0"] = c => Light_550BMayGanGioang = c,///.13
                   // ["DM2007.1"] = c => Light_550BMayKTAuto = c,////.10----> DM2007.1->DM2006.10
                    //["DM2006.2"] = c => Light_550BMayKTDoKhi2 = c,
                    //["DM2006.3"] = c => Light_550BMayKTDien = c,
                    //["DM2006.4"] = c => Light_550BMayKTAssy = c,
                    //["DM2006.5"] = c => Light_550BMayBaoEpMG1 = c,
                    //["DM2006.6"] = c => Light_550BMayChonTuyp2 = c,
                    //["DM2006.7"] = c => Light_550BMayBaoEpINV2 = c,
                    //["DM2006.8"] = c => Light_550BMayBaoEpMG2 = c,
                    //["DM2006.9"] = c => Light_550BMayCoOng1 = c,
                    //["DM2006.10"] = c => Light_550BMayGanGioang = c,
                    //["DM2006.11"] = c => Light_550BMayKTDoKhi1 = c,
                    //["DM2006.12"] = c => Light_550BMayKTDoKhi2 = c,
                    //["DM2006.13"] = c => Light_550BMayKTDien = c,
                    //["DM2006.14"] = c => Light_550BMayGanGioang = c,
                    //["DM2006.15"] = c => Light_550BMayKTDoKhi1 = c,
                };
            }
            catch (Exception ex) 
            {
                MessageBox.Show("Main Loading Error: "+ex.Message);
            }
            
        }

        private void ServerManager__550BDataReceived(string data)
        {
            try
            {
                Console.WriteLine("Data Line 550B LÀ : " + data);
                data = data.Replace("\0", "");
                DateTime today = calculate_Class.GetCurrentShiftDate();
                data = data.Replace("OK", "").Trim();
                if (data != null && data != "")
                {
                    machineid = data.Substring(0, 3).Trim();
                   
                    register = data.Substring(5, 5).Trim();
                    string status = "";
                    if (data.Length == 12)
                    {
                        status = data.Substring(10, 2).Trim();
                        if (status == "ON")
                        {

                            ServerManager.SendCommand(keyenceCommand.ReadDeviceDataSpecial("DM", $"{register}", ".U", 2));
                        }
                    }
                    else if (data.Length == 13)
                    {
                        status = data.Substring(10, 3).Trim();
                        if (status == "OFF")
                        {
                            machineid = MainMySql.GetMachineIDFromIdWithPLC(machineid);
                            //if (!int.TryParse(register, out int regis)) return;

                            //var key = (machineid, regis);
                            //if (_activeBits.TryGetValue(key, out var set))
                            //{
                            //    // OFF hết các bit đã ON trước đó
                            //    foreach (var bitregister in set)
                            //    {
                            //        LogErrorEvent(machineid, bitregister, false);
                            //    }
                            //    // dọn bộ nhớ
                            //    set.Clear();
                            //    _activeBits.Remove(key);
                            //}
                            LogErrorEvent(machineid, register, false);

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in ServerManager_DataReceived: " + ex.Message);
            }
        }

        private void ServerManager__400BDataReceived(string data)
        {
            try
            {
                Console.WriteLine("MainVM: " + data);
                data = data.Replace("\0", "");
                DateTime today = calculate_Class.GetCurrentShiftDate();
                data = data.Replace("OK", "").Trim();
                if (data != null && data != "")
                {
                    machineid = data.Substring(0, 3).Trim();
                    register = data.Substring(5, 5).Trim();
                    string status = "";
                    if (data.Length == 12)
                    {
                        status = data.Substring(10, 2).Trim();
                        if (status == "ON")
                        {

                            ServerManager.SendCommand(keyenceCommand.ReadDeviceDataSpecial("DM", $"{register}", ".U", 2));
                        }
                    }
                    else if (data.Length == 13)
                    {
                        status = data.Substring(10, 3).Trim();
                        if (status == "OFF")
                        {
                            machineid = MainMySql.GetMachineIDFromIdWithPLC(machineid);
                            //if (!int.TryParse(register, out int regis)) return;

                            //var key = (machineid, regis);
                            //if (_activeBits.TryGetValue(key, out var set))
                            //{
                            //    // OFF hết các bit đã ON trước đó
                            //    foreach (var bitregister in set)
                            //    {
                            //        LogErrorEvent(machineid, bitregister, false);
                            //    }
                            //    // dọn bộ nhớ
                            //    set.Clear();
                            //    _activeBits.Remove(key);
                            //}
                            LogErrorEvent(machineid, register, false);

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in ServerManager_DataReceived: " + ex.Message);
            }
        }

        private void ServerManager_STLDataReceived(string data)
        {
            try
            {
                Console.WriteLine("MainVM: " + data);
                data = data.Replace("\0", "");
                DateTime today = calculate_Class.GetCurrentShiftDate();
                data = data.Replace("OK", "").Trim();
                if (data != null && data != "")
                {
                    machineid = data.Substring(0, 3).Trim();
                    register = data.Substring(5, 5).Trim();
                    string status = "";
                    if (data.Length == 12)
                    {
                        status = data.Substring(10, 2).Trim();
                        if (status == "ON")
                        {

                            ServerManager.SendCommand(keyenceCommand.ReadDeviceDataSpecial("DM", $"{register}", ".U", 2));
                        }
                    }
                    else if (data.Length == 13)
                    {
                        status = data.Substring(10, 3).Trim();
                        if (status == "OFF")
                        {
                            machineid = MainMySql.GetMachineIDFromIdWithPLC(machineid);
                            //if (!int.TryParse(register, out int regis)) return;

                            //var key = (machineid, regis);
                            //if (_activeBits.TryGetValue(key, out var set))
                            //{
                            //    // OFF hết các bit đã ON trước đó
                            //    foreach (var bitregister in set)
                            //    {
                            //        LogErrorEvent(machineid, bitregister, false);
                            //    }
                            //    // dọn bộ nhớ
                            //    set.Clear();
                            //    _activeBits.Remove(key);
                            //}
                            LogErrorEvent(machineid, register, false);

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in ServerManager_DataReceived: " + ex.Message);
            }
        }

        public void DisposeAllUserControls()
        {
            try
            {
                // lấy tất cả field UserControl trong MainViewModel
                var fields = this.GetType().GetFields(
                    System.Reflection.BindingFlags.Instance |
                    System.Reflection.BindingFlags.NonPublic |
                    System.Reflection.BindingFlags.Public);

                foreach (var f in fields)
                {
                    if (typeof(UserControl).IsAssignableFrom(f.FieldType))
                    {
                        var uc = f.GetValue(this) as UserControl;
                        if (uc != null)
                        {
                            try
                            {
                                // gọi Cleanup/Close/Stop/Shutdown nếu có
                                InvokeIfExists(uc, "Cleanup");
                                InvokeIfExists(uc, "Close");
                                InvokeIfExists(uc, "Stop");
                                InvokeIfExists(uc, "Shutdown");

                                // Dispose DataContext nếu có
                                if (uc.DataContext is IDisposable dcDisp)
                                    dcDisp.Dispose();

                                uc.DataContext = null;
                                if (uc.Resources != null) uc.Resources.Clear();

                                if (uc is IDisposable disp)
                                    disp.Dispose();
                            }
                            catch { /* nuốt lỗi để không crash */ }

                            // set lại field = null để lần sau property tạo mới
                            f.SetValue(this, null);
                        }
                    }
                }
            }
            catch { /* tránh crash tổng */ }
        }

        private static void InvokeIfExists(object target, string methodName)
        {
            var mi = target.GetType().GetMethod(
                methodName,
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic,
                null,
                Type.EmptyTypes,
                null);
            if (mi != null)
            {
                try { mi.Invoke(target, null); }
                catch { }
            }
        }
        string templatePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "log");
        private void ServerManager_CommandSent(bool obj)
        {
            
            if (!Directory.Exists(templatePath))
                Directory.CreateDirectory(templatePath);
            string logFile = Path.Combine(templatePath, $"log_{DateTime.Now:dd.MM.yyyy}.txt");
            //PLCStatusColor = obj ? Colors.Green : Colors.Red;
            if (obj)
            {
                PLCStatusColor = Colors.Green;
                if (isDisconnect) // reconnect thành công
                {
                    File.AppendAllText(logFile, $"{DateTime.Now:HH:mm:ss}: Reconnect Successful{Environment.NewLine}");
                    isDisconnect = false; // reset lại cờ
                }
            }
            else
            {
                PLCStatusColor = Colors.Red;
                if (!isDisconnect) // chỉ log 1 lần duy nhất khi mới mất kết nối
                {
                    File.AppendAllText(logFile, $"{DateTime.Now:HH:mm:ss} : PLC disconnect{Environment.NewLine}");
                    isDisconnect = true;
                }
            }
        }
        private bool isDisconnect = false;
        
        Timer timerDisconnect = new Timer();
        private void LoadSettingConfig()
        {
            SettingData = new List<string>();
            if (!File.Exists(SettingConfigPath))
            {
                SettingData.Add("127.0.0.1");
                SettingData.Add("8080");
                SettingData.Add("255.255.255.0");
                SettingData.Add("");
                SettingData.Add("server=127.0.0.1;port=3306;database=sdvn;uid=root;password=1234;SslMode=None;");
                SaveSettingConfig();
            }
            else
            {
                string json = File.ReadAllText(SettingConfigPath);
                SettingData = JsonSerializer.Deserialize<List<string>>(json);
            }
        }
        private void SaveSettingConfig()
        {
            string json = JsonSerializer.Serialize(SettingData, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(SettingConfigPath, json);
        }
        void StartServer()
        {
            ServerManager.Connect(8081);
            ServerManager.ConnectSTL(8082);
            ServerManager.Connect400B(8083);
            ServerManager.Connect550B(8084);
        }
        
        private void ServerManager_ClientDisconnected(string obj)
        {
            Console.WriteLine(obj);
        }

        private void ServerManager_ClientConnected(string obj)
        {
            Console.WriteLine(obj);
            
        }

        //Dữ liệu: PLC Move "S" vào thanh ghi để PC đọc tín hiệu bắt đầu xác nhận thời gian (Ví dụ PLC Move "S"(Start) vào DM1000 để báo bắt đầu đếm Operating)
        //         PLC Move "F" vào thanh ghi để PC đọc tín hiệu kết thúc khoảng thời gian (Ví dụ PLC Move "F"(Finish) vào DM1000
        //                                                                                  để báo bắt đầu kết thúc đếm Operating, sau đó PC move O(OK) về lại thanh ghi PLC)
        //         Chỉ có 1 khoảng thời gian được phép S (Còn lại sẽ O hết để chờ, nếu không có tín hiệu nào S sẽ tính vào Others)
        string machineid = "";
        string register = "";
        string bitregister = "";
        string bitBlink = "";
        private static readonly Dictionary<(string MachineId, int Regis), HashSet<string>> _activeBits
    = new Dictionary<(string, int), HashSet<string>>();
        private void ServerManager_DataReceived(string data)
        {
            try
            {
                Console.WriteLine("MainVM: " + data);
                data = data.Replace("\0", "");
                DateTime today = calculate_Class.GetCurrentShiftDate();
                data = data.Replace("OK", "").Trim();
                if (data != null && data != "")
                {
                    machineid = data.Substring(0, 3).Trim();
                   // Console.WriteLine("máy có data: " + machineid);
                    register = data.Substring(5, 5).Trim();
                    string status = "";
                    if (data.Length == 12)
                    {
                        status = data.Substring(10,2).Trim();
                        if(status == "ON")
                        {
                            
                            ServerManager.SendCommand(keyenceCommand.ReadDeviceDataSpecial("DM", $"{register}", ".U", 2));
                        }
                    }
                    else if(data.Length == 13)
                    {
                        status = data.Substring(10, 3).Trim();
                        if (status == "OFF")
                        {
                            machineid = MainMySql.GetMachineIDFromIdWithPLC(machineid);
                            //if (!int.TryParse(register, out int regis)) return;

                            //var key = (machineid, regis);
                            //if (_activeBits.TryGetValue(key, out var set))
                            //{
                            //    // OFF hết các bit đã ON trước đó
                            //    foreach (var bitregister in set)
                            //    {
                            //        LogErrorEvent(machineid, bitregister, false);
                            //    }
                            //    // dọn bộ nhớ
                            //    set.Clear();
                            //    _activeBits.Remove(key);
                            //}
                           // Console.WriteLine("Machine Line 550b LÀ " + machineid);
                            LogErrorEvent(machineid, register, false);

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in ServerManager_DataReceived: " + ex.Message);
            }
        }

        //        private void LogErrorEvent(string machineId, string errorCode, bool isOn)
        //        {
        //            using (var conn = new MySqlConnection(connectionString))
        //            {
        //                conn.Open();
        //                if (isOn)
        //                {
        //                    string sql = @"
        //INSERT INTO errorevent (MachineID, ErrorTypeID, StartTime)
        //SELECT @mid, et.ErrorTypeID, NOW()
        //FROM errortype et
        //WHERE et.MachineID = @mid AND et.ErrorCode = @ecode
        //LIMIT 1;";

        //                    using (var cmd = new MySqlCommand(sql, conn))
        //                    {
        //                        cmd.Parameters.AddWithValue("@mid", machineId);       // int
        //                        cmd.Parameters.AddWithValue("@ecode", errorCode);  // string, ví dụ "DM12345.00"

        //                        int affected = cmd.ExecuteNonQuery();
        //                        if (affected == 0)
        //                        {
        //                            // Không tìm thấy mapping trong errortype
        //                            // -> tuỳ bạn: log cảnh báo / tạo mapping / bỏ qua
        //                        }
        //                    }

        //                }
        //                else
        //                {
        //                    int errorTypeId = -1;
        //                    string selectSql = @"SELECT ErrorTypeID 
        //                     FROM errortype 
        //                     WHERE MachineID = @mid AND ErrorCode = @ecode 
        //                     LIMIT 1";

        //                    using (var selectCmd = new MySqlCommand(selectSql, conn))
        //                    {
        //                        selectCmd.Parameters.AddWithValue("@mid", machineId);
        //                        selectCmd.Parameters.AddWithValue("@ecode", errorCode);

        //                        var result = selectCmd.ExecuteScalar();
        //                        if (result != null)
        //                            errorTypeId = Convert.ToInt32(result);
        //                    }
        //                    if (errorTypeId != -1)
        //                    {
        //                        string updateSql = @"
        //        UPDATE errorevent 
        //        SET EndTime = NOW() 
        //        WHERE MachineID = @mid 
        //          AND ErrorTypeID = @etid
        //          AND EndTime IS NULL
        //        ORDER BY StartTime DESC 
        //        LIMIT 1";

        //                        using (var updateCmd = new MySqlCommand(updateSql, conn))
        //                        {
        //                            updateCmd.Parameters.AddWithValue("@mid", machineId);
        //                            updateCmd.Parameters.AddWithValue("@etid", errorTypeId);
        //                            int affected = updateCmd.ExecuteNonQuery();

        //                            if (affected == 0)
        //                            {
        //                                // Không tìm thấy event nào đang mở
        //                            }
        //                        }
        //                    }

        //                }
        //            }
        //        }
        private void LogErrorEvent(string machineId, string errorCode, bool isOn)
        {
            try 
            {
                using (var conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    if (isOn)
                    {
                        string sql = @"
INSERT INTO errorevent (MachineID, ErrorTypeID, StartTime)
SELECT @mid, et.ErrorTypeID, NOW()
FROM errortype et
WHERE et.MachineID = @mid AND et.ErrorCode = @ecode
LIMIT 1;";

                        using (var cmd = new MySqlCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("@mid", machineId);       // int
                            cmd.Parameters.AddWithValue("@ecode", errorCode);  // string, ví dụ "DM12345.00"

                            int affected = cmd.ExecuteNonQuery();
                            if (affected == 0)
                            {
                                // Không tìm thấy mapping trong errortype
                                // -> tuỳ bạn: log cảnh báo / tạo mapping / bỏ qua
                            }
                        }

                    }
                    else
                    {
                        bool isSingleBit = errorCode?.Contains('.') == true;

                        if (isSingleBit)
                        {
                            int errorTypeId = -1;
                            const string selectSql = @"
SELECT ErrorTypeID
FROM errortype
WHERE MachineID = @mid AND ErrorCode = @ecode
LIMIT 1";
                            using (var selectCmd = new MySqlCommand(selectSql, conn))
                            {
                                selectCmd.Parameters.AddWithValue("@mid", machineId);
                                selectCmd.Parameters.AddWithValue("@ecode", errorCode);
                                var result = selectCmd.ExecuteScalar();
                                if (result != null) errorTypeId = Convert.ToInt32(result);
                            }

                            if (errorTypeId != -1)
                            {
                                const string updateSql = @"
UPDATE errorevent
SET EndTime = NOW()
WHERE MachineID = @mid
  AND ErrorTypeID = @etid
  AND EndTime IS NULL
ORDER BY StartTime DESC
LIMIT 1;";
                                using (var updateCmd = new MySqlCommand(updateSql, conn))
                                {
                                    updateCmd.Parameters.AddWithValue("@mid", machineId);
                                    updateCmd.Parameters.AddWithValue("@etid", errorTypeId);
                                    updateCmd.ExecuteNonQuery();
                                }
                            }
                        }
                        else
                        {
                            // errorCode dạng "DM25044" → đóng đúng 1 event (mới nhất) trong DM25044.* hoặc DM25045.*
                            int baseDm = 0;
                            if (errorCode != null)
                            {
                                var dmPart = errorCode;
                                int.TryParse(dmPart, out baseDm);
                            }
                            string dm0Like = $"DM{baseDm}.%";
                            string dm1Like = $"DM{baseDm + 1}.%";

                            // 1) Tìm đúng 1 EventID đang mở thuộc nhóm đó (mới nhất)
                            const string pickOneSql = @"
SELECT ev.EventID
FROM errorevent ev
JOIN errortype et ON ev.ErrorTypeID = et.ErrorTypeID
WHERE ev.MachineID = @mid
  AND ev.EndTime IS NULL
  AND et.MachineID = @mid
  AND (et.ErrorCode LIKE @dm0 OR et.ErrorCode LIKE @dm1)
ORDER BY ev.StartTime DESC
LIMIT 1;";

                            object pickedIdObj = null;
                            using (var pickCmd = new MySqlCommand(pickOneSql, conn))
                            {
                                pickCmd.Parameters.AddWithValue("@mid", machineId);
                                pickCmd.Parameters.AddWithValue("@dm0", dm0Like);
                                pickCmd.Parameters.AddWithValue("@dm1", dm1Like);
                                pickedIdObj = pickCmd.ExecuteScalar();
                            }

                            // 2) Nếu có, đóng nó
                            if (pickedIdObj != null)
                            {
                                long eventId = Convert.ToInt64(pickedIdObj);
                                const string closeOneSql = @"UPDATE errorevent SET EndTime = NOW() WHERE EventID = @eid;";
                                using (var closeCmd = new MySqlCommand(closeOneSql, conn))
                                {
                                    closeCmd.Parameters.AddWithValue("@eid", eventId);
                                    closeCmd.ExecuteNonQuery();
                                }
                            }
                            // else: không có event nào đang mở trong nhóm này → bỏ qua
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in LogErrorEvent: " + ex.Message);
            }
            
        }
        List<string> ErrorON = new List<string>();
        private void CloseAllOpenAlarm(string machineId)
        {
            try
            {
                using (var conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    // 🔹 Lọc các event chưa đóng, chỉ lấy trong vòng 1 tháng gần đây
                    const string sql = @"
UPDATE errorevent
SET EndTime = NOW()
WHERE MachineID = @mid
  AND EndTime IS NULL
  AND StartTime >= DATE_SUB(NOW(), INTERVAL 1 MONTH);";

                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@mid", machineId);
                        int affected = cmd.ExecuteNonQuery();
                        Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] Closed {affected} open event(s) for machine {machineId}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in CloseAllOpenEvents: {ex.Message}");
            }
        }

        private void ServerManager_ClientDataReceived(string data)
        {
            try
            {
                //Console.WriteLine(obj);
              //  Console.WriteLine("Client: " + data);
                //DateTime today = DateTime.Today;
                DateTime today = calculate_Class.GetCurrentShiftDate();
                data = data.Replace("OK", "").Trim();
                if (data != null && data != "")
                {
                    string[] dataArray = data.Split(' ');
                    string check = keyenceCommand.DecodeRegisters(dataArray[0]);
                  //  Console.WriteLine("trang thai check :" + check);
                    //TH này để check Alarm, vì đọc 2 thanh ghi nên dataArray.Length == 2
                    if (dataArray.Length == 2)
                    {
                        List<string> registerValues = new List<string>();
                        registerValues = keyenceCommand.ConvertMultipleRegistersToBinary($"{data}");
                        string convertBit = registerValues[0] + registerValues[1];
                        
                        
                        registerValues.Clear();
                        for (int i = 0; i < convertBit.Length; i++)
                        {
                            registerValues.Add(convertBit.Substring(i, 1));
                        }
                        int counterbit = 0;
                        for (int i = 31; i >= 0; i--)
                        {
                            if (registerValues[i] == "1")
                            {
                                string machineID = MainMySql.GetMachineIDFromIdWithPLC(machineid);
                                int regis = Convert.ToInt32(register);
                                if (i < 6)
                                {
                                    bitregister = $"DM{regis}.{counterbit}";
                                }
                                else if (i >= 6 && i < 16)
                                {
                                    bitregister = $"DM{regis}.0{counterbit}";

                                }
                                else if (i >= 16 && i < 22)
                                {
                                    bitregister = $"DM{regis + 1}.{counterbit}";
                                }
                                else if (i >= 22 && i < 32)
                                {
                                    bitregister = $"DM{regis + 1}.0{counterbit}";
                                }
                                LogErrorEvent(machineID, bitregister, true);
                            }
                            counterbit++;
                            if (counterbit == 16)
                            {
                                counterbit = 0;
                            }
                        }

                    }
                    //TH này để check connection của các máy
                    else if(check == "CO")
                    {
                        data = data.Remove(0, 6);
                        List<string> result = data.Split(' ').ToList(); // data là chuỗi chứa 8 số decimal 16bit

                        // Convert từng decimal sang binary 16 bit
                        List<string> binaryList = result
                            .Select(d => Convert.ToString(int.Parse(d), 2).PadLeft(16, '0'))
                            .ToList();

                        // Các nhóm regis
                        int[] regisBases = { 2000, 2002, 2004, 2006 };

                        for (int block = 0; block < 4; block++)
                        {
                            int regis = regisBases[block];

                            // Mỗi block gồm 2 word (16 bit mỗi word)
                            for (int word = 0; word < 2; word++)
                            {
                                string bits = binaryList[block * 2 + word];

                                for (int bit = 0; bit < 16; bit++)
                                {
                                    string bitBlink = $"DM{regis + word}.{bit}";
                                    int bitValue = bits[15 - bit] == '1' ? 1 : 0; // đảo chiều nếu cần
                                    BlinkConnectionMachine(bitBlink, bitValue);
                                }
                            }
                        }
                    }
                    else if (check == "AL")
                    {
                        data = data.Remove(0, 6);
                        List<string> result = data.Split(' ').ToList();
                        for(int i=0; i< result.Count; i++)
                        {
                            if(result[i] == "00000")
                            {
                                int regis = 500 + i;
                                string machineID = MainMySql.GetMachineIDFromAlarmRegister($"DM{regis}");
                                CloseAllOpenAlarm(machineID);
                            }
                            else if(result[i] == "00001")
                            {
                                //Console.WriteLine("Không có Alarm May 550B");
                            }
                        }
                    }
                    //Đọc dữ liệu của các máy
                    else
                    {
                        //550B: May Cat Day
                        List<string> result = new List<string>();
                        int machine = Convert.ToInt32(dataArray[0]);
                        int status = Convert.ToInt32(dataArray[1]);
                        //BlinkConnectionMachine(machine, status);
                        for (int i = 0; i < dataArray.Length; i += 2)
                        {
                            if (i + 1 < dataArray.Length)
                                result.Add($"{dataArray[i]} {dataArray[i + 1]}");
                            else
                                result.Add(dataArray[i]); // Nếu lẻ thì thêm phần tử cuối cùng
                        }

                     //   Console.WriteLine("Machine:" + machine + ": " + data);
                        double PowerRun_time = keyenceCommand.ConvertToFloat(result[1]);
                        double Operation_time = keyenceCommand.ConvertToFloat(result[2]);
                        string SmallStop_time = keyenceCommand.ConvertToFloat(result[3]).ToString();
                        string Fault_time = keyenceCommand.ConvertToFloat(result[4]).ToString();
                        string Maintenance_time = keyenceCommand.ConvertToFloat(result[5]).ToString();
                        string Break_time = keyenceCommand.ConvertToFloat(result[6]).ToString();
                        string Eat_time = keyenceCommand.ConvertToFloat(result[7]).ToString();
                        string Waiting_time = keyenceCommand.ConvertToFloat(result[8]).ToString();
                        string CheckMachinery_time = keyenceCommand.ConvertToFloat(result[9]).ToString();
                        string ChangeProductCode_time = keyenceCommand.ConvertToFloat(result[10]).ToString();
                        string GlueCleaningPaper_time = keyenceCommand.ConvertToFloat(result[11]).ToString();
                        string MachineryEdit_time = keyenceCommand.ConvertToFloat(result[12]).ToString();
                        string Other_time = keyenceCommand.ConvertToFloat(result[13]).ToString();

                        int TotalProduct_Target = keyenceCommand.ConvertToInt(result[14]);
                        int TotalProduct_Actual = keyenceCommand.ConvertToInt(result[15]);
                        int TotalProduct_OK = keyenceCommand.ConvertToInt(result[16]);
                        int TotalProduct_NG = keyenceCommand.ConvertToInt(result[17]);

                        //string Activity_Ratio = keyenceCommand.ConvertToFloat(result[18]).ToString();

                        //string OK_Ratio = keyenceCommand.ConvertToFloat(result[19]).ToString();


                        //OK_Ratio_Double = TotalProduct_OK / (TotalProduct_OK + TotalProduct_NG) * 100;
                        OK_Ratio_Double = Calculate_Class.Calculate_OKRatio(TotalProduct_OK, TotalProduct_NG);
                        //ActivityRatio_Double = Calculate_Class.Calculate_ActivityRatio(Operation_time, machine, today);
                        ActivityRatio_Double = Calculate_Class.Calculate_ActivityRatioRealtime(Operation_time, machine, today);
                        Output_Ratio_Double = Calculate_Class.Calculate_OutputRatio(TotalProduct_OK, TotalProduct_NG, machine, today);
                        OEE_Ratio_Double = Calculate_Class.Calculate_OEERatio(ActivityRatio_Double, OK_Ratio_Double, Output_Ratio_Double);



                        string Output_Ratio = keyenceCommand.ConvertToFloat(result[20]).ToString();
                        string OEE_Ratio = keyenceCommand.ConvertToFloat(result[21]).ToString();
                        string OK_Ratio = OK_Ratio_Double.ToString();
                        string Activity_Ratio = ActivityRatio_Double.ToString();
                        Console.WriteLine("Time:" + machine + ": PowerRun: " + PowerRun_time + ", Operation: " + Operation_time + ", SmallStop: " + SmallStop_time + ", Fault: " + Fault_time + ", Break: " + Break_time + ", Maintenance " + Maintenance_time + ", Eat: " +
                            Eat_time + ", Waiting " + Waiting_time + ", CheckMachinery: " + CheckMachinery_time + ",ChangeProduct " + ChangeProductCode_time + ", Cleaning " + GlueCleaningPaper_time + ", MachineryEdit: " + MachineryEdit_time + ", Other: " + Other_time);
                        Console.WriteLine("Ratio:" + machine + ":" + OEE_Ratio_Double + " " + OK_Ratio_Double + " " + Output_Ratio_Double + " " + ActivityRatio_Double);
                        Console.WriteLine("TotalProduct: " + machine + ", Total: " + TotalProduct_Actual + ", OK: " + TotalProduct_OK + ", NG: " + TotalProduct_NG);
                        MainMySql.UpdateDayValue($"{machine}", today, PowerRun_time.ToString(), Operation_time.ToString(), SmallStop_time, Fault_time, Break_time, Maintenance_time, Eat_time, Waiting_time
                            , CheckMachinery_time, ChangeProductCode_time, GlueCleaningPaper_time, MachineryEdit_time, Other_time, OEE_Ratio, OK_Ratio, Output_Ratio, Activity_Ratio, "");
                        MainMySql.UpdateDayValue($"{machine}", today, PowerRun_time.ToString(), Operation_time.ToString(), SmallStop_time, Fault_time, Break_time, Maintenance_time, Eat_time, Waiting_time
                            , CheckMachinery_time, ChangeProductCode_time, GlueCleaningPaper_time, MachineryEdit_time, Other_time, OEE_Ratio_Double.ToString(), OK_Ratio_Double.ToString(), Output_Ratio_Double.ToString(), ActivityRatio_Double.ToString(), "");
                        MainMySql.UpsertProductionOutput(machine, today, TotalProduct_Target, TotalProduct_Actual, TotalProduct_OK, TotalProduct_NG);
                        if (!Directory.Exists(templatePath))
                            Directory.CreateDirectory(templatePath);
                        string logFile = Path.Combine(templatePath, $"log_{DateTime.Now:dd.MM.yyyy}.txt");
                        File.AppendAllText(logFile, $"{DateTime.Now:HH:mm:ss}: $\"{machine}\", {PowerRun_time.ToString()}, {Operation_time.ToString()}, {SmallStop_time}, {Fault_time}, {Break_time}, {Maintenance_time}, {Eat_time}, {Waiting_time}\r\n                            , {CheckMachinery_time}, {ChangeProductCode_time}, {GlueCleaningPaper_time}, {MachineryEdit_time}, {Other_time}, {OEE_Ratio_Double.ToString()}, {OK_Ratio_Double.ToString()}, {Output_Ratio_Double.ToString()}, {ActivityRatio_Double.ToString()}, {TotalProduct_Actual}, \"\"{Environment.NewLine}");
                    }
                }
            }
            catch(Exception ex)
            {
                Console.WriteLine("Error in ServerManager_ClientDataReceived: " + ex.Message);
            }
        }
        double Operation_time = 2;
        private void TestClientDataReceived()
        {
            int machine = 101;
            var today = calculate_Class.GetCurrentShiftDate();
            double PowerRun_time = 19;
            
            Operation_time += 0.002;
            string SmallStop_time = "0.02111111";
            string Fault_time = "0.3016667";
            string Maintenance_time = "0";
            string Break_time = "0";
            string Eat_time = "0";
            string Waiting_time = "0";
            string CheckMachinery_time = "0";
            string ChangeProductCode_time = "0";
            string GlueCleaningPaper_time = "0";
            string MachineryEdit_time = "0";
            string Other_time = "0.1016667";

            int TotalProduct_Target = 100;
            int TotalProduct_Actual = 99;
            int TotalProduct_OK = 99;
            int TotalProduct_NG = 0;


            //OK_Ratio_Double = TotalProduct_OK / (TotalProduct_OK + TotalProduct_NG) * 100;
            OK_Ratio_Double = Calculate_Class.Calculate_OKRatio(TotalProduct_OK, TotalProduct_NG);
            //ActivityRatio_Double = Calculate_Class.Calculate_ActivityRatio(Operation_time, machine, today);
            ActivityRatio_Double = Calculate_Class.Calculate_ActivityRatioRealtime(Operation_time, machine, today);
            Output_Ratio_Double = Calculate_Class.Calculate_OutputRatio(TotalProduct_OK, TotalProduct_NG, machine, today);
            OEE_Ratio_Double = Calculate_Class.Calculate_OEERatio(ActivityRatio_Double, OK_Ratio_Double, Output_Ratio_Double);



            string Output_Ratio = "72.2";
            string OEE_Ratio = "49.98";
            string OK_Ratio = OK_Ratio_Double.ToString();
            string Activity_Ratio = ActivityRatio_Double.ToString();
            Console.WriteLine("Time:" + machine + ": PowerRun: " + PowerRun_time + ", Operation: " + Operation_time + ", SmallStop: " + SmallStop_time + ", Fault: " + Fault_time + ", Break: " + Break_time + ", Maintenance " + Maintenance_time + ", Eat: " +
                Eat_time + ", Waiting " + Waiting_time + ", CheckMachinery: " + CheckMachinery_time + ",ChangeProduct " + ChangeProductCode_time + ", Cleaning " + GlueCleaningPaper_time + ", MachineryEdit: " + MachineryEdit_time + ", Other: " + Other_time);
            Console.WriteLine("Ratio:" + machine + ":" + OEE_Ratio_Double + " " + OK_Ratio_Double + " " + Output_Ratio_Double + " " + ActivityRatio_Double);
            Console.WriteLine("TotalProduct: " + machine + ", Total: " + TotalProduct_Actual + ", OK: " + TotalProduct_OK + ", NG: " + TotalProduct_NG);
            MainMySql.UpdateDayValue($"{machine}", today, PowerRun_time.ToString(), Operation_time.ToString(), SmallStop_time, Fault_time, Break_time, Maintenance_time, Eat_time, Waiting_time
                , CheckMachinery_time, ChangeProductCode_time, GlueCleaningPaper_time, MachineryEdit_time, Other_time, OEE_Ratio, OK_Ratio, Output_Ratio, Activity_Ratio, "");
            MainMySql.UpdateDayValue($"{machine}", today, PowerRun_time.ToString(), Operation_time.ToString(), SmallStop_time, Fault_time, Break_time, Maintenance_time, Eat_time, Waiting_time
                , CheckMachinery_time, ChangeProductCode_time, GlueCleaningPaper_time, MachineryEdit_time, Other_time, OEE_Ratio_Double.ToString(), OK_Ratio_Double.ToString(), Output_Ratio_Double.ToString(), ActivityRatio_Double.ToString(), "");
            MainMySql.UpsertProductionOutput(machine, today, TotalProduct_Target, TotalProduct_Actual, TotalProduct_OK, TotalProduct_NG);
        }

        double OK_Ratio_Double = 0, OEE_Ratio_Double = 0, Output_Ratio_Double = 0, ActivityRatio_Double = 0;
        bool blinkConnecttion = false;
        private void Send1ConnectionPLC()
        {
            blinkConnecttion = true;
            //ServerManager.SendMessageToAll("1");
            ServerManager.SendCommand(keyenceCommand.WriteDataOne("W", "00001", ".U", "00000"));
        }
        private void Send0ConnectionPLC()
        {
            blinkConnecttion = false;
            //ServerManager.SendMessageToAll("0");
            ServerManager.SendCommand(keyenceCommand.WriteDataOne("W", "00001", ".U", "00001"));
        }
        // Khởi tạo 1 lần trong class
        private readonly Dictionary<string, Action<Color>> _bitToAction = new Dictionary<string, Action<Color>>();
        private void BlinkConnectionMachine(string bit, int status)
        {
            Color color = status == 0 ? Colors.Red : Colors.Green;

            if (_bitToAction.TryGetValue(bit, out var action))
            {
                action(color);
            }
        }
        //private void BlinkConnectionMachine(string bit, int status)
        //{
        //    if (status == 0)
        //    {
        //        Color colors = Colors.Red;
        //        switch (bit)
        //        {
        //            //960B
        //            case "DM2000.0":
        //                Light_960BMayCatDay = colors;
        //                break;
        //            case "DM2000.1":
        //                Light_960BMayLotVo = colors;
        //                break;
        //            case "DM2000.2":
        //                Light_960BMayChonTuyp = colors;
        //                break;
        //            case "DM2000.3":
        //                Light_960BMayCoOng = colors;
        //                break;
        //            case "DM2000.4":
        //                Light_960BMayLamSach = colors;
        //                break;
        //            case "DM2000.5":
        //                Light_960BMayBoiKeo = colors;
        //                break;
        //            case "DM2000.6":
        //                Light_960BMayGanGioang = colors;
        //                break;
        //            case "DM2000.7":
        //                Light_960BMayKTDoKhi1 = colors;
        //                break;
        //            case "DM2000.8":
        //                Light_960BMayKTDoKhi2 = colors;
        //                break;
        //            case "DM2000.9":
        //                Light_960BMayKTDien = colors;
        //                break;
        //            case "DM2000.10":
        //                Light_960BMayKTAssy = colors;
        //                Light_960BMayKhacLazer = colors;
        //                break;
        //        }
        //    }
        //    else if (status == 1)
        //    {
        //        Color colors = Colors.Green;
        //        switch (bit)
        //        {
        //            //960B
        //            case "DM2000.0":
        //                Light_960BMayCatDay = colors;
        //                break;
        //            case "DM2000.1":
        //                Light_960BMayLotVo = colors;
        //                break;
        //            case "DM2000.2":
        //                Light_960BMayChonTuyp = colors;
        //                break;
        //            case "DM2000.3":
        //                Light_960BMayCoOng = colors;
        //                break;
        //            case "DM2000.4":
        //                Light_960BMayLamSach = colors;
        //                break;
        //            case "DM2000.5":
        //                Light_960BMayBoiKeo = colors;
        //                break;
        //            case "DM2000.6":
        //                Light_960BMayGanGioang = colors;
        //                break;
        //            case "DM2000.7":
        //                Light_960BMayKTDoKhi1 = colors;
        //                break;
        //            case "DM2000.8":
        //                Light_960BMayKTDoKhi2 = colors;
        //                break;
        //            case "DM2000.9":
        //                Light_960BMayKTDien = colors;
        //                break;
        //            case "DM2000.10":
        //                Light_960BMayKTAssy = colors;
        //                Light_960BMayKhacLazer = colors;
        //                break;
        //        }
        //    }
        //}
        private void ReadDataPLC()
        {
            try
            {
                //counterData = 49;
                //Doc du lieu tu PLC cho ca 74 machine
                //for (int i = 24; i < 110; i++)
                //{

                //    if (counterData == i)
                //    {
                //        int register = 15200 + (200 * i);
                //        //Ghi machineID vao PLC


                //        //Doc du lieu tu PLC
                //        ServerManager.SendCommand(keyenceCommand.ReadDeviceDataSpecial("DM", $"{register}", ".U", 45));
                //        if (counterData == 109)
                //        {
                //            counterData = 24;
                //            //ServerManager.SendCommand(keyenceCommand.ReadDeviceDataSpecial("DM", $"{register}", ".U", 45));
                //            Console.WriteLine("END Cycle");
                //            StartUpDayValue();
                //            return;
                //        }
                //    }
                //}
                for (int i = 0; i < 111; i++)
                {

                    if (counterData == i)
                    {
                        int register = 15000 + (200 * i);
                        //Ghi machineID vao PLC


                        //Doc du lieu tu PLC
                        ServerManager.SendCommand(keyenceCommand.ReadDeviceDataSpecial("DM", $"{register}", ".U", 45));
                        if (counterData == 110)
                        {
                            counterData = 0;
                            //ServerManager.SendCommand(keyenceCommand.ReadDeviceDataSpecial("DM", $"{register}", ".U", 45));
                            Console.WriteLine("END Cycle");
                            StartUpDayValue();
                            return;
                        }
                    }
                }
                counterData++;
                //ServerManager.SendCommand(keyenceCommand.ReadDeviceDataSpecial("DM", $"25842", ".U", 45));
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in ReadDataPLC: " + ex.Message);
            }
        }
        void SetupTimerCheckConnection()
        {
            timerBlink = new Timer(1000);
            timerBlink.Elapsed += TimerBlink_Elapsed;
            timerBlink.AutoReset = true;
            timerBlink.Start();
        }
        void SetupTimerTest()
        {
            timerBlink = new System.Timers.Timer(10000);
            timerBlink.Elapsed += (s, e) =>
            {
                TestClientDataReceived();
            };
            timerBlink.AutoReset = true;
            timerBlink.Start();
        }


        private void TimerBlink_Elapsed(object sender, ElapsedEventArgs e)
        {
            try
            {
                if (blinkConnecttion)
                {
                    Send0ConnectionPLC();
                }
                else
                {
                    Send1ConnectionPLC();
                }
                ServerManager.SendCommand(keyenceCommand.ReadDeviceDataSpecial("DM", $"1999", ".U", 9));
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in TimerBlink_Elapsed: " + ex.Message);
            }
            //Send1ConnectionPLC();
        }
        void SetupTimerCheckAlarm()
        {
            timerAlarm = new Timer(10000);
            timerAlarm.Elapsed += TimerAlarm_Elapsed; ;
            timerAlarm.AutoReset = true;
            timerAlarm.Start();
        }

        private void TimerAlarm_Elapsed(object sender, ElapsedEventArgs e)
        {
            ServerManager.SendCommand(keyenceCommand.ReadDeviceDataSpecial("DM", $"499", ".U", 105));
        }
        public void CheckOffAlarm()
        {
            LogErrorEvent(machineid, register, false);
        }
        void StartHostLinkKeyence()
        {
             string ip = "10.73.132.88";
         //  string ip = "192.168.10.106";
          //  string ip = "172.17.109.101";
            int port = 8501;
            ServerManager.ClientConnect(ip, port);
        }

        void SetupTimerReadData()
        {
            timerData = new Timer(200);
            timerData.Elapsed += TimerData_Elapsed;
            timerData.AutoReset = true;
            timerData.Start();
        }

        private void TimerData_Elapsed(object sender, ElapsedEventArgs e)
        {
            ReadDataPLC();
        }
        // chống spam điều hướng
        private bool _isNavigating;

        // yield một nhịp để WPF kịp render UI (LoadingControl)
        private static Task YieldToRenderAsync()
        {
            return Application.Current.Dispatcher
                .InvokeAsync(() => { }, DispatcherPriority.Render).Task;
        }

        // Điều hướng KHÔNG CACHE cho màn nặng
        private async Task SwapViewNoCacheAsync(Func<UserControl> factory)
        {
            if (_isNavigating) return;
            _isNavigating = true;
            try
            {
                // 1) Cho hiện màn Loading
                //CurrentView = new SDVN.Controls.LoadingControl();
                await Task.Yield();            // nhường nhịp UI
                await YieldToRenderAsync();    // ép UI vẽ Loading ngay
                // 2) Tạo màn nặng (UI element phải tạo trên UI thread)
                var view = factory();

                // 3) Hiển thị
                CurrentView = view;
            }
            finally
            {
                _isNavigating = false;
            }
        }


        #region Mysql Function
        public void StartUpDayValue()
        {
            try
            {
                DateTime today = DateTime.Today;
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    // 1. Lấy danh sách 74 machine_id từ bảng Machine
                    List<int> machineIds = new List<int>();
                    string getMachinesQuery = "SELECT MachineID FROM machine";
                    using (MySqlCommand getMachinesCmd = new MySqlCommand(getMachinesQuery, conn))
                    using (MySqlDataReader reader = getMachinesCmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            machineIds.Add(reader.GetInt32(0));
                        }
                    }
                    // 2. For each machine, check and insert/update as needed
                    foreach (int machineId in machineIds)
                    {
                        string checkQuery = "SELECT COUNT(*) FROM dayvalues WHERE Days = @date AND MachineId = @machine_id";
                        using (MySqlCommand checkCmd = new MySqlCommand(checkQuery, conn))
                        {
                            checkCmd.Parameters.AddWithValue("@date", today);
                            checkCmd.Parameters.AddWithValue("@machine_id", machineId);

                            int count = Convert.ToInt32(checkCmd.ExecuteScalar());
                            if (count == 0)
                            {
                                // No row exists, insert new row with default values (không còn các trường StartTime/EndTime)
                                string insertQuery = "INSERT INTO dayvalues (Days, MachineId, PowerRun, Operation, SmallStop, Fault, Break, Maintenance, Eat, Waiting, CheckMachinery, ChangeProductCode, Glue_CleaningPaper,MachineryEdit, Others, TargetDayHours, OEERatio, OKProductRatio, OutputRatio, ActivityRatio) " +
                                    "VALUES (@date, @machine_id, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 24, 0, 0, 0, 0)";
                                using (MySqlCommand insertCmd = new MySqlCommand(insertQuery, conn))
                                {
                                    insertCmd.Parameters.AddWithValue("@date", today);
                                    insertCmd.Parameters.AddWithValue("@machine_id", machineId);
                                    insertCmd.ExecuteNonQuery();
                                }
                            }
                            // Nếu đã tồn tại thì không cần update gì nữa vì không còn các trường thời gian
                        }
                        MainMySql.InsertStartupPlan(machineId);
                    }
                    Console.WriteLine("Đã khởi tạo dữ liệu daily_data cho tất cả máy trong ngày hôm nay.");
                }
            }
            catch(Exception ex)
            {
                Console.WriteLine("Error in StartUpDayValue: " + ex.Message);
            }
        }
        public void StartUpDayValueManual()
        {
            try
            {
                DateTime today = DateTime.Today.AddDays(-1);
                //DateTime now = DateTime.Now;
                //DateTime currentShiftDate = (now.TimeOfDay >= new TimeSpan(5, 55, 0)) ? now.Date : now.Date.AddDays(-1);
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    // 1. Lấy danh sách 74 machine_id từ bảng Machine
                    List<int> machineIds = new List<int>();
                    string getMachinesQuery = "SELECT MachineID FROM machine";
                    using (MySqlCommand getMachinesCmd = new MySqlCommand(getMachinesQuery, conn))
                    using (MySqlDataReader reader = getMachinesCmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            machineIds.Add(reader.GetInt32(0));
                        }
                    }
                    // 2. For each machine, check and insert/update as needed
                    foreach (int machineId in machineIds)
                    {
                        string checkQuery = "SELECT COUNT(*) FROM dayvalues WHERE Days = @date AND MachineId = @machine_id";
                        using (MySqlCommand checkCmd = new MySqlCommand(checkQuery, conn))
                        {
                            checkCmd.Parameters.AddWithValue("@date", today);
                            checkCmd.Parameters.AddWithValue("@machine_id", machineId);

                            int count = Convert.ToInt32(checkCmd.ExecuteScalar());
                            if (count == 0)
                            {
                                // No row exists, insert new row with default values (không còn các trường StartTime/EndTime)
                                string insertQuery = "INSERT INTO dayvalues (Days, MachineId, PowerRun, Operation, SmallStop, Fault, Break, Maintenance, Eat, Waiting, CheckMachinery, ChangeProductCode, Glue_CleaningPaper,MachineryEdit, Others, TargetDayHours, OEERatio, OKProductRatio, OutputRatio, ActivityRatio) " +
                                    "VALUES (@date, @machine_id, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 24, 0, 0, 0, 0)";
                                using (MySqlCommand insertCmd = new MySqlCommand(insertQuery, conn))
                                {
                                    insertCmd.Parameters.AddWithValue("@date", today);
                                    insertCmd.Parameters.AddWithValue("@machine_id", machineId);
                                    insertCmd.ExecuteNonQuery();
                                }
                            }
                            // Nếu đã tồn tại thì không cần update gì nữa vì không còn các trường thời gian
                        }
                        MainMySql.InsertStartupPlan(machineId);
                    }
                    Console.WriteLine("Đã khởi tạo dữ liệu daily_data cho tất cả máy trong ngày hôm nay.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in StartUpDayValue: " + ex.Message);
            }
        }
        private Timer timerDayCheck;
        private DateTime lastCheckedDate = DateTime.Today;

        private void SetupTimerDayCheck()
        {
            timerDayCheck = new Timer(60000); // Kiểm tra mỗi 60 giây
            timerDayCheck.Elapsed += TimerDayCheck_Elapsed;
            timerDayCheck.AutoReset = true;
            timerDayCheck.Start();
        }

        private void TimerDayCheck_Elapsed(object sender, ElapsedEventArgs e)
        {
            try
            {
                //DateTime currentDate = DateTime.Today;
                //if (currentDate > lastCheckedDate)
                //{
                //    lastCheckedDate = currentDate;
                //    StartUpDayValue();
                //    //ServerManager.SendCommand(keyenceCommand.WriteDataOne("DM", "6000", ".U", "00001")); // Reset PLC signal for new day
                //}
                DateTime now = DateTime.Now;
                DateTime currentShiftDate = (now.TimeOfDay >= new TimeSpan(5, 58, 0)) ? now.Date : now.Date.AddDays(-1);

                if (currentShiftDate > lastCheckedDate)
                {
                    lastCheckedDate = currentShiftDate;
                    StartUpDayValue();
                    if (!Directory.Exists(templatePath))
                        Directory.CreateDirectory(templatePath);
                    string logFile = Path.Combine(templatePath, $"log_{DateTime.Now:dd.MM.yyyy}.txt");
                    File.AppendAllText(logFile, $"{DateTime.Now:HH:mm:ss}: Update New Day - {DateTime.Now:dd.MM.yyyy} {Environment.NewLine}");
                    // Reset PLC signal nếu cần
                    //ServerManager.SendCommand(keyenceCommand.WriteDataOne("DM", "6000", ".U", "00001"));
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in TimerDayCheck_Elapsed: " + ex.Message);
            }
        }
        public void StartUpProduction_Output()
        {
            try
            {
                DateTime today = DateTime.Today;
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    // Lấy danh sách machineid
                    List<int> machineIds = new List<int>();
                    string getMachinesQuery = "SELECT MachineID FROM machine";
                    using (MySqlCommand getMachinesCmd = new MySqlCommand(getMachinesQuery, conn))
                    using (MySqlDataReader reader = getMachinesCmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            machineIds.Add(reader.GetInt32(0));
                        }
                    }

                    // Với mỗi machineid, kiểm tra và insert nếu chưa có
                    foreach (int machineId in machineIds)
                    {
                        string checkQuery = "SELECT COUNT(*) FROM production_output WHERE days = @date AND machineid = @machineid";
                        using (MySqlCommand checkCmd = new MySqlCommand(checkQuery, conn))
                        {
                            checkCmd.Parameters.AddWithValue("@date", today);
                            checkCmd.Parameters.AddWithValue("@machineid", machineId);
                            int count = Convert.ToInt32(checkCmd.ExecuteScalar());
                            if (count == 0)
                            {
                                string insertQuery = @"INSERT INTO production_output 
                        (machineid, days, totalproduct_target, totalproduct_actual, totalproduct_ng, product_shift1_target, product_shift1_actual, product_shift1_ng, product_shift2_target, product_shift2_actual, product_shift2_ng, product_shift3_target, product_shift3_actual, product_shift3_ng)
                        VALUES (@machineid, @date, 0,0,0,0,0,0,0,0,0,0,0,0)";
                                using (MySqlCommand insertCmd = new MySqlCommand(insertQuery, conn))
                                {
                                    insertCmd.Parameters.AddWithValue("@machineid", machineId);
                                    insertCmd.Parameters.AddWithValue("@date", today);
                                    insertCmd.ExecuteNonQuery();
                                }
                            }
                        }
                    }
                }
            }
            catch(Exception ex)
            {
                Console.WriteLine("Error in StartUpProduction_Output: " + ex.Message);
            }
        }

        #endregion

        #region Events
        private void OnMouseEnter(string text, object target)
        {
            // Logic khi MouseEnter
            if(target is UIElement targetbutton)
            {
                CurrentPlacementTarget = targetbutton;
                PopupText = text;
                IsPopupOpen = true;
            }
            
        }

        private void OnMouseLeave()
        {
            // Logic khi MouseLeave
            IsPopupOpen = false;
            Off550BSubNav();
            Off960BSubNav();
            Off400BSubNav();
            OffSTLSubNav();
            OffTroubleSubNav();
            OffPlanSubNav();
        }
        private void Off550BSubNav()
        {
            SubLine550BNavBarWidth = 0;
        }
        private void On550BSubNav()
        {
            SubLine550BNavBarWidth = 200;
        }
        private void Off960BSubNav()
        {
            SubLine960BNavBarWidth = 0;
        }
        private void On960BSubNav()
        {
            SubLine960BNavBarWidth = 200;
        }
        private void Off400BSubNav()
        {
            SubLine400BNavBarWidth = 0;
        }
        private void On400BSubNav()
        {
            SubLine400BNavBarWidth = 200;
        }
        private void OffSTLSubNav()
        {
            SubLineSTLNavBarWidth = 0;
        }
        private void OnSTLSubNav()
        {
            SubLineSTLNavBarWidth = 200;
        }
        private void OnTroubleSubNav()
        {
            SubTroubleNavBarWidth = 200;
        }
        private void OffTroubleSubNav()
        {
            SubTroubleNavBarWidth = 0;
        }
        private void OffPlanSubNav()
        {
            SubPlanNavBarWidth = 0;
        }
        private void OnPlanSubNav()
        {
            SubPlanNavBarWidth = 200;
        }
        #endregion

        #region commands
        private UserControl _currentView;
        public UserControl CurrentView
        {
            get => _currentView;
            set {
                if (!object.ReferenceEquals(_currentView, value))
                {
                    // ❶ TẮT màn cũ (dừng timer trong View & DataContext)
                    if (_currentView != null)
                        ViewCache.BestEffortDeactivate(_currentView);

                    _currentView = value;
                    OnPropertyChanged("CurrentView");
                }
            }
        }
        public ICommand HomeWindowCommand { get; set; }
        public ICommand SettingWindowCommand { get; set; }
        public ICommand LoadedWindowCommand { get; set; }
        public ICommand Line550BWindowCommand { get; set; }
        public ICommand Line960BWindowCommand { get; set; }
        public ICommand Line400BWindowCommand { get; set; }
        public ICommand LineSTLWindowCommand { get; set; }
        public ICommand MouseEnterHomeCommand { get; set; }
        public ICommand MouseEnterLine550BCommand { get; set; }
        public ICommand MouseEnterLine960BCommand { get; set; }
        public ICommand MouseEnterLine400BCommand { get; set; }
        public ICommand MouseEnterLineSTLCommand { get; set; }
        public ICommand MouseEnterDailyCommand { get; set; }
        public ICommand MouseEnterTroubleCommand { get; set; }
        public ICommand MouseEnterSettingCommand { get; set; }
        public ICommand MouseLeaveCommand { get; set; }
        public ICommand ShowSubNavBarCommand { get; set; }
        public ICommand HideSubNavBarCommand { get; set; }
        public ICommand ShowSubLine960BNavBarCommand { get; set; }
        public ICommand HideSubLine960BNavBarCommand { get; set; }
        public ICommand ShowSubLine400BNavBarCommand { get; set; }
        public ICommand HideSubLine400BNavBarCommand { get; set; }
        public ICommand ShowSubLineSTLNavBarCommand { get; set; }
        public ICommand HideSubLineSTLNavBarCommand { get; set; }
        public ICommand ShowSubTroubleNavBarCommand { get; set; }
        public ICommand HideSubTroubleNavBarCommand { get; set; }
        public ICommand PlanWindowCommand { get; set; }
        public ICommand MouseEnterPlanCommand { get; set; }
        public ICommand ShowSubPlanNavBarCommand { get; set; }
        public ICommand HideSubPlanNavBarCommand { get; set; }

        #region Line 550B
        public IAsyncRelayCommand AsyncLine550BWindowCommand { get; set; }
        public IAsyncRelayCommand AsyncbtnMayCatDay_550BCommand { get; set; }
        public IAsyncRelayCommand AsyncbtnMayBaoEpINV1_550BCommand { get; set; }
        public IAsyncRelayCommand AsyncbtnMayBaoEpINV2_550BCommand { get; set; }
        public IAsyncRelayCommand AsyncbtnMayBaoEpMG1_550BCommand { get; set; }
        public IAsyncRelayCommand AsyncbtnMayBaoEpMG2_550BCommand { get; set; }
        public IAsyncRelayCommand AsyncbtnMayLuonOng1_550BCommand { get; set; }
        public IAsyncRelayCommand AsyncbtnMayLuonOng2_550BCommand { get; set; }
        public IAsyncRelayCommand AsyncbtnMayChonTuyp1_550BCommand { get; set; }
        public IAsyncRelayCommand AsyncbtnMayChonTuyp2_550BCommand { get; set; }
        public IAsyncRelayCommand AsyncbtnMayCoOng1_550BCommand { get; set; }
        public IAsyncRelayCommand AsyncbtnMayCoOng2_550BCommand { get; set; }
        public IAsyncRelayCommand AsyncbtnMayBoiKeo1_550BCommand { get; set; }
        public IAsyncRelayCommand AsyncbtnMayBoiKeo2_550BCommand { get; set; }
        public IAsyncRelayCommand AsyncbtnMayCatLuoi_550BCommand { get; set; }
        public IAsyncRelayCommand AsyncbtnDapBRK_550BCommand { get; set; }
        public IAsyncRelayCommand AsyncbtnMaySietOc_550BCommand { get; set; }
        public IAsyncRelayCommand AsyncbtnMayGanGioang_550BCommand { get; set; }
        public IAsyncRelayCommand AsyncbtnMayKTAuto_550BCommand { get; set; }
        public ICommand btnMayCatDay_550BCommand { get; set; }
        public ICommand btnMayBaoEpINV1_550BCommand { get; set; }
        public ICommand btnMayBaoEpINV2_550BCommand { get; set; }
        public ICommand btnMayBaoEpMG1_550BCommand { get; set; }
        public ICommand btnMayBaoEpMG2_550BCommand { get; set; }
        public ICommand btnMayChonTuyp1_550BCommand { get; set; }
        public ICommand btnMayChonTuyp2_550BCommand { get; set; }
        public ICommand btnMayCoOng1_550BCommand { get; set; }
        public ICommand btnMayCoOng2_550BCommand { get; set; }
        public ICommand btnMayBoiKeo1_550BCommand { get; set; }
        public ICommand btnMayBoiKeo2_550BCommand { get; set; }
        public ICommand btnMayCatLuoi_550BCommand { get; set; }
        public ICommand btnDapBRK_550BCommand { get; set; }
        public ICommand btnMaySietOc_550BCommand { get; set; }
        public ICommand btnMayGanGioang_550BCommand { get; set; }
        public ICommand btnMayKTAuto_550BCommand { get; set; }
        #endregion

        #region Line 960B
        public IAsyncRelayCommand AsyncLine960BWindowCommand { get; set; }
        public IAsyncRelayCommand AsyncbtnMayCatDay_960BCommand { get; set; }
        public IAsyncRelayCommand AsyncbtnMayBaoEpINV1_960BCommand { get; set; }
        public IAsyncRelayCommand AsyncbtnMayBaoEpINV2_960BCommand { get; set; }
        public IAsyncRelayCommand AsyncbtnMayBaoEpMG1_960BCommand { get; set; }
        public IAsyncRelayCommand AsyncbtnMayBaoEpMG2_960BCommand { get; set; }
        public IAsyncRelayCommand AsyncbtnMayChonTuyp1_960BCommand { get; set; }
        public IAsyncRelayCommand AsyncbtnMayChonTuyp2_960BCommand { get; set; }
        public IAsyncRelayCommand AsyncbtnMayCoOng1_960BCommand { get; set; }
        public IAsyncRelayCommand AsyncbtnMayCoOng2_960BCommand { get; set; }
        public IAsyncRelayCommand AsyncbtnMayBoiKeo1_960BCommand { get; set; }
        public IAsyncRelayCommand AsyncbtnMayBoiKeo2_960BCommand { get; set; }
        public IAsyncRelayCommand AsyncbtnMayCatLuoi_960BCommand { get; set; }
        public IAsyncRelayCommand AsyncbtnDapBRK_960BCommand { get; set; }
        public IAsyncRelayCommand AsyncbtnMaySietOc_960BCommand { get; set; }
        public IAsyncRelayCommand AsyncbtnMayGanGioang_960BCommand { get; set; }
        public IAsyncRelayCommand AsyncbtnMayKTAuto_960BCommand { get; set; }
        public IAsyncRelayCommand AsyncbtnMayLotVo_960BCommand { get; set; }
        public IAsyncRelayCommand AsyncbtnMayLamSach_960BCommand { get; set; }
        #endregion

        #region Line 400B
        public IAsyncRelayCommand AsyncLine400BWindowCommand { get; set; }
        public IAsyncRelayCommand AsyncbtnMayCatDay_400BCommand { get; set; }
        public IAsyncRelayCommand AsyncbtnMayBaoEpINV1_400BCommand { get; set; }
        public IAsyncRelayCommand AsyncbtnMayBaoEpINV2_400BCommand { get; set; }
        public IAsyncRelayCommand AsyncbtnMayBaoEpMG1_400BCommand { get; set; }
        public IAsyncRelayCommand AsyncbtnMayBaoEpMG2_400BCommand { get; set; }
        public IAsyncRelayCommand AsyncbtnMayChonTuyp1_400BCommand { get; set; }
        public IAsyncRelayCommand AsyncbtnMayChonTuyp2_400BCommand { get; set; }
        public IAsyncRelayCommand AsyncbtnMayCoOng1_400BCommand { get; set; }
        public IAsyncRelayCommand AsyncbtnMayCoOng2_400BCommand { get; set; }
        public IAsyncRelayCommand AsyncbtnMayBoiKeo1_400BCommand { get; set; }
        public IAsyncRelayCommand AsyncbtnMayBoiKeo2_400BCommand { get; set; }
        public IAsyncRelayCommand AsyncbtnMayCatLuoi_400BCommand { get; set; }
        public IAsyncRelayCommand AsyncbtnDapBRK_400BCommand { get; set; }
        public IAsyncRelayCommand AsyncbtnMaySietOc_400BCommand { get; set; }
        public IAsyncRelayCommand AsyncbtnMayGanGioang_400BCommand { get; set; }
        public IAsyncRelayCommand AsyncbtnMayKTDoKhi1_400BCommand { get; set; }
        public IAsyncRelayCommand AsyncbtnMayKTAuto_400BCommand { get; set; }
        public IAsyncRelayCommand AsyncbtnMayLuonOng1_400BCommand { get; set; }
        public IAsyncRelayCommand AsyncbtnMayLuonOng2_400BCommand { get; set; }
        public ICommand btnMayCatDay_400BCommand { get; set; }
        public ICommand btnMayBaoEpINV1_400BCommand { get; set; }
        public ICommand btnMayBaoEpINV2_400BCommand { get; set; }
        public ICommand btnMayBaoEpMG1_400BCommand { get; set; }
        public ICommand btnMayBaoEpMG2_400BCommand { get; set; }
        public ICommand btnMayChonTuyp1_400BCommand { get; set; }
        public ICommand btnMayChonTuyp2_400BCommand { get; set; }
        public ICommand btnMayCoOng1_400BCommand { get; set; }
        public ICommand btnMayCoOng2_400BCommand { get; set; }
        public ICommand btnMayBoiKeo1_400BCommand { get; set; }
        public ICommand btnMayBoiKeo2_400BCommand { get; set; }
        public ICommand btnMayCatLuoi_400BCommand { get; set; }
        public ICommand btnDapBRK_400BCommand { get; set; }
        public ICommand btnMaySietOc_400BCommand { get; set; }
        public ICommand btnMayGanGioang_400BCommand { get; set; }
        public ICommand btnMayKTDoKhi1_400BCommand { get; set; }
        public ICommand btnMayKTAuto_400BCommand { get; set; }
        public ICommand btnMayLuonOng1_400BCommand { get; set; }
        public ICommand btnMayLuonOng2_400BCommand { get; set; }

        #endregion

        #region LineSTL
        public IAsyncRelayCommand AsyncLineSTLWindowCommand { get; set; }
        public IAsyncRelayCommand AsyncbtnMayCatDay_STLCommand { get; set; }
        public IAsyncRelayCommand AsyncbtnMayLuonOng1_STLCommand { get; set; }
        public IAsyncRelayCommand AsyncbtnMayLuonOng2_STLCommand { get; set; }
        public IAsyncRelayCommand AsyncbtnMayInLazer_STLCommand { get; set; }
        public IAsyncRelayCommand AsyncbtnMayBaoEpINV2_STLCommand { get; set; }
        public IAsyncRelayCommand AsyncbtnMayBaoEpMG1_STLCommand { get; set; }
        public IAsyncRelayCommand AsyncbtnMayBaoEpMG2_STLCommand { get; set; }
        public IAsyncRelayCommand AsyncbtnMayChonTuyp1_STLCommand { get; set; }
        public IAsyncRelayCommand AsyncbtnMayChonTuyp2_STLCommand { get; set; }
        public IAsyncRelayCommand AsyncbtnMayCoOng1_STLCommand { get; set; }
        public IAsyncRelayCommand AsyncbtnMayCoOng2_STLCommand { get; set; }
        public IAsyncRelayCommand AsyncbtnMayBoiKeo1_STLCommand { get; set; }
        public IAsyncRelayCommand AsyncbtnMayBoiKeo2_STLCommand { get; set; }
        public IAsyncRelayCommand AsyncbtnMayCatLuoi_STLCommand { get; set; }
        public IAsyncRelayCommand AsyncbtnDapBRK_STLCommand { get; set; }
        public IAsyncRelayCommand AsyncbtnMaySietOc_STLCommand { get; set; }
        public IAsyncRelayCommand AsyncbtnMayGanGioang_STLCommand { get; set; }
        public IAsyncRelayCommand AsyncbtnMayKTDoKhi1_STLCommand { get; set; }
        public IAsyncRelayCommand AsyncbtnMayKTDoKhi2_STLCommand { get; set; }
        public IAsyncRelayCommand AsyncbtnMayKTDien_STLCommand { get; set; }
        public IAsyncRelayCommand AsyncbtnMayKTAuto_STLCommand { get; set; }
        public ICommand btnMayCatDay_STLCommand { get; set; }
        public ICommand btnMayLuonOng1_STLCommand { get; set; }
        public ICommand btnMayLuonOng2_STLCommand { get; set; }
        public ICommand btnMayBaoEpINV1_STLCommand { get; set; }
        public ICommand btnMayBaoEpINV2_STLCommand { get; set; }
        public ICommand btnMayBaoEpMG1_STLCommand { get; set; }
        public ICommand btnMayBaoEpMG2_STLCommand { get; set; }
        public ICommand btnMayChonTuyp1_STLCommand { get; set; }
        public ICommand btnMayChonTuyp2_STLCommand { get; set; }
        public ICommand btnMayCoOng1_STLCommand { get; set; }
        public ICommand btnMayCoOng2_STLCommand { get; set; }
        public ICommand btnMayBoiKeo1_STLCommand { get; set; }
        public ICommand btnMayBoiKeo2_STLCommand { get; set; }
        public ICommand btnMayCatLuoi_STLCommand { get; set; }
        public ICommand btnDapBRK_STLCommand { get; set; }
        public ICommand btnMaySietOc_STLCommand { get; set; }
        public ICommand btnMayGanGioang_STLCommand { get; set; }
        public ICommand btnMayKTDoKhi1_STLCommand { get; set; }
        public ICommand btnMayKTDoKhi2_STLCommand { get; set; }
        public ICommand btnMayKTDien_STLCommand { get; set; }
        public ICommand btnMayKTAuto_STLCommand { get; set; }

        #endregion
        public ICommand TroubleWindowCommand { get; set; }
        public ICommand TroubleListWindowCommand { get; set; }
        #endregion

        #region Variable
        public Calculate_Class Calculate_Class = new Calculate_Class();
        public bool IsLoaded = false;

        private UserControl _homeControl;
        public UserControl HomeControl
        {
            get
            {
                if (_homeControl == null)
                {
                    _homeControl = new View.Home(); // Chỉ tạo mới lần đầu
                }
                return _homeControl;
            }
        }
        private UserControl _settingControl;
        public UserControl SettingControl
        {
            get
            {
                if (_settingControl == null)
                {
                    _settingControl = new View.SettingWindow(); // Chỉ tạo mới lần đầu
                }
                return _settingControl;
            }
        }
        private UserControl _PlanControl;
        public UserControl PlanControl
        {
            get
            {
                if (_PlanControl == null)
                {
                    _PlanControl = new View.Plan_Window(); // Chỉ tạo mới lần đầu
                }
                return _PlanControl;
            }
        }
        #region Line 550B UserControl
        private UserControl _total550BControl;
        public UserControl _Total550BControl
        {
            get
            {
                if (_total550BControl == null)
                {
                    _total550BControl = new View.Line550B.TotalLine550B();  // Chỉ tạo mới lần đầu
                }
                return _total550BControl;
            }
        }
        private UserControl _550BmayCatDayControl;
        public UserControl _550BMayCatDayControl
        {
            get
            {
                if (_550BmayCatDayControl == null)
                {
                    _550BmayCatDayControl = new View.Line550B.MayCatDay();  // Chỉ tạo mới lần đầu
                }
                return _550BmayCatDayControl;
            }
        }
        private UserControl _550BmaBaoEpINV1Control;
        public UserControl _550BMayBaoEpINV1Control
        {
            get
            {
                if (_550BmaBaoEpINV1Control == null)
                {
                    _550BmaBaoEpINV1Control = new View.Line550B.MayBaoEpINV_1();  // Chỉ tạo mới lần đầu
                }
                return _550BmaBaoEpINV1Control;
            }
        }
        private UserControl _550BmayBaoEpINV2Control;
        public UserControl _550BMayBaoEpINV2Control
        {
            get
            {
                if (_550BmayBaoEpINV2Control == null)
                {
                    _550BmayBaoEpINV2Control = new View.Line550B.MayBaoEpINV_2();  // Chỉ tạo mới lần đầu
                }
                return _550BmayBaoEpINV2Control;
            }
        }
        private UserControl _550BmayBaoEpMG1Control;
        public UserControl _550BMayBaoEpMG1Control
        {
            get
            {
                if (_550BmayBaoEpMG1Control == null)
                {
                    _550BmayBaoEpMG1Control = new View.Line550B.MayBaoEpMG_1();  // Chỉ tạo mới lần đầu
                }
                return _550BmayBaoEpMG1Control;
            }
        }
        private UserControl _550BmayBaoEpMG2Control;
        public UserControl _550BMayBaoEpMG2Control
        {
            get
            {
                if (_550BmayBaoEpMG2Control == null)
                {
                    _550BmayBaoEpMG2Control = new View.Line550B.MayBaoEpMG_2();  // Chỉ tạo mới lần đầu
                }
                return _550BmayBaoEpMG2Control;
            }
        }
        private UserControl _550BmayChonTuyp1Control;
        public UserControl _550BMayChonTuyp1Control
        {
            get
            {
                if (_550BmayChonTuyp1Control == null)
                {
                    _550BmayChonTuyp1Control = new View.Line550B.MayChonTuyp_1();  // Chỉ tạo mới lần đầu
                }
                return _550BmayChonTuyp1Control;
            }
        }
        private UserControl _550BmayChonTuyp2Control;
        public UserControl _550BMayChonTuyp2Control
        {
            get
            {
                if (_550BmayChonTuyp2Control == null)
                {
                    _550BmayChonTuyp2Control = new View.Line550B.MayChonTuyp_2();  // Chỉ tạo mới lần đầu
                }
                return _550BmayChonTuyp2Control;
            }
        }
        private UserControl _550BmayCoOng1Control;
        public UserControl _550BMayCoOng1Control
        {
            get
            {
                if (_550BmayCoOng1Control == null)
                {
                    _550BmayCoOng1Control = new View.Line550B.MayCoOng_1();  // Chỉ tạo mới lần đầu
                }
                return _550BmayCoOng1Control;
            }
        }
        private UserControl _550BmayCoOng2Control;
        public UserControl _550BMayCoOng2Control
        {
            get
            {
                if (_550BmayCoOng2Control == null)
                {
                    _550BmayCoOng2Control = new View.Line550B.MayCoOng_2();  // Chỉ tạo mới lần đầu
                }
                return _550BmayCoOng2Control;
            }
        }
        private UserControl _550BmayBoiKeo1Control;
        public UserControl _550BMayBoiKeo1Control
        {
            get
            {
                if (_550BmayBoiKeo1Control == null)
                {
                    _550BmayBoiKeo1Control = new View.Line550B.MayBoiKeo_1();  // Chỉ tạo mới lần đầu
                }
                return _550BmayBoiKeo1Control;
            }
        }
        private UserControl _550BmayBoiKeo2Control;
        public UserControl _550BMayBoiKeo2Control
        {
            get
            {
                if (_550BmayBoiKeo2Control == null)
                {
                    _550BmayBoiKeo2Control = new View.Line550B.MayBoiKeo_2();  // Chỉ tạo mới lần đầu
                }
                return _550BmayBoiKeo2Control;
            }
        }
        private UserControl _550BmayCatLuoiControl;
        public UserControl _550BMayCatLuoiControl
        {
            get
            {
                if (_550BmayCatLuoiControl == null)
                {
                    _550BmayCatLuoiControl = new View.Line550B.MayCatLuoi();  // Chỉ tạo mới lần đầu
                }
                return _550BmayCatLuoiControl;
            }
        }
        private UserControl _550BmayDapBRKControl;
        public UserControl _550BMayDapBRKControl
        {
            get
            {
                if (_550BmayDapBRKControl == null)
                {
                    _550BmayDapBRKControl = new View.Line550B.MayDapBRK();  // Chỉ tạo mới lần đầu
                }
                return _550BmayDapBRKControl;
            }
        }
        private UserControl _550BmaySietOcControl;
        public UserControl _550BMaySietOcControl
        {
            get
            {
                if (_550BmaySietOcControl == null)
                {
                    _550BmaySietOcControl = new View.Line550B.MaySietOc();  // Chỉ tạo mới lần đầu
                }
                return _550BmaySietOcControl;
            }
        }
        private UserControl _550BmayGanGioangControl;
        public UserControl _550BMayGanGioangControl
        {
            get
            {
                if (_550BmayGanGioangControl == null)
                {
                    _550BmayGanGioangControl = new View.Line550B.MayGanGioang();  // Chỉ tạo mới lần đầu
                }
                return _550BmayGanGioangControl;
            }
        }
        private UserControl _550BmayKTAutoControl;
        public UserControl _550BMayKTAutoControl
        {
            get
            {
                if (_550BmayKTAutoControl == null)
                {
                    _550BmayKTAutoControl = new View.Line550B.MayKTAuto();  // Chỉ tạo mới lần đầu
                }
                return _550BmayKTAutoControl;
            }
        }
        #endregion

        #region Line 960B UserControl
        private UserControl _total960BControl;
        public UserControl _Total960BControl
        {
            get
            {
                if (_total960BControl == null)
                {
                    _total960BControl = new View.Line960B.TotalLine960B();  // Chỉ tạo mới lần đầu
                }
                return _total960BControl;
            }
        }
        private UserControl _960BmayCatDayControl;
        public UserControl _960BMayCatDayControl
        {
            get
            {
                if (_960BmayCatDayControl == null)
                {
                    _960BmayCatDayControl = new View.Line960B.MayCatDay();  // Chỉ tạo mới lần đầu
                }
                return _960BmayCatDayControl;
            }
        }
        private UserControl _960BmaBaoEpINV1Control;
        public UserControl _960BMayBaoEpINV1Control
        {
            get
            {
                if (_960BmaBaoEpINV1Control == null)
                {
                    _960BmaBaoEpINV1Control = new View.Line960B.MayBaoEpINV_1();  // Chỉ tạo mới lần đầu
                }
                return _960BmaBaoEpINV1Control;
            }
        }
        private UserControl _960BmayBaoEpINV2Control;
        public UserControl _960BMayBaoEpINV2Control
        {
            get
            {
                if (_960BmayBaoEpINV2Control == null)
                {
                    _960BmayBaoEpINV2Control = new View.Line960B.MayBaoEpINV_2();  // Chỉ tạo mới lần đầu
                }
                return _960BmayBaoEpINV2Control;
            }
        }
        private UserControl _960BmayBaoEpMG1Control;
        public UserControl _960BMayBaoEpMG1Control
        {
            get
            {
                if (_960BmayBaoEpMG1Control == null)
                {
                    _960BmayBaoEpMG1Control = new View.Line960B.MayBaoEpMG_1();  // Chỉ tạo mới lần đầu
                }
                return _960BmayBaoEpMG1Control;
            }
        }
        private UserControl _960BmayBaoEpMG2Control;
        public UserControl _960BMayBaoEpMG2Control
        {
            get
            {
                if (_960BmayBaoEpMG2Control == null)
                {
                    _960BmayBaoEpMG2Control = new View.Line960B.MayBaoEpMG_2();  // Chỉ tạo mới lần đầu
                }
                return _960BmayBaoEpMG2Control;
            }
        }
        private UserControl _960BmayChonTuyp1Control;
        public UserControl _960BMayChonTuyp1Control
        {
            get
            {
                if (_960BmayChonTuyp1Control == null)
                {
                    _960BmayChonTuyp1Control = new View.Line960B.MayChonTuyp_1();  // Chỉ tạo mới lần đầu
                }
                return _960BmayChonTuyp1Control;
            }
        }
        private UserControl _960BmayChonTuyp2Control;
        public UserControl _960BMayChonTuyp2Control
        {
            get
            {
                if (_960BmayChonTuyp2Control == null)
                {
                    _960BmayChonTuyp2Control = new View.Line960B.MayKiemTraDoKhi_1();  // Chỉ tạo mới lần đầu
                }
                return _960BmayChonTuyp2Control;
            }
        }
        private UserControl _960BmayCoOng1Control;
        public UserControl _960BMayCoOng1Control
        {
            get
            {
                if (_960BmayCoOng1Control == null)
                {
                    _960BmayCoOng1Control = new View.Line960B.MayCoOng_1();  // Chỉ tạo mới lần đầu
                }
                return _960BmayCoOng1Control;
            }
        }
        private UserControl _960BmayCoOng2Control;
        public UserControl _960BMayCoOng2Control
        {
            get
            {
                if (_960BmayCoOng2Control == null)
                {
                    _960BmayCoOng2Control = new View.Line960B.MayCoOng_2();  // Chỉ tạo mới lần đầu
                }
                return _960BmayCoOng2Control;
            }
        }
        private UserControl _960BmayBoiKeo1Control;
        public UserControl _960BMayBoiKeo1Control
        {
            get
            {
                if (_960BmayBoiKeo1Control == null)
                {
                    _960BmayBoiKeo1Control = new View.Line960B.MayBoiKeo_1();  // Chỉ tạo mới lần đầu
                }
                return _960BmayBoiKeo1Control;
            }
        }
        private UserControl _960BmayBoiKeo2Control;
        public UserControl _960BMayBoiKeo2Control
        {
            get
            {
                if (_960BmayBoiKeo2Control == null)
                {
                    _960BmayBoiKeo2Control = new View.Line960B.MayBoiKeo_2();  // Chỉ tạo mới lần đầu
                }
                return _960BmayBoiKeo2Control;
            }
        }
        private UserControl _960BmayCatLuoiControl;
        public UserControl _960BMayCatLuoiControl
        {
            get
            {
                if (_960BmayCatLuoiControl == null)
                {
                    _960BmayCatLuoiControl = new View.Line960B.MayCatLuoi();  // Chỉ tạo mới lần đầu
                }
                return _960BmayCatLuoiControl;
            }
        }
        private UserControl _960BmayDapBRKControl;
        public UserControl _960BMayDapBRKControl
        {
            get
            {
                if (_960BmayDapBRKControl == null)
                {
                    _960BmayDapBRKControl = new View.Line960B.MayDapBRK();  // Chỉ tạo mới lần đầu
                }
                return _960BmayDapBRKControl;
            }
        }
        private UserControl _960BmaySietOcControl;
        public UserControl _960BMaySietOcControl
        {
            get
            {
                if (_960BmaySietOcControl == null)
                {
                    _960BmaySietOcControl = new View.Line960B.MaySietOc();  // Chỉ tạo mới lần đầu
                }
                return _960BmaySietOcControl;
            }
        }
        private UserControl _960BmayGanGioangControl;
        public UserControl _960BMayGanGioangControl
        {
            get
            {
                if (_960BmayGanGioangControl == null)
                {
                    _960BmayGanGioangControl = new View.Line960B.MayGanGioang();  // Chỉ tạo mới lần đầu
                }
                return _960BmayGanGioangControl;
            }
        }
        private UserControl _960BmayKTAutoControl;
        public UserControl _960BMayKTAutoControl
        {
            get
            {
                if (_960BmayKTAutoControl == null)
                {
                    _960BmayKTAutoControl = new View.Line960B.MayKTAuto();  // Chỉ tạo mới lần đầu
                }
                return _960BmayKTAutoControl;
            }
        }
        private UserControl _960BmayLotVoControl;
        public UserControl _960BMayLotVoControl
        {
            get
            {
                if (_960BmayLotVoControl == null)
                {
                    _960BmayLotVoControl = new View.Line960B.MayLotVo();  // Chỉ tạo mới lần đầu
                }
                return _960BmayLotVoControl;
            }
        }
        private UserControl _960BmayLamSachControl;
        public UserControl _960BMayLamSachControl
        {
            get
            {
                if (_960BmayLamSachControl == null)
                {
                    _960BmayLamSachControl = new View.Line960B.MayLamSach();  // Chỉ tạo mới lần đầu
                }
                return _960BmayLamSachControl;
            }
        }
        #endregion

        #region Line 400B UserControl
        private UserControl _total400BControl;
        public UserControl _Total400BControl
        {
            get
            {
                if (_total400BControl == null)
                {
                    _total400BControl = new View.Line400B.TotalLine400B();  // Chỉ tạo mới lần đầu
                }
                return _total400BControl;
            }
        }
        private UserControl _400BmayCatDayControl;
        public UserControl _400BMayCatDayControl
        {
            get
            {
                if (_400BmayCatDayControl == null)
                {
                    _400BmayCatDayControl = new View.Line400B.MayCatDay();  // Chỉ tạo mới lần đầu
                }
                return _400BmayCatDayControl;
            }
        }

        private UserControl _400BmaBaoEpINV1Control;
        public UserControl _400BMayBaoEpINV1Control
        {
            get
            {
                if (_400BmaBaoEpINV1Control == null)
                {
                    _400BmaBaoEpINV1Control = new View.Line400B.MayBaoEpINV_1();  // Chỉ tạo mới lần đầu
                }
                return _400BmaBaoEpINV1Control;
            }
        }
        private UserControl _400BmayBaoEpINV2Control;
        public UserControl _400BMayBaoEpINV2Control
        {
            get
            {
                if (_400BmayBaoEpINV2Control == null)
                {
                    _400BmayBaoEpINV2Control = new View.Line400B.MayBaoEpINV_2();  // Chỉ tạo mới lần đầu
                }
                return _400BmayBaoEpINV2Control;
            }
        }
        private UserControl _400BmayBaoEpMG1Control;
        public UserControl _400BMayBaoEpMG1Control
        {
            get
            {
                if (_400BmayBaoEpMG1Control == null)
                {
                    _400BmayBaoEpMG1Control = new View.Line400B.MayBaoEpMG_1();  // Chỉ tạo mới lần đầu
                }
                return _400BmayBaoEpMG1Control;
            }
        }
        private UserControl _400BmayBaoEpMG2Control;
        public UserControl _400BMayBaoEpMG2Control
        {
            get
            {
                if (_400BmayBaoEpMG2Control == null)
                {
                    _400BmayBaoEpMG2Control = new View.Line400B.MayBaoEpMG_2();  // Chỉ tạo mới lần đầu
                }
                return _400BmayBaoEpMG2Control;
            }
        }
        private UserControl _400BmayChonTuyp1Control;
        public UserControl _400BMayChonTuyp1Control
        {
            get
            {
                if (_400BmayChonTuyp1Control == null)
                {
                    _400BmayChonTuyp1Control = new View.Line400B.MayChonTuyp_1();  // Chỉ tạo mới lần đầu
                }
                return _400BmayChonTuyp1Control;
            }
        }
        private UserControl _400BmayChonTuyp2Control;
        public UserControl _400BMayChonTuyp2Control
        {
            get
            {
                if (_400BmayChonTuyp2Control == null)
                {
                    _400BmayChonTuyp2Control = new View.Line400B.MayChonTuyp_2();  // Chỉ tạo mới lần đầu
                }
                return _400BmayChonTuyp2Control;
            }
        }
        private UserControl _400BmayCoOng1Control;
        public UserControl _400BMayCoOng1Control
        {
            get
            {
                if (_400BmayCoOng1Control == null)
                {
                    _400BmayCoOng1Control = new View.Line400B.MayCoOng_1();  // Chỉ tạo mới lần đầu
                }
                return _400BmayCoOng1Control;
            }
        }
        private UserControl _400BmayCoOng2Control;
        public UserControl _400BMayCoOng2Control
        {
            get
            {
                if (_400BmayCoOng2Control == null)
                {
                    _400BmayCoOng2Control = new View.Line400B.MayCoOng_2();  // Chỉ tạo mới lần đầu
                }
                return _400BmayCoOng2Control;
            }
        }
        private UserControl _400BmayBoiKeo1Control;
        public UserControl _400BMayBoiKeo1Control
        {
            get
            {
                if (_400BmayBoiKeo1Control == null)
                {
                    _400BmayBoiKeo1Control = new View.Line400B.MayBoiKeo_1();  // Chỉ tạo mới lần đầu
                }
                return _400BmayBoiKeo1Control;
            }
        }
        private UserControl _400BmayBoiKeo2Control;
        public UserControl _400BMayBoiKeo2Control
        {
            get
            {
                if (_400BmayBoiKeo2Control == null)
                {
                    _400BmayBoiKeo2Control = new View.Line400B.MayBoiKeo_2();  // Chỉ tạo mới lần đầu
                }
                return _400BmayBoiKeo2Control;
            }
        }
        private UserControl _400BmayCatLuoiControl;
        public UserControl _400BMayCatLuoiControl
        {
            get
            {
                if (_400BmayCatLuoiControl == null)
                {
                    _400BmayCatLuoiControl = new View.Line400B.MayCatLuoi();  // Chỉ tạo mới lần đầu
                }
                return _400BmayCatLuoiControl;
            }
        }
        private UserControl _400BmayDapBRKControl;
        public UserControl _400BMayDapBRKControl
        {
            get
            {
                if (_400BmayDapBRKControl == null)
                {
                    _400BmayDapBRKControl = new View.Line400B.MayDapBRK();  // Chỉ tạo mới lần đầu
                }
                return _400BmayDapBRKControl;
            }
        }
        private UserControl _400BmaySietOcControl;
        public UserControl _400BMaySietOcControl
        {
            get
            {
                if (_400BmaySietOcControl == null)
                {
                    _400BmaySietOcControl = new View.Line400B.MaySietOc();  // Chỉ tạo mới lần đầu
                }
                return _400BmaySietOcControl;
            }
        }
        private UserControl _400BmayGanGioangControl;
        public UserControl _400BMayGanGioangControl
        {
            get
            {
                if (_400BmayGanGioangControl == null)
                {
                    _400BmayGanGioangControl = new View.Line400B.MayGanGioang();  // Chỉ tạo mới lần đầu
                }
                return _400BmayGanGioangControl;
            }
        }
        private UserControl _400BmayKTDoKhi1Control;
        public UserControl _400BMayKTDoKhi1Control
        {
            get
            {
                if (_400BmayKTDoKhi1Control == null)
                {
                    _400BmayKTDoKhi1Control = new View.Line400B.MayKTDoKhi_1();  // Chỉ tạo mới lần đầu
                }
                return _400BmayKTDoKhi1Control;
            }
        }
        private UserControl _400BmayKTAutoControl;
        public UserControl _400BMayKTAutoControl
        {
            get
            {
                if (_400BmayKTAutoControl == null)
                {
                    _400BmayKTAutoControl = new View.Line400B.MayKTAuto();  // Chỉ tạo mới lần đầu
                }
                return _400BmayKTAutoControl;
            }
        }
        private UserControl _400BmayLotVoControl;
        public UserControl _400BMayLotVoControl
        {
            get
            {
                if (_400BmayLotVoControl == null)
                {
                    _400BmayLotVoControl = new View.Line400B.MayLuonOng1();  // Chỉ tạo mới lần đầu
                }
                return _400BmayLotVoControl;
            }
        }
        private UserControl _400BmayLamSachControl;
        public UserControl _400BMayLamSachControl
        {
            get
            {
                if (_400BmayLamSachControl == null)
                {
                    _400BmayLamSachControl = new View.Line400B.MayLuonOng2();  // Chỉ tạo mới lần đầu
                }
                return _400BmayLamSachControl;
            }
        }
        #endregion

        #region LineSTL UserControl
        private UserControl _totalSTLControl;
        public UserControl _TotalSTLControl
        {
            get
            {
                if (_totalSTLControl == null)
                {
                    _totalSTLControl = new View.LineSTL.TotalLineSTL();  // Chỉ tạo mới lần đầu
                }
                return _totalSTLControl;
            }
        }
        private UserControl _STLmayCatDayControl;
        public UserControl _STLMayCatDayControl
        {
            get
            {
                if (_STLmayCatDayControl == null)
                {
                    _STLmayCatDayControl = new View.LineSTL.MayCatDay();  // Chỉ tạo mới lần đầu
                }
                return _STLmayCatDayControl;
            }
        }
        private UserControl _STLmayLuonOng1Control;
        public UserControl _STLMayLuonOng1Control
        {
            get
            {
                if (_STLmayLuonOng1Control == null)
                {
                    _STLmayLuonOng1Control = new View.LineSTL.MayLuonOng_1();  // Chỉ tạo mới lần đầu
                }
                return _STLmayLuonOng1Control;
            }
        }
        private UserControl _STLmayLuonOng2Control;
        public UserControl _STLMayLuonOng2Control
        {
            get
            {
                if (_STLmayLuonOng2Control == null)
                {
                    _STLmayLuonOng2Control = new View.LineSTL.MayLuonOng_2();  // Chỉ tạo mới lần đầu
                }
                return _STLmayLuonOng2Control;
            }
        }
        private UserControl _STLmayBaoEpINV1Control;
        public UserControl _STLMayBaoEpINV1Control
        {
            get
            {
                if (_STLmayBaoEpINV1Control == null)
                {
                    _STLmayBaoEpINV1Control = new View.LineSTL.MayInLazer();  // Chỉ tạo mới lần đầu
                }
                return _STLmayBaoEpINV1Control;
            }
        }
        private UserControl _STLmayBaoEpINV2Control;
        public UserControl _STLMayBaoEpINV2Control
        {
            get
            {
                if (_STLmayBaoEpINV2Control == null)
                {
                    _STLmayBaoEpINV2Control = new View.LineSTL.MayBaoEpINV_2();  // Chỉ tạo mới lần đầu
                }
                return _STLmayBaoEpINV2Control;
            }
        }
        private UserControl _STLmayBaoEpMG1Control;
        public UserControl _STLMayBaoEpMG1Control
        {
            get
            {
                if (_STLmayBaoEpMG1Control == null)
                {
                    _STLmayBaoEpMG1Control = new View.LineSTL.MayBaoEpMG_1();  // Chỉ tạo mới lần đầu
                }
                return _STLmayBaoEpMG1Control;
            }
        }
        private UserControl _STLmayBaoEpMG2Control;
        public UserControl _STLMayBaoEpMG2Control
        {
            get
            {
                if (_STLmayBaoEpMG2Control == null)
                {
                    _STLmayBaoEpMG2Control = new View.LineSTL.MayBaoEpMG_2();  // Chỉ tạo mới lần đầu
                }
                return _STLmayBaoEpMG2Control;
            }
        }
        private UserControl _STLmayChonTuyp1Control;
        public UserControl _STLMayChonTuyp1Control
        {
            get
            {
                if (_STLmayChonTuyp1Control == null)
                {
                    _STLmayChonTuyp1Control = new View.LineSTL.MayChonTuyp_1();  // Chỉ tạo mới lần đầu
                }
                return _STLmayChonTuyp1Control;
            }
        }
        private UserControl _STLmayChonTuyp2Control;
        public UserControl _STLMayChonTuyp2Control
        {
            get
            {
                if (_STLmayChonTuyp2Control == null)
                {
                    _STLmayChonTuyp2Control = new View.LineSTL.MayChonTuyp_2();  // Chỉ tạo mới lần đầu
                }
                return _STLmayChonTuyp2Control;
            }
        }
        private UserControl _STLmayCoOng1Control;
        public UserControl _STLMayCoOng1Control
        {
            get
            {
                if (_STLmayCoOng1Control == null)
                {
                    _STLmayCoOng1Control = new View.LineSTL.MayCoOng_1();  // Chỉ tạo mới lần đầu
                }
                return _STLmayCoOng1Control;
            }
        }
        private UserControl _STLmayCoOng2Control;
        public UserControl _STLMayCoOng2Control
        {
            get
            {
                if (_STLmayCoOng2Control == null)
                {
                    _STLmayCoOng2Control = new View.LineSTL.MayCoOng_2();  // Chỉ tạo mới lần đầu
                }
                return _STLmayCoOng2Control;
            }
        }
        private UserControl _STLmayBoiKeo1Control;
        public UserControl _STLMayBoiKeo1Control
        {
            get
            {
                if (_STLmayBoiKeo1Control == null)
                {
                    _STLmayBoiKeo1Control = new View.LineSTL.MayBoiKeo_1();  // Chỉ tạo mới lần đầu
                }
                return _STLmayBoiKeo1Control;
            }
        }
        private UserControl _STLmayBoiKeo2Control;
        public UserControl _STLMayBoiKeo2Control
        {
            get
            {
                if (_STLmayBoiKeo2Control == null)
                {
                    _STLmayBoiKeo2Control = new View.LineSTL.MayBoiKeo_2();  // Chỉ tạo mới lần đầu
                }
                return _STLmayBoiKeo2Control;
            }
        }
        private UserControl _STLmayCatLuoiControl;
        public UserControl _STLMayCatLuoiControl
        {
            get
            {
                if (_STLmayCatLuoiControl == null)
                {
                    _STLmayCatLuoiControl = new View.LineSTL.MayCatLuoi();  // Chỉ tạo mới lần đầu
                }
                return _STLmayCatLuoiControl;
            }
        }
        private UserControl _STLmayDapBRKControl;
        public UserControl _STLMayDapBRKControl
        {
            get
            {
                if (_STLmayDapBRKControl == null)
                {
                    _STLmayDapBRKControl = new View.LineSTL.MayDapBRK();  // Chỉ tạo mới lần đầu
                }
                return _STLmayDapBRKControl;
            }
        }
        private UserControl _STLmaySietOcControl;
        public UserControl _STLMaySietOcControl
        {
            get
            {
                if (_STLmaySietOcControl == null)
                {
                    _STLmaySietOcControl = new View.LineSTL.MaySietOc();  // Chỉ tạo mới lần đầu
                }
                return _STLmaySietOcControl;
            }
        }
        private UserControl _STLmayGanGioangControl;
        public UserControl _STLMayGanGioangControl
        {
            get
            {
                if (_STLmayGanGioangControl == null)
                {
                    _STLmayGanGioangControl = new View.LineSTL.MayGanGioang();  // Chỉ tạo mới lần đầu
                }
                return _STLmayGanGioangControl;
            }
        }
        private UserControl _STLmayKTDoKhi1Control;
        public UserControl _STLMayKTDoKhi1Control
        {
            get
            {
                if (_STLmayKTDoKhi1Control == null)
                {
                    _STLmayKTDoKhi1Control = new View.LineSTL.MayKTDoKhi_1();  // Chỉ tạo mới lần đầu
                }
                return _STLmayKTDoKhi1Control;
            }
        }
        private UserControl _STLmayKTDoKhi2Control;
        public UserControl _STLMayKTDoKhi2Control
        {
            get
            {
                if (_STLmayKTDoKhi2Control == null)
                {
                    _STLmayKTDoKhi2Control = new View.LineSTL.MayKTDoKhi_2();  // Chỉ tạo mới lần đầu
                }
                return _STLmayKTDoKhi2Control;
            }
        }
        private UserControl _STLmayKTDienControl;
        public UserControl _STLMayKTDienControl
        {
            get
            {
                if (_STLmayKTDienControl == null)
                {
                    _STLmayKTDienControl = new View.LineSTL.MayKTDien();  // Chỉ tạo mới lần đầu
                }
                return _STLmayKTDienControl;
            }
        }
        private UserControl _STLmayKTAutoControl;
        public UserControl _STLMayKTAutoControl
        {
            get
            {
                if (_STLmayKTAutoControl == null)
                {
                    _STLmayKTAutoControl = new View.LineSTL.MayKTAuto();  // Chỉ tạo mới lần đầu
                }
                return _STLmayKTAutoControl;
            }
        }
        #endregion
        //Trouble UserControl


        private UserControl _MainTrouble;
        public UserControl MainTrouble
        {
            get
            {
                if (_MainTrouble == null)
                {
                    _MainTrouble = new View.Trouble.MainTrouble();  // Chỉ tạo mới lần đầu
                }
                return _MainTrouble;
            }
        }
        private UserControl _TroubleList;
        public UserControl TroubleList
        {
            get
            {
                if (_TroubleList == null)
                {
                    _TroubleList = new View.Trouble.Trouble_List();  // Chỉ tạo mới lần đầu
                }
                return _TroubleList;
            }
        }
        public TCPServerManager ServerManager { get; private set; }
        public MysqlHelper MainMySql { get; private set; }
        private string _popupText;
        public string PopupText
        {
            get => _popupText;
            set
            {
                _popupText = value;
                OnPropertyChanged(nameof(PopupText));
            }
        }

        private bool _isPopupOpen;
        public bool IsPopupOpen
        {
            get => _isPopupOpen;
            set
            {
                _isPopupOpen = value;
                OnPropertyChanged(nameof(IsPopupOpen));
            }
        }
        private UIElement _currentPlacementTarget;
        public UIElement CurrentPlacementTarget
        {
            get => _currentPlacementTarget;
            set
            {
                _currentPlacementTarget = value;
                OnPropertyChanged(nameof(CurrentPlacementTarget));
            }
        }
        private double _subLine550NavBarWidth;
        private double _subLine960BNavBarWidth;
        private double _subLine400BNavBarWidth;
        private double _subLineSTLNavBarWidth;
        private double _subTroubleNavBarWidth;
        private double _subPlanNavBarWidth;
        
        public double SubLine550BNavBarWidth
        {
            get => _subLine550NavBarWidth;
            set { _subLine550NavBarWidth = value; OnPropertyChanged(); }
        }

        public double SubLine960BNavBarWidth
        {
            get => _subLine960BNavBarWidth;
            set { _subLine960BNavBarWidth = value; OnPropertyChanged(); }
        }

        public double SubLine400BNavBarWidth
        {
            get => _subLine400BNavBarWidth;
            set { _subLine400BNavBarWidth = value; OnPropertyChanged(); }
        }

        public double SubLineSTLNavBarWidth
        {
            get => _subLineSTLNavBarWidth;
            set { _subLineSTLNavBarWidth = value; OnPropertyChanged(); }
        }
        public double SubTroubleNavBarWidth
        {
            get => _subTroubleNavBarWidth;
            set { _subTroubleNavBarWidth = value; OnPropertyChanged(); }
        }
        public double SubPlanNavBarWidth
        {
            get => _subPlanNavBarWidth;
            set { _subPlanNavBarWidth = value; OnPropertyChanged(); }
        }
        #region Color Variable
        private Color _PLCStatusColor;
        public Color PLCStatusColor
        {
            get => _PLCStatusColor;
            set
            {
                _PLCStatusColor = value;
                OnPropertyChanged(nameof(PLCStatusColor));
            }
        }

        #region Line 960B Color
        private Color _Light_960BMayCatDay;
        public Color Light_960BMayCatDay
        {
            get => _Light_960BMayCatDay;
            set
            {
                _Light_960BMayCatDay = value;
                OnPropertyChanged(nameof(Light_960BMayCatDay));
            }
        }
        private Color _Light_960BMayLotVo;
        public Color Light_960BMayLotVo
        {
            get => _Light_960BMayLotVo;
            set
            {
                _Light_960BMayLotVo = value;
                OnPropertyChanged(nameof(Light_960BMayLotVo));
            }
        }
        private Color _Light_960BMayChonTuyp;
        public Color Light_960BMayChonTuyp
        {
            get => _Light_960BMayChonTuyp;
            set
            {
                _Light_960BMayChonTuyp = value;
                OnPropertyChanged(nameof(Light_960BMayChonTuyp));
            }
        }
        private Color _Light_960BMayCoOng;
        public Color Light_960BMayCoOng
        {
            get => _Light_960BMayCoOng;
            set
            {
                _Light_960BMayCoOng = value;
                OnPropertyChanged(nameof(Light_960BMayCoOng));
            }
        }
        private Color _Light_960BMayLamSach;
        public Color Light_960BMayLamSach
        {
            get => _Light_960BMayLamSach;
            set
            {
                _Light_960BMayLamSach = value;
                OnPropertyChanged(nameof(Light_960BMayLamSach));
            }
        }
        private Color _Light_960BMayBoiKeo;
        public Color Light_960BMayBoiKeo
        {
            get => _Light_960BMayBoiKeo;
            set
            {
                _Light_960BMayBoiKeo = value;
                OnPropertyChanged(nameof(Light_960BMayBoiKeo));
            }
        }
        private Color _Light_960BMayGanGioang;
        public Color Light_960BMayGanGioang
        {
            get => _Light_960BMayGanGioang;
            set
            {
                _Light_960BMayGanGioang = value;
                OnPropertyChanged(nameof(Light_960BMayGanGioang));
            }
        }
        private Color _Light_960BMayKTDoKhi1;
        public Color Light_960BMayKTDoKhi1
        {
            get => _Light_960BMayKTDoKhi1;
            set
            {
                _Light_960BMayKTDoKhi1 = value;
                OnPropertyChanged(nameof(Light_960BMayKTDoKhi1));
            }
        }
        private Color _Light_960BMayKTDoKhi2;
        public Color Light_960BMayKTDoKhi2
        {
            get => _Light_960BMayKTDoKhi2;
            set
            {
                _Light_960BMayKTDoKhi2 = value;
                OnPropertyChanged(nameof(Light_960BMayKTDoKhi2));
            }
        }
        private Color _Light_960BMayKTDien;
        public Color Light_960BMayKTDien
        {
            get => _Light_960BMayKTDien;
            set
            {
                _Light_960BMayKTDien = value;
                OnPropertyChanged(nameof(Light_960BMayKTDien));
            }
        }
        private Color _Light_960BMayKTAssy;
        public Color Light_960BMayKTAssy
        {
            get => _Light_960BMayKTAssy;
            set
            {
                _Light_960BMayKTAssy = value;
                OnPropertyChanged(nameof(Light_960BMayKTAssy));
            }
        }
        private Color _Light_960BMayKhacLazer;
        public Color Light_960BMayKhacLazer
        {
            get => _Light_960BMayKhacLazer;
            set
            {
                _Light_960BMayKhacLazer = value;
                OnPropertyChanged(nameof(Light_960BMayKhacLazer));
            }
        }
        #endregion

        #region Line 400B Color
        private Color _Light_400BMayCatDay;
        public Color Light_400BMayCatDay
        {
            get => _Light_400BMayCatDay;
            set
            {
                _Light_400BMayCatDay = value;
                OnPropertyChanged(nameof(Light_400BMayCatDay));
            }
        }
        private Color _Light_400BMayLuonOng1;
        public Color Light_400BMayLuonOng1
        {
            get => _Light_400BMayLuonOng1;
            set
            {
                _Light_400BMayLuonOng1 = value;
                OnPropertyChanged(nameof(Light_400BMayLuonOng1));
            }
        }
        private Color _Light_400BMayLuonOng2;
        public Color Light_400BMayLuonOng2
        {
            get => _Light_400BMayLuonOng2;
            set
            {
                _Light_400BMayLuonOng2 = value;
                OnPropertyChanged(nameof(Light_400BMayLuonOng2));
            }
        }

        private Color _Light_400BMayChonTuyp1;
        public Color Light_400BMayChonTuyp1
        {
            get => _Light_400BMayChonTuyp1;
            set
            {
                _Light_400BMayChonTuyp1 = value;
                OnPropertyChanged(nameof(Light_400BMayChonTuyp1));
            }
        }

        private Color _Light_400BMayBaoEpINV1;
        public Color Light_400BMayBaoEpINV1
        {
            get => _Light_400BMayBaoEpINV1;
            set
            {
                _Light_400BMayBaoEpINV1 = value;
                OnPropertyChanged(nameof(Light_400BMayBaoEpINV1));
            }
        }

        private Color _Light_400BMayBaoEpMG1;
        public Color Light_400BMayBaoEpMG1
        {
            get => _Light_400BMayBaoEpMG1;
            set
            {
                _Light_400BMayBaoEpMG1 = value;
                OnPropertyChanged(nameof(Light_400BMayBaoEpMG1));
            }
        }

        private Color _Light_400BMayChonTuyp2;
        public Color Light_400BMayChonTuyp2
        {
            get => _Light_400BMayChonTuyp2;
            set
            {
                _Light_400BMayChonTuyp2 = value;
                OnPropertyChanged(nameof(Light_400BMayChonTuyp2));
            }
        }

        private Color _Light_400BMayBaoEpINV2;
        public Color Light_400BMayBaoEpINV2
        {
            get => _Light_400BMayBaoEpINV2;
            set
            {
                _Light_400BMayBaoEpINV2 = value;
                OnPropertyChanged(nameof(Light_400BMayBaoEpINV2));
            }
        }

        private Color _Light_400BMayBaoEpMG2;
        public Color Light_400BMayBaoEpMG2
        {
            get => _Light_400BMayBaoEpMG2;
            set
            {
                _Light_400BMayBaoEpMG2 = value;
                OnPropertyChanged(nameof(Light_400BMayBaoEpMG2));
            }
        }

        private Color _Light_400BMayCoOng1;
        public Color Light_400BMayCoOng1
        {
            get => _Light_400BMayCoOng1;
            set
            {
                _Light_400BMayCoOng1 = value;
                OnPropertyChanged(nameof(Light_400BMayCoOng1));
            }
        }

        private Color _Light_400BMayCoOng2;
        public Color Light_400BMayCoOng2
        {
            get => _Light_400BMayCoOng2;
            set
            {
                _Light_400BMayCoOng2 = value;
                OnPropertyChanged(nameof(Light_400BMayCoOng2));
            }
        }

        private Color _Light_400BMayBoiKeo1;
        public Color Light_400BMayBoiKeo1
        {
            get => _Light_400BMayBoiKeo1;
            set
            {
                _Light_400BMayBoiKeo1 = value;
                OnPropertyChanged(nameof(Light_400BMayBoiKeo1));
            }
        }

        private Color _Light_400BMayBoiKeo2;
        public Color Light_400BMayBoiKeo2
        {
            get => _Light_400BMayBoiKeo2;
            set
            {
                _Light_400BMayBoiKeo2 = value;
                OnPropertyChanged(nameof(Light_400BMayBoiKeo2));
            }
        }
        private Color _Light_400BMayCatLuoi;
        public Color Light_400BMayCatLuoi
        {
            get => _Light_400BMayCatLuoi;
            set
            {
                _Light_400BMayCatLuoi = value;
                OnPropertyChanged(nameof(Light_400BMayCatLuoi));
            }
        }
        private Color _Light_400BMayDapBRK;
        public Color Light_400BMayDapBRK
        {
            get => _Light_400BMayDapBRK;
            set
            {
                _Light_400BMayDapBRK = value;
                OnPropertyChanged(nameof(Light_400BMayDapBRK));
            }
        }
        private Color _Light_400BMaySietOc;
        public Color Light_400BMaySietOc
        {
            get => _Light_400BMaySietOc;
            set
            {
                _Light_400BMaySietOc = value;
                OnPropertyChanged(nameof(Light_400BMaySietOc));
            }
        }
        private Color _Light_400BMayGanGioang;
        public Color Light_400BMayGanGioang
        {
            get => _Light_400BMayGanGioang;
            set
            {
                _Light_400BMayGanGioang = value;
                OnPropertyChanged(nameof(Light_400BMayGanGioang));
            }
        }
        private Color _Light_400BMayKTDoKhi1;
        public Color Light_400BMayKTDoKhi1
        {
            get => _Light_400BMayKTDoKhi1;
            set
            {
                _Light_400BMayKTDoKhi1 = value;
                OnPropertyChanged(nameof(Light_400BMayKTDoKhi1));
            }
        }
        private Color _Light_400BMayKTAuto;
        public Color Light_400BMayKTAuto
        {
            get => _Light_400BMayKTAuto;
            set
            {
                _Light_400BMayKTAuto = value;
                OnPropertyChanged(nameof(Light_400BMayKTAuto));
            }
        }
        #endregion

        #region Line STL Color
        private Color _Light_STLMayCatDay;
        public Color Light_STLMayCatDay
        {
            get => _Light_STLMayCatDay;
            set
            {
                _Light_STLMayCatDay = value;
                OnPropertyChanged(nameof(Light_STLMayCatDay));
            }
        }
        private Color _Light_STLMayLuonOng1;
        public Color Light_STLMayLuonOng1
        {
            get => _Light_STLMayLuonOng1;
            set
            {
                _Light_STLMayLuonOng1 = value;
                OnPropertyChanged(nameof(Light_STLMayLuonOng1));
            }
        }
        private Color _Light_STLMayLuonOng2;
        public Color Light_STLMayLuonOng2
        {
            get => _Light_STLMayLuonOng2;
            set
            {
                _Light_STLMayLuonOng2 = value;
                OnPropertyChanged(nameof(Light_STLMayLuonOng2));
            }
        }
        private Color _Light_STLMayChonTuyp1;
        public Color Light_STLMayChonTuyp1
        {
            get => _Light_STLMayChonTuyp1;
            set
            {
                _Light_STLMayChonTuyp1 = value;
                OnPropertyChanged(nameof(Light_STLMayChonTuyp1));
            }
        }
        private Color _Light_STLMayInLazer;
        public Color Light_STLMayInLazer
        {
            get => _Light_STLMayInLazer;
            set
            {
                _Light_STLMayInLazer = value;
                OnPropertyChanged(nameof(Light_STLMayInLazer));
            }
        }

        private Color _Light_STLMayBaoEpMG1;
        public Color Light_STLMayBaoEpMG1
        {
            get => _Light_STLMayBaoEpMG1;
            set
            {
                _Light_STLMayBaoEpMG1 = value;
                OnPropertyChanged(nameof(Light_STLMayBaoEpMG1));
            }
        }

        private Color _Light_STLMayBaoEpINV2;
        public Color Light_STLMayBaoEpINV2
        {
            get => _Light_STLMayBaoEpINV2;
            set
            {
                _Light_STLMayBaoEpINV2 = value;
                OnPropertyChanged(nameof(Light_STLMayBaoEpINV2));
            }
        }

        private Color _Light_STLMayBaoEpMG2;
        public Color Light_STLMayBaoEpMG2
        {
            get => _Light_STLMayBaoEpMG2;
            set
            {
                _Light_STLMayBaoEpMG2 = value;
                OnPropertyChanged(nameof(Light_STLMayBaoEpMG2));
            }
        }

        private Color _Light_STLMayChonTuyp2;
        public Color Light_STLMayChonTuyp2
        {
            get => _Light_STLMayChonTuyp2;
            set
            {
                _Light_STLMayChonTuyp2 = value;
                OnPropertyChanged(nameof(Light_STLMayChonTuyp2));
            }
        }

        private Color _Light_STLMayCoOng1;
        public Color Light_STLMayCoOng1
        {
            get => _Light_STLMayCoOng1;
            set
            {
                _Light_STLMayCoOng1 = value;
                OnPropertyChanged(nameof(Light_STLMayCoOng1));
            }
        }

        private Color _Light_STLMayCoOng2;
        public Color Light_STLMayCoOng2
        {
            get => _Light_STLMayCoOng2;
            set
            {
                _Light_STLMayCoOng2 = value;
                OnPropertyChanged(nameof(Light_STLMayCoOng2));
            }
        }

        private Color _Light_STLMayBoiKeo1;
        public Color Light_STLMayBoiKeo1
        {
            get => _Light_STLMayBoiKeo1;
            set
            {
                _Light_STLMayBoiKeo1 = value;
                OnPropertyChanged(nameof(Light_STLMayBoiKeo1));
            }
        }

        private Color _Light_STLMayBoiKeo2;
        public Color Light_STLMayBoiKeo2
        {
            get => _Light_STLMayBoiKeo2;
            set
            {
                _Light_STLMayBoiKeo2 = value;
                OnPropertyChanged(nameof(Light_STLMayBoiKeo2));
            }
        }

        private Color _Light_STLMayCatLuoi;
        public Color Light_STLMayCatLuoi
        {
            get => _Light_STLMayCatLuoi;
            set
            {
                _Light_STLMayCatLuoi = value;
                OnPropertyChanged(nameof(Light_STLMayCatLuoi));
            }
        }
        private Color _Light_STLMayDapBRK;
        public Color Light_STLMayDapBRK
        {
            get => _Light_STLMayDapBRK;
            set
            {
                _Light_STLMayDapBRK = value;
                OnPropertyChanged(nameof(Light_STLMayDapBRK));
            }
        }
        private Color _Light_STLMaySietOc;
        public Color Light_STLMaySietOc
        {
            get => _Light_STLMaySietOc;
            set
            {
                _Light_STLMaySietOc = value;
                OnPropertyChanged(nameof(Light_STLMaySietOc));
            }
        }
        private Color _Light_STLMayGanGioang;
        public Color Light_STLMayGanGioang
        {
            get => _Light_STLMayGanGioang;
            set
            {
                _Light_STLMayGanGioang = value;
                OnPropertyChanged(nameof(Light_STLMayGanGioang));
            }
        }
        private Color _Light_STLMayKTDoKhi1;
        public Color Light_STLMayKTDoKhi1
        {
            get => _Light_STLMayKTDoKhi1;
            set
            {
                _Light_STLMayKTDoKhi1 = value;
                OnPropertyChanged(nameof(Light_STLMayKTDoKhi1));
            }
        }
        private Color _Light_STLMayKTDoKhi2;
        public Color Light_STLMayKTDoKhi2
        {
            get => _Light_STLMayKTDoKhi2;
            set
            {
                _Light_STLMayKTDoKhi2 = value;
                OnPropertyChanged(nameof(Light_STLMayKTDoKhi2));
            }
        }
        private Color _Light_STLMayKTDien;
        public Color Light_STLMayKTDien
        {
            get => _Light_STLMayKTDien;
            set
            {
                _Light_STLMayKTDien = value;
                OnPropertyChanged(nameof(Light_STLMayKTDien));
            }
        }
        private Color _Light_STLMayKTAssy;
        public Color Light_STLMayKTAssy
        {
            get => _Light_STLMayKTAssy;
            set
            {
                _Light_STLMayKTAssy = value;
                OnPropertyChanged(nameof(Light_STLMayKTAssy));
            }
        }
        #endregion

        #region Line 550B Color
        private Color _Light_550BMayCatDay;
        public Color Light_550BMayCatDay
        {
            get => _Light_550BMayCatDay;
            set
            {
                _Light_550BMayCatDay = value;
                OnPropertyChanged(nameof(Light_550BMayCatDay));
            }
        }
        private Color _Light_550BMayLuonOng1;
        public Color Light_550BMayLuonOng1
        {
            get => _Light_550BMayLuonOng1;
            set
            {
                _Light_550BMayLuonOng1 = value;
                OnPropertyChanged(nameof(Light_550BMayLuonOng1));
            }
        }
        private Color _Light_550BMayLuonOng2;
        public Color Light_550BMayLuonOng2
        {
            get => _Light_550BMayLuonOng2;
            set
            {
                _Light_550BMayLuonOng2 = value;
                OnPropertyChanged(nameof(Light_550BMayLuonOng2));
            }
        }
        private Color _Light_550BMayChonTuyp1;
        public Color Light_550BMayChonTuyp1
        {
            get => _Light_550BMayChonTuyp1;
            set
            {
                _Light_550BMayChonTuyp1 = value;
                OnPropertyChanged(nameof(Light_550BMayChonTuyp1));
            }
        }
        private Color _Light_550BMayChonTuyp2;
        public Color Light_550BMayChonTuyp2
        {
            get => _Light_550BMayChonTuyp2;
            set
            {
                _Light_550BMayChonTuyp2 = value;
                OnPropertyChanged(nameof(Light_550BMayChonTuyp2));
            }
        }
        private Color _Light_550BMayCoOng1;
        public Color Light_550BMayCoOng1
        {
            get => _Light_550BMayCoOng1;
            set
            {
                _Light_550BMayCoOng1 = value;
                OnPropertyChanged(nameof(Light_550BMayCoOng1));
            }
        }
        private Color _Light_550BMayCoOng2;
        public Color Light_550BMayCoOng2
        {
            get => _Light_550BMayCoOng2;
            set
            {
                _Light_550BMayCoOng2 = value;
                OnPropertyChanged(nameof(Light_550BMayCoOng2));
            }
        }
        private Color _Light_550BMayBoiKeo1;
        public Color Light_550BMayBoiKeo1
        {
            get => _Light_550BMayBoiKeo1;
            set
            {
                _Light_550BMayBoiKeo1 = value;
                OnPropertyChanged(nameof(Light_550BMayBoiKeo1));
            }
        }
        private Color _Light_550BMayBoiKeo2;
        public Color Light_550BMayBoiKeo2
        {
            get => _Light_550BMayBoiKeo2;
            set
            {
                _Light_550BMayBoiKeo2 = value;
                OnPropertyChanged(nameof(Light_550BMayBoiKeo2));
            }
        }
        private Color _Light_550BMayCatLuoi;
        public Color Light_550BMayCatLuoi
        {
            get => _Light_550BMayCatLuoi;
            set
            {
                _Light_550BMayCatLuoi = value;
                OnPropertyChanged(nameof(Light_550BMayCatLuoi));
            }
        }
        private Color _Light_550BMayDapBRK;
        public Color Light_550BMayDapBRK
        {
            get => _Light_550BMayDapBRK;
            set
            {
                _Light_550BMayDapBRK = value;
                OnPropertyChanged(nameof(Light_550BMayDapBRK));
            }
        }
        private Color _Light_550BMaySietOc;
        public Color Light_550BMaySietOc
        {
            get => _Light_550BMaySietOc;
            set
            {
                _Light_550BMaySietOc = value;
                OnPropertyChanged(nameof(Light_550BMaySietOc));
            }
        }
        private Color _Light_550BMayGanGioang;
        public Color Light_550BMayGanGioang
        {
            get => _Light_550BMayGanGioang;
            set
            {
                _Light_550BMayGanGioang = value;
                OnPropertyChanged(nameof(Light_550BMayGanGioang));
            }
        }
        private Color _Light_550BMayKTAuto;
        public Color Light_550BMayKTAuto
        {
            get => _Light_550BMayKTAuto;
            set
            {
                _Light_550BMayKTAuto = value;
                OnPropertyChanged(nameof(Light_550BMayKTAuto));
            }
        }
        private Color _Light_550BMayBaoEpINV1;
        public Color Light_550BMayBaoEpINV1
        {
            get => _Light_550BMayBaoEpINV1;
            set
            {
                _Light_550BMayBaoEpINV1 = value;
                OnPropertyChanged(nameof(Light_550BMayBaoEpINV1));
            }
        }
        private Color _Light_550BMayBaoEpMG1;
        public Color Light_550BMayBaoEpMG1
        {
            get => _Light_550BMayBaoEpMG1;
            set
            {
                _Light_550BMayBaoEpMG1 = value;
                OnPropertyChanged(nameof(Light_550BMayBaoEpMG1));
            }
        }
        private Color _Light_550BMayBaoEpINV2;
        public Color Light_550BMayBaoEpINV2
        {
            get => _Light_550BMayBaoEpINV2;
            set
            {
                _Light_550BMayBaoEpINV2 = value;
                OnPropertyChanged(nameof(Light_550BMayBaoEpINV2));
            }
        }
        private Color _Light_550BMayBaoEpMG2;
        public Color Light_550BMayBaoEpMG2
        {
            get => _Light_550BMayBaoEpMG2;
            set
            {
                _Light_550BMayBaoEpMG2 = value;
                OnPropertyChanged(nameof(Light_550BMayBaoEpMG2));
            }
        }
        #endregion
        #endregion
        public string SettingConfigPath = "";
        string appFolder = "";
        string settingFileName = "\\setting.json";
        public List<string> SettingData;
        KeyenceCommand keyenceCommand = new KeyenceCommand();
        Timer timerBlink;
        Timer timerAlarm;
        Timer timerData;
        int counterData = 49;
        //string connectionString = $"server=127.0.0.1;port=3306;database=sdvn;uid=root;password=1234;SslMode=Required";
        string connectionString = "";
        Calculate_Class calculate_Class = new Calculate_Class();
        //MysqlHelper sqlHelper =  new MysqlHelper();
        #endregion
    }
}
