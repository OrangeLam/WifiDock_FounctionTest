using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Threading;
using System.IO;
using CommonLib;
using System.Diagnostics;
using static FountionAutoTest.GlobalClass;
using FountionAutoTest.Common;

namespace FountionAutoTest
{
    public class VOIPAPI
    {
        public ushort TotalLine;
        public LINESTRUCT[] Lines;
        public StringBuilder VoicePath = new StringBuilder();
        public StringBuilder sTmp = new StringBuilder();

        public List<VOIPITEM> _testIteamName = new List<VOIPITEM>();
        public int _testItemCount = 7;
        public string dialNum = "159*";
        public enum CHANNEL_STATE
        {
            CH_FREE,
            CH_CONNECT,
            CH_HANGUP,
            CH_HANGUPVLOT,
            CH_RINGDETECT,
            CH_OFFHOOK,
            CH_OFFHOOKVLOT,
            CH_DIAL,
            CH_HANGUP1,//最后挂机
            OVER
        };
        public struct VOIPITEM
        {
            public string testItemName;
            public bool testOrNo;
        }

        public struct LINESTRUCT
        {
            public int nType;
            public CHANNEL_STATE State;
            public string TelNum;
            public char[] CallerID;
            public char[] Dtmf;
        };
        [DllImport("kernel32 ")] private static extern long WritePrivateProfileString(string section, string key, string val, string filePath);
        [DllImport("kernel32 ")] private static extern int GetPrivateProfileString(string section, string key, string def, StringBuilder retVal, int size, string filePath);
        public void GetVoicePath()
        {
            try
            {
                string str = Environment.GetFolderPath(Environment.SpecialFolder.System);
                string FileName = System.IO.Path.GetDirectoryName(str);

                FileName = FileName + "\\tc08a-v.ini";
                GetPrivateProfileString("SYSTEM", "InstallDir", "", VoicePath, 100, FileName);
                VoicePath.Append("voc\\");
            }
            catch (Exception ex)
            {
                // loggerMain.Fatal(ex.ToString());
                //ShowInfor("Fatal", ex.ToString());
                Trace.WriteLine(ex.ToString());
            }

        }
        public bool VOIPInitSystem()
        {
            ushort i;
            try
            {
                ReadLimit();
                GetVoicePath();

                Tc08a32.DisableCard();
                Tc08a32.FreeDRV();

                int DriverOpenFlag = Tc08a32.LoadDRV();

                if (DriverOpenFlag != 0)
                {
                    Trace.WriteLine("Load driver FAIL !");
                    return false;
                }

                TotalLine = Tc08a32.CheckValidCh();

                if (Tc08a32.EnableCard(TotalLine, 1024 * 8) != 0)
                {
                    Tc08a32.FreeDRV();
                    Trace.WriteLine("Enable Board FAIL!");
                    return false;
                }
                Lines = new LINESTRUCT[TotalLine];
                Tc08a32.SetBusyPara(350);

                for (i = 0; i < TotalLine; i++)
                {
                    LINESTRUCT Line = new LINESTRUCT()
                    {
                        nType = Tc08a32.CheckChTypeNew(i),//应该都为外线通道
                        State = CHANNEL_STATE.CH_FREE,
                        TelNum = "",
                        CallerID = new char[32],
                        Dtmf = new char[32]
                    };
                    Lines[i] = Line;


                }
                NewSig.Sig_Init(0);
            }
            catch (Exception ex)
            {
                Trace.WriteLine(ex.ToString());
                return false;
            }
            return true;
        }
        #region 读取文档测试流程
        public bool ReadLimit()                   // 读取测试SPEC  
        {
            try
            {
                string sFile = voipCfg_path;
                if (!File.Exists(sFile))
                {
                    MessageBox.Show("VOIPConfig.ini 不存在！");
                    Trace.WriteLine("VOIPConfig.ini 不存在！");
                    return false;
                }

                _testIteamName = new List<VOIPITEM>();
                IniFile ini = new IniFile(sFile);
                for (int i = 0; i < _testItemCount; i++)
                {
                    VOIPITEM vOIPITEM = new VOIPITEM();
                    string _testItem = ini.ReadValue("VOIP", "TestItemName" + i.ToString()).Trim();
                    bool _testorNo = ini.ReadValue("VOIP", "TestOrNo" + i.ToString()).Trim() == "true" ? true : false;

                    vOIPITEM.testItemName = _testItem;
                    vOIPITEM.testOrNo = _testorNo;
                    _testIteamName.Add(vOIPITEM);
                }
                return true;
            }
            catch (Exception ex)
            {
                Trace.WriteLine("读取VOIPConfig.ini配置文件异常，检查配置文件是否存在！" + ex);
                return false;
            }
        }
        #endregion

