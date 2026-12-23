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
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Me.ButtonPause = New System.Windows.Forms.Button()
        Me.LabelWindow = New System.Windows.Forms.Label()
        Me.ComboWindow = New System.Windows.Forms.ComboBox()
        Me.LabelRate = New System.Windows.Forms.Label()
        Me.ComboRate = New System.Windows.Forms.ComboBox()
        Me.LabelHistory = New System.Windows.Forms.Label()
        Me.ComboHistory = New System.Windows.Forms.ComboBox()
        Me.CheckAnnounce = New System.Windows.Forms.CheckBox()
        Me.LabelCount = New System.Windows.Forms.Label()
        Me.SftChart1 = New Softelvdm.SftChartNET.SftChart()
        Me.LabelValues = New System.Windows.Forms.Label()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        CType(Me.SftChart1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'ButtonPause
        '
        Me.ButtonPause.Location = New System.Drawing.Point(12, 10)
        Me.ButtonPause.Name = "ButtonPause"
        Me.ButtonPause.Size = New System.Drawing.Size(90, 25)
        Me.ButtonPause.TabIndex = 0
        Me.ButtonPause.Text = "&Pause"
        Me.ButtonPause.UseVisualStyleBackColor = True
        '
        'LabelWindow
        '
        Me.LabelWindow.AutoSize = True
        Me.LabelWindow.Location = New System.Drawing.Point(118, 16)
        Me.LabelWindow.Name = "LabelWindow"
        Me.LabelWindow.Size = New System.Drawing.Size(49, 13)
        Me.LabelWindow.TabIndex = 1
        Me.LabelWindow.Text = "&Window:"
        '
        'ComboWindow
        '
        Me.ComboWindow.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboWindow.FormattingEnabled = True
        Me.ComboWindow.Items.AddRange(New Object() {"10 seconds", "30 seconds", "1 minute", "5 minutes", "Everything"})
        Me.ComboWindow.Location = New System.Drawing.Point(172, 12)
        Me.ComboWindow.Name = "ComboWindow"
        Me.ComboWindow.Size = New System.Drawing.Size(110, 21)
        Me.ComboWindow.TabIndex = 2
        '
        'LabelRate
        '
        Me.LabelRate.AutoSize = True
        Me.LabelRate.Location = New System.Drawing.Point(298, 16)
        Me.LabelRate.Name = "LabelRate"
        Me.LabelRate.Size = New System.Drawing.Size(33, 13)
        Me.LabelRate.TabIndex = 3
        Me.LabelRate.Text = "&Rate:"
        '
        'ComboRate
        '
        Me.ComboRate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboRate.FormattingEnabled = True
        Me.ComboRate.Items.AddRange(New Object() {"10 per second", "100 per second", "1,000 per second"})
        Me.ComboRate.Location = New System.Drawing.Point(336, 12)
        Me.ComboRate.Name = "ComboRate"
        Me.ComboRate.Size = New System.Drawing.Size(120, 21)
        Me.ComboRate.TabIndex = 4
        '
        'LabelHistory
        '
        Me.LabelHistory.AutoSize = True
        Me.LabelHistory.Location = New System.Drawing.Point(472, 16)
        Me.LabelHistory.Name = "LabelHistory"
        Me.LabelHistory.Size = New System.Drawing.Size(42, 13)
        Me.LabelHistory.TabIndex = 5
        Me.LabelHistory.Text = "&History:"
        '
        'ComboHistory
        '
        Me.ComboHistory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboHistory.FormattingEnabled = True
        Me.ComboHistory.Items.AddRange(New Object() {"10,000 values", "100,000 values", "1,000,000 values"})
        Me.ComboHistory.Location = New System.Drawing.Point(520, 12)
        Me.ComboHistory.Name = "ComboHistory"
        Me.ComboHistory.Size = New System.Drawing.Size(120, 21)
        Me.ComboHistory.TabIndex = 6
        '
        'CheckAnnounce
        '
        Me.CheckAnnounce.AutoSize = True
        Me.CheckAnnounce.Location = New System.Drawing.Point(658, 14)
        Me.CheckAnnounce.Name = "CheckAnnounce"
        Me.CheckAnnounce.Size = New System.Drawing.Size(105, 17)
        Me.CheckAnnounce.TabIndex = 7
        Me.CheckAnnounce.Text = "&Announce values"
        Me.CheckAnnounce.UseVisualStyleBackColor = True
        '
        'LabelCount
        '
        Me.LabelCount.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.LabelCount.Location = New System.Drawing.Point(788, 16)
        Me.LabelCount.Name = "LabelCount"
        Me.LabelCount.Size = New System.Drawing.Size(200, 13)
        Me.LabelCount.TabIndex = 8
        Me.LabelCount.TextAlign = System.Drawing.ContentAlignment.TopRight
        '
        'SftChart1
        '
        Me.SftChart1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.SftChart1.Contents = CType(resources.GetObject("SftChart1.Contents"), Softelvdm.SftChartNET.ContentsClass)
        Me.SftChart1.Location = New System.Drawing.Point(12, 44)
        Me.SftChart1.Name = "SftChart1"
        Me.SftChart1.ShowContextMenu = True
        Me.SftChart1.Size = New System.Drawing.Size(976, 552)
        Me.SftChart1.TabIndex = 9
        '
        'LabelValues
        '
        Me.LabelValues.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.LabelValues.Location = New System.Drawing.Point(12, 606)
        Me.LabelValues.Name = "LabelValues"
        Me.LabelValues.Size = New System.Drawing.Size(976, 24)
        Me.LabelValues.TabIndex = 10
        '
        'Timer1
        '
        Me.Timer1.Interval = 40
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1000, 640)
        Me.Controls.Add(Me.ButtonPause)
        Me.Controls.Add(Me.LabelWindow)
        Me.Controls.Add(Me.ComboWindow)
        Me.Controls.Add(Me.LabelRate)
        Me.Controls.Add(Me.ComboRate)
        Me.Controls.Add(Me.LabelHistory)
        Me.Controls.Add(Me.ComboHistory)
        Me.Controls.Add(Me.CheckAnnounce)
        Me.Controls.Add(Me.LabelCount)
        Me.Controls.Add(Me.SftChart1)
        Me.Controls.Add(Me.LabelValues)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MinimumSize = New System.Drawing.Size(800, 400)
        Me.Name = "Form1"
        Me.Text = "SftChart/NET 3.0 - Monitor"
        CType(Me.SftChart1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents ButtonPause As System.Windows.Forms.Button
    Friend WithEvents LabelWindow As System.Windows.Forms.Label
    Friend WithEvents ComboWindow As System.Windows.Forms.ComboBox
    Friend WithEvents LabelRate As System.Windows.Forms.Label
    Friend WithEvents ComboRate As System.Windows.Forms.ComboBox
    Friend WithEvents LabelHistory As System.Windows.Forms.Label
    Friend WithEvents ComboHistory As System.Windows.Forms.ComboBox
    Friend WithEvents CheckAnnounce As System.Windows.Forms.CheckBox
    Friend WithEvents LabelCount As System.Windows.Forms.Label
    Friend WithEvents SftChart1 As Softelvdm.SftChartNET.SftChart
    Friend WithEvents LabelValues As System.Windows.Forms.Label
    Friend WithEvents Timer1 As System.Windows.Forms.Timer

End Class
