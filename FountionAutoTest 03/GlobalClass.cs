using FountionAutoTest.Common;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FountionAutoTest
{
   public static class GlobalClass
   { 
       public static VOIPAPI vOIPAPI ;
       public static string systemCfg_path = ".\\config\\Config.ini";
       public static string TestIPCfg_path = ".\\config\\TestIPConfig.json";
       public static string voipCfg_path = ".\\config\\VOIPConfig.ini";
       public static string dutCfg_path = ".\\config\\";

       public static string MD5file_path = ".\\config\\MAINSTREAM_3GN9030500R27_secure_TK.pkgtb";

       public static List<TestIPCfg> comCfg_L = new List<TestIPCfg>();
       public static List<string> SNisScanedLists = new List<string>();

       public static StructConfig _systemCfg = new StructConfig();

        public static List<TestView2> testViewlist ;//初始化自定义控件


        public static string SelectFolder()
        {
            FolderBrowserDialog folderDialog = new FolderBrowserDialog();
            folderDialog.Description = "请选择文件夹";
            folderDialog.ShowNewFolderButton = true;
            folderDialog.SelectedPath = Environment.CurrentDirectory;
            if (folderDialog.ShowDialog() == DialogResult.OK)
            {
                if (string.IsNullOrEmpty(folderDialog.SelectedPath))
                {
                    MessageBox.Show("文件夹不能为空", "温馨提示");
                    return "";
                }
                return folderDialog.SelectedPath;
            }
            return "";
        }

        public static string SelectFile(string type, string title)
        {
            try
            {
                OpenFileDialog openFileDialog = new OpenFileDialog();
                openFileDialog.Filter = type;
                openFileDialog.Title = title;
                openFileDialog.CheckFileExists = true;
                openFileDialog.InitialDirectory = Environment.CurrentDirectory;
                openFileDialog.AddExtension = true;
                openFileDialog.AutoUpgradeEnabled = true;
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                    return openFileDialog.FileName;
            }
            catch(Exception ex)
            {

            }
            
            return "";
        }
        /// <summary>
        ///     用反射的方法获取对象变量的值
        /// </summary>
        /// <param name="_object">对象,实例</param>
        /// <param name="varName">变量名</param>
        /// <returns></returns>
        public static string GetVerReflection(object _object, string varName)
        {
            string varValue = null;
            try
            {
                if (!string.IsNullOrEmpty(varName))
                {
                    var myFieldInfo = _object.GetType().GetField(varName,
                        BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static);
                    if (myFieldInfo != null)
                    {
                        if (myFieldInfo.GetValue(_object) != null) varValue = myFieldInfo.GetValue(_object).ToString();
                        Trace.WriteLine($"{DateTime.Now.ToString()}[ Fata ] 方法名:{System.Reflection.MethodBase.GetCurrentMethod().Name} Get Reflect variable:{varName}={varValue}");
                    }
                    else
                    {
                        Trace.WriteLine($"{DateTime.Now.ToString()} 方法名:{System.Reflection.MethodBase.GetCurrentMethod().Name} Get Reflect variable value Fail:{varName} does't exist!");
                    }
                }
            }
            catch (Exception ex)
            {
                //logger.Debug(ex.ToString());
                //throw;
                Trace.WriteLine(DateTime.Now.ToString() + " [ Fata ] 方法名：" + System.Reflection.MethodBase.GetCurrentMethod().Name + " " + ex.ToString());
            }

            return varValue;
        }


        /// <summary>
        ///     截取两个子字符中间的字符
        /// </summary>
        /// <param name="sourse"></param>
        /// <param name="startStr"></param>
        /// <param name="endStr"></param>
        /// <returns></returns>
        public static string GetMidStr(string sourse, string startStr, string endStr)
        {
            var result = string.Empty;
            try
            {
                if (startStr != null)
                {
                    var startIndex = sourse.IndexOf(startStr, StringComparison.Ordinal);
                    if (startIndex == -1)
                        return result;
                    var tmpStr = sourse.Substring(startIndex + startStr.Length);
                    if (endStr != null)
                    {
                        var endIndex = tmpStr.IndexOf(endStr, StringComparison.Ordinal);
                        if (endIndex == -1)
                            return result;
                        result = tmpStr.Remove(endIndex);
                    }
                    else
                    {
                        return tmpStr;
                    }
                }
                else
                {
                    var tmpStr = sourse;
                    if (endStr != null)
                    {
                        var endIndex = tmpStr.IndexOf(endStr, StringComparison.Ordinal);
                        if (endIndex == -1)
                            return result;
                        result = tmpStr.Remove(endIndex);
                    }
                }
            }
            catch (Exception ex)
            {
                Trace.WriteLine(ex.ToString());
                //throw ex;
            }
            return result;
        }

        public static long GetFileLength(string filePath)
        {
            if (File.Exists(filePath))
            {
                FileInfo fileInfo = new FileInfo(filePath);
                return fileInfo.Length;
            }
            else
            {
                return -1;
            }
        }
        public struct StructConfig
        {
            public string TestModel;
            public string TestMode;
            public string DGmoid;
            public string DGstationid;
            public string DGlineid;
            public string DGequipID;
            public string DGMESUrl;
            public int MESdataLength;

            public string DGpartno;
            public string DGuserid;
            public string DGproductgroup;
            public string DGcustID;

            public string VOIPTestORNo;//语音卡是否测试

            public string LogPath;//D:\Data
            public string CSVPath;//D:\Data\csv
            public string MESLogPath; //D:\Data\MES
            public string ServiceLogPath;//D:\Data\log


            public string ProgramName;
            public int SN1Length;
            public int SN2Length;
            public int SNInputNumber;

            public string UploadFile;
            public string FixtureNumber;

            public string DGkppn;

            public string CertificatePath;
        }
        public struct TestIPCfg
        {
            public bool Select;
            public string DUTID;
            public string LocalIP;
            public string HostIP;
        }


    }
}
