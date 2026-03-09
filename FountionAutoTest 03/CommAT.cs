using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using System.Diagnostics;
using System.IO;
using System.IO.Ports;
using System.Threading;
using System.Windows.Forms;
using System.Net;
using System.Web;
using System.Security.Cryptography;
using System.Globalization;



namespace CommAT
{

    class COMPORT
    {
        SerialPort portComm;
        int nPortNo;
        int nBaudRate;
        string sPortName;
        bool bGpsOn;
        private List<DevicePort> lSpecialComPorts;
        public int PortNo
        {
            get             //得到
            {
                return nPortNo;
            }
            set             //设置
            {
                Close();
                nPortNo = value;
                portComm.PortName = "COM" + nPortNo.ToString();
            }
        }
        public string PortName  // 串口名 属性  
        {
            get
            {
                return sPortName;
            }
            set
            {
                Close();
                sPortName = value;
                portComm.PortName = sPortName;
            }
        }
        public int BaudRate     // 波特率 属性  
        {
            get
            {
                return nBaudRate;
            }
            set
            {
                nBaudRate = value;
                portComm.BaudRate = nBaudRate;
            }
        }
        public bool GPSStatusON
        {
            get
            {
                return bGpsOn;
            }
            set
            {
                bGpsOn = value;
            }
        }
        /// <summary>
        /// 定义串口
        /// </summary>
        /// <param name="portname">串口名称</param>
        /// <param name="baudrate">串口通信波特率</param>
        public COMPORT(string portname, int baudrate, Parity parity, int dataBits, StopBits stopBits)  //结构函数 串口定义 串口 波特率 
        {
            nPortNo = 1;
            portComm = new SerialPort();
            portComm.BaudRate = baudrate;
            portComm.PortName = portname;
            portComm.Parity = parity;
            portComm.DataBits = dataBits;
            portComm.StopBits = stopBits;
            portComm.ReadBufferSize = 1024 * 1024;
            portComm.WriteBufferSize = 1024 * 1024;
            portComm.NewLine = "\r\n";
            bGpsOn = false;
            lSpecialComPorts = new List<DevicePort>();

        }

