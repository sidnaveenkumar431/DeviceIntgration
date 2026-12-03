
partial class MIFTCPServer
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
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MIFTCPServer));
        this.SplitMain = new System.Windows.Forms.SplitContainer();
        this.SplitRight = new System.Windows.Forms.SplitContainer();
        this.PicFirst = new System.Windows.Forms.PictureBox();
        this.lblMacName = new System.Windows.Forms.Label();
        this.RawText = new System.Windows.Forms.RichTextBox();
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
        this.SplitMain.Panel1.SuspendLayout();
        this.SplitMain.Panel2.SuspendLayout();
        this.SplitMain.SuspendLayout();
        this.SplitRight.Panel1.SuspendLayout();
        this.SplitRight.Panel2.SuspendLayout();
        this.SplitRight.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.PicFirst)).BeginInit();
        this.Cmstrip.SuspendLayout();
        this.SuspendLayout();
        // 
        // SplitMain
        // 
        this.SplitMain.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.SplitMain.Dock = System.Windows.Forms.DockStyle.Fill;
        this.SplitMain.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
        this.SplitMain.IsSplitterFixed = true;
        this.SplitMain.Location = new System.Drawing.Point(0, 0);
        this.SplitMain.Name = "SplitMain";
        // 
        // SplitMain.Panel1
        // 
        this.SplitMain.Panel1.Controls.Add(this.SplitRight);
        // 
        // SplitMain.Panel2
        // 
        this.SplitMain.Panel2.Controls.Add(this.RawText);
        this.SplitMain.Size = new System.Drawing.Size(429, 148);
        this.SplitMain.SplitterDistance = 143;
        this.SplitMain.TabIndex = 0;
        // 
        // SplitRight
        // 
        this.SplitRight.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.SplitRight.Dock = System.Windows.Forms.DockStyle.Fill;
        this.SplitRight.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
        this.SplitRight.IsSplitterFixed = true;
        this.SplitRight.Location = new System.Drawing.Point(0, 0);
        this.SplitRight.Name = "SplitRight";
        this.SplitRight.Orientation = System.Windows.Forms.Orientation.Horizontal;
        // 
        // SplitRight.Panel1
        // 
        this.SplitRight.Panel1.Controls.Add(this.PicFirst);
        // 
        // SplitRight.Panel2
        // 
        this.SplitRight.Panel2.Controls.Add(this.lblMacName);
        this.SplitRight.Size = new System.Drawing.Size(143, 148);
        this.SplitRight.SplitterDistance = 112;
        this.SplitRight.TabIndex = 0;
        // 
        // PicFirst
        // 
        this.PicFirst.BackColor = System.Drawing.Color.Transparent;
        this.PicFirst.Dock = System.Windows.Forms.DockStyle.Fill;
        this.PicFirst.Image = ((System.Drawing.Image)(resources.GetObject("PicFirst.Image")));
        this.PicFirst.Location = new System.Drawing.Point(0, 0);
        this.PicFirst.Name = "PicFirst";
        this.PicFirst.Size = new System.Drawing.Size(141, 110);
        this.PicFirst.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
        this.PicFirst.TabIndex = 4;
        this.PicFirst.TabStop = false;
        // 
        // lblMacName
        // 
        this.lblMacName.BackColor = System.Drawing.Color.Transparent;
        this.lblMacName.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblMacName.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
        this.lblMacName.ForeColor = System.Drawing.SystemColors.ControlText;
        this.lblMacName.Location = new System.Drawing.Point(0, 0);
        this.lblMacName.Name = "lblMacName";
        this.lblMacName.Size = new System.Drawing.Size(141, 30);
        this.lblMacName.TabIndex = 1;
        this.lblMacName.Text = "MachineName";
        this.lblMacName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // RawText
        // 
        this.RawText.BackColor = System.Drawing.SystemColors.Control;
        this.RawText.BorderStyle = System.Windows.Forms.BorderStyle.None;
        this.RawText.Dock = System.Windows.Forms.DockStyle.Fill;
        this.RawText.Location = new System.Drawing.Point(0, 0);
        this.RawText.Name = "RawText";
        this.RawText.Size = new System.Drawing.Size(280, 146);
        this.RawText.TabIndex = 0;
        this.RawText.Text = "";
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
        // 
        // connectToolStripMenuItem
        // 
        this.connectToolStripMenuItem.BackColor = System.Drawing.Color.Transparent;
        this.connectToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("connectToolStripMenuItem.Image")));
        this.connectToolStripMenuItem.Name = "connectToolStripMenuItem";
        this.connectToolStripMenuItem.Size = new System.Drawing.Size(134, 22);
        this.connectToolStripMenuItem.Text = "Connect";
        // 
        // disconnectToolStripMenuItem
        // 
        this.disconnectToolStripMenuItem.BackColor = System.Drawing.Color.Transparent;
        this.disconnectToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("disconnectToolStripMenuItem.Image")));
        this.disconnectToolStripMenuItem.Name = "disconnectToolStripMenuItem";
        this.disconnectToolStripMenuItem.Size = new System.Drawing.Size(134, 22);
        this.disconnectToolStripMenuItem.Text = "Disconnect";
        // 
        // removeToolStripMenuItem
        // 
        this.removeToolStripMenuItem.BackColor = System.Drawing.Color.Transparent;
        this.removeToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("removeToolStripMenuItem.Image")));
        this.removeToolStripMenuItem.Name = "removeToolStripMenuItem";
        this.removeToolStripMenuItem.Size = new System.Drawing.Size(134, 22);
        this.removeToolStripMenuItem.Text = "Remove";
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
        // 
        // eNQToolStripMenuItem
        // 
        this.eNQToolStripMenuItem.Name = "eNQToolStripMenuItem";
        this.eNQToolStripMenuItem.Size = new System.Drawing.Size(98, 22);
        this.eNQToolStripMenuItem.Text = "ENQ";
        // 
        // eOTToolStripMenuItem
        // 
        this.eOTToolStripMenuItem.Name = "eOTToolStripMenuItem";
        this.eOTToolStripMenuItem.Size = new System.Drawing.Size(98, 22);
        this.eOTToolStripMenuItem.Text = "EOT";
        // 
        // toolTip1
        // 
        this.toolTip1.BackColor = System.Drawing.Color.Transparent;
        this.toolTip1.ToolTipIcon = System.Windows.Forms.ToolTipIcon.Error;
        this.toolTip1.ToolTipTitle = "Comport";
        // 
        // MIFTCPServer
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.Controls.Add(this.SplitMain);
        this.Name = "MIFTCPServer";
        this.Size = new System.Drawing.Size(429, 148);
        this.SplitMain.Panel1.ResumeLayout(false);
        this.SplitMain.Panel2.ResumeLayout(false);
        this.SplitMain.ResumeLayout(false);
        this.SplitRight.Panel1.ResumeLayout(false);
        this.SplitRight.Panel2.ResumeLayout(false);
        this.SplitRight.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.PicFirst)).EndInit();
        this.Cmstrip.ResumeLayout(false);
        this.ResumeLayout(false);

    }

    #endregion

    private System.Windows.Forms.SplitContainer SplitMain;
    private System.Windows.Forms.SplitContainer SplitRight;
    private System.Windows.Forms.Label lblMacName;
    private System.Windows.Forms.PictureBox PicFirst;
    private System.Windows.Forms.RichTextBox RawText;
    private System.Windows.Forms.ContextMenuStrip Cmstrip;
    private System.Windows.Forms.ToolStripMenuItem settingsToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem connectToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem disconnectToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem removeToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem comcheckToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem aCKToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem eNQToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem eOTToolStripMenuItem;
    private System.Windows.Forms.ToolTip toolTip1;
}