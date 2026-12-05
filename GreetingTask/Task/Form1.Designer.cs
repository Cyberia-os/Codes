namespace WindowsFormsApp1
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.txtIp1 = new System.Windows.Forms.TextBox();
            this.txtPort1 = new System.Windows.Forms.TextBox();
            this.btnSrv1 = new System.Windows.Forms.Button();
            this.btnCli1 = new System.Windows.Forms.Button();
            this.lstLog1 = new System.Windows.Forms.ListBox();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.txtIp2 = new System.Windows.Forms.TextBox();
            this.txtPort2 = new System.Windows.Forms.TextBox();
            this.btnSrv2 = new System.Windows.Forms.Button();
            this.btnDate2 = new System.Windows.Forms.Button();
            this.btnTime2 = new System.Windows.Forms.Button();
            this.lstLog2 = new System.Windows.Forms.ListBox();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.btnOpenServer = new System.Windows.Forms.Button();
            this.btnOpenClient = new System.Windows.Forms.Button();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.tabPage3.SuspendLayout();
            this.SuspendLayout();

            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(510, 320);
            this.tabControl1.TabIndex = 0;

            this.tabPage1.Controls.Add(this.txtIp1);
            this.tabPage1.Controls.Add(this.txtPort1);
            this.tabPage1.Controls.Add(this.btnSrv1);
            this.tabPage1.Controls.Add(this.btnCli1);
            this.tabPage1.Controls.Add(this.lstLog1);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(502, 294);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Задание 1";
            this.tabPage1.UseVisualStyleBackColor = true;

            this.txtIp1.Location = new System.Drawing.Point(12, 12);
            this.txtIp1.Name = "txtIp1";
            this.txtIp1.Size = new System.Drawing.Size(95, 20);
            this.txtIp1.TabIndex = 0;
            this.txtIp1.Text = "127.0.0.1";

            this.txtPort1.Location = new System.Drawing.Point(115, 12);
            this.txtPort1.Name = "txtPort1";
            this.txtPort1.Size = new System.Drawing.Size(50, 20);
            this.txtPort1.TabIndex = 1;
            this.txtPort1.Text = "8001";

            this.btnSrv1.Location = new System.Drawing.Point(175, 10);
            this.btnSrv1.Name = "btnSrv1";
            this.btnSrv1.Size = new System.Drawing.Size(125, 23);
            this.btnSrv1.TabIndex = 2;
            this.btnSrv1.Text = "Запустить сервер";
            this.btnSrv1.UseVisualStyleBackColor = true;
            this.btnSrv1.Click += new System.EventHandler(this.btnSrv1_Click);

            this.btnCli1.Location = new System.Drawing.Point(310, 10);
            this.btnCli1.Name = "btnCli1";
            this.btnCli1.Size = new System.Drawing.Size(135, 23);
            this.btnCli1.TabIndex = 3;
            this.btnCli1.Text = "Отправить (Клиент)";
            this.btnCli1.UseVisualStyleBackColor = true;
            this.btnCli1.Click += new System.EventHandler(this.btnCli1_Click);

            this.lstLog1.FormattingEnabled = true;
            this.lstLog1.Location = new System.Drawing.Point(12, 45);
            this.lstLog1.Name = "lstLog1";
            this.lstLog1.Size = new System.Drawing.Size(475, 225);
            this.lstLog1.TabIndex = 4;

            this.tabPage2.Controls.Add(this.txtIp2);
            this.tabPage2.Controls.Add(this.txtPort2);
            this.tabPage2.Controls.Add(this.btnSrv2);
            this.tabPage2.Controls.Add(this.btnDate2);
            this.tabPage2.Controls.Add(this.btnTime2);
            this.tabPage2.Controls.Add(this.lstLog2);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(502, 294);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Задание 2";
            this.tabPage2.UseVisualStyleBackColor = true;

            this.txtIp2.Location = new System.Drawing.Point(12, 12);
            this.txtIp2.Name = "txtIp2";
            this.txtIp2.Size = new System.Drawing.Size(90, 20);
            this.txtIp2.TabIndex = 0;
            this.txtIp2.Text = "127.0.0.1";

            this.txtPort2.Location = new System.Drawing.Point(110, 12);
            this.txtPort2.Name = "txtPort2";
            this.txtPort2.Size = new System.Drawing.Size(50, 20);
            this.txtPort2.TabIndex = 1;
            this.txtPort2.Text = "8002";

            this.btnSrv2.Location = new System.Drawing.Point(170, 10);
            this.btnSrv2.Name = "btnSrv2";
            this.btnSrv2.Size = new System.Drawing.Size(100, 23);
            this.btnSrv2.TabIndex = 2;
            this.btnSrv2.Text = "Старт сервера";
            this.btnSrv2.UseVisualStyleBackColor = true;
            this.btnSrv2.Click += new System.EventHandler(this.btnSrv2_Click);

            this.btnDate2.Location = new System.Drawing.Point(280, 10);
            this.btnDate2.Name = "btnDate2";
            this.btnDate2.Size = new System.Drawing.Size(95, 23);
            this.btnDate2.TabIndex = 3;
            this.btnDate2.Text = "Дата";
            this.btnDate2.UseVisualStyleBackColor = true;
            this.btnDate2.Click += new System.EventHandler(this.btnDate2_Click);

            this.btnTime2.Location = new System.Drawing.Point(385, 10);
            this.btnTime2.Name = "btnTime2";
            this.btnTime2.Size = new System.Drawing.Size(95, 23);
            this.btnTime2.TabIndex = 4;
            this.btnTime2.Text = "Время";
            this.btnTime2.UseVisualStyleBackColor = true;
            this.btnTime2.Click += new System.EventHandler(this.btnTime2_Click);

            this.lstLog2.FormattingEnabled = true;
            this.lstLog2.Location = new System.Drawing.Point(12, 45);
            this.lstLog2.Name = "lstLog2";
            this.lstLog2.Size = new System.Drawing.Size(475, 225);
            this.lstLog2.TabIndex = 5;

            this.tabPage3.Controls.Add(this.btnOpenServer);
            this.tabPage3.Controls.Add(this.btnOpenClient);
            this.tabPage3.Location = new System.Drawing.Point(4, 22);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Size = new System.Drawing.Size(502, 294);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "Задание 3";
            this.tabPage3.UseVisualStyleBackColor = true;

            this.btnOpenServer.Location = new System.Drawing.Point(30, 40);
            this.btnOpenServer.Name = "btnOpenServer";
            this.btnOpenServer.Size = new System.Drawing.Size(200, 45);
            this.btnOpenServer.TabIndex = 0;
            this.btnOpenServer.Text = "Открыть окно Сервера";
            this.btnOpenServer.UseVisualStyleBackColor = true;
            this.btnOpenServer.Click += new System.EventHandler(this.btnOpenServer_Click);

            this.btnOpenClient.Location = new System.Drawing.Point(250, 40);
            this.btnOpenClient.Name = "btnOpenClient";
            this.btnOpenClient.Size = new System.Drawing.Size(200, 45);
            this.btnOpenClient.TabIndex = 1;
            this.btnOpenClient.Text = "Открыть окно Клиента";
            this.btnOpenClient.UseVisualStyleBackColor = true;
            this.btnOpenClient.Click += new System.EventHandler(this.btnOpenClient_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(510, 320);
            this.Controls.Add(this.tabControl1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.Text = "Program";
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            this.tabPage3.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TextBox txtIp1;
        private System.Windows.Forms.TextBox txtPort1;
        private System.Windows.Forms.Button btnSrv1;
        private System.Windows.Forms.Button btnCli1;
        private System.Windows.Forms.ListBox lstLog1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TextBox txtIp2;
        private System.Windows.Forms.TextBox txtPort2;
        private System.Windows.Forms.Button btnSrv2;
        private System.Windows.Forms.Button btnDate2;
        private System.Windows.Forms.Button btnTime2;
        private System.Windows.Forms.ListBox lstLog2;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.Button btnOpenServer;
        private System.Windows.Forms.Button btnOpenClient;
    }
}