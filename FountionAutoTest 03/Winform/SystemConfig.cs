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
using static FountionAutoTest.Winform.ConfigTypeClass;

namespace FountionAutoTest.Winform
{
    public partial class SystemConfig : Form
    {
        SystemCfgForm systemForm;
        DutCfgForm dutForm;
        ConfigType _cfgtype;
        
        public SystemConfig(ConfigType configType)
        {
            InitializeComponent();
            _cfgtype = configType;
            InitConfigForm();
        }

        public void InitConfigForm()
        {
            switch (_cfgtype)
            {
                case ConfigType.CaseConfig:
                    DutFormInit();
                    break;
                case ConfigType.System:
                    SystemFormInit();
                    break;
            }
        }
        public void SystemFormInit()
        {
            // this.treeView1.Visible = false;
            systemForm = new SystemCfgForm();
            systemForm.Dock = DockStyle.Fill;
            panel1.Controls.Add(systemForm);
            systemForm.Show();
        }
        public void DutFormInit()
        {
            // this.treeView1.Visible = false;
            dutForm = new DutCfgForm();
            dutForm.Dock = DockStyle.Fill;
            panel1.Controls.Add(dutForm);
            dutForm.Show();
        }

        private void 保存ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            bool result = false ;
            switch (_cfgtype)
            {
                case ConfigType.CaseConfig:
                    result = dutForm.SaveSystemConfig();
                    break;
                case ConfigType.System:
                    result = systemForm.SaveSystemConfig();
                    break;
            }
            if(result)
            {
                Trace.WriteLine("设置成功，将重新打开程序！");
                MessageBox.Show("保存成功，需重新打开程式！");
                System.Diagnostics.Process.Start(Application.ExecutablePath);
                System.Diagnostics.Process.GetCurrentProcess().Kill();
            }
            
        }
    }
}
