
partial class MIFSerialPort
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

    #region Component Designer generated code

    /// <summary> 
    /// Required method for Designer support - do not modify 
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        this.components = new System.ComponentModel.Container();
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MIFSerialPort));
        this.splitContainer1 = new System.Windows.Forms.SplitContainer();
        this.PicBatchUpload = new System.Windows.Forms.PictureBox();
        this.PicError = new System.Windows.Forms.PictureBox();
        this.PicFirst = new System.Windows.Forms.PictureBox();
        this.lblMacName = new System.Windows.Forms.Label();
        this.splitContainer2 = new System.Windows.Forms.SplitContainer();
        this.Cmstrip = new System.Windows.Forms.ContextMenuStrip(this.components);
        this.settingsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        this.connectToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        this.disconnectToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        this.removeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        this.comcheckToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        this.aCKToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        this.eNQToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        this.eOTToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
        this.splitContainer3 = new System.Windows.Forms.SplitContainer();
        this.RawText = new System.Windows.Forms.RichTextBox();
        this.panel1 = new System.Windows.Forms.Panel();
        this.splitContainer1.Panel1.SuspendLayout();
        this.splitContainer1.Panel2.SuspendLayout();
        this.splitContainer1.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.PicBatchUpload)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.PicError)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.PicFirst)).BeginInit();
        this.splitContainer2.SuspendLayout();
        this.Cmstrip.SuspendLayout();
        this.splitContainer3.Panel1.SuspendLayout();
        this.splitContainer3.Panel2.SuspendLayout();
        this.splitContainer3.SuspendLayout();
        this.panel1.SuspendLayout();
        this.SuspendLayout();
        // 
        // splitContainer1
        // 
        this.splitContainer1.BackColor = System.Drawing.Color.Transparent;
        this.splitContainer1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
        this.splitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
        this.splitContainer1.IsSplitterFixed = true;
        this.splitContainer1.Location = new System.Drawing.Point(0, 0);
        this.splitContainer1.Name = "splitContainer1";
        this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
        // 
        // splitContainer1.Panel1
        // 
        this.splitContainer1.Panel1.Controls.Add(this.PicBatchUpload);
        this.splitContainer1.Panel1.Controls.Add(this.PicError);
        this.splitContainer1.Panel1.Controls.Add(this.PicFirst);
        this.splitContainer1.Panel1.RightToLeft = System.Windows.Forms.RightToLeft.No;
        // 
        // splitContainer1.Panel2
        // 
        this.splitContainer1.Panel2.Controls.Add(this.lblMacName);
        this.splitContainer1.Panel2.RightToLeft = System.Windows.Forms.RightToLeft.No;
        this.splitContainer1.Size = new System.Drawing.Size(135, 161);
        this.splitContainer1.SplitterDistance = 122;
        this.splitContainer1.SplitterWidth = 1;
        this.splitContainer1.TabIndex = 10;
        // 
        // PicBatchUpload
        // 
        this.PicBatchUpload.BackColor = System.Drawing.Color.Transparent;
        this.PicBatchUpload.Image = global::DeviceIntegration.Properties.Resources.UpSqure2;
        this.PicBatchUpload.Location = new System.Drawing.Point(109, 1);
        this.PicBatchUpload.Name = "PicBatchUpload";
        this.PicBatchUpload.Size = new System.Drawing.Size(24, 24);
        this.PicBatchUpload.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
        this.PicBatchUpload.TabIndex = 5;
        this.PicBatchUpload.TabStop = false;
        this.PicBatchUpload.Visible = false;
        this.PicBatchUpload.DoubleClick += new System.EventHandler(this.PicBatchUpload_DoubleClick);
        this.PicBatchUpload.Click += new System.EventHandler(this.PicBatchUpload_Click);
        // 
        // PicError
        // 
        this.PicError.BackColor = System.Drawing.Color.Transparent;
        this.PicError.Image = ((System.Drawing.Image)(resources.GetObject("PicError.Image")));
        this.PicError.Location = new System.Drawing.Point(-1, 0);
        this.PicError.Name = "PicError";
        this.PicError.Size = new System.Drawing.Size(24, 24);
        this.PicError.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
        this.PicError.TabIndex = 4;
        this.PicError.TabStop = false;
        this.PicError.Visible = false;
        // 
        // PicFirst
        // 
        this.PicFirst.BackColor = System.Drawing.Color.Transparent;
        this.PicFirst.Dock = System.Windows.Forms.DockStyle.Fill;
        this.PicFirst.Image = ((System.Drawing.Image)(resources.GetObject("PicFirst.Image")));
        this.PicFirst.Location = new System.Drawing.Point(0, 0);
        this.PicFirst.Name = "PicFirst";
        this.PicFirst.Size = new System.Drawing.Size(133, 120);
        this.PicFirst.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
        this.PicFirst.TabIndex = 3;
        this.PicFirst.TabStop = false;
        this.PicFirst.MouseLeave += new System.EventHandler(this.PicFirst_MouseLeave);
        this.PicFirst.Click += new System.EventHandler(this.PicFirst_Click);
        this.PicFirst.MouseEnter += new System.EventHandler(this.PicFirst_MouseEnter);
        // 
        // lblMacName
        // 
        this.lblMacName.BackColor = System.Drawing.Color.Transparent;
        this.lblMacName.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblMacName.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
        this.lblMacName.ForeColor = System.Drawing.SystemColors.ControlText;
        this.lblMacName.Location = new System.Drawing.Point(0, 0);
        this.lblMacName.Name = "lblMacName";
        this.lblMacName.Size = new System.Drawing.Size(133, 36);
        this.lblMacName.TabIndex = 0;
        this.lblMacName.Text = "MachineName";
        this.lblMacName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // splitContainer2
        // 
        this.splitContainer2.Location = new System.Drawing.Point(0, 0);
        this.splitContainer2.Name = "splitContainer2";
        this.splitContainer2.Size = new System.Drawing.Size(150, 100);
        this.splitContainer2.TabIndex = 0;
        // 
        // Cmstrip
        // 
        this.Cmstrip.BackColor = System.Drawing.Color.Transparent;
        this.Cmstrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.settingsToolStripMenuItem,
            this.connectToolStripMenuItem,
            this.disconnectToolStripMenuItem,
            this.removeToolStripMenuItem,
            this.comcheckToolStripMenuItem});
        this.Cmstrip.Name = "Cmstrip";
        this.Cmstrip.Size = new System.Drawing.Size(135, 114);
        // 
        // settingsToolStripMenuItem
        // 
        this.settingsToolStripMenuItem.BackColor = System.Drawing.Color.Transparent;
        this.settingsToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("settingsToolStripMenuItem.Image")));
        this.settingsToolStripMenuItem.Name = "settingsToolStripMenuItem";
        this.settingsToolStripMenuItem.Size = new System.Drawing.Size(134, 22);
        this.settingsToolStripMenuItem.Text = "Settings";
        this.settingsToolStripMenuItem.Click += new System.EventHandler(this.settingsToolStripMenuItem_Click);
        // 
        // connectToolStripMenuItem
        // 
        this.connectToolStripMenuItem.BackColor = System.Drawing.Color.Transparent;
        this.connectToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("connectToolStripMenuItem.Image")));
        this.connectToolStripMenuItem.Name = "connectToolStripMenuItem";
        this.connectToolStripMenuItem.Size = new System.Drawing.Size(134, 22);
        this.connectToolStripMenuItem.Text = "Connect";
        this.connectToolStripMenuItem.Click += new System.EventHandler(this.connectToolStripMenuItem_Click);
        // 
        // disconnectToolStripMenuItem
        // 
        this.disconnectToolStripMenuItem.BackColor = System.Drawing.Color.Transparent;
        this.disconnectToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("disconnectToolStripMenuItem.Image")));
        this.disconnectToolStripMenuItem.Name = "disconnectToolStripMenuItem";
        this.disconnectToolStripMenuItem.Size = new System.Drawing.Size(134, 22);
        this.disconnectToolStripMenuItem.Text = "Disconnect";
        this.disconnectToolStripMenuItem.Click += new System.EventHandler(this.disconnectToolStripMenuItem_Click);
        // 
        // removeToolStripMenuItem
        // 
        this.removeToolStripMenuItem.BackColor = System.Drawing.Color.Transparent;
        this.removeToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("removeToolStripMenuItem.Image")));
        this.removeToolStripMenuItem.Name = "removeToolStripMenuItem";
        this.removeToolStripMenuItem.Size = new System.Drawing.Size(134, 22);
        this.removeToolStripMenuItem.Text = "Remove";
        this.removeToolStripMenuItem.Click += new System.EventHandler(this.removeToolStripMenuItem_Click);
        // 
        // comcheckToolStripMenuItem
        // 
        this.comcheckToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.aCKToolStripMenuItem,
            this.eNQToolStripMenuItem,
            this.eOTToolStripMenuItem});
        this.comcheckToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("comcheckToolStripMenuItem.Image")));
        this.comcheckToolStripMenuItem.Name = "comcheckToolStripMenuItem";
        this.comcheckToolStripMenuItem.Size = new System.Drawing.Size(134, 22);
        this.comcheckToolStripMenuItem.Text = "Com.check";
        // 
        // aCKToolStripMenuItem
        // 
        this.aCKToolStripMenuItem.Name = "aCKToolStripMenuItem";
        this.aCKToolStripMenuItem.Size = new System.Drawing.Size(98, 22);
        this.aCKToolStripMenuItem.Text = "ACK";
        this.aCKToolStripMenuItem.Click += new System.EventHandler(this.aCKToolStripMenuItem_Click);
        // 
        // eNQToolStripMenuItem
        // 
        this.eNQToolStripMenuItem.Name = "eNQToolStripMenuItem";
        this.eNQToolStripMenuItem.Size = new System.Drawing.Size(98, 22);
        this.eNQToolStripMenuItem.Text = "ENQ";
        this.eNQToolStripMenuItem.Click += new System.EventHandler(this.eNQToolStripMenuItem_Click);
        // 
        // eOTToolStripMenuItem
        // 
        this.eOTToolStripMenuItem.Name = "eOTToolStripMenuItem";
        this.eOTToolStripMenuItem.Size = new System.Drawing.Size(98, 22);
        this.eOTToolStripMenuItem.Text = "EOT";
        this.eOTToolStripMenuItem.Click += new System.EventHandler(this.eOTToolStripMenuItem_Click);
        // 
        // toolTip1
        // 
        this.toolTip1.BackColor = System.Drawing.Color.Transparent;
        this.toolTip1.ToolTipIcon = System.Windows.Forms.ToolTipIcon.Error;
        this.toolTip1.ToolTipTitle = "Comport";
        // 
        // splitContainer3
        // 
        this.splitContainer3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.splitContainer3.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
        this.splitContainer3.IsSplitterFixed = true;
        this.splitContainer3.Location = new System.Drawing.Point(3, 3);
        this.splitContainer3.Name = "splitContainer3";
        // 
        // splitContainer3.Panel1
        // 
        this.splitContainer3.Panel1.Controls.Add(this.splitContainer1);
        // 
        // splitContainer3.Panel2
        // 
        this.splitContainer3.Panel2.Controls.Add(this.RawText);
        this.splitContainer3.Size = new System.Drawing.Size(458, 161);
        this.splitContainer3.SplitterDistance = 135;
        this.splitContainer3.TabIndex = 11;
        // 
        // RawText
        // 
        this.RawText.BorderStyle = System.Windows.Forms.BorderStyle.None;
        this.RawText.Dock = System.Windows.Forms.DockStyle.Fill;
        this.RawText.Location = new System.Drawing.Point(0, 0);
        this.RawText.Name = "RawText";
        this.RawText.ReadOnly = true;
        this.RawText.Size = new System.Drawing.Size(317, 159);
        this.RawText.TabIndex = 0;
        this.RawText.Text = "";
        this.RawText.TextChanged += new System.EventHandler(this.RawText_TextChanged);
        // 
        // panel1
        // 
        this.panel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
        this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.panel1.Controls.Add(this.splitContainer3);
        this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
        this.panel1.Location = new System.Drawing.Point(0, 0);
        this.panel1.Name = "panel1";
        this.panel1.Size = new System.Drawing.Size(466, 169);
        this.panel1.TabIndex = 12;
        // 
        // MIFSerialPort
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.Transparent;
        this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.ContextMenuStrip = this.Cmstrip;
        this.Controls.Add(this.panel1);
        this.Name = "MIFSerialPort";
        this.Size = new System.Drawing.Size(466, 169);
        this.splitContainer1.Panel1.ResumeLayout(false);
        this.splitContainer1.Panel2.ResumeLayout(false);
        this.splitContainer1.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.PicBatchUpload)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.PicError)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.PicFirst)).EndInit();
        this.splitContainer2.ResumeLayout(false);
        this.Cmstrip.ResumeLayout(false);
        this.splitContainer3.Panel1.ResumeLayout(false);
        this.splitContainer3.Panel2.ResumeLayout(false);
        this.splitContainer3.ResumeLayout(false);
        this.panel1.ResumeLayout(false);
        this.ResumeLayout(false);

    }

    #endregion

    private System.Windows.Forms.SplitContainer splitContainer2;
    private System.Windows.Forms.SplitContainer splitContainer1;
    private System.Windows.Forms.Label lblMacName;
    private System.Windows.Forms.PictureBox PicFirst;
    private System.Windows.Forms.ContextMenuStrip Cmstrip;
    private System.Windows.Forms.ToolStripMenuItem settingsToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem connectToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem disconnectToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem removeToolStripMenuItem;
    private System.Windows.Forms.PictureBox PicError;
    private System.Windows.Forms.ToolTip toolTip1;
    private System.Windows.Forms.ToolStripMenuItem comcheckToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem aCKToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem eNQToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem eOTToolStripMenuItem;
    private System.Windows.Forms.SplitContainer splitContainer3;
    private System.Windows.Forms.RichTextBox RawText;
    private System.Windows.Forms.Panel panel1;
    private System.Windows.Forms.PictureBox PicBatchUpload;

}