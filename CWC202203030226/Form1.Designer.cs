
namespace CWC202203030226
{
    partial class Form1
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.cwcSendBtn = new System.Windows.Forms.Button();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.cwcSendRtx = new System.Windows.Forms.RichTextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.cwcReceiveRtx = new System.Windows.Forms.RichTextBox();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.cwcSendHexChk = new System.Windows.Forms.CheckBox();
            this.cwcReveiveHexChk = new System.Windows.Forms.CheckBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.cwcIpOtherPortTxt = new System.Windows.Forms.TextBox();
            this.cwcIpOtherAddrTxt = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.LFYgroupBox1 = new System.Windows.Forms.GroupBox();
            this.cwcIpAddrCmb = new System.Windows.Forms.ComboBox();
            this.cwcIpPortTxt = new System.Windows.Forms.TextBox();
            this.cwcConnectBtn = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cwcProtocolCmb = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.clearBtn = new System.Windows.Forms.Button();
            this.groupBox3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.LFYgroupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // cwcSendBtn
            // 
            this.cwcSendBtn.Location = new System.Drawing.Point(172, 160);
            this.cwcSendBtn.Name = "cwcSendBtn";
            this.cwcSendBtn.Size = new System.Drawing.Size(62, 35);
            this.cwcSendBtn.TabIndex = 21;
            this.cwcSendBtn.Text = "发送";
            this.cwcSendBtn.UseVisualStyleBackColor = true;
            this.cwcSendBtn.Click += new System.EventHandler(this.cwcSendBtn_Click_1);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.cwcSendBtn);
            this.groupBox3.Controls.Add(this.cwcSendRtx);
            this.groupBox3.Location = new System.Drawing.Point(365, 330);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(428, 201);
            this.groupBox3.TabIndex = 20;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "发送区";
            // 
            // cwcSendRtx
            // 
            this.cwcSendRtx.Location = new System.Drawing.Point(0, 12);
            this.cwcSendRtx.Name = "cwcSendRtx";
            this.cwcSendRtx.Size = new System.Drawing.Size(435, 142);
            this.cwcSendRtx.TabIndex = 0;
            this.cwcSendRtx.Text = "";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.cwcReceiveRtx);
            this.groupBox2.Location = new System.Drawing.Point(365, 12);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(441, 265);
            this.groupBox2.TabIndex = 19;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "接收区";
            // 
            // cwcReceiveRtx
            // 
            this.cwcReceiveRtx.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cwcReceiveRtx.Location = new System.Drawing.Point(3, 17);
            this.cwcReceiveRtx.Name = "cwcReceiveRtx";
            this.cwcReceiveRtx.Size = new System.Drawing.Size(435, 245);
            this.cwcReceiveRtx.TabIndex = 0;
            this.cwcReceiveRtx.Text = "";
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.cwcSendHexChk);
            this.groupBox5.Controls.Add(this.cwcReveiveHexChk);
            this.groupBox5.Controls.Add(this.label6);
            this.groupBox5.Controls.Add(this.label7);
            this.groupBox5.Location = new System.Drawing.Point(19, 428);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(270, 99);
            this.groupBox5.TabIndex = 18;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "其他设置";
            // 
            // cwcSendHexChk
            // 
            this.cwcSendHexChk.AutoSize = true;
            this.cwcSendHexChk.Location = new System.Drawing.Point(66, 64);
            this.cwcSendHexChk.Name = "cwcSendHexChk";
            this.cwcSendHexChk.Size = new System.Drawing.Size(72, 16);
            this.cwcSendHexChk.TabIndex = 6;
            this.cwcSendHexChk.Text = "十六进制";
            this.cwcSendHexChk.UseVisualStyleBackColor = true;
            this.cwcSendHexChk.CheckedChanged += new System.EventHandler(this.cwcSendHexChk_CheckedChanged);
            // 
            // cwcReveiveHexChk
            // 
            this.cwcReveiveHexChk.AutoSize = true;
            this.cwcReveiveHexChk.Location = new System.Drawing.Point(66, 27);
            this.cwcReveiveHexChk.Name = "cwcReveiveHexChk";
            this.cwcReveiveHexChk.Size = new System.Drawing.Size(72, 16);
            this.cwcReveiveHexChk.TabIndex = 5;
            this.cwcReveiveHexChk.Text = "十六进制";
            this.cwcReveiveHexChk.UseVisualStyleBackColor = true;
            this.cwcReveiveHexChk.CheckedChanged += new System.EventHandler(this.cwcReveiveHexChk_CheckedChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(7, 64);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(53, 12);
            this.label6.TabIndex = 4;
            this.label6.Text = "发送设置";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(7, 27);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(53, 12);
            this.label7.TabIndex = 2;
            this.label7.Text = "接受设置";
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.cwcIpOtherPortTxt);
            this.groupBox4.Controls.Add(this.cwcIpOtherAddrTxt);
            this.groupBox4.Controls.Add(this.label4);
            this.groupBox4.Controls.Add(this.label5);
            this.groupBox4.Location = new System.Drawing.Point(19, 280);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(270, 103);
            this.groupBox4.TabIndex = 17;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = " ";
            // 
            // cwcIpOtherPortTxt
            // 
            this.cwcIpOtherPortTxt.Location = new System.Drawing.Point(118, 65);
            this.cwcIpOtherPortTxt.Name = "cwcIpOtherPortTxt";
            this.cwcIpOtherPortTxt.Size = new System.Drawing.Size(117, 21);
            this.cwcIpOtherPortTxt.TabIndex = 8;
            // 
            // cwcIpOtherAddrTxt
            // 
            this.cwcIpOtherAddrTxt.Location = new System.Drawing.Point(118, 23);
            this.cwcIpOtherAddrTxt.Name = "cwcIpOtherAddrTxt";
            this.cwcIpOtherAddrTxt.Size = new System.Drawing.Size(117, 21);
            this.cwcIpOtherAddrTxt.TabIndex = 7;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(28, 68);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(77, 12);
            this.label4.TabIndex = 4;
            this.label4.Text = "远程主机端口";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(27, 27);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(77, 12);
            this.label5.TabIndex = 2;
            this.label5.Text = "远程主机地址";
            // 
            // LFYgroupBox1
            // 
            this.LFYgroupBox1.Controls.Add(this.cwcIpAddrCmb);
            this.LFYgroupBox1.Controls.Add(this.cwcIpPortTxt);
            this.LFYgroupBox1.Controls.Add(this.cwcConnectBtn);
            this.LFYgroupBox1.Controls.Add(this.label3);
            this.LFYgroupBox1.Controls.Add(this.label2);
            this.LFYgroupBox1.Controls.Add(this.cwcProtocolCmb);
            this.LFYgroupBox1.Controls.Add(this.label1);
            this.LFYgroupBox1.Location = new System.Drawing.Point(19, 12);
            this.LFYgroupBox1.Name = "LFYgroupBox1";
            this.LFYgroupBox1.Size = new System.Drawing.Size(270, 240);
            this.LFYgroupBox1.TabIndex = 16;
            this.LFYgroupBox1.TabStop = false;
            this.LFYgroupBox1.Text = "网络设置";
            // 
            // cwcIpAddrCmb
            // 
            this.cwcIpAddrCmb.FormattingEnabled = true;
            this.cwcIpAddrCmb.Location = new System.Drawing.Point(21, 91);
            this.cwcIpAddrCmb.Name = "cwcIpAddrCmb";
            this.cwcIpAddrCmb.Size = new System.Drawing.Size(169, 20);
            this.cwcIpAddrCmb.TabIndex = 9;
            // 
            // cwcIpPortTxt
            // 
            this.cwcIpPortTxt.Location = new System.Drawing.Point(21, 150);
            this.cwcIpPortTxt.Name = "cwcIpPortTxt";
            this.cwcIpPortTxt.Size = new System.Drawing.Size(169, 21);
            this.cwcIpPortTxt.TabIndex = 8;
            // 
            // cwcConnectBtn
            // 
            this.cwcConnectBtn.Location = new System.Drawing.Point(53, 188);
            this.cwcConnectBtn.Name = "cwcConnectBtn";
            this.cwcConnectBtn.Size = new System.Drawing.Size(101, 38);
            this.cwcConnectBtn.TabIndex = 6;
            this.cwcConnectBtn.Text = "连接";
            this.cwcConnectBtn.UseVisualStyleBackColor = true;
            this.cwcConnectBtn.Click += new System.EventHandler(this.cwcConnectBtn_Click_1);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(19, 123);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(77, 12);
            this.label3.TabIndex = 4;
            this.label3.Text = "本地主机端口";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(19, 64);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(77, 12);
            this.label2.TabIndex = 2;
            this.label2.Text = "本机主机地址";
            // 
            // cwcProtocolCmb
            // 
            this.cwcProtocolCmb.FormattingEnabled = true;
            this.cwcProtocolCmb.Location = new System.Drawing.Point(21, 32);
            this.cwcProtocolCmb.Name = "cwcProtocolCmb";
            this.cwcProtocolCmb.Size = new System.Drawing.Size(169, 20);
            this.cwcProtocolCmb.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(19, 17);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(53, 12);
            this.label1.TabIndex = 0;
            this.label1.Text = "协议类型";
            // 
            // clearBtn
            // 
            this.clearBtn.ForeColor = System.Drawing.Color.Crimson;
            this.clearBtn.Location = new System.Drawing.Point(496, 296);
            this.clearBtn.Name = "clearBtn";
            this.clearBtn.Size = new System.Drawing.Size(128, 23);
            this.clearBtn.TabIndex = 21;
            this.clearBtn.Text = "清空接收和发送区数据";
            this.clearBtn.UseVisualStyleBackColor = true;
            this.clearBtn.Click += new System.EventHandler(this.clearBtn_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(894, 543);
            this.Controls.Add(this.clearBtn);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox5);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.LFYgroupBox1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.groupBox3.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.LFYgroupBox1.ResumeLayout(false);
            this.LFYgroupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button cwcSendBtn;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.RichTextBox cwcSendRtx;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.RichTextBox cwcReceiveRtx;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.CheckBox cwcSendHexChk;
        private System.Windows.Forms.CheckBox cwcReveiveHexChk;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.TextBox cwcIpOtherPortTxt;
        private System.Windows.Forms.TextBox cwcIpOtherAddrTxt;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.GroupBox LFYgroupBox1;
        private System.Windows.Forms.ComboBox cwcIpAddrCmb;
        private System.Windows.Forms.TextBox cwcIpPortTxt;
        private System.Windows.Forms.Button cwcConnectBtn;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cwcProtocolCmb;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button clearBtn;
    }
}

