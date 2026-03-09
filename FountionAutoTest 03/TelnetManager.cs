using System;
using System.IO;
using System.Net;
using System.Text;
using System.Net.Sockets;
using System.Threading;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using System.Diagnostics;

namespace TestStation
{
    class TelnetManager
    {
        private enum Verbs
        {
            WILL = 251,
            WONT = 252,
            DO = 253,
            DONT = 254,
            IAC = 255
        }

        private enum Options
        {
            SGA = 3
        }
        private TcpClient tcpSocket;

        public Action<string, bool> ShowLog;

        private void ShowTestLog(string log, bool isRead = false)
        {
            ShowLog?.Invoke(log, isRead);
        }

        public void Open(string Hostname, int Port, string LocalIP)
        {
            tcpSocket = new TcpClient(new IPEndPoint(IPAddress.Parse(LocalIP), 0));
            tcpSocket.Connect(Hostname, Port);

        }
        public void Open(string Hostname, int Port)
        {
            tcpSocket = new TcpClient();
            tcpSocket.Connect(Hostname, Port);
        }
        public void Close()
        {
            if (tcpSocket.Connected) tcpSocket.Close();
        }
        public string Login(string Hostname, string Username, string Password, int port, double TimeOutMs = 100)
        {
            //string login = "Hostname: " + Hostname + " Username: " + Username + " Password: " + Password + " Port: " + port;
            //form1.ShowSendInfor(login);
            Open(Hostname, port);
            string result = Read(TimeOutMs);
            if (!result.TrimEnd().EndsWith(":")) return result;
            WriteLine(Username);

            result += Read(TimeOutMs);
            if (!result.TrimEnd().EndsWith(":")) return result;
            WriteLine(Password);

            result += Read(TimeOutMs);

            // form1.ShowRecvInfor(result);
            return result;
        }
        public string Login(string Hostname, string Username, string Password, int port, string LocalIP, double TimeOutMs = 100)
        {
            //string login = "Hostname: " + Hostname + " Username: " + Username + " Password: " + Password + " Port: " + port;
            //form1.ShowSendInfor(login);
            Open(Hostname, port, LocalIP);
            string result = Read(TimeOutMs);
            if (!result.TrimEnd().EndsWith(":")) return result;
            WriteLine(Username);

            result += Read(TimeOutMs);
            if (!result.TrimEnd().EndsWith(":")) return result;
            WriteLine(Password);

            result += Read(TimeOutMs);

            // form1.ShowRecvInfor(result);
            return result;
        }
        public void WriteLine(string cmd)
        {
            Write(cmd + Environment.NewLine);
        }

