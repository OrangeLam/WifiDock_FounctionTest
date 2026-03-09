using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace FountionAutoTest.Common
{
    public class PingServer
    {
        public static bool PingIP(string ip)
        {
            bool result = false;
            // Create a buffer of 32 bytes of data to be transmitted.
            string data = "aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa";
            byte[] buffer = Encoding.ASCII.GetBytes(data);

            // Wait 0.12 seconds for a reply.
            int timeout = 120;
            int i = 0;
            while (!result)
            {
                Ping ping = new Ping();
              
                PingOptions options = new PingOptions(128, true);
                try
                {
                    PingReply pingrep = ping.Send(ip, timeout, buffer, options);
                    if (pingrep.Status == IPStatus.Success)
                    {
                        result = true;
                        string address = pingrep.Address.ToString();
                        long roundtriptime = pingrep.RoundtripTime;
                        int ttl = pingrep.Options.Ttl;
                        byte[] receivedBuffer = pingrep.Buffer;
                        break;
                    }
                }
                catch (Exception ex)
                {
                    result = false;
                    Trace.WriteLine(string.Format("{0} method:PingIP() \r\n{1}", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), ex.ToString()));
                }
                finally
                {
                    if (ping != null)
                    {
                        // 2.0 下ping 的一个bug，需要显示转型后释放 
                        IDisposable disposable = ping;
                        disposable.Dispose();
                        ping.Dispose();
                    }
                }
                i++;
                if (i > 3)
                    break;
            }
            Trace.WriteLine(string.Format("{0} PingIP Result...\r\n{1}", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), result));

            return result;
        }
    }
}
