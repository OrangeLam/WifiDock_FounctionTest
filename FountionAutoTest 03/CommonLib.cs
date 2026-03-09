using System;
using System.IO;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using System.Threading;
using System.Diagnostics;
using System.Collections.Specialized;

namespace CommonLib
{
    public class ShellCommand
    {
        public Process procCmd;
        public List<string> listRecvData;

        public ShellCommand()
        {
            procCmd = new Process();
            procCmd.StartInfo.WorkingDirectory = Path.GetDirectoryName(Application.ExecutablePath);
            procCmd.StartInfo.UseShellExecute = false;
            procCmd.StartInfo.RedirectStandardOutput = true;
            procCmd.StartInfo.CreateNoWindow = true;
            procCmd.OutputDataReceived += new DataReceivedEventHandler(DataRecv);

            listRecvData = new List<string>();
        }

        void DataRecv(object sender, DataReceivedEventArgs outLine)
        {
            if (!String.IsNullOrEmpty(outLine.Data))
            {
                listRecvData.Add(outLine.Data);
            }
        }

        public bool RunCmd(string sCmd, string sArg, int nTimeout, ref int nRet)
        {
            procCmd.StartInfo.FileName = sCmd;
            procCmd.StartInfo.Arguments = sArg;

            try
            {
                if (!procCmd.Start())
                    return false;

                if (!procCmd.WaitForExit(nTimeout * 1000))
                    return false;
            }
            catch (Exception)
            {
                return false;
            }

            nRet = procCmd.ExitCode;

            return true;
        }

        public bool RunCmdQuery(string sCmd, string sArg, int nTimeout, ref int nRet)
        {
            listRecvData.Clear();
            procCmd.StartInfo.FileName = sCmd;
            procCmd.StartInfo.Arguments = sArg;

            try
            {
                if (!procCmd.Start())
                    return false;

                procCmd.BeginOutputReadLine();

                if (!procCmd.WaitForExit(nTimeout * 1000))
                    return false;
            }
            catch (Exception)
            {
                return false;
            }

            nRet = procCmd.ExitCode;

            return true;
        }

        
    }

    public class IniFile
    {
        string sPath;

        public IniFile(string IniPath)
        {
            sPath = IniPath;
        }

                //确保资源的释放 
        ~IniFile() 
        { 
            UpdateFile(); 
        } 


        public void WriteValue(string Section, string Key, string Value)
        {
            long ret = Win32Lib.Kernel.WritePrivateProfileString(Section, Key, Value, sPath);
        }
        public string ReadValue(string Section, string Key)
        {
            StringBuilder temp = new StringBuilder(255);

            Win32Lib.Kernel.GetPrivateProfileString(Section, Key, "", temp, 255, sPath);

            return temp.ToString();

        }

        //读整数 
        public int ReadInteger(string Section, string Ident, int Default)
        {
            string intStr = ReadValue(Section, Ident);
            try
            {
                return Convert.ToInt32(intStr);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return Default;
            }
        }

        //写整数 
        public void WriteInteger(string Section, string Ident, int Value)
        {
            WriteValue(Section, Ident, Value.ToString());
        }

        //读布尔 
        public bool ReadBool(string Section, string Ident, bool Default)
        {
            try
            {
                return Convert.ToBoolean(ReadValue(Section, Ident));
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return Default;
            }
        }

        //写Bool 
        public void WriteBool(string Section, string Ident, bool Value)
        {
            WriteValue(Section, Ident, Convert.ToString(Value));
        }

        private void GetStringsFromBuffer(Byte[] Buffer, int bufLen, StringCollection Strings)
        {
            Strings.Clear();
            if (bufLen != 0)
            {
                int start = 0;
                for (int i = 0; i < bufLen; i++)
                {
                    if ((Buffer[i] == 0) && ((i - start) > 0))
                    {
                        String s = Encoding.GetEncoding(0).GetString(Buffer, start, i - start);
                        Strings.Add(s);
                        start = i + 1;
                    }
                }
            }
        }
        public void UpdateFile()
        {
            Win32Lib.Kernel.WritePrivateProfileString(null, null, null, sPath);
        }
        

    }
}