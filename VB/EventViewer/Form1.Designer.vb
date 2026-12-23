<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then
            components.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Me.SftChart1 = New Softelvdm.SftChartNET.SftChart()
        Me.CheckRefuseHiding = New System.Windows.Forms.CheckBox()
        Me.CheckKeepNote = New System.Windows.Forms.CheckBox()
        Me.CheckToolTips = New System.Windows.Forms.CheckBox()
        Me.CheckPaint = New System.Windows.Forms.CheckBox()
        Me.ButtonClear = New System.Windows.Forms.Button()
        Me.ListView1 = New System.Windows.Forms.ListView()
        Me.ColumnEvent = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ColumnValues = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        CType(Me.SftChart1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'SftChart1
        '
        Me.SftChart1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.SftChart1.Contents = CType(resources.GetObject("SftChart1.Contents"), Softelvdm.SftChartNET.ContentsClass)
        Me.SftChart1.Location = New System.Drawing.Point(12, 12)
        Me.SftChart1.Name = "SftChart1"
        Me.SftChart1.SelectionMode = Softelvdm.SftChartNET.ChartSelectionModeEnum.MultiplePoints
        Me.SftChart1.ShowContextMenu = True
        Me.SftChart1.Size = New System.Drawing.Size(976, 370)
        Me.SftChart1.TabIndex = 0
        '
        'CheckRefuseHiding
        '
        Me.CheckRefuseHiding.AutoSize = True
        Me.CheckRefuseHiding.Location = New System.Drawing.Point(12, 393)
        Me.CheckRefuseHiding.Name = "CheckRefuseHiding"
        Me.CheckRefuseHiding.Size = New System.Drawing.Size(124, 17)
        Me.CheckRefuseHiding.TabIndex = 1
        Me.CheckRefuseHiding.Text = "&Refuse hiding Target"
        Me.CheckRefuseHiding.UseVisualStyleBackColor = True
        '
        'CheckKeepNote
        '
        Me.CheckKeepNote.AutoSize = True
        Me.CheckKeepNote.Checked = True
        Me.CheckKeepNote.CheckState = System.Windows.Forms.CheckState.Checked
        Me.CheckKeepNote.Location = New System.Drawing.Point(160, 393)
        Me.CheckKeepNote.Name = "CheckKeepNote"
        Me.CheckKeepNote.Size = New System.Drawing.Size(168, 17)
        Me.CheckKeepNote.TabIndex = 2
        Me.CheckKeepNote.Text = "&Keep the note inside the chart"
        Me.CheckKeepNote.UseVisualStyleBackColor = True
        '
        'CheckToolTips
        '
        Me.CheckToolTips.AutoSize = True
        Me.CheckToolTips.Location = New System.Drawing.Point(350, 393)
        Me.CheckToolTips.Name = "CheckToolTips"
        Me.CheckToolTips.Size = New System.Drawing.Size(99, 17)
        Me.CheckToolTips.TabIndex = 3
        Me.CheckToolTips.Text = "Custom &tooltips"
        Me.CheckToolTips.UseVisualStyleBackColor = True
        '
        'CheckPaint
        '
        Me.CheckPaint.AutoSize = True
        Me.CheckPaint.Location = New System.Drawing.Point(470, 393)
        Me.CheckPaint.Name = "CheckPaint"
        Me.CheckPaint.Size = New System.Drawing.Size(107, 17)
        Me.CheckPaint.TabIndex = 4
        Me.CheckPaint.Text = "Log &paint events"
        Me.CheckPaint.UseVisualStyleBackColor = True
        '
        'ButtonClear
        '
        Me.ButtonClear.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ButtonClear.Location = New System.Drawing.Point(888, 389)
        Me.ButtonClear.Name = "ButtonClear"
        Me.ButtonClear.Size = New System.Drawing.Size(100, 25)
        Me.ButtonClear.TabIndex = 5
        Me.ButtonClear.Text = "&Clear Events"
        Me.ButtonClear.UseVisualStyleBackColor = True
        '
        'ListView1
        '
        Me.ListView1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ListView1.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.ColumnEvent, Me.ColumnValues})
        Me.ListView1.FullRowSelect = True
        Me.ListView1.HideSelection = False
        Me.ListView1.Location = New System.Drawing.Point(12, 424)
        Me.ListView1.Name = "ListView1"
        Me.ListView1.Size = New System.Drawing.Size(976, 284)
        Me.ListView1.TabIndex = 6
        Me.ListView1.UseCompatibleStateImageBehavior = False
        Me.ListView1.View = System.Windows.Forms.View.Details
        '
        'ColumnEvent
        '
        Me.ColumnEvent.Text = "Event"
        Me.ColumnEvent.Width = 220
        '
        'ColumnValues
        '
        Me.ColumnValues.Text = "Event Data"
        Me.ColumnValues.Width = 730
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1000, 720)
        Me.Controls.Add(Me.SftChart1)
        Me.Controls.Add(Me.CheckRefuseHiding)
        Me.Controls.Add(Me.CheckKeepNote)
        Me.Controls.Add(Me.CheckToolTips)
        Me.Controls.Add(Me.CheckPaint)
        Me.Controls.Add(Me.ButtonClear)
        Me.Controls.Add(Me.ListView1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "Form1"
        Me.Text = "SftChart/NET 3.0 - Event Viewer"
        CType(Me.SftChart1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents SftChart1 As Softelvdm.SftChartNET.SftChart
    Friend WithEvents CheckRefuseHiding As System.Windows.Forms.CheckBox
    Friend WithEvents CheckKeepNote As System.Windows.Forms.CheckBox
    Friend WithEvents CheckToolTips As System.Windows.Forms.CheckBox
    Friend WithEvents CheckPaint As System.Windows.Forms.CheckBox
    Friend WithEvents ButtonClear As System.Windows.Forms.Button
    Friend WithEvents ListView1 As System.Windows.Forms.ListView
    Friend WithEvents ColumnEvent As System.Windows.Forms.ColumnHeader
    Friend WithEvents ColumnValues As System.Windows.Forms.ColumnHeader

End Class
