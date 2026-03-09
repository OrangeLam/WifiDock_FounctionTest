using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TestStation;
using System.Threading;

namespace FountionAutoTest
{
    public partial class ButtonTest : Form
    {
        int timer = 0;
        public bool testflag = false;
        public string connect = "";
        public string LocalIP = "";
        public ButtonTest(string localip)
        {
            InitializeComponent();
            LocalIP = localip;
        }
        //Form1 form1 = new Form1();
        TelnetManager telnet = new TelnetManager();
        private void timer1_Tick(object sender, EventArgs e)
        {
            timer++;
            lbtimer.Text = timer.ToString();
        }

        private void ButtonTest_Load(object sender, EventArgs e)
        {
            timer = 0;
            lbtimer.Text = "0";
            timer1.Start();
            Thread dt = new Thread(new ThreadStart(test));
            dt.IsBackground = true;
            dt.Start();
        }

        private void test()
        {
            bool wpsshort = false;
            bool wpslong = false;
            bool resetshort = false;
            bool resetlong = false;
            bool serial = false;

            //string login = "Hostname:192.168.1.1 " + " Username: admin" + " Password: admin" +  " Port: 23" ;
            // form1.ShowSendInfor(login);
            //string str=telnet.Login("192.168.1.1", "admin", "admin", 23, LocalIP);
            telnet.Open("192.168.1.1", 23, LocalIP);
            Thread.Sleep(500);
            //string str=telnet.WriteLineAndRead("sh");
            string str = telnet.WriteLineAndRead("cat /dev/ttyAMA0 &");
            connect += str;
            str = telnet.WriteLineAndRead("/usr/bin/factorytest");
            connect += str;
            string message = "确认所有灯是否闪烁 ： ";
            DialogResult dr = MessageBox.Show(message, "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (dr == DialogResult.Yes)
            {
                lbLED.Text = "PASS";
                lbLED.BackColor = Color.Green;
                // ShowRecvInfor(str);
                for (; timer < 40;)
                {
                    str = telnet.Read(100);
                    //ShowRecvInfor(s);
                    connect += str;
                    if (str.Contains("WPS(short)"))
                    {
                        WPSShort();
                        wpsshort = true;
                    }
                    if (str.Contains("WPS(long)"))
                    {
                        WPSLong();
                        wpslong = true;
                    }
                    if (str.Contains("RESET(short)"))
                    {
                        RESETShort();
                        resetshort = true;
                    }
                    if (str.Contains("RESET(long)"))
                    {
                        RESETLong();
                        resetlong = true;
                    }
                    if (str.Contains("Serial OK"))
                    {
                        SreialTLong();
                        serial = true;
                    }
                    if (wpsshort && wpslong && resetshort && resetlong && serial)
                    {
                        testflag = true;
                        //connect = richTextBox2.Text;
                        this.Close();
                    }
                    Thread.Sleep(1000);
                }
            }
            testflag = false;
            // connect = richTextBox2.Text;
            this.Close();
        }

        public void WPSShort()
        {
            lbWPSShort.Text = "PASS";
            lbWPSShort.BackColor = Color.Green;
        }
        public void WPSLong()
        {
            lbWPSLong.Text = "PASS";
            lbWPSLong.BackColor = Color.Green;
        }
        public void RESETShort()
        {
            lbRESETShort.Text = "PASS";
            lbRESETShort.BackColor = Color.Green;
        }
        public void RESETLong()
        {
            lbRESTLong.Text = "PASS";
            lbRESTLong.BackColor = Color.Green;
        }
        public void SreialTLong()
        {
            lbSerial.Text = "PASS";
            lbSerial.BackColor = Color.Green;
        }

    }
}
