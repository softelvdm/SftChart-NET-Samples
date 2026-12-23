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
        Me.GroupOptions = New System.Windows.Forms.GroupBox()
        Me.LabelType = New System.Windows.Forms.Label()
        Me.ComboType = New System.Windows.Forms.ComboBox()
        Me.LabelDescription = New System.Windows.Forms.Label()
        Me.LabelPalette = New System.Windows.Forms.Label()
        Me.ComboPalette = New System.Windows.Forms.ComboBox()
        Me.LabelDarkMode = New System.Windows.Forms.Label()
        Me.ComboDarkMode = New System.Windows.Forms.ComboBox()
        Me.LabelHighContrast = New System.Windows.Forms.Label()
        Me.ComboHighContrast = New System.Windows.Forms.ComboBox()
        Me.Check3D = New System.Windows.Forms.CheckBox()
        Me.CheckLabels = New System.Windows.Forms.CheckBox()
        Me.CheckMarkers = New System.Windows.Forms.CheckBox()
        Me.CheckLegend = New System.Windows.Forms.CheckBox()
        Me.CheckToolTips = New System.Windows.Forms.CheckBox()
        Me.CheckZoom = New System.Windows.Forms.CheckBox()
        Me.CheckCrosshair = New System.Windows.Forms.CheckBox()
        Me.CheckAnimation = New System.Windows.Forms.CheckBox()
        Me.ButtonPreview = New System.Windows.Forms.Button()
        Me.ButtonSave = New System.Windows.Forms.Button()
        Me.ButtonCopy = New System.Windows.Forms.Button()
        Me.ButtonTable = New System.Windows.Forms.Button()
        Me.LabelHelp = New System.Windows.Forms.Label()
        CType(Me.SftChart1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupOptions.SuspendLayout()
        Me.SuspendLayout()
        '
        'SftChart1
        '
        Me.SftChart1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.SftChart1.Contents = CType(resources.GetObject("SftChart1.Contents"), Softelvdm.SftChartNET.ContentsClass)
        Me.SftChart1.Location = New System.Drawing.Point(12, 12)
        Me.SftChart1.Name = "SftChart1"
        Me.SftChart1.ShowContextMenu = True
        Me.SftChart1.Size = New System.Drawing.Size(720, 616)
        Me.SftChart1.TabIndex = 0
        '
        'GroupOptions
        '
        Me.GroupOptions.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupOptions.Controls.Add(Me.LabelType)
        Me.GroupOptions.Controls.Add(Me.ComboType)
        Me.GroupOptions.Controls.Add(Me.LabelDescription)
        Me.GroupOptions.Controls.Add(Me.LabelPalette)
        Me.GroupOptions.Controls.Add(Me.ComboPalette)
        Me.GroupOptions.Controls.Add(Me.LabelDarkMode)
        Me.GroupOptions.Controls.Add(Me.ComboDarkMode)
        Me.GroupOptions.Controls.Add(Me.LabelHighContrast)
        Me.GroupOptions.Controls.Add(Me.ComboHighContrast)
        Me.GroupOptions.Controls.Add(Me.Check3D)
        Me.GroupOptions.Controls.Add(Me.CheckLabels)
        Me.GroupOptions.Controls.Add(Me.CheckMarkers)
        Me.GroupOptions.Controls.Add(Me.CheckLegend)
        Me.GroupOptions.Controls.Add(Me.CheckToolTips)
        Me.GroupOptions.Controls.Add(Me.CheckZoom)
        Me.GroupOptions.Controls.Add(Me.CheckCrosshair)
        Me.GroupOptions.Controls.Add(Me.CheckAnimation)
        Me.GroupOptions.Controls.Add(Me.ButtonPreview)
        Me.GroupOptions.Controls.Add(Me.ButtonSave)
        Me.GroupOptions.Controls.Add(Me.ButtonCopy)
        Me.GroupOptions.Controls.Add(Me.ButtonTable)
        Me.GroupOptions.Controls.Add(Me.LabelHelp)
        Me.GroupOptions.Location = New System.Drawing.Point(744, 6)
        Me.GroupOptions.Name = "GroupOptions"
        Me.GroupOptions.Size = New System.Drawing.Size(244, 622)
        Me.GroupOptions.TabIndex = 1
        Me.GroupOptions.TabStop = False
        Me.GroupOptions.Text = "Options"
        '
        'LabelType
        '
        Me.LabelType.AutoSize = True
        Me.LabelType.Location = New System.Drawing.Point(8, 22)
        Me.LabelType.Name = "LabelType"
        Me.LabelType.Size = New System.Drawing.Size(58, 13)
        Me.LabelType.TabIndex = 0
        Me.LabelType.Text = "Chart &type:"
        '
        'ComboType
        '
        Me.ComboType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboType.FormattingEnabled = True
        Me.ComboType.Location = New System.Drawing.Point(8, 38)
        Me.ComboType.MaxDropDownItems = 20
        Me.ComboType.Name = "ComboType"
        Me.ComboType.Size = New System.Drawing.Size(228, 21)
        Me.ComboType.TabIndex = 1
        '
        'LabelDescription
        '
        Me.LabelDescription.Location = New System.Drawing.Point(8, 64)
        Me.LabelDescription.Name = "LabelDescription"
        Me.LabelDescription.Size = New System.Drawing.Size(228, 40)
        Me.LabelDescription.TabIndex = 2
        '
        'LabelPalette
        '
        Me.LabelPalette.AutoSize = True
        Me.LabelPalette.Location = New System.Drawing.Point(8, 112)
        Me.LabelPalette.Name = "LabelPalette"
        Me.LabelPalette.Size = New System.Drawing.Size(43, 13)
        Me.LabelPalette.TabIndex = 3
        Me.LabelPalette.Text = "&Palette:"
        '
        'ComboPalette
        '
        Me.ComboPalette.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboPalette.FormattingEnabled = True
        Me.ComboPalette.Location = New System.Drawing.Point(96, 109)
        Me.ComboPalette.MaxDropDownItems = 20
        Me.ComboPalette.Name = "ComboPalette"
        Me.ComboPalette.Size = New System.Drawing.Size(140, 21)
        Me.ComboPalette.TabIndex = 4
        '
        'LabelDarkMode
        '
        Me.LabelDarkMode.AutoSize = True
        Me.LabelDarkMode.Location = New System.Drawing.Point(8, 139)
        Me.LabelDarkMode.Name = "LabelDarkMode"
        Me.LabelDarkMode.Size = New System.Drawing.Size(61, 13)
        Me.LabelDarkMode.TabIndex = 5
        Me.LabelDarkMode.Text = "&Dark mode:"
        '
        'ComboDarkMode
        '
        Me.ComboDarkMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboDarkMode.FormattingEnabled = True
        Me.ComboDarkMode.Location = New System.Drawing.Point(96, 136)
        Me.ComboDarkMode.Name = "ComboDarkMode"
        Me.ComboDarkMode.Size = New System.Drawing.Size(140, 21)
        Me.ComboDarkMode.TabIndex = 6
        '
        'LabelHighContrast
        '
        Me.LabelHighContrast.AutoSize = True
        Me.LabelHighContrast.Location = New System.Drawing.Point(8, 166)
        Me.LabelHighContrast.Name = "LabelHighContrast"
        Me.LabelHighContrast.Size = New System.Drawing.Size(73, 13)
        Me.LabelHighContrast.TabIndex = 7
        Me.LabelHighContrast.Text = "&High contrast:"
        '
        'ComboHighContrast
        '
        Me.ComboHighContrast.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboHighContrast.FormattingEnabled = True
        Me.ComboHighContrast.Location = New System.Drawing.Point(96, 163)
        Me.ComboHighContrast.Name = "ComboHighContrast"
        Me.ComboHighContrast.Size = New System.Drawing.Size(140, 21)
        Me.ComboHighContrast.TabIndex = 8
        '
        'Check3D
        '
        Me.Check3D.AutoSize = True
        Me.Check3D.Location = New System.Drawing.Point(8, 196)
        Me.Check3D.Name = "Check3D"
        Me.Check3D.Size = New System.Drawing.Size(40, 17)
        Me.Check3D.TabIndex = 9
        Me.Check3D.Text = "&3D"
        Me.Check3D.UseVisualStyleBackColor = True
        '
        'CheckLabels
        '
        Me.CheckLabels.AutoSize = True
        Me.CheckLabels.Location = New System.Drawing.Point(8, 219)
        Me.CheckLabels.Name = "CheckLabels"
        Me.CheckLabels.Size = New System.Drawing.Size(81, 17)
        Me.CheckLabels.TabIndex = 10
        Me.CheckLabels.Text = "Point &labels"
        Me.CheckLabels.UseVisualStyleBackColor = True
        '
        'CheckMarkers
        '
        Me.CheckMarkers.AutoSize = True
        Me.CheckMarkers.Location = New System.Drawing.Point(8, 242)
        Me.CheckMarkers.Name = "CheckMarkers"
        Me.CheckMarkers.Size = New System.Drawing.Size(64, 17)
        Me.CheckMarkers.TabIndex = 11
        Me.CheckMarkers.Text = "&Markers"
        Me.CheckMarkers.UseVisualStyleBackColor = True
        '
        'CheckLegend
        '
        Me.CheckLegend.AutoSize = True
        Me.CheckLegend.Checked = True
        Me.CheckLegend.CheckState = System.Windows.Forms.CheckState.Checked
        Me.CheckLegend.Location = New System.Drawing.Point(8, 265)
        Me.CheckLegend.Name = "CheckLegend"
        Me.CheckLegend.Size = New System.Drawing.Size(62, 17)
        Me.CheckLegend.TabIndex = 12
        Me.CheckLegend.Text = "Le&gend"
        Me.CheckLegend.UseVisualStyleBackColor = True
        '
        'CheckToolTips
        '
        Me.CheckToolTips.AutoSize = True
        Me.CheckToolTips.Checked = True
        Me.CheckToolTips.CheckState = System.Windows.Forms.CheckState.Checked
        Me.CheckToolTips.Location = New System.Drawing.Point(8, 288)
        Me.CheckToolTips.Name = "CheckToolTips"
        Me.CheckToolTips.Size = New System.Drawing.Size(64, 17)
        Me.CheckToolTips.TabIndex = 13
        Me.CheckToolTips.Text = "Tooltip&s"
        Me.CheckToolTips.UseVisualStyleBackColor = True
        '
        'CheckZoom
        '
        Me.CheckZoom.AutoSize = True
        Me.CheckZoom.Checked = True
        Me.CheckZoom.CheckState = System.Windows.Forms.CheckState.Checked
        Me.CheckZoom.Location = New System.Drawing.Point(8, 311)
        Me.CheckZoom.Name = "CheckZoom"
        Me.CheckZoom.Size = New System.Drawing.Size(53, 17)
        Me.CheckZoom.TabIndex = 14
        Me.CheckZoom.Text = "&Zoom"
        Me.CheckZoom.UseVisualStyleBackColor = True
        '
        'CheckCrosshair
        '
        Me.CheckCrosshair.AutoSize = True
        Me.CheckCrosshair.Location = New System.Drawing.Point(8, 334)
        Me.CheckCrosshair.Name = "CheckCrosshair"
        Me.CheckCrosshair.Size = New System.Drawing.Size(70, 17)
        Me.CheckCrosshair.TabIndex = 15
        Me.CheckCrosshair.Text = "&Crosshair"
        Me.CheckCrosshair.UseVisualStyleBackColor = True
        '
        'CheckAnimation
        '
        Me.CheckAnimation.AutoSize = True
        Me.CheckAnimation.Location = New System.Drawing.Point(8, 357)
        Me.CheckAnimation.Name = "CheckAnimation"
        Me.CheckAnimation.Size = New System.Drawing.Size(72, 17)
        Me.CheckAnimation.TabIndex = 16
        Me.CheckAnimation.Text = "&Animation"
        Me.CheckAnimation.UseVisualStyleBackColor = True
        '
        'ButtonPreview
        '
        Me.ButtonPreview.Location = New System.Drawing.Point(8, 392)
        Me.ButtonPreview.Name = "ButtonPreview"
        Me.ButtonPreview.Size = New System.Drawing.Size(110, 25)
        Me.ButtonPreview.TabIndex = 17
        Me.ButtonPreview.Text = "Print P&review..."
        Me.ButtonPreview.UseVisualStyleBackColor = True
        '
        'ButtonSave
        '
        Me.ButtonSave.Location = New System.Drawing.Point(126, 392)
        Me.ButtonSave.Name = "ButtonSave"
        Me.ButtonSave.Size = New System.Drawing.Size(110, 25)
        Me.ButtonSave.TabIndex = 18
        Me.ButtonSave.Text = "Sa&ve Image..."
        Me.ButtonSave.UseVisualStyleBackColor = True
        '
        'ButtonCopy
        '
        Me.ButtonCopy.Location = New System.Drawing.Point(8, 423)
        Me.ButtonCopy.Name = "ButtonCopy"
        Me.ButtonCopy.Size = New System.Drawing.Size(110, 25)
        Me.ButtonCopy.TabIndex = 19
        Me.ButtonCopy.Text = "Cop&y"
        Me.ButtonCopy.UseVisualStyleBackColor = True
        '
        'ButtonTable
        '
        Me.ButtonTable.Location = New System.Drawing.Point(126, 423)
        Me.ButtonTable.Name = "ButtonTable"
        Me.ButtonTable.Size = New System.Drawing.Size(110, 25)
        Me.ButtonTable.TabIndex = 20
        Me.ButtonTable.Text = "Data Ta&ble..."
        Me.ButtonTable.UseVisualStyleBackColor = True
        '
        'LabelHelp
        '
        Me.LabelHelp.Location = New System.Drawing.Point(8, 460)
        Me.LabelHelp.Name = "LabelHelp"
        Me.LabelHelp.Size = New System.Drawing.Size(228, 150)
        Me.LabelHelp.TabIndex = 21
        Me.LabelHelp.Text = "Click a legend item to hide or show its series, and a point to select it. With Zoom checked, " &
    "the mouse wheel zooms the X axis, Ctrl with the wheel the Y axis, and dragging scrolls a zoomed chart. " &
    "Tab into the chart to walk its points with the arrow keys. Right-click the chart for its menu."
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1000, 640)
        Me.Controls.Add(Me.SftChart1)
        Me.Controls.Add(Me.GroupOptions)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MinimumSize = New System.Drawing.Size(640, 560)
        Me.Name = "Form1"
        Me.Text = "SftChart/NET 3.0 - Demo Sample"
        CType(Me.SftChart1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupOptions.ResumeLayout(False)
        Me.GroupOptions.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents SftChart1 As Softelvdm.SftChartNET.SftChart
    Friend WithEvents GroupOptions As System.Windows.Forms.GroupBox
    Friend WithEvents LabelType As System.Windows.Forms.Label
    Friend WithEvents ComboType As System.Windows.Forms.ComboBox
    Friend WithEvents LabelDescription As System.Windows.Forms.Label
    Friend WithEvents LabelPalette As System.Windows.Forms.Label
    Friend WithEvents ComboPalette As System.Windows.Forms.ComboBox
    Friend WithEvents LabelDarkMode As System.Windows.Forms.Label
    Friend WithEvents ComboDarkMode As System.Windows.Forms.ComboBox
    Friend WithEvents LabelHighContrast As System.Windows.Forms.Label
    Friend WithEvents ComboHighContrast As System.Windows.Forms.ComboBox
    Friend WithEvents Check3D As System.Windows.Forms.CheckBox
    Friend WithEvents CheckLabels As System.Windows.Forms.CheckBox
    Friend WithEvents CheckMarkers As System.Windows.Forms.CheckBox
    Friend WithEvents CheckLegend As System.Windows.Forms.CheckBox
    Friend WithEvents CheckToolTips As System.Windows.Forms.CheckBox
    Friend WithEvents CheckZoom As System.Windows.Forms.CheckBox
    Friend WithEvents CheckCrosshair As System.Windows.Forms.CheckBox
    Friend WithEvents CheckAnimation As System.Windows.Forms.CheckBox
    Friend WithEvents ButtonPreview As System.Windows.Forms.Button
    Friend WithEvents ButtonSave As System.Windows.Forms.Button
    Friend WithEvents ButtonCopy As System.Windows.Forms.Button
    Friend WithEvents ButtonTable As System.Windows.Forms.Button
    Friend WithEvents LabelHelp As System.Windows.Forms.Label

End Class
