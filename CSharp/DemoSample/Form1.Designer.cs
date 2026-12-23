namespace DemoSample {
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.sftChart1 = new Softelvdm.SftChartNET.SftChart();
            this.groupOptions = new System.Windows.Forms.GroupBox();
            this.labelType = new System.Windows.Forms.Label();
            this.comboType = new System.Windows.Forms.ComboBox();
            this.labelDescription = new System.Windows.Forms.Label();
            this.labelPalette = new System.Windows.Forms.Label();
            this.comboPalette = new System.Windows.Forms.ComboBox();
            this.labelDarkMode = new System.Windows.Forms.Label();
            this.comboDarkMode = new System.Windows.Forms.ComboBox();
            this.labelHighContrast = new System.Windows.Forms.Label();
            this.comboHighContrast = new System.Windows.Forms.ComboBox();
            this.check3D = new System.Windows.Forms.CheckBox();
            this.checkLabels = new System.Windows.Forms.CheckBox();
            this.checkMarkers = new System.Windows.Forms.CheckBox();
            this.checkLegend = new System.Windows.Forms.CheckBox();
            this.checkToolTips = new System.Windows.Forms.CheckBox();
            this.checkZoom = new System.Windows.Forms.CheckBox();
            this.checkCrosshair = new System.Windows.Forms.CheckBox();
            this.checkAnimation = new System.Windows.Forms.CheckBox();
            this.buttonPreview = new System.Windows.Forms.Button();
            this.buttonSave = new System.Windows.Forms.Button();
            this.buttonCopy = new System.Windows.Forms.Button();
            this.buttonTable = new System.Windows.Forms.Button();
            this.labelHelp = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.sftChart1)).BeginInit();
            this.groupOptions.SuspendLayout();
            this.SuspendLayout();
            //
            // sftChart1
            //
            this.sftChart1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.sftChart1.Contents = ((Softelvdm.SftChartNET.ContentsClass)(resources.GetObject("sftChart1.Contents")));
            this.sftChart1.Location = new System.Drawing.Point(12, 12);
            this.sftChart1.Name = "sftChart1";
            this.sftChart1.ShowContextMenu = true;
            this.sftChart1.Size = new System.Drawing.Size(720, 616);
            this.sftChart1.TabIndex = 0;
            //
            // groupOptions
            //
            this.groupOptions.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupOptions.Controls.Add(this.labelType);
            this.groupOptions.Controls.Add(this.comboType);
            this.groupOptions.Controls.Add(this.labelDescription);
            this.groupOptions.Controls.Add(this.labelPalette);
            this.groupOptions.Controls.Add(this.comboPalette);
            this.groupOptions.Controls.Add(this.labelDarkMode);
            this.groupOptions.Controls.Add(this.comboDarkMode);
            this.groupOptions.Controls.Add(this.labelHighContrast);
            this.groupOptions.Controls.Add(this.comboHighContrast);
            this.groupOptions.Controls.Add(this.check3D);
            this.groupOptions.Controls.Add(this.checkLabels);
            this.groupOptions.Controls.Add(this.checkMarkers);
            this.groupOptions.Controls.Add(this.checkLegend);
            this.groupOptions.Controls.Add(this.checkToolTips);
            this.groupOptions.Controls.Add(this.checkZoom);
            this.groupOptions.Controls.Add(this.checkCrosshair);
            this.groupOptions.Controls.Add(this.checkAnimation);
            this.groupOptions.Controls.Add(this.buttonPreview);
            this.groupOptions.Controls.Add(this.buttonSave);
            this.groupOptions.Controls.Add(this.buttonCopy);
            this.groupOptions.Controls.Add(this.buttonTable);
            this.groupOptions.Controls.Add(this.labelHelp);
            this.groupOptions.Location = new System.Drawing.Point(744, 6);
            this.groupOptions.Name = "groupOptions";
            this.groupOptions.Size = new System.Drawing.Size(244, 622);
            this.groupOptions.TabIndex = 1;
            this.groupOptions.TabStop = false;
            this.groupOptions.Text = "Options";
            //
            // labelType
            //
            this.labelType.AutoSize = true;
            this.labelType.Location = new System.Drawing.Point(8, 22);
            this.labelType.Name = "labelType";
            this.labelType.Size = new System.Drawing.Size(58, 13);
            this.labelType.TabIndex = 0;
            this.labelType.Text = "Chart &type:";
            //
            // comboType
            //
            this.comboType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboType.FormattingEnabled = true;
            this.comboType.Location = new System.Drawing.Point(8, 38);
            this.comboType.MaxDropDownItems = 20;
            this.comboType.Name = "comboType";
            this.comboType.Size = new System.Drawing.Size(228, 21);
            this.comboType.TabIndex = 1;
            this.comboType.SelectedIndexChanged += new System.EventHandler(this.comboType_SelectedIndexChanged);
            //
            // labelDescription
            //
            this.labelDescription.Location = new System.Drawing.Point(8, 64);
            this.labelDescription.Name = "labelDescription";
            this.labelDescription.Size = new System.Drawing.Size(228, 40);
            this.labelDescription.TabIndex = 2;
            //
            // labelPalette
            //
            this.labelPalette.AutoSize = true;
            this.labelPalette.Location = new System.Drawing.Point(8, 112);
            this.labelPalette.Name = "labelPalette";
            this.labelPalette.Size = new System.Drawing.Size(43, 13);
            this.labelPalette.TabIndex = 3;
            this.labelPalette.Text = "&Palette:";
            //
            // comboPalette
            //
            this.comboPalette.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboPalette.FormattingEnabled = true;
            this.comboPalette.Location = new System.Drawing.Point(96, 109);
            this.comboPalette.MaxDropDownItems = 20;
            this.comboPalette.Name = "comboPalette";
            this.comboPalette.Size = new System.Drawing.Size(140, 21);
            this.comboPalette.TabIndex = 4;
            this.comboPalette.SelectedIndexChanged += new System.EventHandler(this.comboPalette_SelectedIndexChanged);
            //
            // labelDarkMode
            //
            this.labelDarkMode.AutoSize = true;
            this.labelDarkMode.Location = new System.Drawing.Point(8, 139);
            this.labelDarkMode.Name = "labelDarkMode";
            this.labelDarkMode.Size = new System.Drawing.Size(61, 13);
            this.labelDarkMode.TabIndex = 5;
            this.labelDarkMode.Text = "&Dark mode:";
            //
            // comboDarkMode
            //
            this.comboDarkMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboDarkMode.FormattingEnabled = true;
            this.comboDarkMode.Location = new System.Drawing.Point(96, 136);
            this.comboDarkMode.Name = "comboDarkMode";
            this.comboDarkMode.Size = new System.Drawing.Size(140, 21);
            this.comboDarkMode.TabIndex = 6;
            this.comboDarkMode.SelectedIndexChanged += new System.EventHandler(this.comboDarkMode_SelectedIndexChanged);
            //
            // labelHighContrast
            //
            this.labelHighContrast.AutoSize = true;
            this.labelHighContrast.Location = new System.Drawing.Point(8, 166);
            this.labelHighContrast.Name = "labelHighContrast";
            this.labelHighContrast.Size = new System.Drawing.Size(73, 13);
            this.labelHighContrast.TabIndex = 7;
            this.labelHighContrast.Text = "&High contrast:";
            //
            // comboHighContrast
            //
            this.comboHighContrast.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboHighContrast.FormattingEnabled = true;
            this.comboHighContrast.Location = new System.Drawing.Point(96, 163);
            this.comboHighContrast.Name = "comboHighContrast";
            this.comboHighContrast.Size = new System.Drawing.Size(140, 21);
            this.comboHighContrast.TabIndex = 8;
            this.comboHighContrast.SelectedIndexChanged += new System.EventHandler(this.comboHighContrast_SelectedIndexChanged);
            //
            // check3D
            //
            this.check3D.AutoSize = true;
            this.check3D.Location = new System.Drawing.Point(8, 196);
            this.check3D.Name = "check3D";
            this.check3D.Size = new System.Drawing.Size(40, 17);
            this.check3D.TabIndex = 9;
            this.check3D.Text = "&3D";
            this.check3D.UseVisualStyleBackColor = true;
            this.check3D.CheckedChanged += new System.EventHandler(this.option_CheckedChanged);
            //
            // checkLabels
            //
            this.checkLabels.AutoSize = true;
            this.checkLabels.Location = new System.Drawing.Point(8, 219);
            this.checkLabels.Name = "checkLabels";
            this.checkLabels.Size = new System.Drawing.Size(81, 17);
            this.checkLabels.TabIndex = 10;
            this.checkLabels.Text = "Point &labels";
            this.checkLabels.UseVisualStyleBackColor = true;
            this.checkLabels.CheckedChanged += new System.EventHandler(this.option_CheckedChanged);
            //
            // checkMarkers
            //
            this.checkMarkers.AutoSize = true;
            this.checkMarkers.Location = new System.Drawing.Point(8, 242);
            this.checkMarkers.Name = "checkMarkers";
            this.checkMarkers.Size = new System.Drawing.Size(64, 17);
            this.checkMarkers.TabIndex = 11;
            this.checkMarkers.Text = "&Markers";
            this.checkMarkers.UseVisualStyleBackColor = true;
            this.checkMarkers.CheckedChanged += new System.EventHandler(this.option_CheckedChanged);
            //
            // checkLegend
            //
            this.checkLegend.AutoSize = true;
            this.checkLegend.Checked = true;
            this.checkLegend.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkLegend.Location = new System.Drawing.Point(8, 265);
            this.checkLegend.Name = "checkLegend";
            this.checkLegend.Size = new System.Drawing.Size(62, 17);
            this.checkLegend.TabIndex = 12;
            this.checkLegend.Text = "Le&gend";
            this.checkLegend.UseVisualStyleBackColor = true;
            this.checkLegend.CheckedChanged += new System.EventHandler(this.option_CheckedChanged);
            //
            // checkToolTips
            //
            this.checkToolTips.AutoSize = true;
            this.checkToolTips.Checked = true;
            this.checkToolTips.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkToolTips.Location = new System.Drawing.Point(8, 288);
            this.checkToolTips.Name = "checkToolTips";
            this.checkToolTips.Size = new System.Drawing.Size(64, 17);
            this.checkToolTips.TabIndex = 13;
            this.checkToolTips.Text = "Tooltip&s";
            this.checkToolTips.UseVisualStyleBackColor = true;
            this.checkToolTips.CheckedChanged += new System.EventHandler(this.option_CheckedChanged);
            //
            // checkZoom
            //
            this.checkZoom.AutoSize = true;
            this.checkZoom.Checked = true;
            this.checkZoom.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkZoom.Location = new System.Drawing.Point(8, 311);
            this.checkZoom.Name = "checkZoom";
            this.checkZoom.Size = new System.Drawing.Size(53, 17);
            this.checkZoom.TabIndex = 14;
            this.checkZoom.Text = "&Zoom";
            this.checkZoom.UseVisualStyleBackColor = true;
            this.checkZoom.CheckedChanged += new System.EventHandler(this.option_CheckedChanged);
            //
            // checkCrosshair
            //
            this.checkCrosshair.AutoSize = true;
            this.checkCrosshair.Location = new System.Drawing.Point(8, 334);
            this.checkCrosshair.Name = "checkCrosshair";
            this.checkCrosshair.Size = new System.Drawing.Size(70, 17);
            this.checkCrosshair.TabIndex = 15;
            this.checkCrosshair.Text = "&Crosshair";
            this.checkCrosshair.UseVisualStyleBackColor = true;
            this.checkCrosshair.CheckedChanged += new System.EventHandler(this.option_CheckedChanged);
            //
            // checkAnimation
            //
            this.checkAnimation.AutoSize = true;
            this.checkAnimation.Location = new System.Drawing.Point(8, 357);
            this.checkAnimation.Name = "checkAnimation";
            this.checkAnimation.Size = new System.Drawing.Size(72, 17);
            this.checkAnimation.TabIndex = 16;
            this.checkAnimation.Text = "&Animation";
            this.checkAnimation.UseVisualStyleBackColor = true;
            this.checkAnimation.CheckedChanged += new System.EventHandler(this.option_CheckedChanged);
            //
            // buttonPreview
            //
            this.buttonPreview.Location = new System.Drawing.Point(8, 392);
            this.buttonPreview.Name = "buttonPreview";
            this.buttonPreview.Size = new System.Drawing.Size(110, 25);
            this.buttonPreview.TabIndex = 17;
            this.buttonPreview.Text = "Print P&review...";
            this.buttonPreview.UseVisualStyleBackColor = true;
            this.buttonPreview.Click += new System.EventHandler(this.buttonPreview_Click);
            //
            // buttonSave
            //
            this.buttonSave.Location = new System.Drawing.Point(126, 392);
            this.buttonSave.Name = "buttonSave";
            this.buttonSave.Size = new System.Drawing.Size(110, 25);
            this.buttonSave.TabIndex = 18;
            this.buttonSave.Text = "Sa&ve Image...";
            this.buttonSave.UseVisualStyleBackColor = true;
            this.buttonSave.Click += new System.EventHandler(this.buttonSave_Click);
            //
            // buttonCopy
            //
            this.buttonCopy.Location = new System.Drawing.Point(8, 423);
            this.buttonCopy.Name = "buttonCopy";
            this.buttonCopy.Size = new System.Drawing.Size(110, 25);
            this.buttonCopy.TabIndex = 19;
            this.buttonCopy.Text = "Cop&y";
            this.buttonCopy.UseVisualStyleBackColor = true;
            this.buttonCopy.Click += new System.EventHandler(this.buttonCopy_Click);
            //
            // buttonTable
            //
            this.buttonTable.Location = new System.Drawing.Point(126, 423);
            this.buttonTable.Name = "buttonTable";
            this.buttonTable.Size = new System.Drawing.Size(110, 25);
            this.buttonTable.TabIndex = 20;
            this.buttonTable.Text = "Data Ta&ble...";
            this.buttonTable.UseVisualStyleBackColor = true;
            this.buttonTable.Click += new System.EventHandler(this.buttonTable_Click);
            //
            // labelHelp
            //
            this.labelHelp.Location = new System.Drawing.Point(8, 460);
            this.labelHelp.Name = "labelHelp";
            this.labelHelp.Size = new System.Drawing.Size(228, 150);
            this.labelHelp.TabIndex = 21;
            this.labelHelp.Text = "Click a legend item to hide or show its series, and a point to select it. With Zoom checked, " +
    "the mouse wheel zooms the X axis, Ctrl with the wheel the Y axis, and dragging scrolls a zoomed chart. " +
    "Tab into the chart to walk its points with the arrow keys. Right-click the chart for its menu.";
            //
            // Form1
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 640);
            this.Controls.Add(this.sftChart1);
            this.Controls.Add(this.groupOptions);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(640, 560);
            this.Name = "Form1";
            this.Text = "SftChart/NET 3.0 - Demo Sample";
            this.DpiChanged += new System.Windows.Forms.DpiChangedEventHandler(this.Form1_DpiChanged);
            ((System.ComponentModel.ISupportInitialize)(this.sftChart1)).EndInit();
            this.groupOptions.ResumeLayout(false);
            this.groupOptions.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Softelvdm.SftChartNET.SftChart sftChart1;
        private System.Windows.Forms.GroupBox groupOptions;
        private System.Windows.Forms.Label labelType;
        private System.Windows.Forms.ComboBox comboType;
        private System.Windows.Forms.Label labelDescription;
        private System.Windows.Forms.Label labelPalette;
        private System.Windows.Forms.ComboBox comboPalette;
        private System.Windows.Forms.Label labelDarkMode;
        private System.Windows.Forms.ComboBox comboDarkMode;
        private System.Windows.Forms.Label labelHighContrast;
        private System.Windows.Forms.ComboBox comboHighContrast;
        private System.Windows.Forms.CheckBox check3D;
        private System.Windows.Forms.CheckBox checkLabels;
        private System.Windows.Forms.CheckBox checkMarkers;
        private System.Windows.Forms.CheckBox checkLegend;
        private System.Windows.Forms.CheckBox checkToolTips;
        private System.Windows.Forms.CheckBox checkZoom;
        private System.Windows.Forms.CheckBox checkCrosshair;
        private System.Windows.Forms.CheckBox checkAnimation;
        private System.Windows.Forms.Button buttonPreview;
        private System.Windows.Forms.Button buttonSave;
        private System.Windows.Forms.Button buttonCopy;
        private System.Windows.Forms.Button buttonTable;
        private System.Windows.Forms.Label labelHelp;
    }
}
