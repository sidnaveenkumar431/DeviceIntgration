namespace DeviceIntegration
{
    partial class FrmDBConfig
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.tabDatabase = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.panel2 = new System.Windows.Forms.Panel();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.tabDBType = new System.Windows.Forms.TabControl();
            this.TabSqlite = new System.Windows.Forms.TabPage();
            this.TabSqlServer = new System.Windows.Forms.TabPage();
            this.TabOracle = new System.Windows.Forms.TabPage();
            this.TabAccess = new System.Windows.Forms.TabPage();
            this.TabOdbc = new System.Windows.Forms.TabPage();
            this.WebService = new System.Windows.Forms.TabPage();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtSqliteFile = new System.Windows.Forms.TextBox();
            this.btnBrowse = new System.Windows.Forms.Button();
            this.panel3 = new System.Windows.Forms.Panel();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.tabDatabase.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.tabDBType.SuspendLayout();
            this.TabSqlite.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.tabDatabase);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(394, 377);
            this.panel1.TabIndex = 0;
            // 
            // tabDatabase
            // 
            this.tabDatabase.Controls.Add(this.tabPage1);
            this.tabDatabase.Dock = System.Windows.Forms.DockStyle.Top;
            this.tabDatabase.Location = new System.Drawing.Point(0, 0);
            this.tabDatabase.Name = "tabDatabase";
            this.tabDatabase.SelectedIndex = 0;
            this.tabDatabase.Size = new System.Drawing.Size(394, 377);
            this.tabDatabase.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.panel2);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(386, 351);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "DataBase";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.groupBox2);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(3, 3);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(380, 345);
            this.panel2.TabIndex = 0;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.tabDBType);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox2.Location = new System.Drawing.Point(0, 0);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(380, 345);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            // 
            // tabDBType
            // 
            this.tabDBType.Controls.Add(this.TabSqlite);
            this.tabDBType.Controls.Add(this.TabSqlServer);
            this.tabDBType.Controls.Add(this.TabOracle);
            this.tabDBType.Controls.Add(this.TabAccess);
            this.tabDBType.Controls.Add(this.TabOdbc);
            this.tabDBType.Controls.Add(this.WebService);
            this.tabDBType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabDBType.Location = new System.Drawing.Point(3, 16);
            this.tabDBType.Name = "tabDBType";
            this.tabDBType.SelectedIndex = 0;
            this.tabDBType.Size = new System.Drawing.Size(374, 326);
            this.tabDBType.TabIndex = 0;
            this.tabDBType.MouseClick += new System.Windows.Forms.MouseEventHandler(this.tabDBType_MouseClick);
            // 
            // TabSqlite
            // 
            this.TabSqlite.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TabSqlite.Controls.Add(this.groupBox1);
            this.TabSqlite.Location = new System.Drawing.Point(4, 22);
            this.TabSqlite.Name = "TabSqlite";
            this.TabSqlite.Padding = new System.Windows.Forms.Padding(3);
            this.TabSqlite.Size = new System.Drawing.Size(366, 300);
            this.TabSqlite.TabIndex = 0;
            this.TabSqlite.Text = "SqLite";
            this.TabSqlite.UseVisualStyleBackColor = true;
            // 
            // TabSqlServer
            // 
            this.TabSqlServer.Location = new System.Drawing.Point(4, 22);
            this.TabSqlServer.Name = "TabSqlServer";
            this.TabSqlServer.Padding = new System.Windows.Forms.Padding(3);
            this.TabSqlServer.Size = new System.Drawing.Size(366, 300);
            this.TabSqlServer.TabIndex = 1;
            this.TabSqlServer.Text = "Sql Server";
            this.TabSqlServer.UseVisualStyleBackColor = true;
            // 
            // TabOracle
            // 
            this.TabOracle.Location = new System.Drawing.Point(4, 22);
            this.TabOracle.Name = "TabOracle";
            this.TabOracle.Size = new System.Drawing.Size(366, 300);
            this.TabOracle.TabIndex = 2;
            this.TabOracle.Text = "Oracle";
            this.TabOracle.UseVisualStyleBackColor = true;
            // 
            // TabAccess
            // 
            this.TabAccess.Location = new System.Drawing.Point(4, 22);
            this.TabAccess.Name = "TabAccess";
            this.TabAccess.Size = new System.Drawing.Size(366, 300);
            this.TabAccess.TabIndex = 3;
            this.TabAccess.Text = "MS Access";
            this.TabAccess.UseVisualStyleBackColor = true;
            // 
            // TabOdbc
            // 
            this.TabOdbc.Location = new System.Drawing.Point(4, 22);
            this.TabOdbc.Name = "TabOdbc";
            this.TabOdbc.Size = new System.Drawing.Size(366, 300);
            this.TabOdbc.TabIndex = 4;
            this.TabOdbc.Text = "Odbc";
            this.TabOdbc.UseVisualStyleBackColor = true;
            // 
            // WebService
            // 
            this.WebService.Location = new System.Drawing.Point(4, 22);
            this.WebService.Name = "WebService";
            this.WebService.Size = new System.Drawing.Size(366, 300);
            this.WebService.TabIndex = 6;
            this.WebService.Text = "WebService";
            this.WebService.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnBrowse);
            this.groupBox1.Controls.Add(this.txtSqliteFile);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBox1.Location = new System.Drawing.Point(3, 3);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(358, 41);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(3, 16);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(134, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Select The DataBase File :";
            // 
            // txtSqliteFile
            // 
            this.txtSqliteFile.Location = new System.Drawing.Point(133, 13);
            this.txtSqliteFile.Name = "txtSqliteFile";
            this.txtSqliteFile.Size = new System.Drawing.Size(189, 20);
            this.txtSqliteFile.TabIndex = 2;
            // 
            // btnBrowse
            // 
            this.btnBrowse.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnBrowse.Font = new System.Drawing.Font("Arial Black", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBrowse.Location = new System.Drawing.Point(322, 11);
            this.btnBrowse.Name = "btnBrowse";
            this.btnBrowse.Size = new System.Drawing.Size(27, 23);
            this.btnBrowse.TabIndex = 3;
            this.btnBrowse.Text = "...";
            this.btnBrowse.UseVisualStyleBackColor = true;
            this.btnBrowse.Click += new System.EventHandler(this.btnBrowse_Click);
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.btnSave);
            this.panel3.Controls.Add(this.btnClose);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel3.Location = new System.Drawing.Point(0, 377);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(394, 25);
            this.panel3.TabIndex = 1;
            // 
            // btnClose
            // 
            this.btnClose.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnClose.Location = new System.Drawing.Point(319, 0);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(75, 25);
            this.btnClose.TabIndex = 0;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            this.btnSave.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnSave.Location = new System.Drawing.Point(244, 0);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(75, 25);
            this.btnSave.TabIndex = 1;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // FrmDBConfig
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(394, 402);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "FrmDBConfig";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.Text = "DataBase Configuration";
            this.Load += new System.EventHandler(this.FrmDBConfig_Load);
            this.panel1.ResumeLayout(false);
            this.tabDatabase.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.tabDBType.ResumeLayout(false);
            this.TabSqlite.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TabControl tabDatabase;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TabControl tabDBType;
        private System.Windows.Forms.TabPage TabSqlite;
        private System.Windows.Forms.TabPage TabSqlServer;
        private System.Windows.Forms.TabPage TabOracle;
        private System.Windows.Forms.TabPage TabAccess;
        private System.Windows.Forms.TabPage TabOdbc;
        private System.Windows.Forms.TabPage WebService;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnBrowse;
        private System.Windows.Forms.TextBox txtSqliteFile;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnClose;
    }
}