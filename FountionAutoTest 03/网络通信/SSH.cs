using Renci.SshNet;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace HDXPCBAFunctionTest.网络通信
{
    class SSH
    {
        public SshClient sshClient;
        private ShellStream stream;
        /// <summary>
        /// 登录SSH
        /// </summary>
        public bool Open(ConnectionInfo conInfo)
        {
            bool conResult = true;
            try
            {
                sshClient = new SshClient(conInfo);
                sshClient.Connect();
            }
            catch (Exception ex)
            {
                conResult = false;
            }
            return conResult;
        }

        public  bool Close()
        {
            try
            {
                if (sshClient != null)
                {
                    sshClient.Disconnect();
                    sshClient.Dispose();

                }
                return true;
            }
            catch (Exception ex)
            {
                //throw;
            }
            return false;
        }

        public bool SSHLogin(string host,string user,string possword,ref string redata)
        {
            if (sshClient != null)
            {
                sshClient.Dispose();
                sshClient = null;
            }
            try
            {
                
                Trace.WriteLine($"host:{host},user:{user},Possword:{possword}");
                sshClient = new SshClient(host, user, possword);
                sshClient.Connect();

                stream = sshClient.CreateShellStream("custom", 80, 24, 800, 600, 4096);
                if (sshClient.IsConnected)
                {
                    return true;
                }
            }
           catch(Exception ex)
            {
                redata = ex.ToString();
                Trace.WriteLine("SSHLogin Error:"+ex.ToString());
                Dispose();
            }
            return false;
        }
        /// <summary>
        /// 用于连续发送命令
        /// </summary>
        /// <param name="stream"></param>
        /// <param name="comd"></param>
        /// <param name="line">返回的full log</param>
        /// <param name="waitFor">需要等待的字符串</param>
        /// <param name="timeout">连续几秒没有收到流则超时</param>
        /// <returns></returns>
        //public bool SendCommand(ShellStream stream, string comd, ref string line, string waitFor = "XXXXXXXX", int timeout = 3)
        //{
        //    line = "";
        //    StringBuilder sb = new StringBuilder();
        //    try
        //    {
        //        // Send the command
        //        stream.WriteLine(string.Format("{0} \n", comd));
        //        // Read with a suitable timeout to avoid hanging
        //        while ((line = stream.ReadLine(TimeSpan.FromSeconds(timeout))) != null)
        //        {
        //            //字符串去除制表符回车符换行符
        //            line = line.Replace("\n", "").Replace("\t", "").Replace("\r", "");
        //            sb.Append(line.ToString() + "\n");
        //            if (line.Contains(waitFor))
        //            {
        //                break;
        //            }
        //            // Thread.Sleep(1);
        //        }
        //        line = sb.ToString();
        //        return true;
        //    }
        //    catch (Exception ex)
        //    {
        //        line = sb.ToString();             
        //        return false;
        //    }
        //}

        ///// <summary>
        ///// 用于连续发送命令
        ///// </summary>
        ///// <param name="stream"></param>
        ///// <param name="comd"></param>
        ///// <param name="line">返回的full log</param>
        ///// <param name="waitFor">需要等待的字符串</param>
        ///// <param name="timeout">连续几秒没有收到流则超时</param>
        ///// <returns></returns>
        //public  bool SendCommand(string comd, ref string line, string waitFor = "XXXXXXXX", int timeout = 3)
        //{
        //    line = "";
        //    stream = sshClient.CreateShellStream("", 0, 0, 0, 0, 0);
        //    StringBuilder sb = new StringBuilder();
        //    try
        //    {
        //        // Send the command
        //        stream.WriteLine(string.Format("{0} \n", comd));
        //        // Read with a suitable timeout to avoid hanging
        //        while ((line = stream.ReadLine(TimeSpan.FromSeconds(timeout))) != null)
        //        {
        //            //字符串去除制表符回车符换行符
        //            Trace.WriteLine("SendCommand:"+line);
        //            line = line.Replace("\n", "").Replace("\t", "").Replace("\r", "");
        //            sb.Append(line.ToString() + "\n");
        //            if (line.Contains(waitFor)&&waitFor.ToUpper()=="NA")
        //            {
        //                break;
        //            }
        //            // Thread.Sleep(1);
        //        }
        //        line = sb.ToString();
        //        return true;
        //    }
        //    catch (Exception ex)
        //    {
        //        line = sb.ToString();
        //        return false;
        //    }
        //}
        public bool UsingCreateShellStream(string cmd, out string error)
        {
            bool flag = false;
            using (ShellStream shell = sshClient.CreateShellStream("", 0, 0, 0, 0, 0))
            {

                flag= SendCommand(cmd, shell, out error);
                shell.Close();
            }
            //sshClient.Disconnect();
            return flag;
        }
        public bool UsingCreateShellStream(string cmd, string ip,int timeout,out string error)
        {
            bool flag = false;
            try
            {
                Trace.WriteLine($"{sshClient.IsConnected}");
                if (sshClient.IsConnected)
                {
                    using (ShellStream shell = sshClient.CreateShellStream("", 0, 0, 0, 0, 0))
                    {

                        flag = SendCommand(cmd, shell, ip, timeout, out error);
                        shell.Close();
                    }
                }
                else error = "SSH连接异常断开";


            }
            catch(Exception ex)
            {
                error = ex.ToString();
            }
            return flag;
        }
   
        public bool SendCommand(string cmd, ShellStream sh,out string error)
        {
            StreamReader reader = null;
            bool flag = false;
            try
            {
                reader = new StreamReader(sh);
                StreamWriter writer = new StreamWriter(sh);
                writer.AutoFlush = true;
                writer.WriteLine(cmd);
                while (sh.Length == 0)
                {
                    Thread.Sleep(500);
                }
                flag = true;
            }
            catch (Exception ex)
            {
                Trace.WriteLine("exception: " + ex.ToString());
                flag = false;
            }
            error = reader.ReadToEnd();
            return  flag;
        }
        public bool SendCommand(string cmd, ShellStream sh,string ip,int timeout, out string error)
        {
            StreamReader reader = null;
            bool flag = false;
            error = "";
            try
            {
                reader = new StreamReader(sh);
                Trace.WriteLine("11111111111111");
                StreamWriter writer = new StreamWriter(sh);
                Trace.WriteLine("2222222222222222");

                writer.AutoFlush = true;
                writer.WriteLine(cmd);
                while (sh.Length == 0)
                {
                    Thread.Sleep(500);
                }
                
                int time = 0;
                int Timeout = timeout * 1000;
                Trace.WriteLine($"time:{time}, timeout:{Timeout}");
                while (time < Timeout)
                {
                    error = reader.ReadToEnd();
                    Trace.WriteLine("33333333"+error);
                    if (!string.IsNullOrEmpty(error)&& error.Contains("Rebooting"))
                    {
                        Trace.WriteLine("444444444PASS"+error);
                        return true;
                    }
                    if (!ping(ip))
                    {
                        Trace.WriteLine("4444444444Ping 不通了");
                        return true;
                    }
                    Thread.Sleep(50);
                    time += 50;
                    Trace.WriteLine($"time:{time}, timeout:{Timeout}");
                }
            }
            catch (Exception ex)
            {
                error="exception: " + ex.ToString();
                flag = false;
            }
            
            return flag;
        }
        public bool ping(string url)
        {
            string redata = RunDosCmd($"ping {url} -n 2 -w 500");//ping 192.168.1.101 -n 2 -w 500
            string receive = StrSplit(redata, "已接收 =", "=", 1);
            string send = StrSplit(redata, "已发送 =", "=", 1);
            string re = receive.Split('，')[0].Trim();
            string se = send.Split('，')[0].Trim();
            if (re == se)
            {
                //MessageBox.Show($"re:{re},se:{se}");
                //ShowInfor( $"re:{re},se:{se}\r\n");
                return true;
            }
            return false;
        }
        public string RunDosCmd(string cmd)
        {
            Process s = new Process();
            s.StartInfo.FileName = "cmd.exe";
            s.StartInfo.Arguments = "/C " + cmd;
            s.StartInfo.UseShellExecute = false;    //是否使用操作系统shell启动
            s.StartInfo.RedirectStandardInput = true;//接受来自调用程序的输入信息
            s.StartInfo.RedirectStandardOutput = true;//由调用程序获取输出信息
            s.StartInfo.RedirectStandardError = true;//重定向标准错误输出
            s.StartInfo.CreateNoWindow = true;//不显示程序窗口
            s.Start();//启动程序    
            s.StandardInput.WriteLine("exit");
            var error = "";
            s.ErrorDataReceived += (sender, e) => { error += e.Data; };
            s.StandardInput.AutoFlush = true;
            s.BeginErrorReadLine();
            //error = s.StandardError.ReadToEnd();
            string strOuput = s.StandardOutput.ReadToEnd();
            string Ouput = strOuput.Replace("\0", " ");
            Ouput += error.ToString();
            s.WaitForExit(5000);
            s.Close();
            return Ouput.Trim();
        }
        public string StrSplit(string strdata, string keyword, string startchar, int number)    // 字符串截取  
        {
            string radata = null;
            int nlen = strdata.IndexOf(keyword);
            if (nlen >= 0)
            {
                radata = strdata.Substring(nlen);
                radata = radata.Split(new string[] { startchar }, StringSplitOptions.RemoveEmptyEntries)[number].Trim();
            }

            return radata;
        }
        public bool SendCommandStream(string cmd,string spec,int timeout, out string error)
        {
            StreamReader reader = null;
            bool flag = false;
            error = "";
            try
            {
                reader = new StreamReader(stream);
                Trace.WriteLine("11111111111111");
                StreamWriter writer = new StreamWriter(stream);
                Trace.WriteLine("2222222222222222");

                writer.AutoFlush = true;
                writer.WriteLine(cmd);
                while (stream.Length == 0)
                {
                    Task.Delay(500);
                }

                int time = 0;
                int Timeout = timeout * 1000;
                Trace.WriteLine($"time:{time}, timeout:{Timeout}");
                while (time < Timeout)
                {
                    error = reader.ReadToEnd();
                    Trace.WriteLine(error);
                    if (error.Contains(spec))
                    {
                        flag = true;
                        break;
                    }
                    Task.Delay(300);
                    time += 300;
                    Trace.WriteLine($"time:{time}, timeout:{Timeout}");
                }
            }
            catch (Exception ex)
            {
                error = "exception: " + ex.ToString();
                flag = false;
            }

            return flag;
        }

        public void Dispose()
        {
            if(stream!=null)
            {
                stream.Close();
                stream.Dispose();
            }
            if (sshClient != null)
            {
                sshClient.Dispose();
            }
        }

    }
}
