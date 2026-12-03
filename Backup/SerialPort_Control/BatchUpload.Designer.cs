
partial class BatchUpload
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
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BatchUpload));
        this.panel1 = new System.Windows.Forms.Panel();
        this.panel3 = new System.Windows.Forms.Panel();
        this.splitContainer1 = new System.Windows.Forms.SplitContainer();
        this.Upload = new System.Windows.Forms.Button();
        this.dtp = new System.Windows.Forms.DateTimePicker();
        this.Refresh = new System.Windows.Forms.Button();
        this.checkBox1 = new System.Windows.Forms.CheckBox();
        this.txtBarcode = new System.Windows.Forms.TextBox();
        this.groupBox1 = new System.Windows.Forms.GroupBox();
        this.RbtnAll = new System.Windows.Forms.RadioButton();
        this.RbtnPending = new System.Windows.Forms.RadioButton();
        this.BarCodeList = new System.Windows.Forms.CheckedListBox();
        this.panel2 = new System.Windows.Forms.Panel();
        this.Title = new System.Windows.Forms.Label();
        this.BtnClose = new System.Windows.Forms.Panel();
        this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
        this.timer1 = new System.Windows.Forms.Timer(this.components);
        this.panel1.SuspendLayout();
        this.panel3.SuspendLayout();
        this.splitContainer1.Panel1.SuspendLayout();
        this.splitContainer1.Panel2.SuspendLayout();
        this.splitContainer1.SuspendLayout();
        this.groupBox1.SuspendLayout();
        this.panel2.SuspendLayout();
        this.SuspendLayout();
        // 
        // panel1
        // 
        this.panel1.BackColor = System.Drawing.Color.Transparent;
        this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.panel1.Controls.Add(this.panel3);
        this.panel1.Controls.Add(this.panel2);
        this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
        this.panel1.Location = new System.Drawing.Point(0, 0);
        this.panel1.Name = "panel1";
        this.panel1.Size = new System.Drawing.Size(479, 256);
        this.panel1.TabIndex = 0;
        // 
        // panel3
        // 
        this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.panel3.Controls.Add(this.splitContainer1);
        this.panel3.Dock = System.Windows.Forms.DockStyle.Fill;
        this.panel3.Location = new System.Drawing.Point(0, 24);
        this.panel3.Name = "panel3";
        this.panel3.Size = new System.Drawing.Size(477, 230);
        this.panel3.TabIndex = 1;
        // 
        // splitContainer1
        // 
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
        this.splitContainer1.Panel1.Controls.Add(this.Upload);
        this.splitContainer1.Panel1.Controls.Add(this.dtp);
        this.splitContainer1.Panel1.Controls.Add(this.Refresh);
        this.splitContainer1.Panel1.Controls.Add(this.checkBox1);
        this.splitContainer1.Panel1.Controls.Add(this.txtBarcode);
        this.splitContainer1.Panel1.Controls.Add(this.groupBox1);
        // 
        // splitContainer1.Panel2
        // 
        this.splitContainer1.Panel2.Controls.Add(this.BarCodeList);
        this.splitContainer1.Size = new System.Drawing.Size(475, 228);
        this.splitContainer1.SplitterDistance = 48;
        this.splitContainer1.TabIndex = 0;
        // 
        // Upload
        // 
        this.Upload.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
        this.Upload.Location = new System.Drawing.Point(149, 3);
        this.Upload.Name = "Upload";
        this.Upload.Size = new System.Drawing.Size(58, 22);
        this.Upload.TabIndex = 4;
        this.Upload.Text = "Upload";
        this.Upload.UseVisualStyleBackColor = true;
        this.Upload.Click += new System.EventHandler(this.Upload_Click);
        // 
        // dtp
        // 
        this.dtp.CustomFormat = "dd/MM/yyyy";
        this.dtp.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
        this.dtp.Location = new System.Drawing.Point(2, 4);
        this.dtp.Name = "dtp";
        this.dtp.Size = new System.Drawing.Size(85, 20);
        this.dtp.TabIndex = 0;
        // 
        // Refresh
        // 
        this.Refresh.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
        this.Refresh.Location = new System.Drawing.Point(89, 3);
        this.Refresh.Name = "Refresh";
        this.Refresh.Size = new System.Drawing.Size(59, 22);
        this.Refresh.TabIndex = 1;
        this.Refresh.Text = "Refresh";
        this.Refresh.UseVisualStyleBackColor = true;
        this.Refresh.Click += new System.EventHandler(this.Refresh_Click);
        // 
        // checkBox1
        // 
        this.checkBox1.AutoSize = true;
        this.checkBox1.Location = new System.Drawing.Point(1, 26);
        this.checkBox1.Name = "checkBox1";
        this.checkBox1.Size = new System.Drawing.Size(70, 17);
        this.checkBox1.TabIndex = 2;
        this.checkBox1.Text = "Select All";
        this.checkBox1.UseVisualStyleBackColor = true;
        this.checkBox1.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
        // 
        // txtBarcode
        // 
        this.txtBarcode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtBarcode.Location = new System.Drawing.Point(210, 4);
        this.txtBarcode.Name = "txtBarcode";
        this.txtBarcode.Size = new System.Drawing.Size(115, 20);
        this.txtBarcode.TabIndex = 3;
        this.txtBarcode.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtBarcode_KeyDown);
        // 
        // groupBox1
        // 
        this.groupBox1.Controls.Add(this.RbtnAll);
        this.groupBox1.Controls.Add(this.RbtnPending);
        this.groupBox1.Location = new System.Drawing.Point(75, 20);
        this.groupBox1.Name = "groupBox1";
        this.groupBox1.Size = new System.Drawing.Size(122, 24);
        this.groupBox1.TabIndex = 5;
        this.groupBox1.TabStop = false;
        // 
        // RbtnAll
        // 
        this.RbtnAll.AutoSize = true;
        this.RbtnAll.Checked = true;
        this.RbtnAll.Location = new System.Drawing.Point(73, 7);
        this.RbtnAll.Name = "RbtnAll";
        this.RbtnAll.Size = new System.Drawing.Size(36, 17);
        this.RbtnAll.TabIndex = 1;
        this.RbtnAll.TabStop = true;
        this.RbtnAll.Text = "All";
        this.RbtnAll.UseVisualStyleBackColor = true;
        // 
        // RbtnPending
        // 
        this.RbtnPending.AutoSize = true;
        this.RbtnPending.Location = new System.Drawing.Point(4, 6);
        this.RbtnPending.Name = "RbtnPending";
        this.RbtnPending.Size = new System.Drawing.Size(64, 17);
        this.RbtnPending.TabIndex = 0;
        this.RbtnPending.Text = "Pending";
        this.RbtnPending.UseVisualStyleBackColor = true;
        // 
        // BarCodeList
        // 
        this.BarCodeList.BackColor = System.Drawing.SystemColors.Control;
        this.BarCodeList.Dock = System.Windows.Forms.DockStyle.Fill;
        this.BarCodeList.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
        this.BarCodeList.FormattingEnabled = true;
        this.BarCodeList.Location = new System.Drawing.Point(0, 0);
        this.BarCodeList.MultiColumn = true;
        this.BarCodeList.Name = "BarCodeList";
        this.BarCodeList.Size = new System.Drawing.Size(473, 169);
        this.BarCodeList.TabIndex = 0;
        // 
        // panel2
        // 
        this.panel2.BackColor = System.Drawing.Color.Transparent;
        this.panel2.BackgroundImage = global::DeviceIntegration.Properties.Resources.bg_gradient;
        this.panel2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
        this.panel2.Controls.Add(this.Title);
        this.panel2.Controls.Add(this.BtnClose);
        this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
        this.panel2.Location = new System.Drawing.Point(0, 0);
        this.panel2.Name = "panel2";
        this.panel2.Size = new System.Drawing.Size(477, 24);
        this.panel2.TabIndex = 0;
        // 
        // Title
        // 
        this.Title.AutoSize = true;
        this.Title.Dock = System.Windows.Forms.DockStyle.Left;
        this.Title.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
        this.Title.Location = new System.Drawing.Point(0, 0);
        this.Title.Name = "Title";
        this.Title.Size = new System.Drawing.Size(0, 17);
        this.Title.TabIndex = 1;
        // 
        // BtnClose
        // 
        this.BtnClose.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("BtnClose.BackgroundImage")));
        this.BtnClose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
        this.BtnClose.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.BtnClose.Dock = System.Windows.Forms.DockStyle.Right;
        this.BtnClose.Location = new System.Drawing.Point(453, 0);
        this.BtnClose.Name = "BtnClose";
        this.BtnClose.Size = new System.Drawing.Size(24, 24);
        this.BtnClose.TabIndex = 0;
        this.toolTip1.SetToolTip(this.BtnClose, "Close");
        this.BtnClose.Click += new System.EventHandler(this.BtnClose_Click);
        // 
        // BatchUpload
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(479, 256);
        this.Controls.Add(this.panel1);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
        this.Name = "BatchUpload";
        this.ShowIcon = false;
        this.ShowInTaskbar = false;
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "BatchUpload";
        this.Load += new System.EventHandler(this.BatchUpload_Load);
        this.panel1.ResumeLayout(false);
        this.panel3.ResumeLayout(false);
        this.splitContainer1.Panel1.ResumeLayout(false);
        this.splitContainer1.Panel1.PerformLayout();
        this.splitContainer1.Panel2.ResumeLayout(false);
        this.splitContainer1.ResumeLayout(false);
        this.groupBox1.ResumeLayout(false);
        this.groupBox1.PerformLayout();
        this.panel2.ResumeLayout(false);
        this.panel2.PerformLayout();
        this.ResumeLayout(false);

    }

    #endregion

    private System.Windows.Forms.Panel panel1;
    private System.Windows.Forms.Panel panel2;
    private System.Windows.Forms.Panel panel3;
    private System.Windows.Forms.Panel BtnClose;
    private System.Windows.Forms.ToolTip toolTip1;
    private System.Windows.Forms.SplitContainer splitContainer1;
    private System.Windows.Forms.DateTimePicker dtp;
    private System.Windows.Forms.Button Refresh;
    private System.Windows.Forms.CheckedListBox BarCodeList;
    private System.Windows.Forms.CheckBox checkBox1;
    private System.Windows.Forms.TextBox txtBarcode;
    private System.Windows.Forms.Button Upload;
    private System.Windows.Forms.Timer timer1;
    private System.Windows.Forms.Label Title;
    private System.Windows.Forms.GroupBox groupBox1;
    private System.Windows.Forms.RadioButton RbtnAll;
    private System.Windows.Forms.RadioButton RbtnPending;
}