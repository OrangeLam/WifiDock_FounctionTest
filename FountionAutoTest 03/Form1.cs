using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Net.NetworkInformation;
using System.IO;
using System.IO.Ports;
using CommonLib;
using CommAT;
using static FountionAutoTest.Winform.ConfigTypeClass;
using FountionAutoTest.Winform;
using static FountionAutoTest.GlobalClass;
using Newtonsoft.Json;
using FountionAutoTest.Common;
using HDXPCBAFunctionTest.网络通信;
using HDXPCBAFunctionTest;

namespace FountionAutoTest
{
    public partial class MainForm : Form
    {
        public static MainForm mainform;
        private float X;
        private float Y;
        
        int TestviewCount = 16;
        StructConfig config = new StructConfig();//Config档结构体

        bool VOIPInit = false;//是否成功初始化语音卡
        public MainForm()
        {
            InitializeComponent();
            this.DoubleBuffered = false;
            mainform = this;
            SNisScanedLists = new List<string>();
            testViewlist = new List<TestView2>();//初始化自定义控件
           
            //Control.CheckForIllegalCrossThreadCalls = false;

        }

        /// <summary>
        ///用双缓冲绘制窗口的所有子控件(非常明显！)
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
        private void Form1_Load(object sender, EventArgs e)
        {
            
            Control.CheckForIllegalCrossThreadCalls = false;
            WindowChangeInit();
            this.Resize += new EventHandler(Form1_Resize);
            OpenOnlyWindow();   // 禁止打开多个窗体

            UIInit();
            deleMyDelegate = new DeleMyDelegate(DeleMy);//绑定委托
            this.tb_testviewlist.Invoke(deleMyDelegate);
            

            for (int i = 0; i < testViewlist.Count; i ++)
            {
                testViewlist[i].DisableTableLayout(comCfg_L[i].Select);

                testViewlist[i].onSNflagChange += testViewList_changeEvent;
            }
        }
        public delegate void DeleMyDelegate();//定义委托
        DeleMyDelegate deleMyDelegate;//声明委托
        public void DeleMy()//定义信息函数
        {
            //tb_testviewlist.Controls.Add(tvTmp,0,0)
            for (int i = 0; i < TestviewCount; i++)
            {
                TestView2 testView = new TestView2(i) { Dock = DockStyle.Fill};
                
                tb_testviewlist.Controls.Add(testView);
                testViewlist.Add(testView);
            }
        }
        #region  空间跟随窗体等比例变化

        private void WindowChangeInit()
        {
            X = this.Width;//获取窗体的宽度
            Y = this.Height;//获取窗体的高度
            setTag(this);//调用方法
        }
        /// <summary>
        /// 将控件的宽，高，左边距，顶边距和字体大小暂存到tag属性中
        /// </summary>
        /// <param name="cons">递归控件中的控件</param>
        private void setTag(Control cons)
        {
            foreach (Control con in cons.Controls)
            {
                con.Tag = con.Width + ":" + con.Height + ":" + con.Left + ":" + con.Top + ":" + con.Font.Size;
                if (con.Controls.Count > 0)
                    setTag(con);
            }
        }

        //根据窗体大小调整控件大小
        private void setControls(float newx, float newy, Control cons)
        {
            //遍历窗体中的控件，重新设置控件的值
            foreach (Control con in cons.Controls)
            {
                if(con.Tag != null)
                {
                    string[] mytag = con.Tag.ToString().Split(new char[] { ':' });//获取控件的Tag属性值，并分割后存储字符串数组
                    float a = System.Convert.ToSingle(mytag[0]) * newx;//根据窗体缩放比例确定控件的值，宽度
                    con.Width = (int)a;//宽度
                    a = System.Convert.ToSingle(mytag[1]) * newy;//高度
                    con.Height = (int)(a);
                    a = System.Convert.ToSingle(mytag[2]) * newx;//左边距离
                    con.Left = (int)(a);
                    a = System.Convert.ToSingle(mytag[3]) * newy;//上边缘距离
                    con.Top = (int)(a);
                    Single currentSize = System.Convert.ToSingle(mytag[4]) * newy;//字体大小
                    con.Font = new Font(con.Font.Name, currentSize, con.Font.Style, con.Font.Unit);
                    if (con.Controls.Count > 0)
                    {
                        setControls(newx, newy, con);
                    }
                }
                
            }
        }
        private void Form1_Resize(object sender, EventArgs e)
        {
            float newx = (this.Width) / X; //窗体宽度缩放比例
            float newy = (this.Height) / Y;//窗体高度缩放比例
            setControls(newx, newy, this);//随窗体改变控件大小
        }
        #endregion
        private void OpenOnlyWindow()
        {
            Process[] processes = Process.GetProcesses();     //获得本机所有应用进程
            int currentCount = 0;                              //记录程序打开次数
            foreach (Process item in processes)                //循环本机所有应用进程名字
            {
                if (item.ProcessName == Process.GetCurrentProcess().ProcessName) //判断进程名字和本程序进程名字是否一致
                {
                    currentCount += 1;
                }
            }
            if (currentCount > 1)     //本程序进程大于2就退出
            {
                MessageBox.Show("重复打开");
                Application.Exit();
                return;
            }                           //记录程序打开次数

        }     // 禁止打开多个窗口

