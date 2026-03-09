using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using System.Windows.Forms;
using System.IO;
using System.IO.Ports;
using System.Diagnostics;
using CommAT;
using CommonLib;
using System.Net;
using System.Xml;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using TestStation;
using System.Net.NetworkInformation;
using HDXPCBAFunctionTest;
using HDXPCBAFunctionTest.网络通信;
using System.Text.RegularExpressions;
using HDXPCBAFunctionTest.测试设备驱动;
using System.Drawing.Drawing2D;
using static FountionAutoTest.VOIPAPI;
using FountionAutoTest.升级;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using static FountionAutoTest.GlobalClass;
using FountionAutoTest.Common;
using FountionAutoTest.Winform;

namespace FountionAutoTest
{
    public partial class TestView2 : UserControl
    {
        #region 基础信息定义
        public static TestView2 f1;
        public readonly int index;
        public int VOIPChan;//从1到16
        public bool RestFlag = false;
        private string strExePathPre;
        private const int _testNumber = 180;   // 测试项目数
        private string[] _testNo = new string[_testNumber];               //  测试序号
        public string[] _testItemName = new string[_testNumber];         //   上传MES测试项目名称
        public string[] _dllName = new string[_testNumber];              //   测试步骤
        public string[] _serialPort = new string[_testNumber];            //   串口名称
        public string[] _testcmd = new string[_testNumber];              //   测试指令
        public string[] _Spec = new string[_testNumber];                  // 测试比对值
        public string[] _strstarsub = new string[_testNumber];            // 截取字符串 开始位置
        public string[] _strendsub = new string[_testNumber];            // 截取关键字符串，结束位置
        //public string[] _testLimit = new string[_testNumber];          //   测试测试范围值
        public string[] _limitMax = new string[_testNumber];            //   最大值
        public string[] _limitMin = new string[_testNumber];            //   最小值
        public string[] _unit = new string[_testNumber];                //    单位
        public string[] _testerror = new string[_testNumber];             //    ERRORCODE 定义
        public string[] _testItemflag = new string[_testNumber];        //    测试标志位
        public string[] _testValue = new string[_testNumber];            //   测试值
        public string[] _testResult = new string[_testNumber];           //   测试结果 
        public int[] _retry = new int[_testNumber];  // 重测次数
        public int[] _goto = new int[_testNumber];// 复测开始位置
        public int[] _alwaystest = new int[_testNumber];// 测试FAIL后需要执行的步骤

        string[] DifferenceValue = new string[36];// Calibration 差值

        public string[,] _testSpec = new string[9, _testNumber];
        public string[] _testTitle = new string[9] { "TestName", "DllName", "Command", "StandardValue", "MAXValue", "MinValue", "Uint", "ErrorCode", "TestFlag" };
        public string[,] _rfTestVlave = new string[5, _testNumber];

        public string[] _comName = new string[10];
        public string[] _comPort = new string[10];
        public int[] _comBaudRate = new int[10];

        private int _testpass = 0;
        private int _testtotal = 0;
        private double _testyield = 0;


        private int TotalPASSCount = 0;//测项成功的个数


        public string WifiMAC = "";
        public string BTMAC = "";
        public string KeyDID = "";
        public string KeyWord = "";
        public string ApIP = "";// 获取到的连接到路由器上的IP
        public string CustomerSN = "";
        public string PCBASN = "";
        public string driver = "";

        private static string PcbaSN;//从外部写入
        private string MACCertificate;//从外部写入 截取的MAC后六位

        private string MoldID;//从MES获取工单
        #endregion 基础信息定义

        CharacterConversion charConvert = new CharacterConversion();  // 字符串转换
        DosCmd dosCmd = new DosCmd();    // cmd 调用
        SSH ssh = new SSH();
        TelnetManager telnet = new TelnetManager();

        #region Struct
        public struct TestInfo         // MES 上传信息固定项定义     
        {
            // 测试固定项
            public string SN;           // 测试条码，需要测试前清除
            public string Result;        // 测试结果，需要测试前清除
            public string ErrorCode;     // 测试不良errorcode，需要测试前清除
            public string StartTime;     // 测试开始时间，需要测试前清除
            public string EndTime;       // 测试结束时间，需要测试前清除
            public string TotalTime;          // 测试总时间
            public string Model;         // 测试机种
            public string Mode;          // 测试模式
            public string ProgramVer;    // 测试程式版本
            public string FWVer;         // 测试FW版本
            public string FixtureNumber; // 测试治具号
            public string Station;       // 测试站别
            public long Cycletime;


        }
        TestInfo testInfo = new TestInfo();
        public struct COMSET
        {
            public string PLCCOM;
            public int PLCBaudRate;

            public string ProductCOM;
            public int ProductBaudRate;

            public string BluetoothCOM;
            public int BluetoothBaudRate;

            public string LEDCOM;
            public int LEDBaudRate;

            public string NFCCOM;
            public int NFCBaudRate;

            public string IT8500COM;
            public int IT8500BaudRate;

        }
        COMSET comset = new COMSET();
        public struct MACLIST
        {
            public string foxconn_sn;
            public string product_id;
            public string altice_sn;
            public string gpon_sn;
            public string date;
            public string equip_id;
            public string hw_version;
            public string bom;
            public string sw_version;
            public string cid;
            public string mac;
            public string wifi_pw;
        }
        MACLIST mACLIST = new MACLIST();
        public struct BOSA
        {
            public string bosa_sn;
            public string bosa_pn;
            public string bosa_type;
            public string bosa_ith;
            public string bosa_imod;
            public string bosa_refpwr;
            public string bosa_tiavcc;
            public string bosa_apd_comp;
            public string bosa_apd_max_i;
            public string pin_resp;
            public string rf_oma;
            public string rf_out_target;
            public string target_er_set;
            public string bosa_impd;
            public string bosa_vapd;
            public string darkcurrent_vop;
            public string darkcurrent_vapd10;
            public string bosa_apd_resp;
        }
        BOSA bOSA = new BOSA();
        #endregion Struct

