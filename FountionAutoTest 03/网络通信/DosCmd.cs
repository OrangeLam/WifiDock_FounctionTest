using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Threading;
namespace HDXPCBAFunctionTest.网络通信
{
    class DosCmd
    {
        Process process;

        public  void Close()
        {
            throw new NotImplementedException();
        }

        public void Dispose()
        {
            throw new NotImplementedException();
        }

        public  bool Open()
        {
            throw new NotImplementedException();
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

        public string RunDosCmd(string Login,string cmd,ref string error)
        {
            Process s = new Process();
            s.StartInfo.FileName = "cmd.exe";
            s.StartInfo.Arguments = "/C " + Login;
            s.StartInfo.UseShellExecute = false;    //是否使用操作系统shell启动
            s.StartInfo.RedirectStandardInput = true;//接受来自调用程序的输入信息
            s.StartInfo.RedirectStandardOutput = true;//由调用程序获取输出信息
            s.StartInfo.RedirectStandardError = true;//重定向标准错误输出
            s.StartInfo.CreateNoWindow = false;//不显示程序窗口
            s.Start();//启动程序
            s.StandardInput.WriteLine(cmd);
            s.StandardInput.WriteLine("exit");
            s.StandardInput.AutoFlush = true;
            error = s.StandardError.ReadToEnd();
            string strOuput = s.StandardOutput.ReadToEnd();
            string Ouput = strOuput.Replace("\0", " ");
            s.WaitForExit();
            s.Close();
            return Ouput.Trim();
        }
        public void RunDosSendCmd(string cmd)
        {
            process = new Process();
            process.StartInfo.FileName = "cmd.exe";
            process.StartInfo.Arguments = "/C " + cmd;
            process.StartInfo.UseShellExecute = false;    //是否使用操作系统shell启动
            process.StartInfo.RedirectStandardInput = true;//接受来自调用程序的输入信息
            process.StartInfo.RedirectStandardOutput = true;//由调用程序获取输出信息
            process.StartInfo.RedirectStandardError = true;//重定向标准错误输出
            process.StartInfo.CreateNoWindow = true;//不显示程序窗口
            process.Start();//启动程序
            process.StandardInput.WriteLine("exit");
            process.StandardInput.AutoFlush = true;
        }
        public string RunDosReturn(string DataToWaitFor,int timeout=10)
        {
            string Ouput;
            string redata = "";
            string strOuput;

            process.BeginErrorReadLine();
           for(int i=0;i<timeout;i++)
            {
                strOuput = process.StandardOutput.ReadLine();
                redata += strOuput;
                
                try
                { 
                if (strOuput.Contains(DataToWaitFor))
                {
                    break;
                }
                }
                catch(Exception ex)
                {

                }
                Thread.Sleep(500);
            }
            Ouput = redata.Replace("\0", " ");

            process.WaitForExit();
            process.Close();         
            return Ouput.Trim();
        }  
      
        public void RunCMDCommands(out string output, params string[] command)
        {
            using (Process s = new Process())
            {
                s.StartInfo.FileName = "cmd.exe";
                s.StartInfo.CreateNoWindow = true;//不显示程序窗口
                s.StartInfo.RedirectStandardInput = true;//接受来自调用程序的输入信息
                s.StartInfo.RedirectStandardOutput = true;//由调用程序获取输出信息
                s.StartInfo.RedirectStandardError = true;//重定向标准错误输出
                s.StartInfo.UseShellExecute = false;    //是否使用操作系统shell启动
                s.Start();
                int length = command.Length;
                foreach (string com in command)
                {
                    s.StandardInput.WriteLine(com);// 输入CMD指令
                }
                s.StandardInput.WriteLine("exit");
                s.StandardInput.AutoFlush = true;

                output = s.StandardOutput.ReadToEnd();

                s.WaitForExit();
                s.Close();
            }
        }
        public  bool SendCommand(string command, ref string strRecAll, string DataToWaitFor, int timeout = 5)
        {
            bool rResult = false;     
            using (Process p = new Process())
            {
                p.StartInfo.FileName = "cmd.exe"; //设定程序名
                p.StartInfo.Arguments = "/c" + command;//"C"表示命令发完后立即结束进程
                p.StartInfo.UseShellExecute = false;//是否使用操作系统shell启动
                p.StartInfo.RedirectStandardInput = true;//接受来自调用程序的输入信息
                p.StartInfo.RedirectStandardOutput = true;//由调用程序获取输出信息
                p.StartInfo.RedirectStandardError = true;//重定向标准错误输出
                p.StartInfo.CreateNoWindow = true;//不显示程序窗口
                p.Start();
                p.StandardInput.WriteLine("exit");
                var error = "";
                p.ErrorDataReceived += (sender, e) => { error += e.Data; };            
                p.BeginErrorReadLine();
                var output = p.StandardOutput.ReadToEnd();
                p.WaitForExit(timeout * 1000);
                p.Close();
                if (output.Contains(DataToWaitFor))
                {
                    rResult = true;
                }
                else
                {
                    output = error.ToString();
                    rResult = false;
                }
                strRecAll = output;

            }
            return rResult;
        }
        public bool GetAPFormMACToIP(string cmd, string mac, ref string ip,ref string rdata,ref string error)
        {
           
             rdata = RunDosCmd(cmd);
             
            string[] s = rdata.Split('\r');
            for (int i = 0; i < s.Length; i++)
            {
                string readmac = s[i].Split(" ")[2];
                if (readmac.Contains(":"))
                {
                    readmac = readmac.Replace(":", "");
                }
                if (readmac == mac)
                {
                    ip = s[i].Split(" ")[4];
                    return true;
                }
            }
            return false;

        }
    }
}