        /// <summary>
        /// 发送指令，接收反馈值，并比对是否正确
        /// </summary>
        /// <param name="ATCom">AT指令</param>
        /// <param name="returndata">需要对比的数据</param>
        /// <param name="sleeptime">等待时间</param>
        /// <returns></returns>
        public bool ReceiveReturnData(string ATCom, string returndata, int sleeptime = 100)   // 比对返回值是否一致 
        {
            string returnData;
            try
            {
                if (DiscardInBuffer())
                {
                    portComm.WriteLine(ATCom);
                    Thread.Sleep(sleeptime);
                    returnData = portComm.ReadExisting().ToString();

                    if (returnData.Contains(returndata))
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
                return false;

            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public bool ReceiveReturnData(string ATCom, string keyword, ref string returnData)
        {
            portComm.DiscardInBuffer();    // 丢掉缓存中的数据      
            portComm.WriteLine(ATCom);
            for (int i = 0; i < 15; i++)
            {
                returnData += portComm.ReadExisting().ToString();
                if (returnData.Contains(keyword))
                {
                    return true;
                }
                Thread.Sleep(500);
            }
            return false;
        }
        public string ReceiveReturnData(string ATCom)
        {
            string returnData;
            portComm.DiscardInBuffer();    // 丢掉缓存中的数据
            Thread.Sleep(100);
            portComm.WriteLine(ATCom);
            Thread.Sleep(500);
            returnData = portComm.ReadExisting().ToString();
            return returnData;
        }
        public string ReceiveReturnData(string ATCom, int Testtime = 10)
        {
            string returnData = "";
            portComm.DiscardInBuffer();    // 丢掉缓存中的数据
            Thread.Sleep(100);
            portComm.WriteLine(ATCom);
            for (int i = 0; i < Testtime; i++)
            {
                returnData = portComm.ReadExisting().ToString();
                if (returnData != "")
                {
                    break;
                }
                Thread.Sleep(100);
            }
            return returnData;
        }
        public string ReceiveReturnData(int sleeptime)
        {
            string returnData;
            Thread.Sleep(sleeptime);
            try
            {
                returnData = portComm.ReadExisting();
                return returnData;
            }
            catch (Exception ex)
            {
                return "读取异常";
            }
        }
        public byte[] ReceiveReturnData(byte[] buf,int length, int sleeptime)
        {
            byte[] buf1 = new byte[length];
            if (SendByte(buf))
            {
                Thread.Sleep(sleeptime);
                buf1 = ReceiveByte(length);
            }
            return buf1;
        }
        public string ReceiveReturnData(byte[] buf)
        {
            string re = "";
            if (SendByte(buf))
            {
                Thread.Sleep(100);
                re = portComm.ReadExisting();
            }
            return re;
        }

        ~COMPORT()
        {
            Stop();
            portComm = null;
        }
        public bool DiscardInBuffer()
        {
            try
            {
                portComm.DiscardInBuffer();
            }
            catch (Exception ex)
            {
                return false;
            }
            return true;
        }
        public bool SendByte(byte[] data)
        {
            try
            {
                if (DiscardInBuffer())
                {
                    portComm.Write(data, 0, data.Length);
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {

                return false;
            }


        }
        public bool Write(string sData)
        {
            try
            {
                portComm.Write(sData);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }


        }
        public bool WriteLine(string sdata)
        {
            try
            {
                portComm.WriteLine(sdata);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public byte[] ReceiveByte(int redataLngth)
        {
            byte[] buf = new byte[redataLngth];
            try
            {
                portComm.Read(buf, 0, redataLngth);
                return buf;
            }
            catch (Exception ex)
            {
                return buf;
            }
        }

        public bool Open()   //打开串口
        {
            Close();
            try
            {
                portComm.Open();
            }
            catch (Exception ex)
            {

                return false;
            }
            return true;
        }
        public bool Isopen()
        {
            if (portComm.IsOpen)
            {
                return true;
            }
            return false;
        }
        public void Close()   //关闭串口
        {
            if (portComm.IsOpen)
            {
                try
                {
                    portComm.Close();
                }
                finally
                {

                    portComm.Dispose();
                }
            }

        }
        public void Stop()
        {
            Close();
        }

    }


    class WEBSERVICE
    {
        static string api_secret = "abcdefg";       // time 是 123456789，api_token 即是  md5('123456789abcdef') external
        string sEpoch = "";

        //海外版URL
        const string START_BIND_URL_EXT = "http://dev.misafes2.qiwocloud2.com/?action=bind&api_token=%API_TOKEN&qrcode=%QRCODE&sim=%SIMCODE&time=%TIME";

        //国内版URL
        const string START_BIND_URL_INT = "http://111.206.81.229/start_test?qr=%QRCODE&pn=%SIMCODE";
        // const string CHECK_BIND_URL_INT = "http://111.206.81.229/test_check?hc=%HARDCODE&imei=%IMEICODE&qr=%QRCODE";
        const string CHECK_BIND_URL_INT = "http://111.206.81.229/test_imei?imei=%IMEICODE";

        const string SIMULATIVE_START_URL = "http://m.baby.360.cn/factory/test?mode=1&pn=%SIMCODE&qr=%QRCODE";

        public WEBSERVICE()
        {

        }
        /// <summary> 
        /// 获取时间戳  
        /// </summary>  
        /// <returns></returns>  
        private string GetTimeStamp()
        {
            TimeSpan ts = DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, 0);
            return Convert.ToInt64(ts.TotalSeconds).ToString();
        }
        /// <summary> 
        /// 获取api token  
        /// </summary>  
        /// <returns></returns> 
        private string GetApi_token()
        {
            sEpoch = GetTimeStamp();
            string api_token_BeforeMD5 = sEpoch + api_secret;
            MD5CryptoServiceProvider md5 = new MD5CryptoServiceProvider();

            byte[] bytValue, bytHash;
            bytValue = Encoding.Default.GetBytes(api_token_BeforeMD5);
            bytHash = md5.ComputeHash(bytValue);
            md5.Clear();

            string sTemp = "";
            for (int i = 0; i < bytHash.Length; i++)
            {
                sTemp += bytHash[i].ToString("X").PadLeft(2, '0');
            }

            return sTemp.ToLower();
        }
        /// <summary> 
        /// 海外版绑定
        /// </summary>  
        /// <returns>
        /// TRUE:绑定成功
        /// FALSE:失败
        /// </returns> 
        public bool QRBind_EXT(string strQR, string strSIM, out int outErrCode, out string outErrMessage)
        {
            outErrCode = 0;
            outErrMessage = "";

            if ((strQR.Length <= 0) || (strSIM.Length <= 0))
            {
                outErrMessage = "参数错误";
                outErrCode = 400;
                return false;
            }

            string sURL = START_BIND_URL_EXT;
            sURL = sURL.Replace("%API_TOKEN", GetApi_token());
            sURL = sURL.Replace("%QRCODE", strQR);
            sURL = sURL.Replace("%SIMCODE", strSIM);
            sURL = sURL.Replace("%TIME", sEpoch);
            //创建一个HTTP请求
            try
            {
                HttpWebRequest webrequest = (HttpWebRequest)WebRequest.Create(sURL);
                HttpWebResponse webreponse = (HttpWebResponse)webrequest.GetResponse();
                using (Stream stream = webreponse.GetResponseStream())
                {
                    byte[] rsByte = new Byte[webreponse.ContentLength];  //save data in the stream

                    stream.Read(rsByte, 0, (int)webreponse.ContentLength);
                    string strRs = System.Text.Encoding.UTF8.GetString(rsByte, 0, rsByte.Length).ToString();
                    stream.Close();

                    strRs = strRs.Replace("\"", "");
                    if (strRs.Contains(":0"))
                    {
                        outErrCode = 0;
                        outErrMessage = "绑定成功";
                    }
                    else if (strRs.Contains(":7110"))
                    {
                        outErrCode = 7110;
                        outErrMessage = "绑定错误";
                        return false;
                    }
                    else if (strRs.Contains(":1221"))
                    {
                        outErrCode = 1221;
                        outErrMessage = "sim 卡号非法";
                        return false;
                    }
                    else if (strRs.Contains(":1211"))
                    {
                        outErrCode = 1211;
                        outErrMessage = "QR code非法";
                        return false;
                    }
                    else
                    {
                        outErrCode = 7110;
                        outErrMessage = "绑定错误";
                        return false;
                    }
                }
            }
            catch (Exception exp)
            {
                outErrMessage = exp.ToString();
                outErrCode = 400;
                return false;
            }

            return true;
        }

        /// <summary> 
        /// 国内版绑定
        /// </summary>  
        /// <returns>
        /// TRUE:绑定成功
        /// FALSE:失败
        /// </returns> 
        public bool QRBind_INT(string strQR, string strSIM, out int outErrCode, out string outErrMessage)
        {
            outErrCode = 0;
            outErrMessage = "";

            if ((strQR.Length <= 0) || (strSIM.Length <= 0))
            {
                outErrMessage = "无效QR码或无效手机号";
                outErrCode = 1;
                return false;
            }

            string sURL = START_BIND_URL_INT;
            sURL = sURL.Replace("%QRCODE", strQR);
            sURL = sURL.Replace("%SIMCODE", strSIM);
            try
            {

                //创建一个HTTP请求
                HttpWebRequest webrequest = (HttpWebRequest)WebRequest.Create(sURL);
                HttpWebResponse webreponse = (HttpWebResponse)webrequest.GetResponse();
                using (Stream stream = webreponse.GetResponseStream())
                {
                    byte[] rsByte = new Byte[webreponse.ContentLength];  //save data in the stream

                    stream.Read(rsByte, 0, (int)webreponse.ContentLength);
                    string strRs = System.Text.Encoding.UTF8.GetString(rsByte, 0, rsByte.Length).ToString();
                    stream.Close();
                    if (strRs.Contains("0"))
                    {
                        outErrCode = 0;
                        outErrMessage = "短信已下发";
                    }
                    else if (strRs.Contains("1"))
                    {
                        outErrCode = 1;
                        outErrMessage = "无效QR码或无效手机号";
                        return false;
                    }
                    else if (strRs.Contains("2"))
                    {
                        outErrCode = 2;
                        outErrMessage = "短信下发错误";
                        return false;
                    }
                    else if (strRs.Contains("3"))
                    {
                        outErrCode = 3;
                        outErrMessage = "错误的手机号或iccid";
                        return false;
                    }
                    else
                    {
                        outErrCode = 2;
                        outErrMessage = "短信下发错误";
                        return false;
                    }
                }
            }
            catch (Exception exp)
            {
                outErrMessage = exp.ToString();
                outErrCode = 2;
                return false;
            }

            return true;
        }

        /// <summary> 
        /// 国内版绑定Check
        /// </summary>  
        /// <returns>
        /// 返回已绑定的SIMCODE,返回0，没绑定
        /// </returns> 
        public string QRBind_Check_INT(string strIMEI)
        {

            if ((strIMEI.Length <= 0))
            {
                return "0";
            }

            string sURL = CHECK_BIND_URL_INT;
            sURL = sURL.Replace("%IMEICODE", strIMEI);
            try
            {
                //创建一个HTTP请求
                HttpWebRequest webrequest = (HttpWebRequest)WebRequest.Create(sURL);
                HttpWebResponse webreponse = (HttpWebResponse)webrequest.GetResponse();
                using (Stream stream = webreponse.GetResponseStream())
                {
                    byte[] rsByte = new Byte[webreponse.ContentLength];  //save data in the stream

                    stream.Read(rsByte, 0, (int)webreponse.ContentLength);
                    string strRs = System.Text.Encoding.UTF8.GetString(rsByte, 0, rsByte.Length).ToString();
                    stream.Close();
                    return strRs;
                }

                //WebClient client = new WebClient();
                //using (Stream stream = client.OpenRead(sURL))
                //{
                //    byte[] rsByte = new Byte[stream.Length];  //save data in the stream

                //    stream.Read(rsByte, 0, (int)stream.Length);
                //    string strRs = System.Text.Encoding.UTF8.GetString(rsByte, 0, rsByte.Length).ToString();
                //    stream.Close();
                //    return strRs;
                //}
            }
            catch (Exception)
            {
                return "0";
            }
        }

        /// <summary> 
        /// 测试模拟国内版绑定
        /// </summary>  
        /// <returns>
        /// TRUE:绑定成功
        /// FALSE:失败
        /// </returns> 
        public bool Simulation_QRBind(string strQR, string strSIM, out int outErrCode, out string outErrMessage)
        {
            outErrCode = 0;
            outErrMessage = "";

            if ((strQR.Length <= 0) || (strSIM.Length <= 0))
            {
                outErrMessage = "无效QR码或无效手机号";
                outErrCode = 1;
                return false;
            }

            string sURL = SIMULATIVE_START_URL;
            sURL = sURL.Replace("%QRCODE", strQR);
            sURL = sURL.Replace("%SIMCODE", strSIM);
            try
            {

                //创建一个HTTP请求
                HttpWebRequest webrequest = (HttpWebRequest)WebRequest.Create(sURL);
                HttpWebResponse webreponse = (HttpWebResponse)webrequest.GetResponse();
                using (Stream stream = webreponse.GetResponseStream())
                {
                    byte[] rsByte = new Byte[webreponse.ContentLength];  //save data in the stream

                    stream.Read(rsByte, 0, (int)webreponse.ContentLength);
                    string strRs = System.Text.Encoding.UTF8.GetString(rsByte, 0, rsByte.Length).ToString();
                    stream.Close();
                    if (strRs.Contains("0"))
                    {
                        outErrCode = 0;
                        outErrMessage = "短信已下发";
                    }
                    else if (strRs.Contains("1"))
                    {
                        outErrCode = 1;
                        outErrMessage = "无效QR码或无效手机号";
                        return false;
                    }
                    else if (strRs.Contains("2"))
                    {
                        outErrCode = 2;
                        outErrMessage = "短信下发错误";
                        return false;
                    }
                    else if (strRs.Contains("3"))
                    {
                        outErrCode = 3;
                        outErrMessage = "错误的手机号或iccid";
                        return false;
                    }
                    else
                    {
                        outErrCode = 2;
                        outErrMessage = "短信下发错误";
                        return false;
                    }
                }
            }
            catch (Exception exp)
            {
                outErrMessage = exp.ToString();
                outErrCode = 2;
                return false;
            }

            return true;
        }
    }
}