        #region 读写配置档       
        public bool ReadConfig()
        {
            string sFile = systemCfg_path;
            if (File.Exists(sFile))
            {
                try
                {
                    IniFile ini = new IniFile(sFile);
                    config.TestModel = ini.ReadValue("INFO", "TestModel").Trim();
                    config.TestMode = ini.ReadValue("INFO", "TestMode").Trim();

                    config.DGmoid = ini.ReadValue("INFO", "DGmoid").Trim();
                    config.DGstationid = ini.ReadValue("INFO", "DGstationid").Trim();
                    config.DGlineid = ini.ReadValue("INFO", "DGlineid").Trim();
                    config.DGequipID = ini.ReadValue("INFO", "DGequipID").Trim();

                    config.DGMESUrl = ini.ReadValue("INFO", "DGMESUrl").Trim();
                    config.MESdataLength = Convert.ToInt32(ini.ReadValue("INFO", "MESdataLength").Trim());//暂时保留
                    config.LogPath = ini.ReadValue("INFO", "LogPath").Trim();
                    config.CertificatePath = ini.ReadValue("INFO", "CertificatePath").Trim();

                    config.VOIPTestORNo = ini.ReadValue("INFO", "VOIPTestORNo").Trim();

                    config.ProgramName = ini.ReadValue("INFO", "ProgramName").Trim();
                    config.SN1Length = Convert.ToInt32(ini.ReadValue("INFO", "SN1Length"));
                    config.SN2Length = Convert.ToInt32(ini.ReadValue("INFO", "SN2Length"));
                    config.SNInputNumber = Convert.ToInt32(ini.ReadValue("INFO", "SNInputNumber"));


                    config.DGcustID = ini.ReadValue("INFO", "DGcustID").Trim();
                    config.DGpartno = ini.ReadValue("INFO", "DGpartno").Trim();
                    config.DGuserid = ini.ReadValue("INFO", "DGuserid").Trim();
                    config.DGproductgroup = ini.ReadValue("INFO", "DGproductgroup").Trim();
                    config.UploadFile = ini.ReadValue("INFO", "UploadFile").Trim();
                    config.ServiceLogPath = ini.ReadValue("INFO", "ServiceLogPath").Trim();

                    config.MESdataLength = Convert.ToInt32(ini.ReadValue("INFO", "MESdataLength").Trim());
                    if (config.TestMode.Contains("production") && string.IsNullOrEmpty(config.ServiceLogPath))
                    {
                        MessageBox.Show("上传到服务器的Log 路径为空！请重新设置！", "Log路径错误", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        Trace.WriteLine("基本设置上传到服务器的Log 路径为空！请重新设置并保存！");
                        return false;
                    }
                    if (string.IsNullOrEmpty(config.LogPath))
                    {
                        MessageBox.Show("程序测试Log 路径为空！请重新设置！", "Log路径错误", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        Trace.WriteLine("基本设置程序测试Log 路径为空！请重新设置并保存！");
                        return false;
                    }

                    return true;
                }
                catch (Exception ex)
                {
                    Trace.WriteLine(System.Reflection.MethodBase.GetCurrentMethod().Name + " " + ex.ToString());
                }
            }
            return false;

        }
        public bool ReadJsonToComCFG()
        {
            string sFile = TestIPCfg_path;
            try
            {
                if (File.Exists(sFile))
                {
                    string JsonStr = File.ReadAllText(sFile);
                    comCfg_L = new List<TestIPCfg>();
                    comCfg_L = JsonConvert.DeserializeObject<List<TestIPCfg>>(JsonStr);
                    return true;
                }
            }
            catch (Exception ex)
            {
              
                Trace.WriteLine(System.Reflection.MethodBase.GetCurrentMethod().Name + " " + ex.ToString());
            }
            return false;

        }
        private void UIInit()
        {
            if (ReadConfig()&& ReadJsonToComCFG())
            {
                this.tbModel.Text = config.TestModel;
                this.tbstationID.Text = config.DGstationid;
                this.tbTestMode.Text = config.TestMode;

                _systemCfg = new StructConfig();
                _systemCfg = config;//全局用

                string s = tbstationID.Text;
                s = s.Split('.')[0];
                this.Text = config.TestModel + "_" + s + "_V" + System.Reflection.Assembly.GetExecutingAssembly().GetName().Version.ToString();
                Trace.WriteLine("打开程序，程序版本是："+this.Text);

            }
            else
            {
                Trace.WriteLine(System.Reflection.MethodBase.GetCurrentMethod().Name + " config 读取失败");
            }
            if (config.VOIPTestORNo.ToLower().Contains("true"))
            {
                vOIPAPI = new VOIPAPI();
                VOIPInit = vOIPAPI.VOIPInitSystem();//语音卡driver初始化
                Trace.WriteLine(System.Reflection.MethodBase.GetCurrentMethod().Name + $"语音卡初始化结果：{VOIPInit}");
            }
        }
        #endregion

        #region 定时器
        void testViewList_changeEvent(bool value, int index)
        {
            Trace.WriteLine(System.Reflection.MethodBase.GetCurrentMethod().Name +  $" testViewList_changeEvent index:{index}");

            int index1 = (index + 1) % testViewlist.Count;
            for(int i = 0; i < testViewlist.Count-2; i ++)
            {
                if (!comCfg_L[index1].Select || testViewlist[index1].lbTestResultColor() == Color.Yellow)
                    index1 = (index1 + 1) % testViewlist.Count;
                else break;
            }
            testViewlist[index1].tbSNFocus();
           
        }
        #endregion
        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                Trace.WriteLine(System.Reflection.MethodBase.GetCurrentMethod().Name + " 关闭程序");
                Process[] processes = Process.GetProcesses();
                foreach (Process p in processes)
                {
                    if (p.ProcessName == "ATSuite")
                    {
                        p.Kill();
                    }
                }
                if (VOIPInit)//语音卡初始成功就全关闭了
                {
                    vOIPAPI.ExitSystem();
                }
            }
            catch (Exception ex)
            {
                Trace.WriteLine(System.Reflection.MethodBase.GetCurrentMethod().Name + " " + ex.ToString());

            }
            GC.Collect();
            System.Environment.Exit(0);
        }