        /// <summary>
        /// Exit
        /// </summary>
        public void ExitSystem()
        {
            Tc08a32.DisableCard();
            Tc08a32.FreeDRV();
        }

        /// <summary>
        /// 挂机
        /// </summary>
        public void ResetChannel(int chan)
        {
            if (Lines[chan].nType == Tc08a32.CHTYPE_TRUNK)
            {
                Tc08a32.HangUp(chan);
                NewSig.Sig_ResetCheck(chan);
                Tc08a32.StartSigCheck(chan);
            }
            Lines[chan].State = CHANNEL_STATE.CH_FREE;
            Lines[chan].Dtmf[0] = '0';
            Lines[chan].CallerID[0] = '0';
        }
        /// <summary>
        /// 电压
        /// </summary>
        private int GetVol(int chan)
        {
            if (Tc08a32.CHTYPE_TRUNK != Lines[chan].nType)
            {
                string error = $"{DateTime.Now.ToString()} [FATA] Line{chan}不是外线，无法获取电压\r\n";
                Trace.WriteLine(error);
                return -1;
            }
            int vol = Tc08a32.GetLineVoltage(chan, null);
            return vol;
        }
        /// <summary>
        /// 振铃检测
        /// </summary>
        private bool RingDetect(int chan)
        {
            if (Tc08a32.CHTYPE_TRUNK != Lines[chan].nType)
            {
                string error = $"{DateTime.Now.ToString()} [FATA] Line{chan}不是外线，无法获取电压\r\n";
                Trace.WriteLine(error);
                return false;
            }
            return Tc08a32.RingDetect(chan);
        }
        /// <summary>
        /// 摘机
        /// </summary>
        private void OffHook(int chan)
        {
            if (Tc08a32.CHTYPE_TRUNK != Lines[chan].nType)
            {
                string error = $"{DateTime.Now.ToString()} [FATA] Line{chan}不是外线，无法获取电压\r\n";
                Trace.WriteLine(error);
                return;
            }
            Tc08a32.ResetCallerIDBuffer(chan);

            StringBuilder callerid = new StringBuilder();
            foreach (var item in Lines[chan].CallerID) callerid.Append(item);

            int time = 3000;
            int a = -1;
            while (a != 3 && time > 0)
            {
                a = Tc08a32.GetCallerIDStr(chan, callerid);
                Trace.WriteLine($"Line{chan}  GetCallerIDStr: {a}");
                Thread.Sleep(300);
                time -= 300;
            }

            Tc08a32.OffHook(chan);
            Tc08a32.StartSigCheck(chan);

            Trace.WriteLine("摘机!!!!!!!!!!!");
        }
        /// <summary>
        /// 拨号
        /// </summary>
        /// <param name="chan"></param>
        /// <param name="hangupvolt"></param>
        /// <param name="ringdetectRes"></param>
        /// <returns></returns>
        private bool DialOut(int chan, out string dialmessage)
        {
            bool dialResult = false;
            string error = "";
            dialmessage = "";
            try
            {

                if (Tc08a32.CHTYPE_TRUNK != Lines[chan].nType)
                {

                    error = $"{DateTime.Now.ToString()} [FATA] Line{chan}不是外线，无法获取电压\r\n";
                    Trace.WriteLine(error);
                    return false;
                }
                Tc08a32.SendDtmfBuf(chan, dialNum);
                dialmessage = $"SendDtmfBuf({chan},{dialNum})\r\n";
                Trace.WriteLine($"Line{chan} CheckSendEnd " + Tc08a32.CheckSendEnd(chan));
                int timeout = 6 * 1000;
                int time = 0;
                while (!Tc08a32.CheckSendEnd(chan) && time < timeout)
                {
                    Tc08a32.PUSH_PLAY();
                    Tc08a32.FeedSigFunc();
                    Trace.WriteLine($"Line{chan} CheckSendEnd " + Tc08a32.CheckSendEnd(chan));
                    Thread.Sleep(200);
                    time += 200;
                }
                dialmessage += $"Line{chan} CheckSendEnd " + Tc08a32.CheckSendEnd(chan) + "\r\n";
                Trace.WriteLine($"Line{chan} CheckSendEnd " + Tc08a32.CheckSendEnd(chan) + "\r\n");
                if (Tc08a32.CheckSendEnd(chan))
                {
                    List<short> dtmfs = new List<short>();
                    short DtmfCode = Tc08a32.GetDtmfCode(chan);
                    Trace.WriteLine($"Line{chan} DtmfCode " + DtmfCode);
                    dtmfs.Add(DtmfCode);

                    while (DtmfCode != -1)
                    {
                        DtmfCode = Tc08a32.GetDtmfCode(chan);
                        if (DtmfCode != -1)
                        {
                            Trace.WriteLine($"Line{chan} DtmfCode " + DtmfCode);
                            dtmfs.Add(DtmfCode);
                        }
                    }
                    if (dtmfs.Count == 0)
                    {
                        dialmessage += $"Line{chan} CheckSendEnd Line{chan} GetDtmfCode 为空\r\n";
                        Trace.WriteLine($"Line{chan} CheckSendEnd Line{chan} GetDtmfCode 为空\r\n");
                        dialResult = false;
                    }
                    else if (dtmfs.Count == 1 && dtmfs[0] == -1)
                    {
                        dialmessage += $"Line{chan} CheckSendEnd Line{chan} GetDtmfCode {dtmfs[0]}\r\n";
                        Trace.WriteLine($"Line{chan} CheckSendEnd Line{chan} GetDtmfCode {dtmfs[0]}\r\n");
                        dialResult = false;
                    }
                    else
                    {
                        string strDtmfCode = "";
                        string strDtmfCodeSource = "";
                        foreach (var item in dtmfs)
                        {
                            strDtmfCodeSource = strDtmfCodeSource + item + " ";
                            strDtmfCode = strDtmfCode + DtmfToStr(item) + " ";
                        }

                        dialmessage += $"Line{chan} CheckSendEnd Line{chan} GetDtmfCode：{strDtmfCodeSource} 解析后：{strDtmfCode}  拨号：{dialNum}\r\n";
                        Trace.WriteLine($"Line{chan} CheckSendEnd Line{chan} GetDtmfCode：{strDtmfCodeSource} 解析后：{strDtmfCode}  拨号：{dialNum}\r\n");
                        dialResult = true;
                    }

                }
            }
            catch (Exception ex)
            {
                error = $"{DateTime.Now.ToString()} [FATA] Line{chan} {ex.ToString()}\r\n";
                Trace.WriteLine(error);
                dialmessage += error;
            }
            return dialResult;
        }
        private string DtmfToStr(short dtmfcode)
        {
            /// 1～9：1～9 键。10：0 键。11：*键。12：＃键。13：A 键。14：B 键。15：C 键。16：D 键
            string[] strDTMFCode = new string[17] { "-1", "1", "2", "3", "4", "5", "6", "7", "8", "9", "0", "*", "#", "A", "B", "C", "D" };
            string result = strDTMFCode[dtmfcode];
            return result;
        }

