
namespace FountionAutoTest
{
    partial class ButtonTest
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.label1 = new System.Windows.Forms.Label();
            this.lbtimer = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.lbWPSShort = new System.Windows.Forms.Label();
            this.lbWPSLong = new System.Windows.Forms.Label();
            this.lbRESETShort = new System.Windows.Forms.Label();
            this.lbRESTLong = new System.Windows.Forms.Label();
            this.lbSerial = new System.Windows.Forms.Label();
            this.lbLED = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // timer1
            // 
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.DarkGray;
            this.label1.Font = new System.Drawing.Font("Microsoft YaHei UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label1.Location = new System.Drawing.Point(3, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(325, 48);
            this.label1.TabIndex = 0;
            this.label1.Text = "Button _串口_测试";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbtimer
            // 
            this.lbtimer.BackColor = System.Drawing.Color.Coral;
            this.lbtimer.Font = new System.Drawing.Font("Microsoft YaHei UI", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lbtimer.Location = new System.Drawing.Point(334, 9);
            this.lbtimer.Name = "lbtimer";
            this.lbtimer.Size = new System.Drawing.Size(67, 48);
            this.lbtimer.TabIndex = 1;
            this.lbtimer.Text = "0";
            this.lbtimer.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label2.Location = new System.Drawing.Point(44, 70);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(130, 21);
            this.label2.TabIndex = 2;
            this.label2.Text = "WPS(short)测试:";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label3.Location = new System.Drawing.Point(49, 117);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(125, 21);
            this.label3.TabIndex = 3;
            this.label3.Text = "WPS(long)测试:";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label4.Location = new System.Drawing.Point(33, 159);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(141, 21);
            this.label4.TabIndex = 4;
            this.label4.Text = "RESET(short)测试:";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label5.Location = new System.Drawing.Point(38, 203);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(136, 21);
            this.label5.TabIndex = 5;
            this.label5.Text = "RESET(long)测试:";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label6.Location = new System.Drawing.Point(96, 250);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(78, 21);
            this.label6.TabIndex = 6;
            this.label6.Text = "串口测试:";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label7.Location = new System.Drawing.Point(99, 297);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(75, 21);
            this.label7.TabIndex = 7;
            this.label7.Text = "LED测试:";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbWPSShort
            // 
            this.lbWPSShort.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbWPSShort.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lbWPSShort.Location = new System.Drawing.Point(204, 70);
            this.lbWPSShort.Name = "lbWPSShort";
            this.lbWPSShort.Size = new System.Drawing.Size(152, 23);
            this.lbWPSShort.TabIndex = 8;
            this.lbWPSShort.Text = "NA";
            this.lbWPSShort.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbWPSLong
            // 
            this.lbWPSLong.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbWPSLong.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lbWPSLong.Location = new System.Drawing.Point(204, 114);
            this.lbWPSLong.Name = "lbWPSLong";
            this.lbWPSLong.Size = new System.Drawing.Size(152, 23);
            this.lbWPSLong.TabIndex = 9;
            this.lbWPSLong.Text = "NA";
            this.lbWPSLong.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbRESETShort
            // 
            this.lbRESETShort.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbRESETShort.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lbRESETShort.Location = new System.Drawing.Point(204, 159);
            this.lbRESETShort.Name = "lbRESETShort";
            this.lbRESETShort.Size = new System.Drawing.Size(152, 23);
            this.lbRESETShort.TabIndex = 10;
            this.lbRESETShort.Text = "NA";
            this.lbRESETShort.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbRESTLong
            // 
            this.lbRESTLong.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbRESTLong.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lbRESTLong.Location = new System.Drawing.Point(204, 205);
            this.lbRESTLong.Name = "lbRESTLong";
            this.lbRESTLong.Size = new System.Drawing.Size(152, 23);
            this.lbRESTLong.TabIndex = 11;
            this.lbRESTLong.Text = "NA";
            this.lbRESTLong.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbSerial
            // 
            this.lbSerial.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbSerial.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lbSerial.Location = new System.Drawing.Point(204, 248);
            this.lbSerial.Name = "lbSerial";
            this.lbSerial.Size = new System.Drawing.Size(152, 23);
            this.lbSerial.TabIndex = 12;
            this.lbSerial.Text = "NA";
            this.lbSerial.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbLED
            // 
            this.lbLED.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbLED.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lbLED.Location = new System.Drawing.Point(204, 294);
            this.lbLED.Name = "lbLED";
            this.lbLED.Size = new System.Drawing.Size(152, 23);
            this.lbLED.TabIndex = 13;
            this.lbLED.Text = "NA";
            this.lbLED.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // ButtonTest
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(404, 351);
            this.Controls.Add(this.lbLED);
            this.Controls.Add(this.lbSerial);
            this.Controls.Add(this.lbRESTLong);
            this.Controls.Add(this.lbRESETShort);
            this.Controls.Add(this.lbWPSLong);
            this.Controls.Add(this.lbWPSShort);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lbtimer);
            this.Controls.Add(this.label1);
            this.Name = "ButtonTest";
            this.Text = "ButtonTest";
            this.Load += new System.EventHandler(this.ButtonTest_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lbtimer;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label lbWPSShort;
        private System.Windows.Forms.Label lbWPSLong;
        private System.Windows.Forms.Label lbRESETShort;
        private System.Windows.Forms.Label lbRESTLong;
        private System.Windows.Forms.Label lbSerial;
        private System.Windows.Forms.Label lbLED;
    }
}