        #region 信息设置
        private void 基本信息设置ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if(PassowordConfirm())
            {
                SystemConfig system_config = new SystemConfig(ConfigType.System);
                system_config.ShowDialog();
            }
            
        }
        MessageBoxPassword PasswordFrm;
        private void dUT设置ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (PassowordConfirm())
            {
                SystemConfig system_config = new SystemConfig(ConfigType.CaseConfig);
                system_config.ShowDialog();
            }
            
        }
        private bool PassowordConfirm()
        {
            PasswordFrm = new MessageBoxPassword();
            PasswordFrm.MessageBoxShow("信息确认", "请输入密码");
        
            DialogResult result = PasswordFrm.ShowDialog();
            PasswordFrm.tbSNFocus();
            if (PasswordFrm.isOK)
                return true;
            return false;
        }
        #endregion

        /// <summary>
        /// 重置所有测项
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void bt_Reset_Click(object sender, EventArgs e)
        {

            try
            {
                Trace.WriteLine(" 重置所有测项！");

                for (int i = 0; i < TestviewCount; i++)
                {
                    testViewlist[i].FormInit();
                }

                Process[] processes = Process.GetProcesses();
                foreach (Process p in processes)
                {
                    if (p.ProcessName == "ATSuite")
                    {
                        p.Kill();
                    }
                }
                if (VOIPInit)//语音卡初始成功就全关闭了
                {
                    vOIPAPI.ExitSystem();
                }
            }
            catch (Exception ex)
            {
                Trace.WriteLine(System.Reflection.MethodBase.GetCurrentMethod().Name +"  "+ex.ToString());

            }
        }

        //DosCmd dosCmd = new DosCmd();    // cmd 调用
        //string Str = dosCmd.RunDosCmd($"cd {_systemCfg.CertificatePath}");
        //Trace.WriteLine("DOSSSSSSSSSSSSSSSSS "+ Str);
        //Str = dosCmd.RunDosCmd($"dir Config.ini");
        //Trace.WriteLine("DOSSSSSSSSSSSSSSSSS " + Str);

        //Trace.WriteLine("Print item");
        //string[] Str2 = Str.Split(new char[] { ' ','\r','\n'});
        //foreach(var item in Str2)
        //{
        //    if(!string.IsNullOrEmpty(item))
        //    {
        //        Trace.WriteLine(item);
        //    }
        //}

        //return;
        //CharacterConversion charConvert = new CharacterConversion();  // 字符串转换
        //string result = "";
        //string redata = "nEnter = 10\r\nThe usb is not mounted\r\npress q to exit!\r\nvrgEndptPacketCb1: endpt[0] uHdl[0] epPacketp[0x0xa5afec28] length[28]\r\nvrgEndptPacketCb1: endpt[0] uHdl[0] epPacketp[0x0xa5afec28] length[28]\r\nvrgEndptPacketCb1: endpt[0] uHdl[0] epPacketp[0x0xa5afec28] length[28]\r\nvrgEndptPacketCb1: endpt[0] uHdl[0] epPacketp[0x0xa5afec28] length[28]";
        //charConvert.CompareTestValue(redata, "the USB2.0 test OK!", "the", "NA", "NA", "NA", ref result);
        //MessageBox.Show(result);
    }
}
