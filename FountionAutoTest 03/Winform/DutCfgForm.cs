using CommonLib;
using Newtonsoft.Json;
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
    public partial class DutCfgForm : UserControl
    {
        public string[] Communication_Header = { "Select", "DUTID", "LocalIP","HostIP" };
        public DutCfgForm()
        {
            InitializeComponent();
            Init();
        }
        public void Init()
        {
            TestIPGridView.DataSource = null;
            InitdataGridViewColumns();
            FillListDataToDataGridView(TestIPGridView);
        }
        private void InitdataGridViewColumns()
        {
            for (int i = 0; i < Communication_Header.Length; i++)
            {

                switch (Communication_Header[i])
                {
                    case "Select":
                        DataGridViewCheckBoxColumn newColumn = new DataGridViewCheckBoxColumn();
                        newColumn.Name = Communication_Header[i];
                        newColumn.HeaderText = Communication_Header[i];
                        newColumn.TrueValue = true;
                        newColumn.FalseValue = false;
                        TestIPGridView.Columns.Add(newColumn);
                        break;
                    default:
                        TestIPGridView.Columns.Add(Communication_Header[i], Communication_Header[i]);
                        TestIPGridView.Columns[Communication_Header[i]].HeaderText = Communication_Header[i];
                        TestIPGridView.Columns[Communication_Header[i]].SortMode = DataGridViewColumnSortMode.NotSortable;
                        TestIPGridView.Columns[Communication_Header[i]].DefaultCellStyle.ForeColor = Color.Black;
                        TestIPGridView.Columns[Communication_Header[i]].HeaderCell.Style.BackColor = Color.Blue;
                        TestIPGridView.Columns[Communication_Header[i]].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                        TestIPGridView.Columns[Communication_Header[i]].ReadOnly = false;
                        TestIPGridView.Columns[Communication_Header[i]].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                        break;
                }
            }
        }
        public bool SaveSystemConfig()
        {
            try
            {
                string CfgJson = SaveTestIPJson();
                File.WriteAllText(TestIPCfg_path, CfgJson);
            }
            catch(Exception ex)
            {
                //loggerMain.Fatal(System.Reflection.MethodBase.GetCurrentMethod().Name + " " + ex.ToString());
                MessageBox.Show(System.Reflection.MethodBase.GetCurrentMethod().Name + " " + ex.ToString());
                Trace.WriteLine(System.Reflection.MethodBase.GetCurrentMethod().Name + " " + ex.ToString());
                return false;
            }
            return true;

        }

        /// <summary>
        /// 0:界面赋值  1:将界面的值保存
        /// </summary>
        /// <param name="flag"></param>

        #region 读ip分配json文件
        public void FillListDataToDataGridView(DataGridView dataGridView)
        {
            ReadJsonToComCFG();
            for (int i = 0; i < comCfg_L.Count; i++)
            {
                dataGridView.Rows.Add();
                for (int j = 0; j < Communication_Header.Length; j++)
                {
                    dataGridView.Rows[i].Cells[Communication_Header[j]].Value = GetVerReflection(comCfg_L[i], Communication_Header[j]);
                }

            }
        }

        public void ReadJsonToComCFG()
        {
            try
            {
                if (File.Exists(TestIPCfg_path))
                {
                    string JsonStr = File.ReadAllText(TestIPCfg_path);
                    comCfg_L = JsonConvert.DeserializeObject<List<TestIPCfg>>(JsonStr);
                }
            }
            catch(Exception ex)
            {
                Trace.WriteLine(System.Reflection.MethodBase.GetCurrentMethod().Name + " " + ex.ToString());
                //loggerMain.Fatal(System.Reflection.MethodBase.GetCurrentMethod().Name + " " + ex.ToString());
            }


        }
        #endregion 读ip分配json文件

        #region 保存ip分配
        public string SaveTestIPJson()
        {
            return DataTableToJsonWithJsonNet(DataGridViewToDataTable(TestIPGridView));
        }
        public string DataTableToJsonWithJsonNet(DataTable table)
        {
            return JsonConvert.SerializeObject(table, Formatting.Indented);
        }
        public DataTable DataGridViewToDataTable(DataGridView dataGridView)
        {
            var dataTable = new DataTable();

            for (var i = 0; i < dataGridView.RowCount - 1; i++)
            {
                var dr = dataTable.NewRow();
                for (var j = 0; j < dataGridView.ColumnCount; j++)
                {
                    if (i == 0)
                    {
                        var dc = new DataColumn(dataGridView.Columns[j].Name);
                        dataTable.Columns.Add(dc);
                    }

                    dr[j] = dataGridView[j, i].Value;
                }
                dataTable.Rows.Add(dr);
            }

            return dataTable;
        }
        #endregion 保存ip分配
    }
}