        public bool DoWork(int chan, out int hangupvolt, out string message)
        {
            bool result = false;
            message = "";
            hangupvolt = 0;
            try
            {

                Tc08a32.PUSH_PLAY();
                Tc08a32.FeedSigFunc();

                switch (Lines[chan].State)     //state transfer
                {
                    case CHANNEL_STATE.CH_FREE:
                        {
                            message = $"通道{chan}的状态{Lines[chan].State}开始初始化语音卡\rResetCallerIDBuffer\rInitDtmfBuf";
                            Tc08a32.InitDtmfBuf(chan);

                            Lines[chan].State = CHANNEL_STATE.CH_HANGUP;
                            Lines[chan].Dtmf[0] = '0';
                            Lines[chan].CallerID[0] = '0';
                            Thread.Sleep(300);
                            result = true;
                        }
                        break;
                    case CHANNEL_STATE.CH_HANGUP:
                        {
                            if (_testIteamName[0].testOrNo)                     //  不测试
                            {
                                message = $"通道{chan}VOIP_HandUp 挂机";
                                if (Lines[chan].nType == Tc08a32.CHTYPE_TRUNK)
                                {
                                    Tc08a32.HangUp(chan);
                                }
                            }
                            else
                            {
                                message = $"通道{chan}跳过 VOIP_HandUp 挂机";
                            }
                            result = true;

                            Lines[chan].State = CHANNEL_STATE.CH_HANGUPVLOT;
                        }
                        break;
                    case CHANNEL_STATE.CH_HANGUPVLOT:
                        {
                            if (_testIteamName[1].testOrNo)                     //  不测试
                            {
                                message = $"通道{chan}VOIP_Vlot 挂机电压: ";
                                int volt = GetVol(chan);
                                message += volt + "V";
                                hangupvolt = volt;
                            }
                            else
                            {
                                message = $"通道{chan}跳过 VOIP_Vlot 挂机电压";
                            }
                            result = true;
                            Lines[chan].State = CHANNEL_STATE.CH_RINGDETECT;
                        }
                        break;
                    case CHANNEL_STATE.CH_RINGDETECT:
                        {
                            if (_testIteamName[2].testOrNo)                     //  不测试
                            {
                                message = $"通道{chan}RingDetect 振铃检测 ";
                                for (int i = 0; i < 3; i++)
                                {
                                    result = RingDetect(chan);
                                    if (result) break;
                                    Thread.Sleep(200);
                                }
                                message += result;
                            }
                            else
                            {
                                message = $"通道{chan}跳过 RingDetect 振铃检测";
                                result = true;
                            }
                            Lines[chan].State = CHANNEL_STATE.CH_OFFHOOK;
                        }
                        break;
                    case CHANNEL_STATE.CH_OFFHOOK://摘机
                        {
                            if (_testIteamName[3].testOrNo)                     //  不测试
                            {
                                message = $"通道{chan}OffHook 摘机";
                                OffHook(chan);
                            }
                            else
                            {
                                message = $"通道{chan}跳过 OffHook 摘机";
                            }
                            result = true;
                            Lines[chan].State = CHANNEL_STATE.CH_OFFHOOKVLOT;
                        }
                        break;
                    case CHANNEL_STATE.CH_OFFHOOKVLOT:
                        {
                            if (_testIteamName[4].testOrNo)                     //  不测试
                            {
                                message = $"通道{chan}OFFHOOK_VLOT 摘机电压: ";
                                int volt = GetVol(chan);
                                message += volt + "V";
                            }
                            else
                            {
                                message = $"通道{chan}跳过 OFFHOOK_VLOT 摘机电压 ";
                            }
                            result = true;
                            Lines[chan].State = CHANNEL_STATE.CH_DIAL;
                        }
                        break;
                    case CHANNEL_STATE.CH_DIAL:
                        {
                            if (_testIteamName[5].testOrNo)                     //  不测试
                            {
                                message = $"通道{chan} Start Dial拨号测试\r\n ";
                                string dialmessage = "";
                                result = DialOut(chan, out dialmessage);
                                message += dialmessage;
                            }
                            else
                            {
                                message = $"通道{chan}跳过拨号Dial测试 ";
                                result = true;
                            }
                            Lines[chan].State = CHANNEL_STATE.CH_HANGUP1;
                        }
                        break;
                    case CHANNEL_STATE.CH_HANGUP1:
                        {
                            if (_testIteamName[6].testOrNo)                     //  不测试
                            {
                                message = $"通道{chan}VOIP_HandUp 挂机";

                                if (Lines[chan].nType == Tc08a32.CHTYPE_TRUNK)
                                {
                                    Tc08a32.HangUp(chan);
                                    //NewSig.Sig_ResetCheck(chan);
                                }
                            }
                            else
                            {
                                message = $"通道{chan}跳过 VOIP_HandUp 挂机";
                            }
                            result = true;
                            Lines[chan].State = CHANNEL_STATE.OVER;
                        }
                        break;
                    case CHANNEL_STATE.OVER:
                        {
                            message = $"通道{chan}语音卡结束测试";
                            result = true;
                        }
                        break;

                }//end switch

                if (Lines[chan].nType == Tc08a32.CHTYPE_TRUNK && Lines[chan].State != CHANNEL_STATE.CH_FREE)        //exception
                {
                    if (NewSig.Sig_CheckBusy(chan) != 0)
                    {
                        Trace.WriteLine($"chan:{chan}  Sig_CheckBusy->ResetChannel");
                        ResetChannel(chan);
                    }
                }
                Thread.Sleep(200);
            }
            catch (Exception ex)
            {
                message = ex.ToString();
            }
            string error = $"{DateTime.Now.ToString()} [Receive] Line{chan} {message}\r\n";
            Trace.WriteLine(error);
            return result;
        }




    }
}
