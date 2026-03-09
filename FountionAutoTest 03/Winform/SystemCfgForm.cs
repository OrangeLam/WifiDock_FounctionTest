using CommonLib;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static FountionAutoTest.GlobalClass;

namespace FountionAutoTest.Winform
{
    public partial class SystemCfgForm : UserControl
    {

        StructConfig config = new StructConfig();
       
        public SystemCfgForm()
        {
            InitializeComponent();
            Init();
        }

        public void Init()
        {
            GetModelStation();
            InitSystem(0);
        }
        public void GetModelStation()
        {
            GetSystemConfig();
        }
        public void GetSystemConfig()
        {
            if (File.Exists(systemCfg_path))
            {
                try
                {
                    IniFile ini = new IniFile(systemCfg_path);
                    config.TestModel = ini.ReadValue("INFO", "TestModel").Trim();
                    config.TestMode = ini.ReadValue("INFO", "TestMode").Trim();

                    config.DGmoid = ini.ReadValue("INFO", "DGmoid").Trim();
                    config.DGstationid = ini.ReadValue("INFO", "DGstationid").Trim();
                    config.DGlineid = ini.ReadValue("INFO", "DGlineid").Trim();
                    config.DGequipID = ini.ReadValue("INFO", "DGequipID").Trim();
                 
                    config.DGMESUrl = ini.ReadValue("INFO", "DGMESUrl").Trim();
                    config.MESdataLength = Convert.ToInt32(ini.ReadValue("INFO", "MESdataLength").Trim());//暂时保留
                    config.LogPath = ini.ReadValue("INFO", "LogPath").Trim();
                    config.ServiceLogPath = ini.ReadValue("INFO", "ServiceLogPath").Trim();

                    config.VOIPTestORNo = ini.ReadValue("INFO", "VOIPTestORNo").Trim();

                    config.ProgramName = ini.ReadValue("INFO", "ProgramName").Trim();
                    config.SN1Length = Convert.ToInt32(ini.ReadValue("INFO", "SN1Length"));
                    config.SN2Length = Convert.ToInt32(ini.ReadValue("INFO", "SN2Length"));
                    config.SNInputNumber = Convert.ToInt32(ini.ReadValue("INFO", "SNInputNumber"));


                    config.DGcustID = ini.ReadValue("INFO", "DGcustID").Trim();
                    config.DGpartno = ini.ReadValue("INFO", "DGpartno").Trim();
                    config.DGuserid = ini.ReadValue("INFO", "DGuserid").Trim();
                    config.DGproductgroup = ini.ReadValue("INFO", "DGproductgroup").Trim();
                    config.UploadFile = ini.ReadValue("INFO", "UploadFile").Trim();
                    config.CertificatePath = ini.ReadValue("INFO", "CertificatePath").Trim();

                    config.MESdataLength = Convert.ToInt32( ini.ReadValue("INFO", "MESdataLength").Trim());
                }
                catch (Exception ex)
                {
                    Trace.WriteLine(System.Reflection.MethodBase.GetCurrentMethod().Name + " " + ex.ToString());
                }
            }
        }
        public bool SaveSystemConfig()
        {
            try
            {
                InitSystem(1);
                IniFile ini = new IniFile(systemCfg_path);
                if (config.TestMode.Contains("production") && string.IsNullOrEmpty(config.ServiceLogPath))
                {
                    MessageBox.Show("上传到服务器的Log 路径为空！请重新设置并保存！","Log路径错误",MessageBoxButtons.OK,MessageBoxIcon.Warning);
                    Trace.WriteLine("基本设置上传到服务器的Log 路径为空！请重新设置并保存！");
                    return false;
                }
                if (string.IsNullOrEmpty(config.LogPath))
                {
                    MessageBox.Show("程序测试Log 路径为空！请重新设置并保存！", "Log路径错误", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    Trace.WriteLine("基本设置程序测试Log 路径为空！请重新设置并保存！");
                    return false;
                }

                ini.WriteValue("INFO", "TestMode", config.TestMode);
                ini.WriteValue("INFO", "TestModel", config.TestModel);


                ini.WriteValue("INFO", "DGmoid", config.DGmoid);
                ini.WriteValue("INFO", "DGstationid", config.DGstationid);
                ini.WriteValue("INFO", "DGlineid", config.DGlineid);
                ini.WriteValue("INFO", "DGequipID", config.DGequipID);
                ini.WriteValue("INFO", "DGMESUrl", config.DGMESUrl);

                ini.WriteValue("INFO", "MESdataLength", config.MESdataLength.ToString());
                ini.WriteValue("INFO", "LogPath", config.LogPath);
                ini.WriteValue("INFO", "VOIPTestORNo", config.VOIPTestORNo);

                ini.WriteValue("INFO", "ProgramName", config.ProgramName);
                ini.WriteValue("INFO", "SN1Length", config.SN1Length.ToString());
                ini.WriteValue("INFO", "SN2Length", config.SN2Length.ToString());
                ini.WriteValue("INFO", "SNInputNumber", config.SNInputNumber.ToString());

                ini.WriteValue("INFO", "UploadFile", config.UploadFile);
                ini.WriteValue("INFO", "ServiceLogPath", config.ServiceLogPath);
                ini.WriteValue("INFO", "DGcustID", config.DGcustID);
                ini.WriteValue("INFO", "DGuserid", config.DGuserid);
                ini.WriteValue("INFO", "DGpartno", config.DGpartno);
                ini.WriteValue("INFO", "DGproductgroup", config.DGproductgroup);

                ini.WriteValue("INFO", "CertificatePath", config.CertificatePath);

                ini.WriteValue("INFO", "MESdataLength", config.MESdataLength.ToString());
                
            }
            catch(Exception ex)
            {
                Trace.WriteLine(System.Reflection.MethodBase.GetCurrentMethod().Name + " " + ex.ToString());
                return false;
            }
            return true;
            

        }

        public void InitSystem(int flag = 0)
        {
            switch (flag)
            {
                case 0:
                    {
                        tb_model.Text = config.TestModel;
                        cb_mode.Text = config.TestMode;
                        tb_logpath.Text = config.LogPath;
                        tb_certificatepath.Text = config.CertificatePath;
                        tb_URL.Text = config.DGMESUrl;
                        tb_stationid.Text = config.DGstationid;
                        tb_moid.Text = config.DGmoid;
                        tb_equipid.Text = config.DGequipID;
                        tb_lineiD.Text = config.DGlineid;
                        cb_voiptest.Text = config.VOIPTestORNo;

                        tb_uploadfile.Text = config.UploadFile;
                        tb_UpLogPath.Text = config.ServiceLogPath;
                        tb_script.Text = config.ProgramName;
                        tb_SN1Len.Text = config.SN1Length.ToString();
                        tb_SN2Len.Text = config.SN2Length.ToString();
                        cb_SNInputNumber.Text = config.SNInputNumber.ToString();

                        tb_custid.Text = config.DGcustID;
                        tb_partno.Text = config.DGpartno;
                        tb_userid.Text = config.DGuserid;
                        tb_productgroup.Text = config.DGproductgroup;

                        tb_mesdatalen.Text = config.MESdataLength.ToString();
                    }
            break;
                case 1:
                    {
                        config = new StructConfig();
                        config.TestModel = tb_model.Text;
                        config.TestMode = cb_mode.Text;
                        config.LogPath = tb_logpath.Text;
                        config.CertificatePath = tb_certificatepath.Text;
                        config.DGMESUrl = tb_URL.Text;
                        config.DGstationid = tb_stationid.Text;
                        config.DGmoid = tb_moid.Text;
                        config.DGequipID = tb_equipid.Text;
                        config.DGlineid = tb_lineiD.Text;
                        config.VOIPTestORNo = cb_voiptest.Text;

                        config.UploadFile = tb_uploadfile.Text;
                        config.ServiceLogPath = tb_UpLogPath.Text;
                        config.SNInputNumber = Convert.ToInt32(cb_SNInputNumber.Text);
                        config.SN1Length = Convert.ToInt32(tb_SN1Len.Text);
                        config.SN2Length = Convert.ToInt32(tb_SN2Len.Text);
                        config.ProgramName = tb_script.Text;

                        config.DGcustID = tb_custid.Text;
                        config.DGpartno = tb_partno.Text;
                        config.DGuserid = tb_userid.Text;
                        config.DGproductgroup = tb_productgroup.Text;

                        config.MESdataLength = Convert.ToInt32(tb_mesdatalen.Text);

                    }
                    break;
                default:
                    break;
            }
        }

        private void bt_logpath_Click(object sender, EventArgs e)
        {
            tb_logpath.Text = SelectFolder();
        }

        private void bt_uploadfile_Click(object sender, EventArgs e)
        {
            tb_uploadfile.Text = SelectFile("所有文件|*.*", "选择web升级文件");
        }
        private void bt_chooseTestFile_Click(object sender, EventArgs e)
        {
            tb_script.Text = SelectFile("CSV文件|*.csv", "选择测试文件");
        }

        private void bt_certificatepath_Click(object sender, EventArgs e)
        {
            tb_certificatepath.Text = SelectFolder();
        }

        private void bt_UpLogPath_Click(object sender, EventArgs e)
        {
            tb_UpLogPath.Text = SelectFolder();
        }
    }
}