        public void Write(string cmd)
        {
            if (tcpSocket!=null)
            {
                byte[] buf = Encoding.ASCII.GetBytes(cmd.Replace("\0xFF", "\0xFF\0xFF"));
                tcpSocket.GetStream().Write(buf, 0, buf.Length);
            }
           
        }
        public string Read(double TimeOutMs = 100)
        {
            StringBuilder sb = new StringBuilder();
            do
            {
                while (tcpSocket.Available > 0)
                {
                    int input = tcpSocket.GetStream().ReadByte();
                    switch (input)
                    {
                        case -1:
                            break;
                        case (int)Verbs.IAC:
                            int inputverb = tcpSocket.GetStream().ReadByte();
                            switch (inputverb)
                            {
                                case -1:
                                    break;
                                case (int)Verbs.IAC:
                                    //literal IAC = 255 escaped, so append char 255 to string
                                    sb.Append(inputverb);
                                    break;
                                case (int)Verbs.DO:
                                case (int)Verbs.DONT:
                                case (int)Verbs.WILL:
                                case (int)Verbs.WONT:
                                    // reply to all commands with "WONT", unless it is SGA (suppres go ahead)
                                    int inputoption = tcpSocket.GetStream().ReadByte();
                                    if (inputoption != -1)
                                    {
                                        tcpSocket.GetStream().WriteByte((byte)Verbs.IAC);
                                        if (inputoption == (int)Options.SGA)
                                            tcpSocket.GetStream().WriteByte(inputverb == (int)Verbs.DO ? (byte)Verbs.WILL : (byte)Verbs.DO);
                                        else
                                            tcpSocket.GetStream().WriteByte(inputverb == (int)Verbs.DO ? (byte)Verbs.WONT : (byte)Verbs.DONT);
                                        tcpSocket.GetStream().WriteByte((byte)inputoption);
                                    }
                                    break;
                                default:
                                    break;
                            }
                            break;
                        default:
                            sb.Append((char)input);
                            break;
                    }
                }
                Thread.Sleep(Convert.ToInt32(TimeOutMs));
            } while (tcpSocket.Available > 0);
            return sb.ToString();
        }
        public string Read(double TimeOut, double TimeOutMs = 100)
        {
            double timeout = 0;
            StringBuilder sb = new StringBuilder();
            do
            {
                while (tcpSocket.Available > 0)
                {
                    int input = tcpSocket.GetStream().ReadByte();
                    switch (input)
                    {
                        case -1:
                            break;
                        case (int)Verbs.IAC:
                            int inputverb = tcpSocket.GetStream().ReadByte();
                            switch (inputverb)
                            {
                                case -1:
                                    break;
                                case (int)Verbs.IAC:
                                    //literal IAC = 255 escaped, so append char 255 to string
                                    sb.Append(inputverb);
                                    break;
                                case (int)Verbs.DO:
                                case (int)Verbs.DONT:
                                case (int)Verbs.WILL:
                                case (int)Verbs.WONT:
                                    // reply to all commands with "WONT", unless it is SGA (suppres go ahead)
                                    int inputoption = tcpSocket.GetStream().ReadByte();
                                    if (inputoption != -1)
                                    {
                                        tcpSocket.GetStream().WriteByte((byte)Verbs.IAC);
                                        if (inputoption == (int)Options.SGA)
                                            tcpSocket.GetStream().WriteByte(inputverb == (int)Verbs.DO ? (byte)Verbs.WILL : (byte)Verbs.DO);
                                        else
                                            tcpSocket.GetStream().WriteByte(inputverb == (int)Verbs.DO ? (byte)Verbs.WONT : (byte)Verbs.DONT);
                                        tcpSocket.GetStream().WriteByte((byte)inputoption);
                                    }
                                    break;
                                default:
                                    break;
                            }
                            break;
                        default:
                            sb.Append((char)input);
                            break;
                    }
                }
                Thread.Sleep(Convert.ToInt32(TimeOutMs));
                timeout += TimeOutMs;
            } while (timeout <= TimeOut);
            return sb.ToString();
        }
        public string Read(string expectStr, double TimeOut, double TimeOutMs = 100)
        {
            double timeout = 0;
            StringBuilder sb = new StringBuilder();
            do
            {
                if (sb.ToString().Contains(expectStr))
                    break;
                while (tcpSocket.Available > 0)
                {
                    int input = tcpSocket.GetStream().ReadByte();
                    switch (input)
                    {
                        case -1:
                            break;
                        case (int)Verbs.IAC:
                            int inputverb = tcpSocket.GetStream().ReadByte();
                            switch (inputverb)
                            {
                                case -1:
                                    break;
                                case (int)Verbs.IAC:
                                    //literal IAC = 255 escaped, so append char 255 to string
                                    sb.Append(inputverb);
                                    break;
                                case (int)Verbs.DO:
                                case (int)Verbs.DONT:
                                case (int)Verbs.WILL:
                                case (int)Verbs.WONT:
                                    // reply to all commands with "WONT", unless it is SGA (suppres go ahead)
                                    int inputoption = tcpSocket.GetStream().ReadByte();
                                    if (inputoption != -1)
                                    {
                                        tcpSocket.GetStream().WriteByte((byte)Verbs.IAC);
                                        if (inputoption == (int)Options.SGA)
                                            tcpSocket.GetStream().WriteByte(inputverb == (int)Verbs.DO ? (byte)Verbs.WILL : (byte)Verbs.DO);
                                        else
                                            tcpSocket.GetStream().WriteByte(inputverb == (int)Verbs.DO ? (byte)Verbs.WONT : (byte)Verbs.DONT);
                                        tcpSocket.GetStream().WriteByte((byte)inputoption);
                                    }
                                    break;
                                default:
                                    break;
                            }
                            break;
                        default:
                            sb.Append((char)input);
                            break;
                    }
                }
                Thread.Sleep(Convert.ToInt32(TimeOutMs));
                timeout += TimeOutMs;
            } while (timeout <= TimeOut && !sb.ToString().Contains(expectStr));
            return sb.ToString();
        }
        public string WriteLineAndRead(string cmd, double TimeOutMs = 100)
        {
           
            WriteLine(cmd); return Read(TimeOutMs);
        }
        public string WriteLineAndRead(string cmd, double TimeOut, double TimeOutMs = 100)
        {
            WriteLine(cmd); return Read(TimeOut, TimeOutMs);
        }
        public string WriteLineAndRead(string cmd, string expectStr,double TimeOut, double TimeOutMs = 100)
        {
            WriteLine(cmd); return Read(expectStr,TimeOut, TimeOutMs);
        }
        public void ClearReadBuffer()
        {
            NetworkStream stream = tcpSocket.GetStream();
            byte[] buffer = new byte[tcpSocket.Available]; // 设置一个合适的缓冲区大小
            int bytesRead;
            // 设置超时（毫秒）
            stream.ReadTimeout = 5000;
            DateTime endTime = DateTime.Now.AddSeconds(5); // 3秒后停止
            try
            {
                while ( DateTime.Now  < endTime)
                {
                    // 清空缓冲区（实际不需要操作，Read已自动处理）
                    if((bytesRead = stream.Read(buffer, 0, buffer.Length))> 0)
                    {

                    }
                    else Thread.Sleep(50); // 避免CPU空转
                }
            }
            catch (IOException ex) when (ex.InnerException is SocketException se && se.SocketErrorCode == SocketError.TimedOut)
            {
                Console.WriteLine("读取超时");
            }
        }

    }
}
