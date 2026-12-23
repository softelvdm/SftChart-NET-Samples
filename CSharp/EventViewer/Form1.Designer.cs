namespace EventViewer {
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
            this.checkRefuseHiding = new System.Windows.Forms.CheckBox();
            this.checkKeepNote = new System.Windows.Forms.CheckBox();
            this.checkToolTips = new System.Windows.Forms.CheckBox();
            this.checkPaint = new System.Windows.Forms.CheckBox();
            this.buttonClear = new System.Windows.Forms.Button();
            this.listView1 = new System.Windows.Forms.ListView();
            this.columnEvent = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnValues = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            ((System.ComponentModel.ISupportInitialize)(this.sftChart1)).BeginInit();
            this.SuspendLayout();
            //
            // sftChart1
            //
            this.sftChart1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.sftChart1.Contents = ((Softelvdm.SftChartNET.ContentsClass)(resources.GetObject("sftChart1.Contents")));
            this.sftChart1.Location = new System.Drawing.Point(12, 12);
            this.sftChart1.Name = "sftChart1";
            this.sftChart1.SelectionMode = Softelvdm.SftChartNET.ChartSelectionModeEnum.MultiplePoints;
            this.sftChart1.ShowContextMenu = true;
            this.sftChart1.Size = new System.Drawing.Size(976, 370);
            this.sftChart1.TabIndex = 0;
            this.sftChart1.SelectionChanged += new System.EventHandler(this.sftChart1_SelectionChanged);
            this.sftChart1.FocusedPointChanged += new System.EventHandler(this.sftChart1_FocusedPointChanged);
            this.sftChart1.LegendItemToggling += new Softelvdm.SftChartNET.LegendItemTogglingEventHandler(this.sftChart1_LegendItemToggling);
            this.sftChart1.GetToolTipText += new Softelvdm.SftChartNET.ChartToolTipEventHandler(this.sftChart1_GetToolTipText);
            this.sftChart1.AxisViewChanging += new Softelvdm.SftChartNET.ViewEventHandler(this.sftChart1_AxisViewChanging);
            this.sftChart1.AxisViewChanged += new Softelvdm.SftChartNET.ViewEventHandler(this.sftChart1_AxisViewChanged);
            this.sftChart1.AxisScrollBarClicked += new Softelvdm.SftChartNET.ScrollBarEventHandler(this.sftChart1_AxisScrollBarClicked);
            this.sftChart1.CursorPositionChanging += new Softelvdm.SftChartNET.CursorEventHandler(this.sftChart1_CursorPositionChanging);
            this.sftChart1.CursorPositionChanged += new Softelvdm.SftChartNET.CursorEventHandler(this.sftChart1_CursorPositionChanged);
            this.sftChart1.SelectionRangeChanging += new Softelvdm.SftChartNET.CursorEventHandler(this.sftChart1_SelectionRangeChanging);
            this.sftChart1.SelectionRangeChanged += new Softelvdm.SftChartNET.CursorEventHandler(this.sftChart1_SelectionRangeChanged);
            this.sftChart1.AnnotationSelectionChanged += new Softelvdm.SftChartNET.AnnotationEventHandler(this.sftChart1_AnnotationSelectionChanged);
            this.sftChart1.AnnotationPositionChanging += new Softelvdm.SftChartNET.AnnotationPositionChangingEventHandler(this.sftChart1_AnnotationPositionChanging);
            this.sftChart1.AnnotationPositionChanged += new Softelvdm.SftChartNET.AnnotationEventHandler(this.sftChart1_AnnotationPositionChanged);
            this.sftChart1.AnnotationTextChanged += new Softelvdm.SftChartNET.AnnotationEventHandler(this.sftChart1_AnnotationTextChanged);
            this.sftChart1.Customize += new System.EventHandler(this.sftChart1_Customize);
            this.sftChart1.PrePaint += new Softelvdm.SftChartNET.ChartPaintEventHandler(this.sftChart1_PrePaint);
            this.sftChart1.PostPaint += new Softelvdm.SftChartNET.ChartPaintEventHandler(this.sftChart1_PostPaint);
            this.sftChart1.Enter += new System.EventHandler(this.sftChart1_Enter);
            this.sftChart1.Leave += new System.EventHandler(this.sftChart1_Leave);
            this.sftChart1.MouseClick += new System.Windows.Forms.MouseEventHandler(this.sftChart1_MouseClick);
            //
            // checkRefuseHiding
            //
            this.checkRefuseHiding.AutoSize = true;
            this.checkRefuseHiding.Location = new System.Drawing.Point(12, 393);
            this.checkRefuseHiding.Name = "checkRefuseHiding";
            this.checkRefuseHiding.Size = new System.Drawing.Size(124, 17);
            this.checkRefuseHiding.TabIndex = 1;
            this.checkRefuseHiding.Text = "&Refuse hiding Target";
            this.checkRefuseHiding.UseVisualStyleBackColor = true;
            //
            // checkKeepNote
            //
            this.checkKeepNote.AutoSize = true;
            this.checkKeepNote.Checked = true;
            this.checkKeepNote.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkKeepNote.Location = new System.Drawing.Point(160, 393);
            this.checkKeepNote.Name = "checkKeepNote";
            this.checkKeepNote.Size = new System.Drawing.Size(168, 17);
            this.checkKeepNote.TabIndex = 2;
            this.checkKeepNote.Text = "&Keep the note inside the chart";
            this.checkKeepNote.UseVisualStyleBackColor = true;
            //
            // checkToolTips
            //
            this.checkToolTips.AutoSize = true;
            this.checkToolTips.Location = new System.Drawing.Point(350, 393);
            this.checkToolTips.Name = "checkToolTips";
            this.checkToolTips.Size = new System.Drawing.Size(99, 17);
            this.checkToolTips.TabIndex = 3;
            this.checkToolTips.Text = "Custom &tooltips";
            this.checkToolTips.UseVisualStyleBackColor = true;
            //
            // checkPaint
            //
            this.checkPaint.AutoSize = true;
            this.checkPaint.Location = new System.Drawing.Point(470, 393);
            this.checkPaint.Name = "checkPaint";
            this.checkPaint.Size = new System.Drawing.Size(107, 17);
            this.checkPaint.TabIndex = 4;
            this.checkPaint.Text = "Log &paint events";
            this.checkPaint.UseVisualStyleBackColor = true;
            //
            // buttonClear
            //
            this.buttonClear.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonClear.Location = new System.Drawing.Point(888, 389);
            this.buttonClear.Name = "buttonClear";
            this.buttonClear.Size = new System.Drawing.Size(100, 25);
            this.buttonClear.TabIndex = 5;
            this.buttonClear.Text = "&Clear Events";
            this.buttonClear.UseVisualStyleBackColor = true;
            this.buttonClear.Click += new System.EventHandler(this.buttonClear_Click);
            //
            // listView1
            //
            this.listView1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.listView1.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnEvent,
            this.columnValues});
            this.listView1.FullRowSelect = true;
            this.listView1.HideSelection = false;
            this.listView1.Location = new System.Drawing.Point(12, 424);
            this.listView1.Name = "listView1";
            this.listView1.Size = new System.Drawing.Size(976, 284);
            this.listView1.TabIndex = 6;
            this.listView1.UseCompatibleStateImageBehavior = false;
            this.listView1.View = System.Windows.Forms.View.Details;
            //
            // columnEvent
            //
            this.columnEvent.Text = "Event";
            this.columnEvent.Width = 220;
            //
            // columnValues
            //
            this.columnValues.Text = "Event Data";
            this.columnValues.Width = 730;
            //
            // Form1
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 720);
            this.Controls.Add(this.sftChart1);
            this.Controls.Add(this.checkRefuseHiding);
            this.Controls.Add(this.checkKeepNote);
            this.Controls.Add(this.checkToolTips);
            this.Controls.Add(this.checkPaint);
            this.Controls.Add(this.buttonClear);
            this.Controls.Add(this.listView1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.Text = "SftChart/NET 3.0 - Event Viewer";
            ((System.ComponentModel.ISupportInitialize)(this.sftChart1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Softelvdm.SftChartNET.SftChart sftChart1;
        private System.Windows.Forms.CheckBox checkRefuseHiding;
        private System.Windows.Forms.CheckBox checkKeepNote;
        private System.Windows.Forms.CheckBox checkToolTips;
        private System.Windows.Forms.CheckBox checkPaint;
        private System.Windows.Forms.Button buttonClear;
        private System.Windows.Forms.ListView listView1;
        private System.Windows.Forms.ColumnHeader columnEvent;
        private System.Windows.Forms.ColumnHeader columnValues;
    }
}