        /// <summary>
        /// 优化界面渲染
        /// </summary>
        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x02000000; // 用双缓冲绘制窗口的所有子控件
                return cp;
            }
        }
        public TestView2(int iIndex)
        {
            f1 = this;
            index = iIndex;//把index+1 作为voip通道 + 机器号
            VOIPChan = iIndex;//把index 作为voip通道 + 机器号
            InitializeComponent();
            Control.CheckForIllegalCrossThreadCalls = false;
            strExePathPre = "DUT" + (index + 1).ToString();
            label3.Text = strExePathPre + " TEST";
        }
        private void TestView2_Load(object sender, EventArgs e)
        {
            Control.CheckForIllegalCrossThreadCalls = false;

            ButtonUIInit();
            UIInit();
            DataGridViewInt("Init");
            //COMMPortInit();
            InitTimer();
            timer2.Start();
        }

        #region  定时器初始化  共用类

        Stopwatch stopwatch = new Stopwatch();
        public delegate void SetControlValue(string value);
        System.Timers.Timer timer;  // 计时器  共用类 ，记录测试时间
        public double _testTime = 0;             // 测试时间
        private void InitTimer()
        {
            //设置定时间隔(毫秒为单位)
            int interval = 100;
            timer = new System.Timers.Timer(interval);
            //设置执行一次（false）还是一直执行(true)           
            timer.AutoReset = true;
            //设置是否执行System.Timers.Timer.Elapsed事件
            timer.Enabled = true;
            //绑定Elapsed事件
            timer.Elapsed += new System.Timers.ElapsedEventHandler(TimerUp);
            timer.Stop();
        }
        private void TimerUp(object sender, System.Timers.ElapsedEventArgs e)
        {
            try
            {
                _testTime += 0.1;

                this.BeginInvoke(new SetControlValue(SetTextBoxText), _testTime.ToString());
            }
            catch (Exception ex)
            {
                ShowRecvInfor("WARN", "TimerUp 执行定时到点事件失败:" + ex.Message);
            }
        }

        /// <summary>
        /// ButtonTest 和 LEDTest 的弹窗显示及控件显示
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void timer2_Tick(object sender, EventArgs e)
        {
            if (flag == true)
            {
                showboxflag = 0;
                plShowBox.Visible = true;
                ShowBoxInit();
                if (boxButtonShow)
                {
                    button1.Visible = true;
                    button3.Visible = true;
                    button1.Focus();
                }
                else
                {
                    button3.Visible = false;
                    button1.Visible = false;
                }
                if (buttonTests != null && buttonTests.Count > 0)
                {
                    foreach (var item in buttonTests)
                    {
                        if (item.Key.Contains("WPS(short)")) { SetLabelVisible(labelWPS, true); ; SetLabelVisible(lbWPShort, true); }
                        if (item.Key.Contains("RESET(short)")) { SetLabelVisible(labelRST, true); ; SetLabelVisible(lbRSTShort, true); }
                        if (item.Key.Contains("WIFI(short)")) { SetLabelVisible(labelWIFI, true); ; SetLabelVisible(lbWIFIShort, true); }
                        if (item.Key.Contains("Serial OK")) { SetLabelVisible(labelSer, true); ; SetLabelVisible(lbSerialPort, true); }
                        if (item.Key.Contains("RMA")) { SetLabelVisible(lbRMAactive, true); ; SetLabelVisible(lbRMA_active, true); }
                        //if (item.Key.Contains("RMA debug pin active")) { SetLabelVisible(lbRMAactive, true); ; SetLabelVisible(lbRMA_active, true); }
                        //if (item.Key.Contains("RMA debug pin released")) { SetLabelVisible(lbRMAreleased, true); ; SetLabelVisible(lbRMA_released, true); }

                    }
                }
                else//LED
                {
                    SetLabelVisible(labelWPS, true); SetLabelVisible(lbWPShort, true);
                    SetLabelVisible(labelRST, true); SetLabelVisible(lbRSTShort, true);
                    SetLabelVisible(labelWIFI, true); SetLabelVisible(lbWIFIShort, true);
                    SetLabelVisible(labelSer, true); SetLabelVisible(lbSerialPort, true);
                    SetLabelVisible(lbRMAactive, true); ; SetLabelVisible(lbRMA_active, true);
                    //SetLabelVisible(lbRMAreleased, true); ; SetLabelVisible(lbRMA_released, true);
                }
                flag = false;
            }
        }
        #endregion 定时器初始化  共用类

        #region 扫码
        public delegate void SNflagChangeDelegate(bool value, int index);
        public event SNflagChangeDelegate onSNflagChange;
        private bool tbSNflag; /*= false;////输入条码是否成功Enter*/
        public bool SNFLAG
        {
            get { return tbSNflag; }
            set
            {
                tbSNflag = value;
                if (tbSNflag)
                {
                    onSNflagChange(value, index);
                }
            }
        }
        #endregion 扫码

        #region 测试过程
        public bool testflag = true;
        public bool testover = true;
        public bool comChoose = true;
        public bool testoverflag = false;
        public int sninputnumber = 0;
        MessageBoxInfo PasswordFrm;
        private void tbPLCSN_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

                Trace.WriteLine($"tbSNflag{tbSNflag}");
                if (sninputnumber == 0)
                {
                    testInfo.SN = tbSN.Text.Trim();
                    if (testInfo.SN.Length == _systemCfg.SN1Length)
                    {
                        sninputnumber++;
                        if (sninputnumber == _systemCfg.SNInputNumber)
                        {
                            sninputnumber = 0;
                            if (SNisScanedLists.Count > 0 && SNisScanedLists.Contains(testInfo.SN))
                            {
                                PasswordFrm = new MessageBoxInfo();
                                PasswordFrm.MessageBoxShow($"{testInfo.SN} \nThis Barcode has already been scanned!!!!", "Warning");
                                PasswordFrm.ShowDialog();
                                tbSN.Text = "";
                                tbSN.Focus();
                                return;
                            }
                            SNisScanedLists.Add(testInfo.SN);
                            SNFLAG = true;
                            btStart_Click(sender, e);
                        }
                        else
                        {
                            tbSN.Text = "";
                            tbSN.Focus();
                        }
                    }
                    else
                    {
                        MessageBox.Show("The barcode length is wrong! Required length:" + _systemCfg.SN2Length + ", Actual length：" + testInfo.SN.Length);

                        tbSN.Text = "";
                        tbSN.Focus();
                        sninputnumber = 0;
                    }
                }
                else if (sninputnumber == 1)
                {
                    BTMAC = tbSN.Text.Trim();
                    if (BTMAC.Length == _systemCfg.SN2Length)
                    {
                        if (BTMAC.Contains(":"))
                        {
                            BTMAC = BTMAC.Replace(":", "");
                        }
                        sninputnumber++;
                        if (sninputnumber == _systemCfg.SNInputNumber)
                        {
                            sninputnumber = 0;
                            if (SNisScanedLists.Count > 0 && SNisScanedLists.Contains(testInfo.SN))
                            {
                                MessageBoxInfo PasswordFrm = new MessageBoxInfo();
                                PasswordFrm.MessageBoxShow($"{testInfo.SN} This Barcode has already been scanned!!!!", "Warning");
                                PasswordFrm.ShowDialog();
                                tbSN.Text = "";
                                tbSN.Focus();
                                return;
                            }
                            SNisScanedLists.Add(testInfo.SN);

                            SNFLAG = true;
                            btStart_Click(sender, e);
                        }
                        else
                        {
                            tbSN.Text = "";
                            tbSN.Focus();
                        }
                    }
                    else
                    {
                        MessageBox.Show("The barcode length is wrong! Required length:" + _systemCfg.SN2Length + ", Actual length：" + BTMAC.Length);
                        tbSN.Text = "";
                        tbSN.Focus();
                        sninputnumber = 0;
                    }
                }

            }
        }

        CancellationTokenSource cts = new CancellationTokenSource();//中断线程标志
        CancellationToken token;
        private async void btStart_Click(object sender, EventArgs e)// 开始测试
        {
            try
            {
                Init();
                cts = new CancellationTokenSource();
                testInfo.SN = tbSN.Text;
                tbSN.Enabled = false;

                PcbaSN = testInfo.SN;

                ShowInfor("PcbaSN:" + PcbaSN);

                token = cts.Token;
                testInfo.Result = "FAIL";
                await Task.Run(() =>
                {
                    TestStart_Task();
                });

            }
            catch (Exception ex)
            {
                ShowRecvInfor("Fatal", ex.Message);

            }
        }
        public void Init()
        {
            stopwatch.Reset();
            stopwatch.Start();
            ShowSendInfor("Clear");
            ShowInfor("TestVer : " + this.Text);
            ShowInfor("* * * * * * * * * * 开始测试  * * * * * * * * * *");
            testInfo.SN = "";
            testInfo.EndTime = "";
            testInfo.StartTime = "";
            testInfo.ErrorCode = "NA";
            _testTime = 0;

            SNFLAG = false;

            BTMAC = "";
            KeyWord = "";
            KeyDID = "";
            WifiMAC = "";//全局的MAC值
            ApIP = "";
            PcbaSN = "";
            MACCertificate = "";//截取的MAC后六位
            MoldID = "";//截取的MAC后六位
            DataGridViewInt("Clear");
            for (int i = 0; i < _testItemName.Length; i++)
            {
                _testValue[i] = "NA";
                _testResult[i] = "NA";
            }
            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < _testNumber; j++)
                {
                    _rfTestVlave[i, j] = "NA";
                }
            }
            InterfaceRefresh.Invoke(lbTestResult, lb => { lb.BackColor = Color.Yellow; lb.Text = ""; });
            InitTimer();
            timer.Start();
            testInfo.StartTime = DateTime.Now.ToString();

        }
        public void tbSNFocus()
        {
            tbSN.Focus();
        }
        public void DisableTableLayout(bool state)
        {
            tableLayoutPanel1.Enabled = state;
        }
        public Color lbTestResultColor()
        {
            return lbTestResult.BackColor;
        }

        public void FormInit()
        {
            if (timer != null)
            {
                timer.Stop();
            }
            if (timer2 != null)
            {
                timer2.Stop();
                timer2.Start();
            }

            stopwatch.Stop();

            //ShowSendInfor("Clear");
            ShowInfor("TestVer : " + this.Text);
            ShowInfor("* * * * * * * * * * 重置测试  * * * * * * * * * *");
            cts.Cancel();//结束功能测试线程
            SNisScanedLists.Remove(tbSN.Text);
            tbSNflag = false;
            tbSN.Enabled = true;
            tbSN.Text = "";
            if (index == 0) tbSN.Focus();
            InterfaceRefresh.Invoke(lbTestResult, lb => { lb.BackColor = Color.Silver; lb.Text = ""; });
            DataGridViewInt("Clear");
        }

        #region  共用程式
        private int showboxflag = 0;//0 默认  1 LED点了pass, 2 LED点了FAIL
        public bool flag = false;
        private bool ShowBox(int step)  // 显示提示对话框  
        {
            TitleMessage(step);
            string message = " ";
            message = _testcmd[step];
            int time = Convert.ToInt32(_Spec[step]);
            flag = true;
            ShowSendInfor(message);
            lbMessage.Text = message;
            showboxflag = 0;
            for (int i = 0; i < time; i++)
            {
                if (showboxflag == 1)
                {
                    _testValue[step] = "OK";

                    return true;
                }
                else if (showboxflag == 2)
                {
                    _testValue[step] = "NG";
                    showboxflag = 0;
                    return false;

                }
                Thread.Sleep(1000);
            }
            _testValue[step] = "NG";
            showboxflag = 0;
            return false;
        }
        private bool DelayS(int step) // 延长时间ms    
        {
            TitleMessage(step);
            try
            {
                for (int i = 0; i < int.Parse(_testcmd[step]); i++)
                {
                    Thread.Sleep(1000);
                    ShowRecvInfor("- - - - - - - " + (i + 1).ToString() + " s");
                }

                _testValue[step] = "OK";
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                _testValue[step] = "NG";
                return false;
            }
        }
        private bool CheckSNrule(int step)  // check SN 规则    
        {
            TitleMessage(step);
            _testValue[step] = testInfo.SN;
            ShowRecvInfor(testInfo.SN);
            if (testInfo.SN.Contains(_Spec[step]))
            {
                return true;
            }
            return false;
        }
        private bool CheckSNLength(int step)  // check SN 长度 
        {
            TitleMessage(step);
            int length = int.Parse(_Spec[step]);
            _testValue[step] = testInfo.SN.Length.ToString();
            ShowRecvInfor(testInfo.SN);
            if (testInfo.SN.Length == length)
            {
                return true;
            }
            return false;
        }

        #endregion

        #region 机种测试
        bool TestResult;
        int teststep;
        bool boxButtonShow;
        private bool PingHostCMD(int step)               // ping 产品   
        {
            TitleMessage(step);
            try
            {
                string cmd = _testcmd[step];
                int length = int.Parse(_Spec[step]);
                for (int i = 0; i < length; i++)
                {
                    if(PingIP(cmd))
                    {
                        _testValue[step] = "OK";
                        ShowSendInfor(cmd + " - - - - -  PASS");
                        return true;
                    }
                    ShowRecvInfor(cmd + " - - - - - - - " + (i + 1).ToString() + " s");
                }
            }
            catch (Exception ex)
            {
                ShowInfor(ex.ToString());
            }
            ShowSendInfor(_testcmd[step] + " - - - - -  FAIL");
            _testValue[step] = "NG";
            return false;
        }
        private bool PingIP(string cmd)
        {
            string receive = "";
            string send = "";
            string re = "";
            string se = "";
            try
            {
                string redata = dosCmd.RunDosCmd(cmd);
                if (redata.Contains("已接收"))
                {
                    receive = charConvert.StrSplit(redata, "已接收 =", "=", 1);
                    send = charConvert.StrSplit(redata, "已发送 =", "=", 1);
                    re = receive.Split('，')[0].Trim();
                    se = send.Split('，')[0].Trim();
                }
                else if (redata.Contains("Received"))
                {
                    receive = charConvert.StrSplit(redata, "Received =", "=", 1);
                    send = charConvert.StrSplit(redata, "Sent =", "=", 1);
                    re = receive.Split(',')[0].Trim();
                    se = send.Split(',')[0].Trim();
                }
                ShowInfor($"send:{send}, receive :{receive}");

                if (re == se && !string.IsNullOrEmpty(re) && re.Trim() != "")
                {
                    return true;
                }
                
            }
            catch(Exception ex)
            {
                ShowInfor(ex.ToString());
            }
            return false;
        }
        private bool PingHostCMDDisConn(int step)               // ping 不通产品   
        {
            TitleMessage(step);
            try
            {


                string cmd = _testcmd[step];
                int length = int.Parse(_Spec[step]);
                for (int i = 0; i < length; i++)
                {
                    string redata = dosCmd.RunDosCmd(_testcmd[step]);
                    string receive = "";
                    string send = "";
                    string re = "";
                    string se = "";
                    if (redata.Contains("已接收"))
                    {
                        receive = charConvert.StrSplit(redata, "已接收 =", "=", 1);
                        send = charConvert.StrSplit(redata, "已发送 =", "=", 1);
                        re = receive.Split('，')[0].Trim();
                        se = send.Split('，')[0].Trim();
                    }
                    else if (redata.Contains("Received"))
                    {
                        receive = charConvert.StrSplit(redata, "Received =", "=", 1);
                        send = charConvert.StrSplit(redata, "Sent =", "=", 1);
                        re = receive.Split(',')[0].Trim();
                        se = send.Split(',')[0].Trim();
                    }
                    else
                    {
                        ShowRecvInfor(redata);
                        _testValue[step] = "OK";
                        return true;
                    }
                    Trace.WriteLine($"send:{send}, receive :{receive}");

                    if (re != se)
                    {
                        _testValue[step] = "OK";
                        return true;
                    }

                }
            }
            catch (Exception ex)
            {
                ShowInfor(ex.ToString());
            }
            _testValue[step] = "NG";
            return false;
        }
        private bool TelnetOpen(string hostname, string localIP, out string redata)
        {
            string message = string.Empty;
            var Child_t1 = System.Threading.Tasks.Task.Factory.StartNew(() =>
            {
                telnet.Open(hostname, 23, localIP);
                message = telnet.Read();
            });
            //等待t1执行完
            Child_t1.Wait(1500);
            redata = message;
            if (redata.Contains("#")) return true;
            else return false;
        }
        private bool TelnetConnect(int step)            // 连接产品 
        {

            TitleMessage(step);
            try
            {
                int length = int.Parse(_Spec[step]);
                string[] _testTelnetCmd = _testcmd[step].Split("&");
                if (_testTelnetCmd.Length < 2)
                    return false;
                string Host = _testTelnetCmd[0];
                string localip = _testTelnetCmd[1];
                string redata = "";
                for (int i = 0; i < length; i++)
                {
                    if (TelnetOpen(Host, localip, out redata))
                    {
                        if (redata.Contains("#"))
                        {
                            ShowSendInfor("Tenlnet Connect - - - - - - PASS");
                            if (_testTelnetCmd.Length > 2)
                            {
                                for (int j = 2; j < _testTelnetCmd.Length; j++)
                                {
                                    ShowSendInfor(_testTelnetCmd[j]);
                                    string redata2 = telnet.WriteLineAndRead(_testTelnetCmd[j], 300);
                                    Thread.Sleep(200);
                                    if (!redata2.Contains("#"))
                                    {
                                        _testValue[step] = "NG";
                                        return false;
                                    }

                                }
                            }
                            _testValue[step] = "OK";
                            return true;
                        }

                    }
                    ShowSendInfor("Tenlnet Connect - - - - - - Fail");
                    Thread.Sleep(1000);
                }
            }
            catch (Exception ex)
            {
                ShowInfor(ex.ToString());
            }
            _testValue[step] = "NG";
            return false;
        }
        private bool TelnetWriteLine(int step)            // 下指令   
        {
            TitleMessage(step);
            ShowSendInfor(_testcmd[step]);
            try
            {
                for (int i = 0; i < 5; i++)
                {
                    string s = telnet.WriteLineAndRead(_testcmd[step], 500);
                    ShowRecvInfor(s);
                    if (s.Contains("#"))
                    {
                        if (s.Contains(_Spec[step]) || _Spec[step] == "NA")
                        {
                            _testValue[step] = "OK";
                            return true;
                        }
                    }
                    Thread.Sleep(200);
                }
            }
            catch (Exception ex)
            {
                ShowInfor(ex.ToString());
            }

            _testValue[step] = "NG";
            return false;
        }
        private bool TelnetExitWriteLine(int step)            // 下指令   
        {
            TitleMessage(step);
            ShowSendInfor(_testcmd[step]);
            try
            {

                for (int i = 0; i < 5; i++)
                {
                    string s = telnet.WriteLineAndRead(_testcmd[step], 150);
                    ShowRecvInfor(s);
                    if (charConvert.CompareTestValue(s, _Spec[step], _strstarsub[step], _strendsub[step], _limitMax[step], _limitMin[step], ref _testValue[step]))
                    {
                        if (s.Contains(_Spec[step]) || _Spec[step] == "NA")
                        {
                            _testValue[step] = "OK";
                            return true;
                        }
                    }
                    Thread.Sleep(200);
                }
            }
            catch (Exception ex)
            {
                ShowInfor(ex.ToString());
            }
            _testValue[step] = "NG";
            return false;
        }
        private bool TelnetWriteLineGetValue(int step)
        {
            TitleMessage(step);
            ShowSendInfor(_testcmd[step]);
            try
            {
                string s = telnet.WriteLineAndRead(_testcmd[step], 50);//"cd /mnt/defaults/wl;md5sum nvram.nvm\r\nc40db187b011559f9e2c9834cdcf1ccd  nvram.nvm\r\n# "
                for (int i = 0; i < 5; i++)
                {
                    ShowRecvInfor(s);
                    if (s.Contains("#"))
                    {
                        //wl -i wl0 revinfo | grep -i boardrev\r\nboardrev P101\r\n#
                        if (charConvert.CompareTestValue(s, _Spec[step], _strstarsub[step], _strendsub[step], _limitMax[step], _limitMin[step], ref _testValue[step]))
                        {
                            if (Regex.Matches(s, "\r\n").Count > 1)
                                _testValue[step] = s.Split(new string[] { "\r\n" }, StringSplitOptions.RemoveEmptyEntries)[1];
                            else _testValue[step] = s;
                            return true;
                        }
                    }
                    Thread.Sleep(200);
                    s = telnet.WriteLineAndRead(_testcmd[step], 500, 50);
                }
            }
            catch (Exception ex)
            {
                ShowInfor(ex.ToString());
            }

            _testValue[step] = "NG";
            return false;
        }
        private bool SshConnect(int step)            // 连接产品 
        {

            TitleMessage(step);
            try
            {


                int length = int.Parse(_Spec[step]);
                string[] _testSSHCmd = _testcmd[step].Split("&");
                if (_testSSHCmd.Length < 2)
                    return false;
                string Host = _testSSHCmd[0].Trim();//
                Trace.WriteLine($"{Host}");
                string user = _testSSHCmd[1].Trim();
                string password = _testSSHCmd[2].Trim();
                string redata = "";
                for (int i = 0; i < length; i++)
                {
                    if (ssh.SSHLogin(Host, user, password, ref redata))
                    {
                        ShowSendInfor("SSH Connect - - - - - - PASS");
                        _testValue[step] = "OK";
                        return true;
                    }
                    ShowSendInfor("SSH Connect - - - - - - Fail");
                    Thread.Sleep(1000);
                }
            }
            catch (Exception ex)
            {
                ShowInfor(ex.ToString());
            }
            _testValue[step] = "NG";
            return false;
        }
        private bool SSHWriteLine(int step)            // 下指令   
        {
            TitleMessage(step);
            string errorlist;
            ShowSendInfor(_testcmd[step]);
            for (int i = 0; i < 5; i++)
            {
                if (ssh.UsingCreateShellStream(_testcmd[step], out errorlist))
                {
                    _testValue[step] = "OK";
                    return true;
                }

                ShowRecvInfor(errorlist);
                Thread.Sleep(200);
            }
            _testValue[step] = "NG";
            return false;
        }
        private bool SSHRestoreWriteLine(int step)            // 下指令   
        {
            TitleMessage(step);
            string errorlist;
            ShowSendInfor(_testcmd[step]);
            ShowSendInfor(_Spec[step]);
            for (int i = 0; i < 3; i++)
            {
                if (ssh.UsingCreateShellStream(_testcmd[step], comCfg_L[index].HostIP, Convert.ToInt32(_Spec[step]), out errorlist))
                {
                    ShowRecvInfor("SSH");
                    _testValue[step] = "OK";

                    ssh.Close();
                    ssh.Dispose();
                    return true;
                }

                ShowRecvInfor(errorlist);
                Thread.Sleep(200);
            }

            ssh.Close();
            ssh.Dispose();

            _testValue[step] = "NG";
            return false;
        }
        private bool SSHExitConnect(int step)            // 下指令   
        {
            TitleMessage(step);
            string errorlist = "";
            ShowSendInfor(_testcmd[step]);
            for (int i = 0; i < 5; i++)
            {
                if (ssh.UsingCreateShellStream(_testcmd[step], out errorlist))
                {
                    ShowSendInfor("SSH Exit - - - - - - PASS");
                    _testValue[step] = "OK";
                    return true;
                }

                Thread.Sleep(200);
            }
            ShowSendInfor("SSH Exit - - - - - - FAIL");
            ShowRecvInfor(errorlist);
            _testValue[step] = "NG";


            return false;
        }

        private bool CheckMD5(int step)
        {
            TitleMessage(step);
            ShowSendInfor(_testcmd[step]);
            for (int i = 0; i < 5; i++)
            {
                string s = telnet.WriteLineAndRead(_testcmd[step], 50);//"cd /mnt/defaults/wl;md5sum nvram.nvm\r\nc40db187b011559f9e2c9834cdcf1ccd  nvram.nvm\r\n# "
                ShowRecvInfor(s);
                if (s.Contains("#"))
                {
                    //wl -i wl0 revinfo | grep -i boardrev\r\nboardrev P101\r\n#
                    if (charConvert.CompareTestValue(s, _Spec[step], _strstarsub[step], _strendsub[step], _limitMax[step], _limitMin[step], ref _testValue[step]))
                    {
                        if (Regex.Matches(s, "\r\n").Count > 1)
                        {
                            string result = s.Split(new string[] { "\r\n" }, StringSplitOptions.RemoveEmptyEntries)[1];
                            string md5 = result.Split(' ')[0].Trim();
                            string md5HashGet = GetMD5HashFromFile().Trim();
                            if (md5HashGet == md5) { _testValue[step] = result; return true; }
                            _testValue[step] = result + "  md5检验失败，校验值:  " + md5HashGet;
                            return false;
                        }
                    }
                }
                Thread.Sleep(200);
            }
            _testValue[step] = "NG";
            return false;
        }
        private string GetMD5HashFromFile()
        {
            string fileName = MD5file_path;
            FileStream file = new FileStream(fileName, FileMode.Open);
            MD5 md5 = new MD5CryptoServiceProvider();
            byte[] retVal = md5.ComputeHash(file);
            file.Close();
            ASCIIEncoding enc = new ASCIIEncoding();
            return enc.GetString(retVal);

        }
        private bool GetMACList(int step)                     // 获取MAC list 信息 
        {
            TitleMessage(step);
            try
            {
                string writeKey = "serialization";
                string key = GetMesReturnMessage(_testcmd[step]);
                //<string xmlns=\"http://tempuri.org/\">OK;NP5436G3C1023324;5C7B5CCBFC5F;GR140IG;PTIN5CCBFC5F;GR140IG;3NTRGW21262S01;1.0.0;3GN9030500R27;0xe;cyan-2459-56;0;0;5054494E5CCBFC5F</string>
                if (string.IsNullOrEmpty(key))
                    return false;
                key = StrSplit(key, "<string xmlns=\"http://tempuri.org/\">");
                key = key.Substring(3);
                string[] maclists = key.Split(';');
                Array.Copy(maclists, maclistvalue, maclists.Length);
                WifiMAC = maclistvalue[1];
                string tmp = maclistvalue[12];
                MACCertificate = tmp.Length > 10 ? tmp.Substring(0,10) : "";
                MACCertificate += WifiMAC.Length > 6 ? WifiMAC.Substring(6) : "";
                ShowInfor($"MACCertificate:{MACCertificate}");
                Trace.WriteLine($"!!!!!!!!!!!!!!!!!!!!!!!!!!!!MACCertificate: {MACCertificate}");

                if (!maclistvalue[1].Contains(":"))
                {
                    string s = maclistvalue[1];
                    for (int i = 0; i < 5; i++)
                    {
                        s = s.Insert(i * 3 + 2, ":");
                    }
                    maclistvalue[1] = s;
                }
                string strDate = DateTime.Now.ToString("yyyyMMdd-HHmm");
                maclistvalue[maclistmacName.Length - 1] = strDate;
                _testValue[step] = "OK";
                return true;
            }
            catch (Exception ex)
            {
                ShowRecvInfor("ERROR", ex.ToString());
            }
            _testValue[step] = "NG";
            return false;
        }
        private bool CheckMACList(int step)                     // 获取MAC list 信息 
        {
            TitleMessage(step);
            try
            {
                if (!GetMACList(step))
                {
                    _testValue[step] = "NG";
                    return false;
                }
                string redata = telnet.WriteLineAndRead("serialization --show", 500);
                ShowRecvInfor(redata);//serialization --show\r\nsap=0\r\nproduct_id=GR140IG\r\naltice_sn=NP5436G331000007\r\nfoxconn_sn=NP5436G331000007\r\ndate=20230523-1348\r\nequip_id=GR140IG\r\nhw_version=3NTRGW21261S01\r\nbom=1.0.0\r\nsw_version=3GN9030500R20\r\ncid=0xe\r\nrf_filter=0\r\nmac=B4:9D:FD:B4:E6:7F\r\ngpon_sn=PTINFDB4E67F\r\ngpon_pw=20202020202020202020\r\nwifi_pw=orange-845-292\r\nwifi_pw_len=14\r\nwifi_ssid=\r\nwifi_ssid_len=0\r\nbosa_sn=G3422CN0753\r\nbosa_pn=RG1001-36-4025-42-HXD06\r\nbosa_type=\r\nbosa_vapd=4200\r\nbosa_ith=80\r\nbosa_imod=380\r\nbosa_impd=192\r\nbosa_refpwr=2500\r\nbosa_tiavcc=1\r\nbosa_apd_resp=92\r\nbosa_apd_comp=110\r\nbosa_apd_max_i=10\r\nbosa_rssi_gain2=75\r\nbosa_rssi_gain3=50\r\nbosa_rssi_point2=26\r\nbosa_rssi_point3=350\r\ndarkcurrent_vapd10=88\r\ndarkcurrent_vop=91\r\npin_resp=-1\r\nrf_oma=-1\r\nrf_out_target=-1\r\ntarget_er_set=2\r\n#
                for (int i = 0; i < maclistmacName.Length - 1; i++) //date没有固定值 ，不考虑
                {
                    string key = maclistmacName[i] + maclistvalue[i];
                    key = key.Split("--")[1].Trim();
                    if (!redata.Contains(key))
                    {
                        _testValue[step] = key;
                        return false;
                    }
                }

                _testValue[step] = "OK";
                return true;
            }
            catch (Exception ex)
            {
                ShowRecvInfor("ERROR", ex.ToString());
            }
            _testValue[step] = "NG";
            return false;
        }
        private bool DelateCertificates(int step)            // 写MAC 证书     
        {
            TitleMessage(step);

            string privilegesCmd = "mount -t ubifs ubi:security /security/certificates -oremount,rw";
            string pushTLScmd = _testcmd[step];
            ShowSendInfor(privilegesCmd);
            ShowSendInfor(pushTLScmd);

            string strPri = telnet.WriteLineAndRead(privilegesCmd, "#", 4000, 200);
            ShowRecvInfor(strPri);
            if (strPri.Contains("#"))
            {
                string str = telnet.WriteLineAndRead(pushTLScmd,"#",4000,200); 
                ShowRecvInfor(str);

                if (str.Contains("#"))
                {
                    str = telnet.WriteLineAndRead("ls /security/certificates/","#" , 4000, 200);

                    ShowRecvInfor(str);
                    if (!str.Contains(".pem"))
                    {
                        _testValue[step] = "OK";
                        return true;
                    }
                    _testValue[step] = "pem文件没有删除";
                }
            }
            _testValue[step] = "NG";
            return false;
        }
        private bool WriteMACCertificates(int step)            // 写MAC 证书     
        {
            TitleMessage(step);
            string cer = MACCertificate+ ".pem";
            string privilegesCmd = "mount -t ubifs ubi:security /security/certificates -oremount,rw";
            string pushTLScmd = "tftp -g -r " + cer + " -l /security/certificates/" + cer + " " + _testcmd[step];
            ShowSendInfor(privilegesCmd);
            Trace.WriteLine($"dut{index} WriteMACCertificates cmd:{pushTLScmd}");
            ShowSendInfor(pushTLScmd);
            string strPri = telnet.WriteLineAndRead(privilegesCmd, "#", 4000, 200);
            if (strPri.Contains("#"))
            {
                string str = telnet.WriteLineAndRead(pushTLScmd, "#", 4000, 200);
                ShowRecvInfor(str);
                if (str.Contains("#"))
                {
                    str = telnet.WriteLineAndRead("ls /security/certificates/", 300);
                    ShowRecvInfor(str);
                    if (str.Contains(cer))
                    {
                        _testValue[step] = "OK";
                        return true;
                    }
                }
            }

            _testValue[step] = "NG";
            return false;


        }
        private bool CheckMACCertificates(int step)            // 写MAC 证书     
        {
            TitleMessage(step);
            //string cer = _Spec[step].Trim() + MACCertificate + ".pem";//5054494E5C{MACCertificate}.pem        alticelabs-pubca-chain.pem
            string cer = MACCertificate + ".pem";
            ShowSendInfor("ls /security/certificates/");
            string str = telnet.WriteLineAndRead("ls /security/certificates/", 300);
            ShowRecvInfor(str);
            ShowRecvInfor($"需要比对的证书:{cer}", "Info");
            if (str.Contains(cer))
            {
                _testValue[step] = "OK";
                return true;
            }

            _testValue[step] = "NG";
            return false;


        }
        private bool CheckMACCertificatesSSL(int step)            // 写MAC 证书     
        {
            try
            {
                TitleMessage(step);
                string date = DateTime.Now.ToString("yyyy-MM-dd");
                //string cer = _testcmd[step].Trim() + MACCertificate + ".pem";//5054494E5C{MACCertificate}.pem        alticelabs-pubca-chain.pem
                string cer = MACCertificate + ".pem";
                ShowSendInfor($"date -s {date}");
                string readdata = telnet.WriteLineAndRead($"date -s {date}", 200);
                ShowRecvInfor(readdata);
                if (readdata.Contains("#"))
                {
                    string cmd = $"openssl verify -verbose -CAfile /security/certificates/alticelabs-pubca-chain.pem /security/certificates/{cer}";
                    ShowSendInfor(cmd);
                    readdata = telnet.WriteLineAndRead(cmd, 500);
                    ShowRecvInfor(readdata);
                    if (readdata.Contains(_Spec[step].Trim()))
                    {
                        _testValue[step] = "OK";
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                ShowRecvInfor(ex.ToString(), "Fatal");
            }

            _testValue[step] = "NG";
            return false;


        }
        private bool CompareCertificatesLength(int step)            // 写MAC 证书     
        {
            try
            {
                TitleMessage(step);
                long SourceCertificatesLength;
                long WriteCertificatesLength;
                //string cer = _testcmd[step].Trim() + MACCertificate + ".pem";
                string cer = MACCertificate + ".pem";
                if (_testcmd[step].Contains(".pem"))
                    cer = _testcmd[step].Trim();//5054494E5C{MACCertificate}.pem        alticelabs-pubca-chain.pem
                ShowInfor($"证书文件路径: {_systemCfg.CertificatePath + "\\" + cer}");
                if (File.Exists(_systemCfg.CertificatePath + "\\" + cer))
                {
                    SourceCertificatesLength = GetFileLength(_systemCfg.CertificatePath + "\\" + cer);
                    ShowInfor($"证书文件存在，且文件大小为: {SourceCertificatesLength}");
                }
                else
                {
                    ShowInfor($"证书在本地路径不存在！");
                    _testValue[step] = "本地证书路径不正确!";
                    return false;
                }

                ShowSendInfor($"ls -l security/certificates/{cer}");//ls -l security/certificates/5054494EFD<mac后6位>.pem
                string str = telnet.WriteLineAndRead($"ls -l security/certificates/{cer}", 300);
                ShowRecvInfor(str);

                if (!string.IsNullOrEmpty(str))
                {
                    string[] temp = str.Split(new char[] { ' ', '\r', '\n' });
                    string[] Str = new string[100];
                    int count = 0;
                    foreach (var item in temp)
                    {
                        if (!string.IsNullOrEmpty(item))
                            Str[count++] = item;
                    }
                    WriteCertificatesLength = Str.Length > 7 ? Convert.ToInt32(Str[7]) : -2;
                    ShowRecvInfor($"产品内导入的 {cer} 证书大小:{WriteCertificatesLength}");

                    if (WriteCertificatesLength == SourceCertificatesLength)
                    {
                        ShowInfor($"{cer} 证书产品内和本地文件大小一样！");
                        _testValue[step] = "OK";
                        return true;
                    }
                    _testValue[step] = "产品内证书和本地文件大小不一致！";
                    return false;
                }

                _testValue[step] = "获取产品内证书大小失败";
                return false;
            }
            catch (Exception ex)
            {
                ShowInfor(ex.ToString());
            }
            _testValue[step] = "NG";
            return false;
        }
        private void ShowBoxInit()
        {
            lbWPShort.Text = "NA";
            lbWPShort.BackColor = Color.Gray;
            lbWIFIShort.Text = "NA";
            lbWIFIShort.BackColor = Color.Gray;
            lbRSTShort.Text = "NA";
            lbRSTShort.BackColor = Color.Gray;
            lbSerialPort.Text = "NA";
            lbSerialPort.BackColor = Color.Gray;
            lbRMA_active.Text = "NA";
            lbRMA_active.BackColor = Color.Gray;
            lbRMA_released.Text = "NA";
            lbRMA_released.BackColor = Color.Gray;
        }
        private bool RingTest(int step)                       //  振铃测试  
        {
            TitleMessage(step);
            int chan = VOIPChan;//语音卡通道
            string message = " ";
            message = _testcmd[step];
            try
            {
                ShowSendInfor("killall voice");
                string redata = telnet.WriteLineAndRead("killall voice", 200);
                ShowRecvInfor(redata);
                ShowSendInfor(_testcmd[step]);
                redata = telnet.WriteLineAndRead(_testcmd[step], _Spec[step], 10000, 500);
                //redata = telnet.WriteLineAndRead(_testcmd[step], 10000, 500);
                ShowRecvInfor(redata);
                Thread.Sleep(1000);
                if (charConvert.CompareTestValue(redata, _Spec[step], _strstarsub[step], _strendsub[step], _limitMax[step], _limitMin[step], ref _testValue[step]))
                {
                    ShowInfor($"检查{_Spec[step]}成功!!");
                    if (vOIPAPI.Lines[chan].State != CHANNEL_STATE.CH_FREE)
                    {
                        vOIPAPI.Lines[chan].State = CHANNEL_STATE.CH_FREE;

                        _testValue[step] = "语音卡测试失败";
                        return false;
                    }
                    int haungupvolt = -1;
                    string erromessage = "";
                    while (vOIPAPI.Lines[chan].State != CHANNEL_STATE.OVER)//CHANNEL_STATE.OVER
                    {
                        bool voipResult = vOIPAPI.DoWork(chan, out haungupvolt, out erromessage);
                        ShowRecvInfor($"语音卡测试信息{erromessage}");
                        ShowRecvInfor($"voipResult:{voipResult} 下一个状态：{vOIPAPI.Lines[chan].State}");
                        if (vOIPAPI.Lines[chan].State == CHANNEL_STATE.CH_RINGDETECT)//测试完挂机电压后要重新启动
                        {
                            if (haungupvolt < 40 || haungupvolt > 55)
                            {
                                vOIPAPI.Lines[chan].State = CHANNEL_STATE.CH_FREE;

                                _testValue[step] = "语音卡测试失败;挂机电压失败";
                                return false;
                            }
                            ShowSendInfor("进入语音测试");
                            ShowSendInfor("killall voice");
                            redata = telnet.WriteLineAndRead("killall voice", 200);
                            ShowRecvInfor(redata);
                            ShowSendInfor(_testcmd[step]);
                            //redata = telnet.WriteLineAndRead(_testcmd[step], 10000, 500);
                            redata = telnet.WriteLineAndRead(_testcmd[step], _Spec[step], 10000, 500);
                            ShowRecvInfor(redata);
                            if (!charConvert.CompareTestValue(redata, _Spec[step], _strstarsub[step], _strendsub[step], _limitMax[step], _limitMin[step], ref _testValue[step]))
                            {
                                break;
                            }
                        }
                        if (vOIPAPI.Lines[chan].State == CHANNEL_STATE.CH_OFFHOOK)//振铃检测
                        {
                            if (!voipResult)//振铃3次检测失败
                            {
                                vOIPAPI.Lines[chan].State = CHANNEL_STATE.CH_FREE;

                                _testValue[step] = "语音卡测试失败;振铃检测失败";
                                return false;
                            }
                        }
                        if (!voipResult)
                        {
                            break;
                        }
                    }
                    redata = telnet.Read(50);
                    ShowRecvInfor(redata);
                    if (vOIPAPI.Lines[chan].State == CHANNEL_STATE.OVER)
                    {
                        vOIPAPI.Lines[chan].State = CHANNEL_STATE.CH_FREE;

                        _testValue[step] = "OK";
                        //先清空缓存
                        telnet.ClearReadBuffer();
                        return true;
                    }
                    vOIPAPI.Lines[chan].State = CHANNEL_STATE.CH_FREE;

                }
           
                _testValue[step] = "NG";
                showboxflag = 0;
                //先清空缓存
                telnet.ClearReadBuffer();
            }
            catch (Exception ex)
            {
                ShowInfor(ex.ToString());
            }
            return false;
        }
        private bool WebUpgradeTest(int step)                       //  振铃测试  
        {
            TitleMessage(step);
            string url = comCfg_L[index].HostIP;//用ipbox后的ip
            string errorDetail = "";
            try
            {
                string uploadfile = _systemCfg.UploadFile;
                UpgradeClass upgradeClass = new UpgradeClass();
                bool flag = upgradeClass.UpgradeTest(uploadfile, Convert.ToInt32(_Spec[step]), url, "C:\\", out errorDetail);
                ShowInfor("WebUpgradeTest      " + errorDetail);
                if (flag)
                {
                    _testValue[step] = "OK";
                    return true;
                }
            }
            catch (Exception ex)
            {
                ShowInfor(ex.ToString());
            }
            _testValue[step] = "NG";

            return false;

        }

        Dictionary<string, bool> buttonTests = new Dictionary<string, bool>();

        private bool ButtonTest(int step)       // 按键  串口测试 
        {
            TitleMessage(step);
            try
            {
                string strTempTest = _testcmd[step].Trim();
                string[] temp = _testcmd[step].Split("&");
                int time = Convert.ToInt32(_Spec[step]);

                buttonTests = new Dictionary<string, bool>();
                foreach (var item in temp)
                {
                    buttonTests.Add(item, false);
                }

                //先清空缓存
                telnet.ClearReadBuffer();
                ShowSendInfor("cat /dev/ttyAMA0 &");
                string readdata = telnet.WriteLineAndRead("cat /dev/ttyAMA0 &", 200);
                ShowRecvInfor(readdata);
                if (readdata.Contains("#"))
                {
                    ShowSendInfor("factorytest");
                    readdata = telnet.WriteLineAndRead("factorytest", 500);
                    ShowRecvInfor(readdata);
                    if (readdata.Contains("press q to exit"))
                    {
                        string redata = "";
                        boxButtonShow = false;
                        flag = true;
                        lbMessage.Text = "Button & Serial Port Test";
                        for (int i = 0; i < time ; i++)
                        {
                            redata = telnet.Read(50);
                            if(redata.Contains("WPS(short)") || redata.Contains("RESET(short)") || redata.Contains("WIFI(short)")|| redata.Contains("Serial OK") || redata.Contains("RMA"))
                            {
                                ShowRecvInfor(redata);
                                if (redata.Contains("WPS(short)"))
                                {
                                    InterfaceRefresh.Invoke(lbWPShort, lb => { lb.Text = "PASS"; lb.BackColor = Color.Green; });
                                    ShowInfor("==WPS(short)== - - - - - - - PASS");
                                    buttonTests["WPS(short)"] = true;
                                }
                                if (redata.Contains("RESET(short)"))
                                {
                                    InterfaceRefresh.Invoke(lbRSTShort, lb => { lb.Text = "PASS"; lb.BackColor = Color.Green; });
                                    ShowInfor("===RESET(short)== - - - - - - - PASS");
                                    buttonTests["RESET(short)"] = true;
                                }
                                if (redata.Contains("WIFI(short)"))
                                {
                                    InterfaceRefresh.Invoke(lbWIFIShort, lb => { lb.Text = "PASS"; lb.BackColor = Color.Green; });
                                    ShowInfor("===WIFI(short)== - - - - - - - PASS");
                                    buttonTests["WIFI(short)"] = true;
                                }
                                if (redata.Contains("Serial OK"))
                                {
                                    InterfaceRefresh.Invoke(lbSerialPort, lb => { lb.Text = "PASS"; lb.BackColor = Color.Green; });
                                    ShowInfor("Serial Test - - - - - - - PASS");
                                    buttonTests["Serial OK"] = true;
                                }
                                if (redata.Contains("RMA"))
                                {
                                    InterfaceRefresh.Invoke(lbRMA_active, lb => { lb.Text = "PASS"; lb.BackColor = Color.Green; });
                                    ShowInfor("RMA debug pin - - - - - - - PASS");
                                    buttonTests["RMA"] = true;
                                }

                                int count = 0;
                                foreach (var item in buttonTests)
                                {
                                    if (item.Value) count++;
                                }

                                if (count >= buttonTests.Count)
                                {
                                    redata = telnet.WriteLineAndRead("q", 200);
                                    ShowRecvInfor(redata);
                                    flag = false;
                                    plShowBox.Visible = false;
                                    Thread.Sleep(1000);
                                    _testValue[step] = "OK";
                                    return true;
                                }
                            }
                            
                            
                        }
                    }
                }
                readdata = telnet.WriteLineAndRead("q", 200);
                ShowRecvInfor(readdata);
                Trace.WriteLine("flag: " + flag);
            }
            catch (Exception ex)
            {
                ShowInfor(ex.ToString());
            }
            flag = false;
            plShowBox.Visible = false;
            _testValue[step] = "NG";
            return false;
        }
        private bool LEDTest(int step)         //  LED 常亮 人工检测 
        {
            TitleMessage(step);

            buttonTests = new Dictionary<string, bool>();
            showboxflag = 0;
            boxButtonShow = true;
            flag = true;
            try
            {

                int time = Convert.ToInt32(_Spec[step]);
                
                lbMessage.Text = _testcmd[step];
                ShowSendInfor("cat /dev/ttyAMA0 &");
                string redata = telnet.WriteLineAndRead("cat /dev/ttyAMA0 &", 200);
                ShowRecvInfor(redata);
                ShowSendInfor("factorytest");
                redata = telnet.WriteLineAndRead("factorytest");
                ShowRecvInfor(redata);
                if (redata.Contains("press q to exit"))
                {
                    //if (redata.Contains("#"))
                    Thread.Sleep(1000);
                    ShowSendInfor("echo 255 > /sys/class/leds/INTERNET/brightness");
                    redata = telnet.WriteLineAndRead("echo 255 > /sys/class/leds/INTERNET/brightness");
                    ShowRecvInfor(redata);
                    ShowSendInfor("echo 255 > /sys/class/leds/PON/brightness");
                    redata = telnet.WriteLineAndRead("echo 255 > /sys/class/leds/PON/brightness");
                    ShowRecvInfor(redata);
                    ShowSendInfor("echo 255 > /sys/class/leds/VOIP/brightness");
                    redata = telnet.WriteLineAndRead("echo 255 > /sys/class/leds/VOIP/brightness");
                    ShowRecvInfor(redata);
                    ShowSendInfor("echo 255 > /sys/class/leds/WIFI/brightness");
                    redata = telnet.WriteLineAndRead("echo 255 > /sys/class/leds/WIFI/brightness");
                    ShowRecvInfor(redata);
                    ShowSendInfor("echo 255 > /sys/class/leds/WPS/brightness");
                    redata = telnet.WriteLineAndRead("echo 255 > /sys/class/leds/WPS/brightness");
                    ShowRecvInfor(redata);
                    for (int i = 0; i < time; i++)
                    {
                        if (showboxflag == 1)
                        {
                            redata = telnet.WriteLineAndRead("q", 200);
                            ShowRecvInfor(redata);
                            _testValue[step] = "OK";
                            showboxflag = 0;
                            return true;
                        }
                        else if (showboxflag == 2)
                        {
                            redata = telnet.WriteLineAndRead("q", 200);
                            ShowRecvInfor(redata);
                            _testValue[step] = "NG";
                            showboxflag = 0;
                            boxButtonShow = false;
                            return false;

                        }
                        Thread.Sleep(500);
                    }
                    redata = telnet.WriteLineAndRead("q", 200);
                    ShowRecvInfor(redata);
                    _testValue[step] = "time out";
                    flag = false;
                    showboxflag = 0;
                    boxButtonShow = false;
                    return false;
                }
                redata = telnet.WriteLineAndRead("q", 200);
                ShowRecvInfor(redata);
            }
            catch (Exception ex)
            {
                ShowInfor(ex.ToString());
            }
            flag = false;
            _testValue[step] = "NG";
            showboxflag = 0;
            boxButtonShow = false;
            return false;
        }
        private bool USBTest(int step)        // USxB 及生成security nvram 测试
        {
            TitleMessage(step);
            ShowSendInfor("cat /dev/ttyAMA0 &");
            try
            {
                string redata = telnet.WriteLineAndRead("cat /dev/ttyAMA0 &", 200);

                ShowRecvInfor(redata);
                ShowSendInfor("factorytest");
                redata = telnet.WriteLineAndRead("factorytest", "press q to exit", 4000, 200);

                ShowRecvInfor(redata);
                if (redata.Contains("press q to exit"))
                {
                    for (int i = 0; i < 3; i++)
                    {
                        ShowSendInfor(_testcmd[step]);
                        telnet.WriteLine(_testcmd[step]);
                        redata = telnet.Read(_Spec[step], 20000, 200);
                        ShowRecvInfor(redata);
                        if (charConvert.CompareTestValue(redata, _Spec[step], _strstarsub[step], _strendsub[step], _limitMax[step], _limitMin[step], ref _testValue[step]))
                        {
                            redata = telnet.WriteLineAndRead("q", 200);
                            telnet.ClearReadBuffer();
                            ShowRecvInfor(redata);
                            return true;
                        }
                    }
                }
                redata = telnet.WriteLineAndRead("q", 200);
                telnet.ClearReadBuffer();
                ShowRecvInfor(redata);
            }
            catch (Exception ex)
            {
                ShowInfor(ex.ToString());
            }
            _testValue[step] = "NG";
            return false;
        }
        private bool WriteAlticelabsCertificates(int step)     //   写  Alticelabs  证书
        {
            TitleMessage(step);
            string pushTLScmd = "tftp -g -r " + _Spec[step] + " -l /security/certificates/" + _Spec[step] + " " + _testcmd[step];
            ShowSendInfor(pushTLScmd);
            string privilegesCmd = "mount -t ubifs ubi:security /security/certificates -oremount,rw";
            ShowSendInfor(privilegesCmd);
            string strPri = telnet.WriteLineAndRead(privilegesCmd, 300);
            if (strPri.Contains("#"))
            {
                string str = telnet.WriteLineAndRead(pushTLScmd, 300);
                ShowRecvInfor(str);
                if (str.Contains("#"))
                {
                    str = telnet.WriteLineAndRead("ls /security/certificates/", 300);
                    ShowRecvInfor(str);
                    if (str.Contains(_Spec[step]))
                    {
                        _testValue[step] = "OK";
                        return true;
                    }
                }
            }

            _testValue[step] = "NG";
            return false;


        }
        private bool WriteMACList(int step)                   // 写 MAC list 信息 
        {
            TitleMessage(step);
            try
            {
                string cmd = "serialization";
                for (int i = 0; i < maclistmacName.Length; i++)
                {
                    cmd += " " + maclistmacName[i] + maclistvalue[i];
                }
                ShowInfor(cmd);
                string redata = telnet.WriteLineAndRead(cmd, 300);
                ShowRecvInfor(redata);
                if (redata.Contains("#"))
                {
                    ShowSendInfor("serialization --show");
                    redata = telnet.WriteLineAndRead("serialization --show", 500);
                    ShowRecvInfor(redata);//serialization --show\r\nsap=0\r\nproduct_id=GR140IG\r\naltice_sn=NP5436G331000007\r\nfoxconn_sn=NP5436G331000007\r\ndate=20230523-1348\r\nequip_id=GR140IG\r\nhw_version=3NTRGW21261S01\r\nbom=1.0.0\r\nsw_version=3GN9030500R20\r\ncid=0xe\r\nrf_filter=0\r\nmac=B4:9D:FD:B4:E6:7F\r\ngpon_sn=PTINFDB4E67F\r\ngpon_pw=20202020202020202020\r\nwifi_pw=orange-845-292\r\nwifi_pw_len=14\r\nwifi_ssid=\r\nwifi_ssid_len=0\r\nbosa_sn=G3422CN0753\r\nbosa_pn=RG1001-36-4025-42-HXD06\r\nbosa_type=\r\nbosa_vapd=4200\r\nbosa_ith=80\r\nbosa_imod=380\r\nbosa_impd=192\r\nbosa_refpwr=2500\r\nbosa_tiavcc=1\r\nbosa_apd_resp=92\r\nbosa_apd_comp=110\r\nbosa_apd_max_i=10\r\nbosa_rssi_gain2=75\r\nbosa_rssi_gain3=50\r\nbosa_rssi_point2=26\r\nbosa_rssi_point3=350\r\ndarkcurrent_vapd10=88\r\ndarkcurrent_vop=91\r\npin_resp=-1\r\nrf_oma=-1\r\nrf_out_target=-1\r\ntarget_er_set=2\r\n#
                    for (int i = 0; i < maclistmacName.Length; i++)
                    {
                        string key = maclistmacName[i] + maclistvalue[i];
                        key = key.Split("--")[1].Trim();
                        if (!key.Contains("date") && !redata.Contains(key))
                        {
                            _testValue[step] = key;
                            return false;
                        }
                    }
                }
                _testValue[step] = "OK";
                return true;
            }
            catch (Exception ex)
            {
                ShowRecvInfor("ERROR", ex.ToString());
            }
            _testValue[step] = "NG";
            return false;
        }
        private bool WriteBOSA(int step)                  // 写BOSA 参数
        {
            TitleMessage(step);
            try
            {
                for (int i = 0; i < bosavalue.Length; i++)
                {
                    string cmd = "serialization " + BosaName[i] + bosavalue[i];
                    ShowInfor(cmd);
                    telnet.WriteLine(cmd);
                    string redata = telnet.Read(_Spec[step], 8000, 50);
                    ShowRecvInfor(redata);
                    if (!redata.Contains(_Spec[step]))
                    {
                        _testValue[step] = "NG";
                        return false;
                    }
                }

                string redata2 = telnet.WriteLineAndRead("serialization --show", 500);
                ShowRecvInfor(redata2);//serialization --show\r\nsap=0\r\nproduct_id=GR140IG\r\naltice_sn=NP5436G331000007\r\nfoxconn_sn=NP5436G331000007\r\ndate=20230523-1348\r\nequip_id=GR140IG\r\nhw_version=3NTRGW21261S01\r\nbom=1.0.0\r\nsw_version=3GN9030500R20\r\ncid=0xe\r\nrf_filter=0\r\nmac=B4:9D:FD:B4:E6:7F\r\ngpon_sn=PTINFDB4E67F\r\ngpon_pw=20202020202020202020\r\nwifi_pw=orange-845-292\r\nwifi_pw_len=14\r\nwifi_ssid=\r\nwifi_ssid_len=0\r\nbosa_sn=G3422CN0753\r\nbosa_pn=RG1001-36-4025-42-HXD06\r\nbosa_type=\r\nbosa_vapd=4200\r\nbosa_ith=80\r\nbosa_imod=380\r\nbosa_impd=192\r\nbosa_refpwr=2500\r\nbosa_tiavcc=1\r\nbosa_apd_resp=92\r\nbosa_apd_comp=110\r\nbosa_apd_max_i=10\r\nbosa_rssi_gain2=75\r\nbosa_rssi_gain3=50\r\nbosa_rssi_point2=26\r\nbosa_rssi_point3=350\r\ndarkcurrent_vapd10=88\r\ndarkcurrent_vop=91\r\npin_resp=-1\r\nrf_oma=-1\r\nrf_out_target=-1\r\ntarget_er_set=2\r\n#
                for (int i = 0; i < bosavalue.Length; i++)
                {
                    string key = BosaName[i] + bosavalue[i];
                    key = key.Split("--")[1].Trim();
                    if (!key.Contains("bosa_type") && !redata2.Contains(key))
                    {
                        _testValue[step] = key;
                        return false;
                    }
                }

                _testValue[step] = "OK";
                return true;
            }
            catch (Exception ex)
            {
                ShowInfor(ex.ToString());
            }
            _testValue[step] = "NG";
            return false;
        }
        private bool CheckBOSAMESCompare(int step)                  // 写BOSA 参数
        {
            TitleMessage(step);
            string key = "";
            string error = "NG";
            bool testFailFlag = false;
            if (!GetBOSAList(_testcmd[step]))
            {
                _testValue[step] = "NG";
                ShowInfor("从MES获取BOSA值失败!");
                return false;
            }
            for (int i = 13; i < bosavalue.Length; i++)
            {
                key = BosaName[i] + bosavalue[i] + "      " + bosavalueMesCompare[i - 13];
                if (bosavalue[i].Trim() == bosavalueMesCompare[i - 13].Trim())
                {
                    key += $"\r检查{BosaName[i]}值\r和MES数据库一致!\r\n";
                }
                else
                {
                    key += $"\r检查{BosaName[i]}值\r和MES数据库不一致，请注意!\r\n";
                    testFailFlag = true;
                    error = "bosa处理与MES处理结果检查失败";
                }
                ShowInfor(key);
            }

            //key = BosaName[12] + bosavalue[12] + "     2";
            //if (bosavalue[12].Trim() != "2")
            //{
            //    key += $"\r检查{BosaName[12]}2不一致!\r\n";

            //    error = "bosa值不为固定值2";
            //    testFailFlag = true;
            //}
            //else key += $"\r检查{BosaName[12]}2一致!\r\n";

            key = BosaName[12] + bosavalue[12] + "     4";
            if (bosavalue[12].Trim() != "4")
            {
                key += $"\r检查{BosaName[12]}4不一致!\r\n";

                error = "bosa值不为固定值4";
                testFailFlag = true;
            }
            else key += $"\r检查{BosaName[12]}4一致!\r\n";
            ShowInfor(key);


            if (testFailFlag)
            {
                _testValue[step] = error;
                return false;
            }
            _testValue[step] = "OK";
            return true;
        }
        /// <summary>
        /// 四舍五入注意
        /// https://blog.csdn.net/qq_39956202/article/details/107837263
        /// </summary>
        /// <param name="cmd"></param>
        /// <returns></returns>
        private bool GetBOSAList(string cmd)                     // 获取MAC list 信息 
        {
            try
            {
                string key = GetMesReturnMessage(cmd);
                //string key = "<string xmlns=\"http://tempuri.org/\">

                key = StrSplit(key, "<string xmlns=\"http://tempuri.org/\">");
                key = key.Substring(3);//去掉ok
                // G3423300059;PA6-GPON-ONU-BOSA-IT-250;PA6; 80; 380; 2500; 1; 110; 10; -1; -1; -1; 1; 227.42; 42; 9.5; 0.94; 10.11 </ string > ";
                // G3423300059;PA6-GPON-ONU-BOSA-IT-250;PA6; 80; 380; 2500; 1; 110; 10; -1; -1; -1; 2; 155.03; 42; 10.55; 1.07; 9.86; 155; 4200; 106; 107; 89
                string[] bosalist = new string[25];
                bosalist = key.Split(";");
                Array.ConstrainedCopy(bosalist, 0, bosavalue, 0, 18);
                Array.ConstrainedCopy(bosalist, 18, bosavalueMesCompare, 0, 5);

                if (string.IsNullOrEmpty(key))
                    return false;

                double value = 0;
                if (maclistvalue[8] == "0xe")
                {
                    value = double.Parse(bosavalue[13]);
                    value = Math.Round(value, MidpointRounding.AwayFromZero);
                    bosavalue[13] = value.ToString();

                    value = double.Parse(bosavalue[14]);
                    value = value * 100;
                    value = Math.Round(value, MidpointRounding.AwayFromZero);
                    bosavalue[14] = value.ToString();

                    value = double.Parse(bosavalue[15]);
                    value = value * 10;
                    value = Math.Round(value, MidpointRounding.AwayFromZero);
                    bosavalue[15] = value.ToString();

                    value = double.Parse(bosavalue[16]);
                    value = value * 100;
                    value = Math.Round(value, MidpointRounding.AwayFromZero);
                    bosavalue[16] = value.ToString();

                    value = double.Parse(bosavalue[17]);
                    value = value * 9;
                    value = Math.Round(value, MidpointRounding.AwayFromZero);
                    bosavalue[17] = value.ToString();
                }
                else if (maclistvalue[8] == "0x2")
                {
                    value = double.Parse(bosavalue[13]);
                    value = Math.Round(value, MidpointRounding.AwayFromZero);
                    bosavalue[13] = value.ToString();

                    value = double.Parse(bosavalue[14]);
                    value = value * 100;
                    value = Math.Round(value, MidpointRounding.AwayFromZero);
                    bosavalue[14] = value.ToString();

                    value = double.Parse(bosavalue[15]);
                    value = value * 10;
                    value = Math.Round(value, MidpointRounding.AwayFromZero);
                    bosavalue[15] = value.ToString();

                    value = double.Parse(bosavalue[16]);
                    value = value * 100;
                    value = Math.Round(value, MidpointRounding.AwayFromZero);
                    bosavalue[16] = value.ToString();

                    value = double.Parse(bosavalue[17]);
                    value = value * 9;
                    value = Math.Round(value, MidpointRounding.AwayFromZero);
                    bosavalue[17] = value.ToString();
                }
                else
                {
                    //_testValue[step] = "国别不对";
                    ShowInfor("从mes获取bosa值处理失败，国别不对!");
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                ShowRecvInfor("ERROR", ex.ToString());
            }
            return false;
        }
        private bool CheckBOSA(int step)                  // Check BOSA 参数
        {
            TitleMessage(step);
            try
            {
                if (!GetBOSAList(_testcmd[step]))
                {
                    _testValue[step] = "NG";
                    return false;
                }
                string redata = telnet.WriteLineAndRead("serialization --show", 500);
                ShowRecvInfor(redata);//serialization --show\r\nsap=0\r\nproduct_id=GR140IG\r\naltice_sn=NP5436G331000007\r\nfoxconn_sn=NP5436G331000007\r\ndate=20230523-1348\r\nequip_id=GR140IG\r\nhw_version=3NTRGW21261S01\r\nbom=1.0.0\r\nsw_version=3GN9030500R20\r\ncid=0xe\r\nrf_filter=0\r\nmac=B4:9D:FD:B4:E6:7F\r\ngpon_sn=PTINFDB4E67F\r\ngpon_pw=20202020202020202020\r\nwifi_pw=orange-845-292\r\nwifi_pw_len=14\r\nwifi_ssid=\r\nwifi_ssid_len=0\r\nbosa_sn=G3422CN0753\r\nbosa_pn=RG1001-36-4025-42-HXD06\r\nbosa_type=\r\nbosa_vapd=4200\r\nbosa_ith=80\r\nbosa_imod=380\r\nbosa_impd=192\r\nbosa_refpwr=2500\r\nbosa_tiavcc=1\r\nbosa_apd_resp=92\r\nbosa_apd_comp=110\r\nbosa_apd_max_i=10\r\nbosa_rssi_gain2=75\r\nbosa_rssi_gain3=50\r\nbosa_rssi_point2=26\r\nbosa_rssi_point3=350\r\ndarkcurrent_vapd10=88\r\ndarkcurrent_vop=91\r\npin_resp=-1\r\nrf_oma=-1\r\nrf_out_target=-1\r\ntarget_er_set=2\r\n#
                for (int i = 0; i < bosavalue.Length; i++)
                {
                    string key = BosaName[i] + bosavalue[i];
                    key = key.Split("--")[1].Trim();
                    if (!key.Contains("bosa_type") && !redata.Contains(key))
                    {
                        _testValue[step] = key;
                        return false;
                    }
                }

                _testValue[step] = "OK";
                return true;
            }
            catch (Exception ex)
            {
                ShowInfor(ex.ToString());
            }
            _testValue[step] = "NG";
            return false;
        }

        #region LED分析仪
        LED_Analyzer ledAnalyzer = new LED_Analyzer();
        private bool Led_RGB_HSITest(int step)
        {
            TitleMessage(step);
            int time = Convert.ToInt32(_Spec[step]);
            string cmd = _testcmd[step];
            string[] Valuemax = _limitMax[step].Split('/');
            string[] Valuemin = _limitMin[step].Split('/');
            int[] RGBmax = new int[3];
            int[] RGBmin = new int[3];
            int[] RGB = new int[3];
            for (int i = 0; i < 3; i++)
            {
                RGBmax[i] = Convert.ToInt32(Valuemax[i]);
                RGBmin[i] = Convert.ToInt32(Valuemin[i]);
            }
            for (int i = 0; i < 3; i++)
            {
                ShowInfor(cmd);
                //LEDSport.WriteLine(cmd);
                string str = LEDSport.ReceiveReturnData(cmd, time);
                _testValue[step] = str;
                ShowRecvInfor(str);
                RGB = ledAnalyzer.LED_GetRGBIOrHSI(str);

                if (RGBmax[0] >= RGB[0] && RGB[0] >= RGBmin[0])
                {
                    if (RGBmax[1] >= RGB[1] && RGB[1] >= RGBmin[1])
                    {
                        if (RGBmax[2] >= RGB[2] && RGB[2] >= RGBmin[2])
                        {
                            return true;
                        }

                    }

                }

            }

            return false;

        }
        private bool Led_GetSingleParameter(int step)
        {
            TitleMessage(step);

            int Valuemax = Convert.ToInt32(_limitMax[step].Split(','));
            int Valuemin = Convert.ToInt32(_limitMin[step].Split(','));
            int value = 0;
            ShowInfor(_testcmd[step]);
            string str = LEDSport.ReceiveReturnData(_testcmd[step], 100);
            _testValue[step] = str;
            ShowRecvInfor(str);
            value = ledAnalyzer.LED_GetSingleParameter(str);
            if (Valuemax >= value && value >= Valuemin)
            {
                return true;
            }

            return false;
        }
        #endregion

        #endregion

        #region  测试框架结构
        private void DataGridViewInt(string status)
        {
            int index = 0;
            for (int i = 0; i < _testItemName.Length; i++)
            {
                if (_testItemName[i] == "" || _testItemName[i] == null)
                {
                    break;
                }
                if (status == "Clear")
                {
                    index = i;
                }
                else if (status == "Init")
                {
                    index = this.dataGridView1.Rows.Add();
                }
                else
                {

                    break;
                }
                this.dataGridView1.Rows[index].Cells[0].Value = index.ToString();
                this.dataGridView1.Rows[index].Cells[1].Value = _testItemName[index];

                this.dataGridView1.Rows[index].Cells[2].Value = "";
                this.dataGridView1.Rows[index].Cells[3].Value = "";
                this.dataGridView1.Rows[index].Cells[4].Value = "";

                this.dataGridView1.Rows[index].DefaultCellStyle.BackColor = Color.White;
            }

        }
        private void TitleMessage(int step)
        {
            testInfo.Cycletime = stopwatch.ElapsedMilliseconds;
            ShowInfor("- - - - - - - -   Step" + step + ": " + _testItemName[step] + "  - - - - - - - - - ");
            ShowInfor("Spec : " + _Spec[step]);
            ShowInfor("Limit : " + _limitMax[step] + ":" + _limitMin[step]);
            ShowInfor("Unit : " + _unit[step]);
            ShowInfor("CMD : " + _testcmd[step]);
        }
        private void ShowTestResult()
        {
            long testtime = stopwatch.ElapsedMilliseconds;
            testtime = testtime - testInfo.Cycletime;
            if (!this.dataGridView1.IsDisposed)
            {

                this.dataGridView1.Rows[teststep].Cells[2].Value = _testValue[teststep];
                this.dataGridView1.Rows[teststep].Cells[3].Value = _testResult[teststep]; ;
                this.dataGridView1.Rows[teststep].Cells[4].Value = ((double)testtime / 1000).ToString();
                if (TestResult == true)
                {
                    this.dataGridView1.Rows[teststep].DefaultCellStyle.BackColor = Color.White;
                }
                else
                {
                    this.dataGridView1.Rows[teststep].DefaultCellStyle.BackColor = Color.Red;
                }
                this.dataGridView1.CurrentCell = this.dataGridView1.Rows[teststep].Cells[0];
            }
        }
        private void TestResultJudge(bool restule, int step)
        {
            
            if (restule == true)
            {
                _testResult[step] = "PASS";
            }
            else
            {
                _testResult[step] = "FAIL";
                testInfo.ErrorCode = _testerror[step];
            }
            if (!cts.IsCancellationRequested)
            {
                ShowInfor("Value : " + _testValue[step]);
                ShowInfor("Result : " + _testResult[step]);
                TestResult = restule;
                teststep = step;
                Thread dt = new Thread(new ThreadStart(ShowTestResult));
                dt.IsBackground = true;
                dt.Start();
            }
            
        }   
        private void CancelTest(int step)
        {
            ShowSendInfor("- - - - - - - -   TestItem" + step + ": " + _testItemName[step] + "  - - - - - - - - - ");
            ShowSendInfor("CancelTest.......");
            _testValue[step] = "NA";
            _testResult[step] = "cancle";
            teststep = step;
            Thread.Sleep(200);
            Thread dt = new Thread(new ThreadStart(GridViewCancel));
            dt.IsBackground = true;
            dt.Start();

        }
        public void GridViewCancel()
        {
            this.dataGridView1.Rows[teststep].Cells[2].Value = _testValue[teststep];
            this.dataGridView1.Rows[teststep].Cells[3].Value = _testResult[teststep];
            this.dataGridView1.Rows[teststep].Cells[4].Value = "0";

            this.dataGridView1.Rows[teststep].DefaultCellStyle.BackColor = Color.Gray;
            this.dataGridView1.CurrentCell = this.dataGridView1.Rows[teststep].Cells[0];
        }
        private void TestStart_Task()
        {
            try
            {
                #region 功能测试
                Trace.WriteLine("token.IsCancellationRequested   " + token.IsCancellationRequested);
                int length = 0;
                int testtime = 0;

                for (int i = 0; i < _dllName.Length; i++)
                {
                    if (_dllName[i] == null || _dllName[i] == "")
                    {
                        length = i;
                        break;
                    }
                }
                for (int i = 0; !token.IsCancellationRequested && i < length;)
                {
                    if (token.IsCancellationRequested)
                    {
                        testoverflag = false;
                        break;
                    }
                    if (_testItemflag[i] != "0")
                    {
                        string step = _dllName[i];
                        if (_testItemName[i].ToLower().Contains("writepcbasn") || _testItemName[i].ToLower().Contains("checkpcbasn"))
                        {
                            if (!PcbaSN.Contains(":"))
                            {
                                string s = PcbaSN;
                                for (int k = 0; k < 5; k++)
                                {
                                    s = s.Insert(k * 3 + 2, ":");
                                }
                                PcbaSN = s;
                            }
                        }
                        while (!string.IsNullOrEmpty(_testcmd[i]) && _testcmd[i].Contains("{") && _testcmd[i].Contains("}"))
                        {
                            string verName = GetMidStr(_testcmd[i], "{", "}");
                            ShowInfor("verName: " + verName);
                            if(verName == "MACCertificate")
                                _testcmd[i] = GetMidStr(_testcmd[i], null, "{") + MACCertificate + GetMidStr(_testcmd[i], "}", null);
                            if(verName == "PcbaSN")
                                _testcmd[i] = GetMidStr(_testcmd[i], null, "{") + PcbaSN + GetMidStr(_testcmd[i], "}", null);
                        }
                        while (!string.IsNullOrEmpty(_Spec[i]) && _Spec[i].Contains("{") && _Spec[i].Contains("}"))
                        {
                            string verName = GetMidStr(_Spec[i], "{", "}");
                            if (verName == "MACCertificate")
                                _Spec[i] = GetMidStr(_Spec[i], null, "{") + MACCertificate + GetMidStr(_Spec[i], "}", null);
                            if (verName == "PcbaSN")
                                _Spec[i] = GetMidStr(_Spec[i], null, "{") + PcbaSN + GetMidStr(_Spec[i], "}", null);
                        }
                        try
                        {
                            Trace.WriteLine(step);
                            switch (step)
                            {
                                case "CheckSNrule": TestResultJudge(CheckSNrule(i), i); break;
                                case "CheckSNLength": TestResultJudge(CheckSNLength(i), i); break;
                                case "MESTest":
                                    if (_systemCfg.TestMode.Contains("debug"))
                                    {
                                        CancelTest(i);
                                    }
                                    else
                                    {
                                        TestResultJudge(MESTest(i), i);
                                    }
                                    break;

                                case "MESCheckRoute":
                                    if (_systemCfg.TestMode.Contains("debug"))
                                    {
                                        CancelTest(i);
                                    }
                                    else
                                    {
                                        TestResultJudge(MESCheckRoute(i), i);
                                    }
                                    break;
                                case "MESUpLoad":
                                    if (_systemCfg.TestMode.Contains("debug"))
                                    {
                                        CancelTest(i);
                                    }
                                    else
                                    {
                                        TestResultJudge(MESUpLoad(i), i);
                                    }
                                    break;
                                case "MESUpFile": TestResultJudge(MESUpFile(i), i); break;
                                case "MESGetKeyValue": TestResultJudge(MESGetKeyValue(i), i); break;
                                case "MESWoInputSN": TestResultJudge(MESWoInputSN(i), i); break;
                                case "ShowBox": TestResultJudge(ShowBox(i), i); break;
                                case "DelayS": TestResultJudge(DelayS(i), i); break;
                                case "PingHostCMD": TestResultJudge(PingHostCMD(i), i); break;
                                case "PingHostCMDDisConn": TestResultJudge(PingHostCMDDisConn(i), i); break;
                                case "TelnetConnect": TestResultJudge(TelnetConnect(i), i); break; // telnet.ClearReadBuffer(); break;
                                case "TelnetWriteLine": TestResultJudge(TelnetWriteLine(i), i); break;//telnet.ClearReadBuffer(); break;
                                case "TelnetWriteLineGetValue": TestResultJudge(TelnetWriteLineGetValue(i), i);  break;//telnet.ClearReadBuffer(); break;
                                case "TelnetExitWriteLine": TestResultJudge(TelnetExitWriteLine(i), i); break;

                                case "SSHConnect": TestResultJudge(SshConnect(i), i); break;
                                case "SSHWriteLineGetValue": TestResultJudge(SSHWriteLine(i), i); break;
                                case "SSHRestoreWriteLine": TestResultJudge(SSHRestoreWriteLine(i), i); break;
                                case "SSHExitConnect": TestResultJudge(SSHExitConnect(i), i); break;

                                case "GetMACList": TestResultJudge(GetMACList(i), i); break;
                                case "CheckMACList": TestResultJudge(CheckMACList(i), i); break;
                                case "CheckBOSAMESCompare": TestResultJudge(CheckBOSAMESCompare(i), i); break;
                                case "DelateCertificates": TestResultJudge(DelateCertificates(i), i); break;
                                case "WriteMACCertificates": TestResultJudge(WriteMACCertificates(i), i); break;
                                case "CheckMACCertificates": TestResultJudge(CheckMACCertificates(i), i); break;
                                case "CompareCertificatesLength": TestResultJudge(CompareCertificatesLength(i), i); break;
                                case "CheckMACCertificatesSSL": TestResultJudge(CheckMACCertificatesSSL(i), i); break;
                                case "WriteAlticelabsCertificates": TestResultJudge(WriteAlticelabsCertificates(i), i); break; // telnet.ClearReadBuffer(); break;
                                case "RingTest": TestResultJudge(RingTest(i), i); /*break;*/  telnet.ClearReadBuffer(); break;
                                case "ButtonTest": TestResultJudge(ButtonTest(i), i); /*break;*/  telnet.ClearReadBuffer(); break;
                                case "LEDTest": TestResultJudge(LEDTest(i), i);/* break;*/  telnet.ClearReadBuffer(); break;
                                case "USBTest": TestResultJudge(USBTest(i), i); /*break;*/  telnet.ClearReadBuffer(); break;
                                case "WriteMACList": TestResultJudge(WriteMACList(i), i); break;
                                case "WriteBOSA": TestResultJudge(WriteBOSA(i), i); break;
                                case "CheckBOSA": TestResultJudge(CheckBOSA(i), i); break;
                                case "Led_RGB_HSITest": TestResultJudge(Led_RGB_HSITest(i), i); break;
                                case "Led_GetSingleParameter": TestResultJudge(Led_GetSingleParameter(i), i); break;

                                case "PLCPortOpen": TestResultJudge(PLCPortOpen(i), i); break;
                                case "PLCPortClos": TestResultJudge(PLCPortClose(i), i); break;
                                case "PLCPortArrayToStr": TestResultJudge(PLCPortArrayToStr(i), i); break;
                                case "PLCPortArrayToArray": TestResultJudge(PLCPortArrayToArray(i), i); break;
                                case "PLCPortSendArray": TestResultJudge(PLCPortSendArray(i), i); break;
                                case "PLCPortWaitForCmd": TestResultJudge(PLCPortWaitForCmd(i), i); break;
                                case "PLCPortWaitForHexCmd": TestResultJudge(PLCPortWaitForHexCmd(i), i); break;
                                case "PLCPortStrToStr": TestResultJudge(PLCPortStrToStr(i), i); break;
                                case "PLCPortStrToStrGetValue": TestResultJudge(PLCPortStrToStrGetValue(i), i); break;

                                case "ProductPortStrToStr": TestResultJudge(ProductPortStrToStr(i), i); break;
                                case "ProductPortOpen": TestResultJudge(ProductPortOpen(i), i); break;
                                case "ProductProtClose": TestResultJudge(ProductProtClose(i), i); break;
                                case "ProductPortStrToStrGetValue": TestResultJudge(ProductPortStrToStrGetValue(i), i); break;
                                case "DosCmdLogin": TestResultJudge(DosCmdLogin(i), i); break;
                                case "DosCmdGetIPFormAP": TestResultJudge(DosCmdGetIPFormAP(i), i); break;
                                case "DosCmdStrToStr": TestResultJudge(DosCmdStrToStr(i), i); break;
                                case "DosCmdStrToStr1": TestResultJudge(DosCmdStrToStr1(i), i); break;
                                case "DosCmdGetDrives": TestResultJudge(DosCmdGetDrives(i), i); break;
                                case "DosCmdSendcmd": TestResultJudge(DosCmdSendcmd(i), i); break;
                                case "DosCmdReturn": TestResultJudge(DosCmdReturn(i), i); break;

                                case "WebUpgradeTest": TestResultJudge(WebUpgradeTest(i), i); break;
                                default: MessageBox.Show("dll调用错误！"); TestResultJudge(false, i); break;
                            }
                        }
                        catch (Exception ex)
                        {
                            ShowInfor(ex.ToString());
                            _testResult[i] = string.IsNullOrEmpty(_testResult[i])&&_testResult[i]=="NA" ? "FAIL" : _testResult[i];
                        }

                        if (_testResult[i] == "FAIL")
                        {
                            if (i != 0 && testtime < _retry[i])
                            {
                                i = _goto[i] - 1;
                                testtime++;
                                this.dataGridView1.Rows[i + 1].Cells[2].Value = "";
                                this.dataGridView1.Rows[i + 1].Cells[3].Value = "";
                                this.dataGridView1.Rows[i + 1].Cells[4].Value = "";
                                this.dataGridView1.Rows[i + 1].DefaultCellStyle.BackColor = Color.White;

                            }
                            else
                            {
                                i = _alwaystest[i] - 1;
                            }
                            testInfo.Result = "FAIL";
                            Trace.WriteLine($"------------------------- testInfo.Result:{testInfo.Result}   step:{i}------------------");

                        }
                        else
                        {
                            testInfo.Result = "PASS";
                            i++;
                            Trace.WriteLine($"------------------------- testInfo.Result:{testInfo.Result}   step:{i}------------------");
                        }
                    }
                    else
                    {
                        CancelTest(i);
                        i++;
                    }

                }
                #endregion 功能测试
                if (!token.IsCancellationRequested)
                {
                    testoverflag = true;
                }
                else testoverflag = false;

            }
            catch (Exception ex)
            {
                ShowInfor(ex.ToString());
            }
            finally
            {

                TestOver(testoverflag);
                SNisScanedLists.Remove(tbSN.Text.Trim());
                InterfaceRefresh.Invoke(tbSN, lb => { lb.Enabled = true; lb.Text = ""; });
                testoverflag = false;
            }
        }
        private void TestOver(bool testoverflag)
        {
            try
            {
                // 判断所有测试项的测试结果
                for (int i = 0; i < _dllName.Length; i++)
                {
                    if (_dllName[i] == "" || _dllName[i] == null)
                    {
                        break;
                    }
                    if (_testResult[i] == "FAIL" || _testResult[i] == "")
                    {
                        testInfo.Result = "FAIL";
                        break;
                    }
                }
                _testtotal++;
                testInfo.EndTime = DateTime.Now.ToString();

                ShowInfor("- - - - - - - -  TestItems have been completed  - - - - - - - -");
                ShowInfor($"TestItems Test Time:{this.lbTestResult.Text}, TestItem Result:{testInfo.Result}");

                #region MES上传
                if (testoverflag && _systemCfg.TestMode.Contains("production"))
                {
                    ShowInfor("- - - - - - - -    MESUpLoad  - - - - - - - -");
                    string rdata = "";
                    string redata = "";
                    string getMoidredata = "";
                    var Child_t1 = System.Threading.Tasks.Task.Factory.StartNew(() =>
                    {
                        rdata = GetMesReturnMessage("CommonCompleteStationNew");

                        getMoidredata = GetMesReturnMessage("GetMoidBySN");
                    });
                    //等待t1执行完
                    Child_t1.Wait(10 * 1000);
                    if (string.IsNullOrEmpty(rdata))
                    {
                        ShowInfor($"- - - - - - - - MES上传结果:FAIL- - - - - - - -");
                    }
                    else
                    {
                        bool MESUploadResult = charConvert.CompareTestValue(rdata, "OK", "<string xmlns=\"http://tempuri.org/\">", "</string>", "NA", "NA", ref redata);
                        ShowInfor($"- - - - - - - - MES上传结果:{MESUploadResult}- - - - - - - -");
                    }
                    if (!string.IsNullOrEmpty(getMoidredata))
                    {
                        redata = "";
                        bool getMoidResult = charConvert.CompareTestValue(getMoidredata, "OK", "<string xmlns=\"http://tempuri.org/\">", "</string>", "NA", "NA", ref redata);
                        if (getMoidResult)
                        {
                            MoldID = redata.Substring(3).Trim();
                        }
                        ShowInfor($"{testInfo.SN}的工单号是：{MoldID}");

                    }
                    
                }
                #endregion MES上传
                timer.Stop();
                timer.Dispose();//测试时间停止
                if (!token.IsCancellationRequested && testInfo.Result == "PASS")
                {
                    InterfaceRefresh.Invoke(lbTestResult, lb => { lb.BackColor = Color.Green; lb.Text = _testTime.ToString(); });

                    _testpass++;
                }
                else if (!token.IsCancellationRequested && testInfo.Result == "FAIL")
                {
                    InterfaceRefresh.Invoke(lbTestResult, lb => { lb.BackColor = Color.Red; lb.Text = _testTime.ToString(); });

                }

                ShowInfor("TestTime : " + this.lbTestResult.Text);
                ShowSendInfor("* * * * * * * * * * 测试结束  * * * * * * * * * *");
                CsvLogSave();
                ServiceLogSave(MoldID);
                DetailLogSave();
                TestYieldShow();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        #endregion 测试框架结构

        #endregion 测试过程

        #region 读取配置文档              
        private bool readcsv()
        {
            //string sFile = Application.StartupPath + "config\\" + strExePathPre + "\\" + config.ProgramName;
            string sFile = _systemCfg.ProgramName;
            if (File.Exists(sFile))
            {
                FileStream fs = new FileStream(sFile, FileMode.Open, FileAccess.Read);
                StreamReader sr = new StreamReader(fs, new System.Text.UTF8Encoding());
                string str = "";
                for (int i = 0; i < _testItemName.Length; i++)
                {
                    _testNo[i] = null;
                    _testItemName[i] = null;
                    _dllName[i] = null;
                    _serialPort[i] = null;
                    _testcmd[i] = null;
                    _Spec[i] = null;
                    _strendsub[i] = null;
                    _strendsub[i] = null;
                    _limitMax[i] = null;
                    _limitMin[i] = null;
                    _unit[i] = null;
                    _testValue[i] = null;
                    _testResult[i] = null;
                    _testItemflag[i] = null;
                    _retry[i] = 0;
                    _goto[i] = 0;
                    _alwaystest[i] = 0;
                }
                try
                {
                    int j = 0;
                    str = sr.ReadLine();
                    while (str != null)
                    {
                        str = sr.ReadLine();
                        if (str != "" && str != null)
                        {
                            string[] specValue = str.Split(',');
                            _testNo[j] = specValue[0];
                            _testItemName[j] = specValue[1];
                            _dllName[j] = specValue[2];
                            _serialPort[j] = specValue[3];
                            _testcmd[j] = specValue[4];
                            _Spec[j] = specValue[5];
                            _strendsub[j] = specValue[7];
                            _strstarsub[j] = specValue[6];
                            _limitMax[j] = specValue[8];
                            _limitMin[j] = specValue[9];
                            _unit[j] = specValue[10];
                            _testerror[j] = specValue[11];
                            _testItemflag[j] = specValue[12];
                            _retry[j] = int.Parse(specValue[13]);
                            _goto[j] = int.Parse(specValue[14]);
                            _alwaystest[j] = int.Parse(specValue[15]);
                        }

                        j++;
                    }
                    sr.Close();

                    // 发送的命令中有变量
                    return true;
                }
                catch (Exception ex)
                {
                    //MessageBox.Show(ex.ToString());
                    ShowRecvInfor("Fatal", ex.Message);
                    sr.Close();
                }
            }
            return false;
        }    // 读取测试spec 测试步骤
        private void ButtonUIInit()
        {
            InterfaceRefresh.Invoke(lbTestResult, lb => { lb.BackColor = Color.Silver; });
        }
        private void UIInit()
        {
            if (ReadTestResultRecord())
            {
                if (readcsv())//把这个拿到Form里
                {
                    for (int i = 0; i < _testItemName.Length; i++)
                    {
                        if (string.IsNullOrEmpty(_testcmd[i]) || _testcmd[i] == "NA") continue;
                        // 发送的命令中有变量

                        while (!string.IsNullOrEmpty(_testcmd[i]) && (_testcmd[i].Contains("hostip") || _testcmd[i].Contains("localip")))
                        {
                            string hostip = comCfg_L[index].HostIP;
                            string localip = comCfg_L[index].LocalIP;
                            string temp = GetMidStr(_testcmd[i], "{", "}").Trim();
                            string verName = temp == "hostip" ? hostip : (temp == "localip" ? localip : temp);

                            _testcmd[i] = GetMidStr(_testcmd[i], null, "{") + verName + GetMidStr(_testcmd[i], "}", null);
                        }
                        string value = _testcmd[i].Trim().Trim('\"');
                        if (!string.IsNullOrEmpty(_testcmd[i]) && _testcmd[i].Contains("\"\""))
                        {
                            _testcmd[i] = value.Replace("\"\"", "\"");
                        }
                    }
                }
                else
                {

                    ShowRecvInfor("Error", _systemCfg.ProgramName + "读取失败");
                    //logger.Error(_systemCfg.ProgramName + "读取失败");
                    MessageBox.Show(_systemCfg.ProgramName + "读取失败");
                }
            }
            else
            {
                //logger.Error("TestResultRecord.ini 读取失败");
                ShowRecvInfor("Error", "TestResultRecord.ini 读取失败");
                MessageBox.Show("TestResultRecord.ini 读取失败");
            }

        }    // 读取测试spec 测试步骤  
        #endregion

        #region UI 测试过程及结果打印
        private void SetTextBoxText(string strValue)
        {
            InterfaceRefresh.Invoke(lbTestResult, lb => { lb.BackColor = Color.Yellow; lb.Text = this._testTime.ToString("0.00").Trim(); });
        }

        delegate void SetLabelDelegate(Label label, bool state); // 输出显示  共用类   
        public void SetLabelVisible(Label label, bool state)
        {
            if (label.InvokeRequired)
            {
                SetLabelDelegate d = new SetLabelDelegate(SetLabelVisible);
                this.Invoke(d, new object[] { label, state });
            }
            else
            {
                label.Visible = state;
            }
        }

        delegate void SetTextCallback(string text); // 输出显示  共用类   
        public void ShowInfor(string strInfo)
        {
            if (this.rb_log.InvokeRequired)
            {
                SetTextCallback d = new SetTextCallback(ShowInfor);
                this.Invoke(d, new object[] { strInfo });
            }
            else
            {

                if (strInfo == "Clear")
                {
                    rb_log.Clear();
                }
                else
                {
                    //rb_log.Focus();
                    //string[] s = strInfo.Split('\n');
                    //for(int i=0;i<s.Length;i++)
                    //{
                    //    rb_log.AppendText(DateTime.Now.ToString() + " " + "[ Info ]:" + s[i] + Environment.NewLine);
                    //}
                    rb_log.AppendText(DateTime.Now.ToString() + " [ Info ] " + strInfo + Environment.NewLine);
                }
            }
        }
        public void ShowSendInfor(string strInfo)
        {
            if (this.rb_log.InvokeRequired)
            {

                SetTextCallback d = new SetTextCallback(ShowSendInfor);
                this.Invoke(d, new object[] { strInfo });
            }
            else
            {

                if (strInfo == "Clear")
                {
                    rb_log.Clear();
                }
                else
                {
                    rb_log.AppendText(DateTime.Now.ToString() + " [ Send ] " + strInfo + Environment.NewLine);
                }
            }
        }
        public void ShowRecvInfor(string strInfo)
        {
            if (this.rb_log.InvokeRequired)
            {
                SetTextCallback d = new SetTextCallback(ShowRecvInfor);
                this.Invoke(d, new object[] { strInfo });
            }
            else
            {

                if (strInfo == "Clear")
                {
                    rb_log.Clear();
                }
                else
                {
                    rb_log.AppendText(DateTime.Now.ToString() + " [ Recv ] " + strInfo + Environment.NewLine);
                }
            }
        }
        public void ShowRecvInfor(string status, string strInfo)
        {
            if (this.rb_log.InvokeRequired)
            {
                SetTextCallback d = new SetTextCallback(ShowRecvInfor);
                this.Invoke(d, new object[] { strInfo });
            }
            else
            {

                if (strInfo == "Clear")
                {
                    rb_log.Clear();
                }
                else
                {

                    rb_log.AppendText(DateTime.Now.ToString() + " [ " + status + " ] " + strInfo + Environment.NewLine);
                }
            }
        }
        #endregion

        #region 数据保存
        public void DetailLogSave()   //  保存测试详细LOG 
        {
            string messagePrintingSave = _systemCfg.LogPath + "\\log";
            if (!Directory.Exists(messagePrintingSave))
            {
                Directory.CreateDirectory(messagePrintingSave);
            }
            try
            {
                string sn = testInfo.SN.Replace('/', '_');
                rb_log.SaveFile(messagePrintingSave + "\\" + sn + "_" + DateTime.Now.ToString("yyyy-MM-dd_HH_mm_ss") + "_" + testInfo.Result + ".txt", RichTextBoxStreamType.PlainText);
            }

            catch (Exception ex)
            {
                //MessageBox.Show(ex.ToString());
                ShowRecvInfor("Error", ex.ToString());
                //return;
            }
        }
        public void ServiceLogSave(string MorldID)   //
        {
            if(string.IsNullOrEmpty(MorldID))
            {
                ShowInfor($"{testInfo.SN} 工单:{MoldID}为空,不将log文件存储到服务器指定位置！");
                return;
            }
            string messagePrintingSave = _systemCfg.ServiceLogPath + "\\" + MorldID + "\\" + testInfo.Result;
            ShowInfor($"备份到服务器地址：{messagePrintingSave}");
            if (!Directory.Exists(messagePrintingSave))
            {
                Directory.CreateDirectory(messagePrintingSave);
            }
            try
            {
                string sn = testInfo.SN.Replace('/', '_');
                rb_log.SaveFile(messagePrintingSave + "\\" + sn + "_" + DateTime.Now.ToString("yyyy-MM-dd_HH_mm_ss") + "_" + testInfo.Result + ".txt", RichTextBoxStreamType.PlainText);
            }

            catch (Exception ex)
            {
                ShowRecvInfor("Error", ex.ToString());
            }
        }
        public void CsvLogSave()  // 按照日期将所有测试数据保存在一个CSV中 
        {
            string path = _systemCfg.LogPath + "\\CSV";
            //string path = logpath+"\\CSV";
            string filetime = DateTime.Now.ToString("yyyy-MM-dd");
            //string csvLogSavePath = string.Format(@"{0}\{1}_{2}_{3}.csv", path, _systemCfg.TestModel, config.StationNumber, filetime);
            string csvLogSavePath = string.Format(@"{0}\{1}_{2}_{3}.csv", path, _systemCfg.TestModel, index, filetime);
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            try
            {
                FileInfo fi = new FileInfo(csvLogSavePath);
                if (File.Exists(csvLogSavePath))
                {
                    FileStream fs = new FileStream(csvLogSavePath, FileMode.Append, FileAccess.Write);
                    StreamWriter sw = new StreamWriter(fs, System.Text.Encoding.UTF8);
                    //sw.WriteLine(testinfo.testSN1 + "," + testinfo.testStartTime + "," + testinfo.testEndTime + "," + testinfo.testResult + "," + testinfo.testErrorCode);
                    sw.WriteLine(TestData());
                    sw.Flush();
                    sw.Close();
                    fs.Close();
                }
                else
                {
                    FileStream fs = new FileStream(csvLogSavePath, FileMode.Append, FileAccess.Write);
                    StreamWriter sw = new StreamWriter(fs, System.Text.Encoding.UTF8);
                    sw.WriteLine(Condition());
                    sw.WriteLine(UpperLimit());
                    sw.WriteLine(LowerLimit());
                    sw.WriteLine(TestTitle());
                    sw.WriteLine(TestData());
                    sw.Flush();
                    sw.Close();
                    fs.Close();
                }



            }

            catch (Exception ex)
            {
                ShowInfor(ex.ToString());
                return;
            }

        }
        public string TestData()
        {
            string rdata = "";
            rdata = testInfo.SN;
            rdata += "," + _systemCfg.TestModel;
            rdata += "," + _systemCfg.TestMode;
            rdata += "," + testInfo.StartTime;
            rdata += "," + testInfo.EndTime;
            rdata += "," + testInfo.Result;
            rdata += "," + charConvert.StrReplace(testInfo.ErrorCode, ",", "_");
            if (_systemCfg.DGcustID == "WIFIMAC")
            {
                rdata += "," + WifiMAC;
            }
            else
            {
                rdata += "," + _systemCfg.DGcustID;
            }
            rdata += "," + _systemCfg.DGmoid;
            rdata += "," + _systemCfg.DGpartno;
            rdata += "," + _systemCfg.DGstationid;
            rdata += "," + _systemCfg.DGlineid;
            rdata += "," + _systemCfg.DGequipID;
            rdata += "," + _systemCfg.DGuserid;
            rdata += "," + _systemCfg.DGproductgroup;

            for (int i = 0; i < _testItemName.Length; i++)
            {
                if (_testItemName[i] == "" || _testItemName[i] == null)
                {
                    break;
                }
                _testValue[i] = charConvert.StrReplace(_testValue[i], ",", "_");
                rdata += "," + _testValue[i];
            }
            for (int i = 0; i < _testNumber; i++)
            {
                if (_rfTestVlave[1, i] == "" || _rfTestVlave[1, i] == null)
                {
                    break;
                }
                rdata += "," + _rfTestVlave[4, i];
            }
            testInfo.ErrorCode = charConvert.StrReplace(testInfo.ErrorCode, ",", "_");
            rdata += "," + testInfo.ErrorCode;
            rdata += "," + _systemCfg.DGequipID;
            rdata += "," + _systemCfg.DGuserid;
            rdata += "," + lbTestResult.Text.ToString();
            return rdata;
        }
        public string TestTitle()
        {
            string logtitleconvert = "SN,TestModel,TestMode,StartTime,EndTime,TestResult,ErrorCode,custID,moid,partno,stationid,lineid,equipID,userid,proudutgroup"; // log 标题栏位 固定项
            for (int i = 0; i < _testItemName.Length; i++)
            {
                if (_testItemName[i] == "" || _testItemName[i] == null)
                {
                    break;
                }
                logtitleconvert += "," + _testItemName[i];
            }
            for (int i = 0; i < _testNumber; i++)
            {
                if (_rfTestVlave[1, i] == "" || _rfTestVlave[1, i] == null)
                {
                    break;
                }
                logtitleconvert += "," + _rfTestVlave[1, i];
            }
            logtitleconvert += ",ErrorCode";
            logtitleconvert += ",FixNumber";
            logtitleconvert += ",OPID";
            logtitleconvert += ",TestTime";
            return logtitleconvert;
        }
        public string UpperLimit()
        {
            string upperlimit = ",,,,,,,,,,,,,,UpperLimit";
            for (int i = 0; i < _limitMax.Length; i++)
            {
                if (_limitMax[i] == "" || _limitMax[i] == null)
                {
                    break;
                }
                upperlimit += "," + _limitMax[i];
            }
            for (int i = 0; i < _testNumber; i++)
            {
                if (_rfTestVlave[1, i] == "" || _rfTestVlave[1, i] == null)
                {
                    break;
                }
                upperlimit += "," + _rfTestVlave[2, i];
            }
            upperlimit += ",NA";
            upperlimit += ",NA";
            upperlimit += ",NA";
            upperlimit += ",NA";
            return upperlimit;
        }
        public string LowerLimit()
        {
            string lowerlimit = ",,,,,,,,,,,,,,LowerLimit";
            for (int i = 0; i < _limitMax.Length; i++)
            {
                if (_limitMin[i] == "" || _limitMin[i] == null)
                {
                    break;
                }
                lowerlimit += "," + _limitMin[i];
            }
            for (int i = 0; i < _testNumber; i++)
            {
                if (_rfTestVlave[1, i] == "" || _rfTestVlave[1, i] == null)
                {
                    break;
                }
                lowerlimit += "," + _rfTestVlave[3, i];
            }
            lowerlimit += ",NA";
            lowerlimit += ",NA";
            lowerlimit += ",NA";
            lowerlimit += ",NA";
            return lowerlimit;
        }
        public string Condition()
        {
            string lowerlimit = ",,,,,,,,,,,,,,Condition";
            for (int i = 0; i < _limitMax.Length; i++)
            {
                if (_limitMin[i] == "" || _limitMin[i] == null)
                {
                    break;
                }
                lowerlimit += ",NA";
            }
            for (int i = 0; i < _testNumber; i++)
            {
                if (_rfTestVlave[1, i] == "" || _rfTestVlave[1, i] == null)
                {
                    break;
                }
                lowerlimit += "," + _rfTestVlave[0, i];
            }
            lowerlimit += ",NA";
            lowerlimit += ",NA";
            lowerlimit += ",NA";
            lowerlimit += ",NA";
            return lowerlimit;
        }

        #endregion

        #region COM 初始化

        COMPORT PLCSport;
        COMPORT LEDSport;
        COMPORT NFCSport;
        COMPORT BluetoothSport;
        COMPORT ProductSport;

        private void COMMPortInit()
        {
            if (comset.PLCCOM != "")
            {
                PLCSport = new COMPORT(comset.PLCCOM, comset.PLCBaudRate, Parity.None, 8, StopBits.One);
                PLCSport.Open();
                if (!PLCSport.Isopen())
                {
                    MessageBox.Show("PLC 串口打开失败");
                }
            }

            if (comset.LEDCOM != "")
            {
                LEDSport = new COMPORT(comset.LEDCOM, comset.LEDBaudRate, Parity.None, 8, StopBits.One);
                LEDSport.Open();
                if (!LEDSport.Isopen())
                {
                    MessageBox.Show("LED 串口打开失败");
                }
            }
            if (comset.NFCCOM != "")
            {
                NFCSport = new COMPORT(comset.NFCCOM, comset.NFCBaudRate, Parity.None, 8, StopBits.One);
                NFCSport.Open();
                if (!NFCSport.Isopen())
                {
                    MessageBox.Show("NFC 串口打开失败");
                }
            }
            if (comset.BluetoothCOM != "")
            {
                BluetoothSport = new COMPORT(comset.BluetoothCOM, comset.BluetoothBaudRate, Parity.None, 8, StopBits.One);
                BluetoothSport.Open();
                if (!BluetoothSport.Isopen())
                {
                    MessageBox.Show("Bluetooth 串口打开失败");
                }
            }

            if (comset.ProductCOM != "")
            {
                ProductSport = new COMPORT(comset.ProductCOM, comset.ProductBaudRate, Parity.None, 8, StopBits.One);
                ProductSport.Open();
                if (!ProductSport.Isopen())
                {
                    MessageBox.Show("Product 串口打开失败");
                }
            }

        }
        private bool PLCPortClose(int step)
        {
            TitleMessage(step);
            PLCSport.Close();
            if (PLCSport.Isopen())
            {
                _testValue[step] = "NG";
                return false;
            }
            _testValue[step] = "OK";
            return true;
        }
        private bool PLCPortOpen(int step)
        {
            TitleMessage(step);
            PLCSport = new COMPORT(comset.PLCCOM, comset.PLCBaudRate, Parity.None, 8, StopBits.One);
            if (!PLCSport.Isopen())
            {
                PLCSport.Open();
                if (PLCSport.Isopen())
                {
                    return true;
                }
                return false;
            }
            return true;
        }
        private bool PLCPortWaitForCmd(int step)
        {
            TitleMessage(step);
            int time = Convert.ToInt32(_testcmd[step]);
            string receive = "";
            for (int i = 0; i < time; i++)
            {
                receive = PLCSport.ReceiveReturnData(100);
                ShowRecvInfor(receive);
                if (receive.Contains(_Spec[step]) || _Spec[step] == "NA")
                {
                    _testValue[step] = receive;
                    return true;
                }
                Thread.Sleep(1000);
            }
            return false;
        }
        private bool PLCPortWaitForHexCmd(int step)
        {
            TitleMessage(step);
            int time = Convert.ToInt32(_testcmd[step]);
            // byte[] command = charConvert.HexStrToArray(_Spec[step]);
            byte[] receive = new byte[7];

            for (int i = 0; i < time; i++)
            {
                receive = PLCSport.ReceiveByte(7);
                string str = charConvert.ArrayToHexStr(receive);

                ShowRecvInfor(str);
                _testValue[step] = str;
                if (str.Contains(_Spec[step]) || _Spec[step] == "NA")
                {
                    return true;
                }
                Thread.Sleep(1000);
            }
            return false;
        }
        private bool PLCPortStrToStr(int step)
        {
            TitleMessage(step);
            string cmd = _testcmd[step];
            ShowSendInfor(cmd);
            string redata = "";
            if (PLCSport.ReceiveReturnData(cmd, _Spec[step], ref redata))
            {
                ShowRecvInfor(redata);
                return true;

            }
            ShowRecvInfor(redata);

            return false;
        }
        private bool PLCPortStrToStrGetValue(int step)
        {
            TitleMessage(step);
            string cmd = _testcmd[step];
            string receive = PLCSport.ReceiveReturnData(cmd, 20);
            ShowRecvInfor(receive);
            if (charConvert.CompareTestValue(receive, _Spec[step], _strstarsub[step], _strendsub[step], _limitMax[step], _limitMin[step], ref _testValue[step]))
            {
                return true;
            }
            return false;
        }
        private bool PLCPortArrayToStr(int step)
        {
            TitleMessage(step);
            string cmd = _testcmd[step];
            byte[] command = charConvert.HexStrToArray(cmd);
            string receive = PLCSport.ReceiveReturnData(command);
            _testValue[step] = receive;
            if (_Spec[step] == "NA")
            {
                _testValue[step] = "OK";
                return true;
            }
            else if (receive.Contains(_Spec[step]))
            {
                return true;
            }
            return false;
        }
        private bool PLCPortArrayToArray(int step)
        {
            TitleMessage(step);
            byte[] command = charConvert.HexStrToArray(_testcmd[step]);
            byte[] compare = charConvert.HexStrToArray(_Spec[step]);
            try
            {
                if (!PLCSport.Isopen())
                {
                    PLCSport.Open();
                }
                byte[] receive = PLCSport.ReceiveReturnData(command, compare.Length, 1000);
                string str = charConvert.ArrayToHexStr(receive);
                _testValue[step] = str;
                ShowRecvInfor(str);
                if (str.Contains(_Spec[step]) || _Spec[step] == "NA")
                {
                    return true;
                }
            }
            catch (Exception ex)
            {
                ShowRecvInfor("ERROR", ex.ToString());
            }

            return false;
        }
        private bool PLCPortSendArray(int step)
        {
            TitleMessage(step);
            string cmd = _testcmd[step];
            int time = Convert.ToInt32(_Spec[step]);
            byte[] command = charConvert.HexStrToArray(cmd);
            try
            {
                if (!PLCSport.Isopen())
                {
                    PLCSport.Open();
                }
                byte[] receive = PLCSport.ReceiveReturnData(command, command.Length, time);
                string str = charConvert.ArrayToHexStr(receive);
                _testValue[step] = str;
                ShowRecvInfor(str);
                if (str.Contains(_Spec[step]) || _Spec[step] == "NA")
                {
                    return true;
                }
            }
            catch (Exception ex)
            {
                ShowRecvInfor("ERROR", ex.ToString());
            }

            return false;
        }

        private bool LEDPortOpen()
        {
            LEDSport = new COMPORT(comset.LEDCOM, comset.LEDBaudRate, Parity.None, 8, StopBits.One);
            if (!LEDSport.Isopen())
            {
                LEDSport.Open();
                if (LEDSport.Isopen())
                {
                    return true;
                }
                return false;
            }
            return true;
        }
        private bool ProductPortOpen()
        {
            if (!ProductSport.Isopen())
            {
                ProductSport = new COMPORT(comset.ProductCOM, comset.ProductBaudRate, Parity.None, 8, StopBits.One);
                ProductSport.Open();
                if (ProductSport.Isopen())
                {
                    return true;
                }
                return false;
            }

            return true;
        }
        private bool ProductPortOpen(int step)
        {
            TitleMessage(step);
            ProductSport = new COMPORT(comset.ProductCOM, comset.ProductBaudRate, Parity.None, 8, StopBits.One);
            ProductSport.Open();
            if (ProductSport.Isopen())
            {
                _testValue[step] = "OK";
                return true;
            }
            _testValue[step] = "NG";
            return false;
        }
        private bool ProductProtClose(int step)
        {

            ProductSport.Close();
            if (ProductSport.Isopen())
            {
                ProductSport.Close();
                if (ProductSport.Isopen())
                {
                    _testValue[step] = "NG";
                    return false;
                }

            }
            _testValue[step] = "OK";
            return true;
        }
        private bool ProductPortStrToStr(int step)
        {

            TitleMessage(step);
            string cmd = _testcmd[step];
            //int time = Convert.ToInt32(_Spec[step]);
            ShowSendInfor(cmd);
            try
            {
                string redata = ProductSport.ReceiveReturnData(cmd);
                ShowRecvInfor(redata);
                _testValue[step] = redata;
                if (redata.Contains(_Spec[step]) || _Spec[step] == "NA")
                {
                    return true;
                }
            }
            catch (Exception ex)
            {
                ShowRecvInfor(ex.ToString());
            }

            _testValue[step] = "NG";
            return false;
        }
        private bool ProductPortStrToStrGetValue(int step)
        {
            TitleMessage(step);
            string cmd = _testcmd[step];
            string receive = ProductSport.ReceiveReturnData(cmd, 20);
            ShowRecvInfor(receive);
            if (charConvert.CompareTestValue(receive, _Spec[step], _strstarsub[step], _strendsub[step], _limitMax[step], _limitMin[step], ref _testValue[step]))
            {
                return true;
            }
            return false;
        }

        #endregion

        #region WebAPI 调用
        public bool MESGetKeyValue(int step)
        {
            TitleMessage(step);
            string key = _testcmd[step];
            //string strstart = _strstarsub[step];
            string content = "";
            string url = _systemCfg.DGMESUrl + key;
            if (key.Contains("ApplyKeyValueBySn"))  // 不同站别 用不同的SN 获取信息
            {

                content = "sn=" + PCBASN + "&returnColumns=WIFI_MAC,DID,KEY";

            }
            else if (key.Contains("GetGponSN"))
            {
                content = "barcode=" + testInfo.SN;
            }
            else
            {
                _testerror[step] = "命令不存在";
                return false;
            }

            ShowSendInfor(url + content);
            string remsg = HttpPost(testViewlist[index], url, content);
            ShowRecvInfor(remsg);
            if (charConvert.CompareTestValue(remsg, _Spec[step], _strstarsub[step], _strendsub[step], _limitMax[step], _limitMin[step], ref _testValue[step]))
            {
                try
                {
                    if (key.Contains("GetGponSN"))
                    {
                        CustomerSN = _testValue[step];
                    }
                    return true;
                }
                catch (Exception ex)
                {
                    ShowRecvInfor("Fatal", ex.ToString());
                    return false;
                }
            }
            return false;

        }
        public bool MESWoInputSN(int step)
        {
            TitleMessage(step);
            string key = _testcmd[step];
            string content = "";
            string url = _systemCfg.DGMESUrl + key;
            if (key.Contains("Common1WoInputSnNoTransfer"))
            {
                content = "sn=" + testInfo.SN + "&wo=" + _systemCfg.DGmoid + "&passkey=MesInputPermit";
            }
            else
            {
                _testerror[step] = "命令不存在";
                return false;
            }

            ShowSendInfor(url + content);
            string remsg = HttpPost(testViewlist[index], url, content);
            ShowRecvInfor(remsg);
            if (charConvert.CompareTestValue(remsg, _Spec[step], "<string xmlns=\"http://tempuri.org/\">", _strendsub[step], _limitMax[step], _limitMin[step], ref _testValue[step]))
            {
                try
                {
                    return true;
                }
                catch (Exception ex)
                {
                    ShowRecvInfor("Fatal", ex.ToString());
                    return false;
                }
            }
            return false;
        }
        public bool MESCheckRoute(int step)
        {
            TitleMessage(step);
            string key = _testcmd[step];
            string url = _systemCfg.DGMESUrl + key;
            string content = "";
            if (key.Contains("CommonApproveStationNew"))
            {
                content = postdata();
            }
            else
            {
                _testValue[step] = "MES上传接口有误";
                _testerror[step] = "MES上传接口有误";
                return false;
            }


            ShowSendInfor(url + content);
            string remsg = HttpPost(testViewlist[index], url, content);
            ShowRecvInfor(remsg);
            if (charConvert.CompareTestValue(remsg, _Spec[step], "<string xmlns=\"http://tempuri.org/\">", _strendsub[step], _limitMax[step], _limitMin[step], ref _testValue[step]))
            {
                try
                {
                    _testValue[step] = "OK";
                    return true;
                }
                catch (Exception ex)
                {
                    ShowRecvInfor("Fatal", ex.ToString());
                    _testValue[step] = "过站异常";
                    return false;
                }
            }
            _testerror[step] = _testValue[step];
            return false;
        }
        public bool MESUpLoad(int step)
        {
            TitleMessage(step);
            string key = _testcmd[step];
            string url = _systemCfg.DGMESUrl + key;
            string content = "";
            if (key.Contains("CommonCompleteStationNew"))
            {
                testInfo.EndTime = DateTime.Now.ToString();
                for (int i = 0; i < _testResult.Length; i++)
                {
                    if (_testResult[i] == "FAIL")
                    {
                        testInfo.Result = "FAIL";
                    }
                }
                if (testInfo.Result == "PASS")
                {
                    testInfo.ErrorCode = "NA";
                }
                content = postdata() + "&testresult=" + testInfo.Result + "&errorcode=" + testInfo.ErrorCode + JsonTestData();
            }
            ShowSendInfor(url + content);
            string remsg = HttpPost(testViewlist[index], url, content);
            ShowRecvInfor(remsg);
            if (charConvert.CompareTestValue(remsg, _Spec[step], _strstarsub[step], _strendsub[step], _limitMax[step], _limitMin[step], ref _testValue[step]))
            {
                try
                {
                    return true;
                }
                catch (Exception ex)
                {
                    ShowRecvInfor("Fatal", ex.ToString());
                    return false;
                }
            }
            return false;
        }
        public bool MESUpFile(int step)
        {
            try
            {
                TitleMessage(step);
                string key = _testcmd[step].Split("&")[0].Trim();//前一个指接口；
                string file = _testcmd[step].Split("&")[1].Trim();//后一个指内容；
                string url = _systemCfg.DGMESUrl + key;

                //string content = $"MAC={WifiMAC}&{file}";
                string content = $"MAC={WifiMAC}&{file}";
                ShowSendInfor(url + "  " + content);
                string remsg = HttpPost(testViewlist[index], url, content);
                ShowRecvInfor(remsg);


                if (charConvert.CompareTestValue(remsg, _Spec[step], _strstarsub[step], _strendsub[step], _limitMax[step], _limitMin[step], ref _testValue[step]))
                {
                    _testValue[step] = "OK";
                    return true;
                }
            }
            catch (Exception ex)
            {
                ShowRecvInfor("Fatal", ex.ToString());
                _testValue[step] = "NG";
                return false;
            }
            return false;
        }
        private string StrSplit(string strdata, string keyword)
        {
            string radata = "";
            try
            {
                radata = strdata.Split(keyword)[1];
                if (radata.Length > 0)
                {
                    radata = radata.Split('<')[0].Trim();
                }
            }

            catch (Exception ex)
            {
                ShowRecvInfor("Fatal", ex.ToString());
                //MessageBox.Show(ex.ToString());
            }
            return radata;
        }  // MES 反馈信息截取         
        public bool MESTest(int step)
        {
            TitleMessage(step);
            try
            {
                string rdata = GetMesReturnMessage(_testcmd[step]);
                //string rdata = " <?xml version=\"1.0\"encoding=\"utf - 8\"?>< string xmins = \"http:/tempuri.org/\"NG:该座品: 5C7B5CC7E49F上 - 工站(R03002: F1 - WIF校准未通测试! </ string > ";
                //"<?xml version=\"1.0\" encoding=\"utf - 8\"?> < string xmlns = \"http://tempuri.org/\" > NG:2.Please to Station:流量测试</ string > ";

                ShowRecvInfor("MESMessage : " + rdata);


                _testerror[step] = rdata;
                if (rdata.Contains(_Spec[step]))
                {
                    _testValue[step] = "OK";
                    return true;
                }
                else if (rdata.Contains("條碼測試結果失敗"))
                {
                    return true;
                }
                else
                {
                    //<string xmins="http://tempuri.org/">

                    if (rdata.Contains("NG"))
                    {
                        string msg = "";
                        if (_strendsub[step] != "NA" && _strstarsub[step] != "NA")
                        {
                            charConvert.CompareTestValue(rdata, "NA", _strstarsub[step], _strendsub[step], "NA", "NA", ref msg);
                        }
                        else charConvert.CompareTestValue(rdata, "NA", "<string xmlns=\"http://tempuri.org/\">", "</string>", "NA", "NA", ref msg);
                        _testValue[step] = !string.IsNullOrEmpty(msg) ? msg : "NG";
                    }
                    else _testValue[step] = rdata;

                }
            }
            catch (Exception ex)
            {
                ShowInfor(ex.ToString());
                _testValue[step] = "NG";
            }
            return false;
        }
        public string postdata()
        {
            string postdata = "barcode=" + testInfo.SN;

            postdata += "&custID=" + _systemCfg.DGcustID;

            postdata += "&moid=" + _systemCfg.DGmoid;
            postdata += "&partno=" + _systemCfg.DGpartno;
            postdata += "&stationid=" + _systemCfg.DGstationid;
            postdata += "&lineid=" + _systemCfg.DGlineid;
            postdata += "&equipID=" + _systemCfg.DGequipID;
            postdata += "&userid=" + _systemCfg.DGuserid;
            postdata += "&productgroup=" + _systemCfg.DGproductgroup;
            return postdata;
        }
        public string JsonTestData()
        {
            string testdata = "&json={";
            testdata += "\"item1\":" + "\"" + testInfo.SN + "\",";
            testdata += "\"item2\":" + "\"" + testInfo.Result + "\",";
            testdata += "\"item3\":" + "\"" + _systemCfg.DGstationid + "\",";
            string item = "";

            for (int i = 4; i < _systemCfg.MESdataLength - 3; i++)
            {
                if (_testItemName[i - 4] != "" && _testItemName[i - 4] != null)
                {
                    item = "item" + (i).ToString();
                    testdata += "\"" + item + "\":" + "\"" + _testValue[i - 4] + "\",";
                }
                //else if(_rfTestVlave[1, i-_testItemName.Length-3] == "" || _rfTestVlave[1, i - _testItemName.Length - 3] == null)
                //{
                //    item = "item" + (i).ToString();
                //    testdata += "\"" + item + "\":" + "\"" + _rfTestVlave[4, i - _testItemName.Length - 3] + "\",";
                //}
                else
                {
                    item = "item" + (i).ToString();
                    testdata += "\"" + item + "\":" + "\"NA\",";
                }

            }

            item = "item" + (_systemCfg.MESdataLength - 3).ToString();
            testdata += "\"" + item + "\":" + "\"" + testInfo.ErrorCode + "\",";
            item = "item" + (_systemCfg.MESdataLength - 2).ToString();
            testdata += "\"" + item + "\":" + "\"" + _systemCfg.DGequipID + "\",";
            item = "item" + (_systemCfg.MESdataLength - 1).ToString();
            testdata += "\"" + item + "\":" + "\"" + _systemCfg.DGuserid + "\",";
            item = "item" + (_systemCfg.MESdataLength).ToString();
            testdata += "\"" + item + "\":" + "\"" + lbTestResult.Text.ToString() + "\"";
            testdata += "}";
            return testdata;
        }
        private string GetMesReturnMessage(string key)
        {
            string url = _systemCfg.DGMESUrl + key;
            string content = "";
            if (key.Contains("CommonApproveStationNew"))
            {
                content = postdata();
            }
            else if (key.Contains("CommonCompleteStationNew"))
            {
                testInfo.EndTime = DateTime.Now.ToString();
                for (int i = 0; i < _testResult.Length; i++)
                {
                    if (_testResult[i] == "FAIL")
                    {
                        testInfo.Result = "FAIL";
                    }
                }
                if (testInfo.Result == "PASS")
                {
                    testInfo.ErrorCode = "NA";
                }
                content = postdata() + "&testresult=" + testInfo.Result + "&errorcode=" + testInfo.ErrorCode + JsonTestData();
            }
            else if (key.Contains("GetWIFI6GearData"))
            {
                content = "barcode=" + testInfo.SN;
                //content = "barcode=222312A200001";
            }
            else if (key.Contains("ApplyKeyValueBySn"))
            {
                content = "sn=" + testInfo.SN + "&returnColumns=WIFI_MAC,DID,KEY";
            }
            else if (key.Contains("GetMoidBySN"))
            {
                content = "sn=" + testInfo.SN;
            }
            else
            {
                content = "barcode=" + testInfo.SN;
            }
            ShowSendInfor(url + content);
            string remsg = HttpPost(testViewlist[index], url, content);
            ShowRecvInfor(remsg);
            return remsg;
        }
        public static string HttpPost(TestView2 form, string url, string content)
        {
            string result = "";
            try
            {
                HttpWebRequest req = (HttpWebRequest)WebRequest.Create(url);
                req.Method = "POST";
                req.ContentType = "application/x-www-form-urlencoded";

                #region 添加Post 参数
                byte[] data = Encoding.UTF8.GetBytes(content);
                req.ContentLength = data.Length;
                using (Stream reqStream = req.GetRequestStream())
                {
                    reqStream.Write(data, 0, data.Length);
                    reqStream.Close();
                }
                #endregion


                HttpWebResponse resp = (HttpWebResponse)req.GetResponse();
                Stream stream = resp.GetResponseStream();
                Thread.Sleep(100);
                //获取响应内容
                using (StreamReader reader = new StreamReader(stream, Encoding.UTF8))
                {
                    result = reader.ReadToEnd();
                }
            }
            catch (Exception ex)
            {
                form.ShowInfor(DateTime.Now.ToString() + "[Send] " + ex.ToString() + Environment.NewLine);
                result = "MES连接异常";
            }
            return result;
        }
        #endregion

        #region  测试良率显示
        private void button3_Click(object sender, EventArgs e)
        {
            if (WriteTestResultRecord(0, 0))
            {
                if (ReadTestResultRecord())
                {
                    MessageBox.Show("重置成功！");
                }
            }
        }
        private void TestYieldShow()
        {
            //lbTestPass.Text = _testpass.ToString();

            if (_testpass > 0)
            {
                _testyield = Math.Round(1.0 * _testpass / _testtotal, 3);
            }
            else
            {
                _testyield = 0;
            }
            string testyield = (_testyield * 100).ToString("0.00");
            WriteTestResultRecord(_testpass, _testtotal);

        }
        private bool WriteTestResultRecord(int pass, int total)
        {
            double tpass = 0;
            if (pass > 0)
            {
                tpass = Math.Round(1.0 * _testpass / total, 3);
            }

            string testyield = (tpass * 100).ToString("0.00");

            string sFile1 = Application.StartupPath + "\\" + "TestResultRecord.ini";
            if (!File.Exists(sFile1))
                return false;
            try
            {
                IniFile ini = new IniFile(sFile1);
                ini.WriteValue("TestResult", "TestPass", pass.ToString());
                ini.WriteValue("TestResult", "TestTotal", total.ToString());
                ini.WriteValue("TestResult", "TestYied", Convert.ToString(testyield + "%"));
                return true;
            }
#pragma warning disable CS0168 // 声明了变量“ex”，但从未使用过
            catch (Exception ex)
#pragma warning restore CS0168 // 声明了变量“ex”，但从未使用过
            {
                MessageBox.Show("读取配置文件异常，检查配置文件是否存在！");
                return false;
            }

        }
        private bool ReadTestResultRecord()
        {

            string sFile1 = Application.StartupPath + "\\" + "TestResultRecord.ini";
            if (!File.Exists(sFile1))
                return false;

            try
            {
                IniFile ini = new IniFile(sFile1);

                _testpass = Convert.ToInt32(ini.ReadValue("TestResult", "TestPass").Trim());
                _testtotal = Convert.ToInt32(ini.ReadValue("TestResult", "TestTotal").Trim());
                string yield = ini.ReadValue("TestResult", "TestYied").Trim();
                return true;
            }
#pragma warning disable CS0168 // 声明了变量“ex”，但从未使用过
            catch (Exception ex)
#pragma warning restore CS0168 // 声明了变量“ex”，但从未使用过
            {

                return false;
            }

        }
        #endregion

        #region cmd.exe调用
        public bool DosCmdGetIPFormAP(int step)
        {
            TitleMessage(step);
            string cmd = _testcmd[step];
            string rdata = "";
            string error = "";
            ShowRecvInfor(cmd);
            if (dosCmd.GetAPFormMACToIP(cmd, WifiMAC, ref ApIP, ref rdata, ref error))
            {
                ShowRecvInfor(rdata);
                _testValue[step] = ApIP;
                return true;
            }
            _testValue[step] = ApIP;
            ShowRecvInfor(rdata);
            ShowRecvInfor(error);
            return false;
        }
        public bool DosCmdStrToStr(int step)
        {
            TitleMessage(step);
            string cmd = _testcmd[step];
            string error = "";
            string rdata = dosCmd.RunDosCmd(cmd);
            ShowRecvInfor(rdata);
            if (charConvert.CompareTestValue(rdata, _Spec[step], _strstarsub[step], _strendsub[step], _limitMax[step], _limitMin[step], ref _testValue[step]))
            {
                return true;
            }
            ShowRecvInfor(error);
            return false;



        }
        public bool DosCmdStrToStr1(int step)
        {
            TitleMessage(step);
            string cmd = _testcmd[step].Trim();
            //string cmd = "NuLink -cks D:\\公司资料\\机种资料\\机种\\IA01\\Tyr_Release_V0.01.0_CapTouch_SMT\\Tyr_Release_V0.01.0_CapTouch_SMT\\MCU-NU_LINK\\LDROM\\I94100_ISP_HID_PD2_1209.bin";
            string error = "";
            string rdata = "";
            if (dosCmd.SendCommand(cmd, ref rdata, _Spec[step]))
            {
                ShowRecvInfor(rdata);
                if (charConvert.CompareTestValue(rdata, _Spec[step], _strstarsub[step], _strendsub[step], _limitMax[step], _limitMin[step], ref _testValue[step]))
                {
                    return true;
                }
            }
            ShowRecvInfor(error);
            return false;
        }
        public bool DosCmdLogin(int step)
        {
            TitleMessage(step);
            //string cmd = _testcmd[step] + ApIP;
            string cmd = "ssh";
            string error = "";
            ShowSendInfor(cmd);
            string rdata = dosCmd.RunDosCmd(cmd);
            ShowRecvInfor(rdata);
            if (charConvert.CompareTestValue(rdata, _Spec[step], _strstarsub[step], _strendsub[step], _limitMax[step], _limitMin[step], ref _testValue[step]))
            {
                return true;
            }
            ShowRecvInfor(error);
            return false;
        }
        public bool DosCmdGetDrives(int step)
        {
            TitleMessage(step);
            int testtime = Convert.ToInt32(_testcmd[step]);
            string error = "";
            for (int i = 0; i < testtime; i++)
            {
                string rdata = dosCmd.RunDosCmd("adb devices");
                //string rdata = dosCmd.RunDosCmd("arp-scan -t 192.168.0.1/24", ref error);
                ShowRecvInfor(rdata);
                string s = charConvert.GetMidStr(rdata, _strstarsub[step], _strendsub[step]);
                _testValue[step] = s.Trim();

                if (s != "")
                {
                    return true;
                }
                Thread.Sleep(1000);
            }
            return false;
        }
        public bool DosCmdSendcmd(int step)
        {
            TitleMessage(step);
            string cmd = _testcmd[step];
            try
            {
                dosCmd.RunDosSendCmd(cmd);
                _testValue[step] = "OK";
                return true;
            }
            catch (Exception ex)
            {

            }
            _testValue[step] = "NG";
            return false;
        }
        public bool DosCmdReturn(int step)
        {
            TitleMessage(step);
            string key = _Spec[step];
            string error = "";
            string redata = dosCmd.RunDosReturn(key);
            ShowRecvInfor(redata);
            _testValue[step] = redata;
            if (redata.Contains(_Spec[step]) || _Spec[step] == "NA")
            {
                return true;
            }
            return false;
        }
        #endregion

        #region  各种格式解析
        JsonSerializer serializer = new JsonSerializer();
        public string[] maclistvalue = new string[13];
        public string[] bosavalue = new string[18];
        public string[] bosavalueMesCompare = new string[5];
        //public string[] maclistmesname = new string[] { "Product ID", "MAC", "SAP", "GPON SN", "Equip_Id", "HW Version", "Bom ", "SW Version", "CID", "wifi_pw", "altice_sn" };
        //public string[] maclistmacName = new string[] { "--product_id=", "--mac=", "--foxconn_sn=", "--gpon_sn=", "--equip_id=", "--hw_version=", "--bom=", "--sw_version=", "--cid=", "--wifi_pw=", "--altice_sn=", "--date=" };
        public string[] maclistmesname = new string[] { "SAP", "MAC", "Product ID", "GPON SN", "Equip_Id", "HW Version", "Bom", "SW Version", "CID", "wifi_pw", "altice_sn" };
        public static string[] maclistmacName = new string[] { "--foxconn_sn=", "--mac=", "--product_id=", "--gpon_sn=", "--equip_id=", "--hw_version=", "--bom=", "--sw_version=", "--cid=", "--wifi_pw=", "--altice_sn=", "--sap=", "--date=" };
        public string[] BosaName = new string[] { "--bosa_sn=", "--bosa_pn=", "--bosa_type=", "--bosa_ith=", "--bosa_imod=", "--bosa_refpwr=", "--bosa_tiavcc=", "--bosa_apd_comp=", "--bosa_apd_max_i=", "--pin_resp=", "--rf_oma=" ,
                "--rf_out_target=","--target_er_set=","--bosa_impd=","--bosa_vapd=","--darkcurrent_vop=","--darkcurrent_vapd10=","--bosa_apd_resp="};

        public string Json_ReadMACList(string datajosan)   // 解析josn格式的字符串
        {
            JObject jsonObj = JObject.Parse(datajosan);
            string maclist = "serialization";
            for (int i = 0; i < maclistmesname.Length; i++)
            {
                maclistvalue[i] = ((JObject)jsonObj["KeyValue"])[maclistmesname[i]].ToString();
            }
            if (!maclistvalue[1].Contains(":"))
            {
                string s = maclistvalue[1];
                for (int i = 0; i < 5; i++)
                {
                    s = s.Insert(i * 3 + 2, ":");
                }
                maclistvalue[1] = s;
            }
            maclistvalue[11] = DateTime.Now.ToString("yyyyMMddHHmmssfffffff");
            maclistvalue[11] = maclistvalue[10].Substring(0, 12);
            maclistvalue[11] = maclistvalue[10].Insert(8, "-");
            for (int i = 0; i < maclistvalue.Length; i++)
            {
                maclist += " " + maclistmacName[i] + maclistvalue[i];
            }
            return maclist;
        }
        public void Json_ReadBOSA(string datajosan)   // 解析josn格式的字符串
        {
            JObject jsonObj = JObject.Parse(datajosan);
            WifiMAC = ((JObject)jsonObj["KeyValue"])["WIFI_MAC"].ToString();
            KeyDID = ((JObject)jsonObj["KeyValue"])["DID"].ToString();
            KeyWord = ((JObject)jsonObj["KeyValue"])["KEY"].ToString();
        }
        #endregion
    }
}

