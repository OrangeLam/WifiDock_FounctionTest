using OpenQA.Selenium;
using OpenQA.Selenium.Edge;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace WebUpgradeTest
{
    public class WebUpgradeClass
    {

        public bool WebUpgrade(string uploadFile, int timeout, string url, string driver_path,out string errormessage)
        {
            bool flag = false;
            errormessage = "";
            Trace.WriteLine("WebUpgrade 开始测试!!!!!!!!!!!!!");
            try
            {
                var service = EdgeDriverService.CreateDefaultService(driver_path, "msedgedriver.exe");
                service.HideCommandPromptWindow = true;
                EdgeOptions edgeOptions = new EdgeOptions();
                edgeOptions.AddArgument("--headless");
                edgeOptions.AddArgument("no-sandbox");
                errormessage += "正在加载Microsoft EdgeDriver\r\n";
                using (IWebDriver driver = new OpenQA.Selenium.Edge.EdgeDriver(service, edgeOptions, TimeSpan.FromSeconds(180)))
                {
                    errormessage += $"http://admin:admin@{url}/\r\n";
                    driver.Navigate().GoToUrl($"http://admin:admin@{url}/");//http:admin:admin@192.168.1.101/
                    Thread.Sleep(10);
                    driver.Navigate().GoToUrl($"http://{url}/");//http://192.168.1.101/
                    errormessage += $"GoToUrl: http://admin:admin@{url}/\r\n";

                    driver.SwitchTo().Frame("menufrm");
                    errormessage += $"GoToFrame: menufrm\r\n";

                    driver.FindElement(By.LinkText("Management")).Click();//ok
                    errormessage += $"GoToText: Management\r\n";

                    driver.FindElement(By.LinkText("Update Software")).Click();//ok
                    errormessage += $"GoToText: Update Software\r\n";

                    Thread.Sleep(100);
                    driver.SwitchTo().DefaultContent();
                    driver.SwitchTo().Frame("basefrm");
                    errormessage += $"SwitchToFrame: basefrm\r\n";

                    driver.FindElement(By.Name("filename")).SendKeys(uploadFile);
                    errormessage += $"Click filename and sub {uploadFile}\r\n";

                    driver.FindElement(By.CssSelector("[type=\'submit\']")).Click();
                    errormessage += $"Sumbit!!!\r\n";

                    errormessage += $"Waiting for ping {url} pass...";
                    int time = 0;
                    timeout = timeout * 1000;
                    while (!flag && time < timeout)
                    {
                        if (!ping(url))
                        {
                            flag = true;
                            errormessage += $"Ping {url} PASS!!!";
                            break;
                        }
                        else Thread.Sleep(300);
                        time += 3;
                    }
                    driver.Close();
                    driver.Quit();
                    errormessage += $"退出Microsoft EdgeDriver...";
                }
            }
            catch (Exception ex)
            {
                errormessage = $"请确认{url}是否已经升级过！！！！！errormessage:"+ex.ToString();
                Trace.WriteLine(errormessage);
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
                Trace.WriteLine( $"re:{re},se:{se}\r\n");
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
    }
}
