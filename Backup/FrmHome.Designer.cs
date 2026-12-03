namespace DeviceIntegration
{
    partial class FrmHome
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmHome));
            this.toolStripContainer1 = new System.Windows.Forms.ToolStripContainer();
            this.AddPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.button1 = new System.Windows.Forms.Button();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.loginToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.resultTypeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.serialPortToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.serialPortToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.addNewToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.dataBaseConfigurationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.queryToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.serviceCheckToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.outPutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.machineOutPutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.queryDataToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.MIFNotify = new System.Windows.Forms.NotifyIcon(this.components);
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.toolStripContainer1.ContentPanel.SuspendLayout();
            this.toolStripContainer1.TopToolStripPanel.SuspendLayout();
            this.toolStripContainer1.SuspendLayout();
            this.AddPanel.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // toolStripContainer1
            // 
            this.toolStripContainer1.BottomToolStripPanelVisible = false;
            // 
            // toolStripContainer1.ContentPanel
            // 
            this.toolStripContainer1.ContentPanel.Controls.Add(this.AddPanel);
            this.toolStripContainer1.ContentPanel.Size = new System.Drawing.Size(494, 178);
            this.toolStripContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.toolStripContainer1.Location = new System.Drawing.Point(0, 0);
            this.toolStripContainer1.Name = "toolStripContainer1";
            this.toolStripContainer1.RightToolStripPanelVisible = false;
            this.toolStripContainer1.Size = new System.Drawing.Size(494, 202);
            this.toolStripContainer1.TabIndex = 0;
            this.toolStripContainer1.Text = "toolStripContainer1";
            // 
            // toolStripContainer1.TopToolStripPanel
            // 
            this.toolStripContainer1.TopToolStripPanel.Controls.Add(this.menuStrip1);
            // 
            // AddPanel
            // 
            this.AddPanel.AutoScroll = true;
            this.AddPanel.Controls.Add(this.button1);
            this.AddPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.AddPanel.Location = new System.Drawing.Point(0, 0);
            this.AddPanel.Name = "AddPanel";
            this.AddPanel.Size = new System.Drawing.Size(494, 178);
            this.AddPanel.TabIndex = 0;
            this.AddPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.AddPanel_Paint);
            // 
            // button1
            // 
            this.AddPanel.SetFlowBreak(this.button1, true);
            this.button1.Location = new System.Drawing.Point(3, 3);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(95, 41);
            this.button1.TabIndex = 1;
            this.button1.Text = "button1";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // menuStrip1
            // 
            this.menuStrip1.Dock = System.Windows.Forms.DockStyle.None;
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem1,
            this.serialPortToolStripMenuItem,
            this.outPutToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(494, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "MainMenu";
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.loginToolStripMenuItem,
            this.resultTypeToolStripMenuItem,
            this.exitToolStripMenuItem});
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(37, 20);
            this.toolStripMenuItem1.Text = "&File";
            // 
            // loginToolStripMenuItem
            // 
            this.loginToolStripMenuItem.Name = "loginToolStripMenuItem";
            this.loginToolStripMenuItem.Size = new System.Drawing.Size(132, 22);
            this.loginToolStripMenuItem.Text = "&Login";
            this.loginToolStripMenuItem.Click += new System.EventHandler(this.loginToolStripMenuItem_Click);
            // 
            // resultTypeToolStripMenuItem
            // 
            this.resultTypeToolStripMenuItem.Name = "resultTypeToolStripMenuItem";
            this.resultTypeToolStripMenuItem.Size = new System.Drawing.Size(132, 22);
            this.resultTypeToolStripMenuItem.Text = "ResultType";
            this.resultTypeToolStripMenuItem.Click += new System.EventHandler(this.resultTypeToolStripMenuItem_Click);
            // 
            // exitToolStripMenuItem
            // 
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.Size = new System.Drawing.Size(132, 22);
            this.exitToolStripMenuItem.Text = "E&xit";
            // 
            // serialPortToolStripMenuItem
            // 
            this.serialPortToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.serialPortToolStripMenuItem1,
            this.dataBaseConfigurationToolStripMenuItem,
            this.queryToolStripMenuItem,
            this.serviceCheckToolStripMenuItem});
            this.serialPortToolStripMenuItem.Name = "serialPortToolStripMenuItem";
            this.serialPortToolStripMenuItem.Size = new System.Drawing.Size(93, 20);
            this.serialPortToolStripMenuItem.Text = "&Configuration";
            this.serialPortToolStripMenuItem.Visible = false;
            // 
            // serialPortToolStripMenuItem1
            // 
            this.serialPortToolStripMenuItem1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.addNewToolStripMenuItem,
            this.saveToolStripMenuItem});
            this.serialPortToolStripMenuItem1.Name = "serialPortToolStripMenuItem1";
            this.serialPortToolStripMenuItem1.Size = new System.Drawing.Size(199, 22);
            this.serialPortToolStripMenuItem1.Text = "&SerialPort";
            // 
            // addNewToolStripMenuItem
            // 
            this.addNewToolStripMenuItem.Name = "addNewToolStripMenuItem";
            this.addNewToolStripMenuItem.Size = new System.Drawing.Size(137, 22);
            this.addNewToolStripMenuItem.Text = "&Add New";
            this.addNewToolStripMenuItem.Click += new System.EventHandler(this.addNewToolStripMenuItem_Click);
            // 
            // saveToolStripMenuItem
            // 
            this.saveToolStripMenuItem.Name = "saveToolStripMenuItem";
            this.saveToolStripMenuItem.Size = new System.Drawing.Size(137, 22);
            this.saveToolStripMenuItem.Text = "&Save Config";
            this.saveToolStripMenuItem.Click += new System.EventHandler(this.saveToolStripMenuItem_Click);
            // 
            // dataBaseConfigurationToolStripMenuItem
            // 
            this.dataBaseConfigurationToolStripMenuItem.Name = "dataBaseConfigurationToolStripMenuItem";
            this.dataBaseConfigurationToolStripMenuItem.Size = new System.Drawing.Size(199, 22);
            this.dataBaseConfigurationToolStripMenuItem.Text = "&DataBase Configuration";
            this.dataBaseConfigurationToolStripMenuItem.Visible = false;
            this.dataBaseConfigurationToolStripMenuItem.Click += new System.EventHandler(this.dataBaseConfigurationToolStripMenuItem_Click);
            // 
            // queryToolStripMenuItem
            // 
            this.queryToolStripMenuItem.Name = "queryToolStripMenuItem";
            this.queryToolStripMenuItem.Size = new System.Drawing.Size(199, 22);
            this.queryToolStripMenuItem.Text = "Query";
            this.queryToolStripMenuItem.Click += new System.EventHandler(this.queryToolStripMenuItem_Click);
            // 
            // serviceCheckToolStripMenuItem
            // 
            this.serviceCheckToolStripMenuItem.Name = "serviceCheckToolStripMenuItem";
            this.serviceCheckToolStripMenuItem.Size = new System.Drawing.Size(199, 22);
            this.serviceCheckToolStripMenuItem.Text = "Service Check";
            this.serviceCheckToolStripMenuItem.Click += new System.EventHandler(this.serviceCheckToolStripMenuItem_Click);
            // 
            // outPutToolStripMenuItem
            // 
            this.outPutToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.machineOutPutToolStripMenuItem,
            this.queryDataToolStripMenuItem});
            this.outPutToolStripMenuItem.Name = "outPutToolStripMenuItem";
            this.outPutToolStripMenuItem.Size = new System.Drawing.Size(57, 20);
            this.outPutToolStripMenuItem.Text = "OutPut";
            this.outPutToolStripMenuItem.Click += new System.EventHandler(this.outPutToolStripMenuItem_Click);
            // 
            // machineOutPutToolStripMenuItem
            // 
            this.machineOutPutToolStripMenuItem.Name = "machineOutPutToolStripMenuItem";
            this.machineOutPutToolStripMenuItem.Size = new System.Drawing.Size(161, 22);
            this.machineOutPutToolStripMenuItem.Text = "Machine OutPut";
            this.machineOutPutToolStripMenuItem.Click += new System.EventHandler(this.machineOutPutToolStripMenuItem_Click);
            // 
            // queryDataToolStripMenuItem
            // 
            this.queryDataToolStripMenuItem.Name = "queryDataToolStripMenuItem";
            this.queryDataToolStripMenuItem.Size = new System.Drawing.Size(161, 22);
            this.queryDataToolStripMenuItem.Text = "Query Data";
            this.queryDataToolStripMenuItem.Click += new System.EventHandler(this.queryDataToolStripMenuItem_Click);
            // 
            // MIFNotify
            // 
            this.MIFNotify.Icon = ((System.Drawing.Icon)(resources.GetObject("MIFNotify.Icon")));
            this.MIFNotify.Text = "Mediinterface";
            this.MIFNotify.DoubleClick += new System.EventHandler(this.MIFNotify_DoubleClick);
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // FrmHome
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(494, 202);
            this.Controls.Add(this.toolStripContainer1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Location = new System.Drawing.Point(10, 50);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "FrmHome";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "DeviceIntegration";
            this.Load += new System.EventHandler(this.FrmHome_Load);
            this.SizeChanged += new System.EventHandler(this.FrmHome_SizeChanged);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FrmHome_FormClosing);
            this.toolStripContainer1.ContentPanel.ResumeLayout(false);
            this.toolStripContainer1.TopToolStripPanel.ResumeLayout(false);
            this.toolStripContainer1.TopToolStripPanel.PerformLayout();
            this.toolStripContainer1.ResumeLayout(false);
            this.toolStripContainer1.PerformLayout();
            this.AddPanel.ResumeLayout(false);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ToolStripContainer toolStripContainer1;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem loginToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem serialPortToolStripMenuItem;
        private System.Windows.Forms.FlowLayoutPanel AddPanel;
        private System.Windows.Forms.ToolStripMenuItem serialPortToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem addNewToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem dataBaseConfigurationToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveToolStripMenuItem;
        private System.Windows.Forms.NotifyIcon MIFNotify;
        private System.Windows.Forms.ToolStripMenuItem outPutToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem queryToolStripMenuItem;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.ToolStripMenuItem resultTypeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem serviceCheckToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem machineOutPutToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem queryDataToolStripMenuItem;
        private System.Windows.Forms.Timer timer1;

    }
}