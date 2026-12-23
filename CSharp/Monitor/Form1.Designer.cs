namespace Monitor {
    partial class Form1 {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.buttonPause = new System.Windows.Forms.Button();
            this.labelWindow = new System.Windows.Forms.Label();
            this.comboWindow = new System.Windows.Forms.ComboBox();
            this.labelRate = new System.Windows.Forms.Label();
            this.comboRate = new System.Windows.Forms.ComboBox();
            this.labelHistory = new System.Windows.Forms.Label();
            this.comboHistory = new System.Windows.Forms.ComboBox();
            this.checkAnnounce = new System.Windows.Forms.CheckBox();
            this.labelCount = new System.Windows.Forms.Label();
            this.sftChart1 = new Softelvdm.SftChartNET.SftChart();
            this.labelValues = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.sftChart1)).BeginInit();
            this.SuspendLayout();
            //
            // buttonPause
            //
            this.buttonPause.Location = new System.Drawing.Point(12, 10);
            this.buttonPause.Name = "buttonPause";
            this.buttonPause.Size = new System.Drawing.Size(90, 25);
            this.buttonPause.TabIndex = 0;
            this.buttonPause.Text = "&Pause";
            this.buttonPause.UseVisualStyleBackColor = true;
            this.buttonPause.Click += new System.EventHandler(this.buttonPause_Click);
            //
            // labelWindow
            //
            this.labelWindow.AutoSize = true;
            this.labelWindow.Location = new System.Drawing.Point(118, 16);
            this.labelWindow.Name = "labelWindow";
            this.labelWindow.Size = new System.Drawing.Size(49, 13);
            this.labelWindow.TabIndex = 1;
            this.labelWindow.Text = "&Window:";
            //
            // comboWindow
            //
            this.comboWindow.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboWindow.FormattingEnabled = true;
            this.comboWindow.Items.AddRange(new object[] {
            "10 seconds",
            "30 seconds",
            "1 minute",
            "5 minutes",
            "Everything"});
            this.comboWindow.Location = new System.Drawing.Point(172, 12);
            this.comboWindow.Name = "comboWindow";
            this.comboWindow.Size = new System.Drawing.Size(110, 21);
            this.comboWindow.TabIndex = 2;
            this.comboWindow.SelectedIndexChanged += new System.EventHandler(this.comboWindow_SelectedIndexChanged);
            //
            // labelRate
            //
            this.labelRate.AutoSize = true;
            this.labelRate.Location = new System.Drawing.Point(298, 16);
            this.labelRate.Name = "labelRate";
            this.labelRate.Size = new System.Drawing.Size(33, 13);
            this.labelRate.TabIndex = 3;
            this.labelRate.Text = "&Rate:";
            //
            // comboRate
            //
            this.comboRate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboRate.FormattingEnabled = true;
            this.comboRate.Items.AddRange(new object[] {
            "10 per second",
            "100 per second",
            "1,000 per second"});
            this.comboRate.Location = new System.Drawing.Point(336, 12);
            this.comboRate.Name = "comboRate";
            this.comboRate.Size = new System.Drawing.Size(120, 21);
            this.comboRate.TabIndex = 4;
            this.comboRate.SelectedIndexChanged += new System.EventHandler(this.comboRate_SelectedIndexChanged);
            //
            // labelHistory
            //
            this.labelHistory.AutoSize = true;
            this.labelHistory.Location = new System.Drawing.Point(472, 16);
            this.labelHistory.Name = "labelHistory";
            this.labelHistory.Size = new System.Drawing.Size(42, 13);
            this.labelHistory.TabIndex = 5;
            this.labelHistory.Text = "&History:";
            //
            // comboHistory
            //
            this.comboHistory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboHistory.FormattingEnabled = true;
            this.comboHistory.Items.AddRange(new object[] {
            "10,000 values",
            "100,000 values",
            "1,000,000 values"});
            this.comboHistory.Location = new System.Drawing.Point(520, 12);
            this.comboHistory.Name = "comboHistory";
            this.comboHistory.Size = new System.Drawing.Size(120, 21);
            this.comboHistory.TabIndex = 6;
            this.comboHistory.SelectedIndexChanged += new System.EventHandler(this.comboHistory_SelectedIndexChanged);
            //
            // checkAnnounce
            //
            this.checkAnnounce.AutoSize = true;
            this.checkAnnounce.Location = new System.Drawing.Point(658, 14);
            this.checkAnnounce.Name = "checkAnnounce";
            this.checkAnnounce.Size = new System.Drawing.Size(105, 17);
            this.checkAnnounce.TabIndex = 7;
            this.checkAnnounce.Text = "&Announce values";
            this.checkAnnounce.UseVisualStyleBackColor = true;
            this.checkAnnounce.CheckedChanged += new System.EventHandler(this.checkAnnounce_CheckedChanged);
            //
            // labelCount
            //
            this.labelCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelCount.Location = new System.Drawing.Point(788, 16);
            this.labelCount.Name = "labelCount";
            this.labelCount.Size = new System.Drawing.Size(200, 13);
            this.labelCount.TabIndex = 8;
            this.labelCount.TextAlign = System.Drawing.ContentAlignment.TopRight;
            //
            // sftChart1
            //
            this.sftChart1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.sftChart1.Contents = ((Softelvdm.SftChartNET.ContentsClass)(resources.GetObject("sftChart1.Contents")));
            this.sftChart1.Location = new System.Drawing.Point(12, 44);
            this.sftChart1.Name = "sftChart1";
            this.sftChart1.ShowContextMenu = true;
            this.sftChart1.Size = new System.Drawing.Size(976, 552);
            this.sftChart1.TabIndex = 9;
            this.sftChart1.AxisViewChanging += new Softelvdm.SftChartNET.ViewEventHandler(this.sftChart1_AxisViewChanging);
            //
            // labelValues
            //
            this.labelValues.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.labelValues.Location = new System.Drawing.Point(12, 606);
            this.labelValues.Name = "labelValues";
            this.labelValues.Size = new System.Drawing.Size(976, 24);
            this.labelValues.TabIndex = 10;
            //
            // timer1
            //
            this.timer1.Interval = 40;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            //
            // Form1
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 640);
            this.Controls.Add(this.buttonPause);
            this.Controls.Add(this.labelWindow);
            this.Controls.Add(this.comboWindow);
            this.Controls.Add(this.labelRate);
            this.Controls.Add(this.comboRate);
            this.Controls.Add(this.labelHistory);
            this.Controls.Add(this.comboHistory);
            this.Controls.Add(this.checkAnnounce);
            this.Controls.Add(this.labelCount);
            this.Controls.Add(this.sftChart1);
            this.Controls.Add(this.labelValues);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(800, 400);
            this.Name = "Form1";
            this.Text = "SftChart/NET 3.0 - Monitor";
            ((System.ComponentModel.ISupportInitialize)(this.sftChart1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button buttonPause;
        private System.Windows.Forms.Label labelWindow;
        private System.Windows.Forms.ComboBox comboWindow;
        private System.Windows.Forms.Label labelRate;
        private System.Windows.Forms.ComboBox comboRate;
        private System.Windows.Forms.Label labelHistory;
        private System.Windows.Forms.ComboBox comboHistory;
        private System.Windows.Forms.CheckBox checkAnnounce;
        private System.Windows.Forms.Label labelCount;
        private Softelvdm.SftChartNET.SftChart sftChart1;
        private System.Windows.Forms.Label labelValues;
        private System.Windows.Forms.Timer timer1;
    }
}
