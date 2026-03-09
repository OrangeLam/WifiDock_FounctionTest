using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace FountionAutoTest.Winform
{
    public partial class MessageBoxPassword : Form
    {
        public MessageBoxPassword()
        {
            InitializeComponent();
        }
        public bool isOK = false;

        public void MessageBoxShow(string showMessage,string title)
        {
            this.lbl_title.Text = title;
            this.lbl_showText.Text = showMessage;
        }
        
        public void tbSNFocus()
        {
            this.tb_pwd.Focus();
        }

        private void tb_pwd_TextChanged(object sender, EventArgs e)
        {
            tb_pwd.UseSystemPasswordChar = true;
            btn_ok_Click(btn_ok, null);
        }
        private void btn_ok_Click(object sender, EventArgs e)
        {
            string eid = this.tb_pwd.Text;
            if (eid.Length == 16)
            {
                if (string.Equals(tb_pwd.Text, "Administrator123"))
                {
                    isOK = true;
                    this.Close();
                }
            }
        }

        #region 窗体拖动

        private Point mouseOff;//鼠标移动位置变量
        private bool leftFlag;//标签是否为左键

        private void Frm_MosuDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                mouseOff = new Point(-e.X, -e.Y);//得到变量的值
                leftFlag = true;                //点击左键按下时标注为true
            }
        }
        private void Frm_MosueMove(object sender, MouseEventArgs e)
        {
            if (leftFlag)
            {
                Point mouseSet = Control.MousePosition;
                mouseSet.Offset(mouseOff.X, mouseOff.Y);//设置移动后的位置
                Location = mouseSet;
            }
        }
        private void Frm_MosueUp(object sender, MouseEventArgs e)
        {
            if (leftFlag)
            {
                leftFlag = false;//释放鼠标后标注为false
            }
        }


        #endregion

        private void bt_cancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
