Imports System.ComponentModel
Imports System.IO
Imports System.Linq
Imports System.Runtime.InteropServices
Imports Softelvdm.SftChartNET
Imports Softelvdm.SftChartNET.Controls

Public Class Form1

    Private Shared ReadOnly months() As String = {"Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"}

    Public Sub New()
        InitializeComponent()
        FillCombo(ComboPalette, GetType(ChartColorPaletteEnum), SftChart1.Palette)
        FillCombo(ComboDarkMode, GetType(DarkModeEnum), SftChart1.DarkMode)
        FillCombo(ComboHighContrast, GetType(HighContrastModeEnum), SftChart1.HighContrastMode)
        FillCombo(ComboType, GetType(ChartTypeEnum), ChartTypeEnum.Column)
    End Sub

    ' On the .NET Framework, a ComboBox in a container keeps its old font when the window moves to a monitor with another
    ' scale. Setting another font and then the inherited one again makes it use the new one.
    Private Sub Form1_DpiChanged(ByVal sender As Object, ByVal e As DpiChangedEventArgs) Handles Me.DpiChanged
        BeginInvoke(New MethodInvoker(
            Sub()
                For Each c As ComboBox In GroupOptions.Controls.OfType(Of ComboBox)()
                    Using other As New Font(Font.FontFamily, Font.Size + 1, Font.Style, Font.Unit)
                        c.Font = other
                        c.Font = Nothing
                    End Using
                Next
            End Sub))
    End Sub

    Private Sub FillCombo(ByVal combo As ComboBox, ByVal enumType As Type, ByVal current As Object)
        For Each value As Object In [Enum].GetValues(enumType)
            combo.Items.Add(value)
        Next
        combo.SelectedItem = current
    End Sub

    ' Chart types

    Private Sub ComboType_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles ComboType.SelectedIndexChanged
        Dim type As ChartTypeEnum = CType(ComboType.SelectedItem, ChartTypeEnum)
        Dim description As DescriptionAttribute = TryCast(Attribute.GetCustomAttribute(GetType(ChartTypeEnum).GetField(type.ToString()), GetType(DescriptionAttribute)), DescriptionAttribute)
        LabelDescription.Text = If(description IsNot Nothing, description.Description, "")
        Fill(type)
        ApplyOptions()
    End Sub

    Private Function AddSeries(ByVal name As String, ByVal type As ChartTypeEnum) As SeriesClass
        Dim s As SeriesClass = SftChart1.Series.Add(name)
        s.ChartType = type
        Return s
    End Function

    ' Each chart type gets data of the kind it shows: values by category, pairs of values, prices, samples or a grid.
    Private Sub Fill(ByVal type As ChartTypeEnum)
        Dim area As ChartAreaClass = SftChart1.ChartAreas(0)
        SftChart1.Series.Clear()
        SftChart1.Titles.Clear()
        area.AxisX.Title = ""
        area.AxisY.Title = ""
        area.AxisY.IsReversed = False
        area.AxisY.CustomLabels.Clear()
        Dim rnd As New Random(7)
        Select Case type
            Case ChartTypeEnum.Pie, ChartTypeEnum.Doughnut
                Dim s As SeriesClass = AddSeries("Sales", type)
                Dim regions() As String = {"North", "South", "East", "West", "Central"}
                Dim shares() As Double = {38, 24, 17, 13, 8}
                For i As Integer = 0 To regions.Length - 1
                    s.Points.AddXY(regions(i), shares(i))
                Next
                SftChart1.Titles.Add("Sales by Region")

            Case ChartTypeEnum.Funnel, ChartTypeEnum.Pyramid
                Dim s As SeriesClass = AddSeries("Customers", type)
                s.Label = "#AXISLABEL: #VALY{N0}"
                Dim stages() As String = {"Visits", "Leads", "Offers", "Orders", "Repeat orders"}
                Dim counts() As Double = {5000, 2600, 1300, 700, 260}
                For i As Integer = 0 To stages.Length - 1
                    s.Points.AddXY(stages(i), counts(i))
                Next
                SftChart1.Titles.Add("Sales Funnel")

            Case ChartTypeEnum.Point
                For k As Integer = 0 To 1
                    Dim s As SeriesClass = AddSeries(If(k = 0, "Plant A", "Plant B"), type)
                    For i As Integer = 0 To 59
                        Dim hours As Double = 10 + rnd.NextDouble() * 30
                        s.Points.AddXY(hours, 20 + hours * (1.2 + k * 0.4) + (rnd.NextDouble() - 0.5) * 18)
                    Next
                Next
                SftChart1.Titles.Add("Output by Hours Worked")
                area.AxisX.Title = "Hours"
                area.AxisY.Title = "Units"

            Case ChartTypeEnum.Bubble
                Dim products() As String = {"Product A", "Product B", "Product C"}
                For Each product As String In products
                    Dim s As SeriesClass = AddSeries(product, type)
                    For i As Integer = 0 To 5
                        s.Points.AddXY(Math.Round(2 + rnd.NextDouble() * 18, 1), Math.Round(5 + rnd.NextDouble() * 40, 1), Math.Round(1 + rnd.NextDouble() * 9))
                    Next
                Next
                SftChart1.Titles.Add("Growth, Market Share and Revenue")
                area.AxisX.Title = "Growth (%)"
                area.AxisY.Title = "Market share (%)"

            Case ChartTypeEnum.Range, ChartTypeEnum.SplineRange, ChartTypeEnum.RangeColumn
                Dim s As SeriesClass = AddSeries("Temperature", type)
                For i As Integer = 0 To 11
                    Dim middle As Double = 12 + 10 * Math.Sin((i - 3) / 12.0 * 2 * Math.PI)
                    s.Points.AddXY(months(i), Math.Round(middle - 4 - rnd.NextDouble() * 2, 1), Math.Round(middle + 4 + rnd.NextDouble() * 2, 1))
                Next
                SftChart1.Titles.Add("Daily Low and High Temperatures")
                area.AxisY.Title = "Celsius"

            Case ChartTypeEnum.RangeBar
                Dim s As SeriesClass = AddSeries("Tasks", type)
                s.YValueType = ChartValueTypeEnum.Date
                Dim tasks() As String = {"Design", "Build", "Test", "Document", "Release"}
                Dim start As New DateTime(2026, 1, 5)
                For i As Integer = 0 To tasks.Length - 1
                    s.Points.AddXY(tasks(i), start.AddDays(i * 9).ToOADate(), start.AddDays(i * 9 + 12).ToOADate())
                Next
                SftChart1.Titles.Add("Project Plan")

            Case ChartTypeEnum.Stock, ChartTypeEnum.Candlestick, ChartTypeEnum.Renko, ChartTypeEnum.ThreeLineBreak, ChartTypeEnum.Kagi, ChartTypeEnum.PointAndFigure
                ' high, low, open and close of each day
                Dim s As SeriesClass = AddSeries("Price", type)
                Dim days As Integer = If(type = ChartTypeEnum.Stock OrElse type = ChartTypeEnum.Candlestick, 60, 200)
                Dim close As Double = 100
                Dim day As New DateTime(2026, 3, 2)
                For i As Integer = 0 To days - 1
                    Dim open As Double = close + (rnd.NextDouble() - 0.5) * 2
                    close = open + (rnd.NextDouble() - 0.48) * 4
                    s.Points.AddXY(day, Math.Max(open, close) + rnd.NextDouble() * 1.5, Math.Min(open, close) - rnd.NextDouble() * 1.5, open, close)
                    day = day.AddDays(1)
                Next
                SftChart1.Titles.Add("Share Price")

            Case ChartTypeEnum.Radar
                Dim qualities() As String = {"Speed", "Power", "Range", "Comfort", "Price", "Safety"}
                For k As Integer = 0 To 1
                    Dim s As SeriesClass = AddSeries(If(k = 0, "Model A", "Model B"), type)
                    s.Circular.DrawingStyle = If(k = 0, CircularDrawingStyleEnum.Area, CircularDrawingStyleEnum.Line)
                    s.BorderWidth = 2
                    For Each quality As String In qualities
                        s.Points.AddXY(quality, Math.Round(3 + rnd.NextDouble() * 7, 1))
                    Next
                Next
                SftChart1.Titles.Add("Two Models Compared")

            Case ChartTypeEnum.Polar
                Dim s As SeriesClass = AddSeries("Signal", type)
                s.BorderWidth = 2
                For angle As Integer = 0 To 355 Step 5
                    s.Points.AddXY(angle, Math.Round(Math.Abs(Math.Sin(3 * angle * Math.PI / 180)) * 10, 2))
                Next
                SftChart1.Titles.Add("Antenna Pattern")

            Case ChartTypeEnum.ErrorBar
                ' the error bars stand on columns of the mean values; each has the mean, the lower and the upper value
                Dim mean As SeriesClass = AddSeries("Mean", ChartTypeEnum.Column)
                Dim errors As SeriesClass = AddSeries("Error", type)
                For i As Integer = 0 To 5
                    Dim v As Double = Math.Round(30 + rnd.NextDouble() * 50, 1)
                    Dim [error] As Double = Math.Round(3 + rnd.NextDouble() * 8, 1)
                    mean.Points.AddXY(months(i), v)
                    errors.Points.AddXY(months(i), v, v - [error], v + [error])
                Next
                SftChart1.Titles.Add("Measurements with Their Error")

            Case ChartTypeEnum.BoxPlot
                ' each point holds the samples of a group; the chart finds the quartiles, whiskers and outliers
                Dim s As SeriesClass = AddSeries("Delivery times", type)
                s.BoxPlot.FromSamples = True
                For i As Integer = 0 To 4
                    Dim samples(39) As Double
                    For j As Integer = 0 To samples.Length - 1
                        samples(j) = Math.Round(20 + i * 6 + (rnd.NextDouble() + rnd.NextDouble() + rnd.NextDouble() - 1.5) * 12 + If(j = 0, 25, 0), 1)
                    Next
                    s.Points.AddXY("Week " & (i + 1), samples)
                Next
                SftChart1.Titles.Add("Delivery Times by Week")
                area.AxisY.Title = "Hours"

            Case ChartTypeEnum.Waterfall
                Dim s As SeriesClass = AddSeries("Cash", type)
                Dim steps() As String = {"Start", "Sales", "Costs", "Taxes", "Other", "End"}
                Dim amounts() As Double = {120, 80, -60, -25, 15, 0}
                For i As Integer = 0 To steps.Length - 1
                    s.Points.AddXY(steps(i), amounts(i))
                Next
                s.Points(steps.Length - 1).IsTotal = True
                SftChart1.Titles.Add("Cash Flow")

            Case ChartTypeEnum.Histogram
                ' the chart counts how many of the values fall into each interval
                Dim s As SeriesClass = AddSeries("Heights", type)
                Dim heights(1999) As Double
                For i As Integer = 0 To heights.Length - 1
                    heights(i) = 170 + (rnd.NextDouble() + rnd.NextDouble() + rnd.NextDouble() + rnd.NextDouble() - 2) * 20
                Next
                s.SetYValues(heights)
                SftChart1.Titles.Add("Heights of 2,000 People")
                area.AxisX.Title = "Centimeters"

            Case ChartTypeEnum.Pareto
                Dim s As SeriesClass = AddSeries("Defects", type)
                Dim causes() As String = {"Scratches", "Dents", "Paint", "Wiring", "Labels", "Other"}
                Dim defects() As Double = {18, 64, 9, 31, 5, 12}
                For i As Integer = 0 To causes.Length - 1
                    s.Points.AddXY(causes(i), defects(i))
                Next
                SftChart1.Titles.Add("Defects by Cause")

            Case ChartTypeEnum.Heatmap
                ' X is the hour, Y the day and the value the cell's color
                Dim s As SeriesClass = AddSeries("Calls", type)
                s.Heatmap.ShowValues = True
                s.LabelFormat = "N0"
                Dim days() As String = {"Mon", "Tue", "Wed", "Thu", "Fri"}
                For day As Integer = 0 To days.Length - 1
                    For hour As Integer = 8 To 17
                        s.Points.AddXY(hour, day + 1, Math.Round(20 + 60 * Math.Exp(-Math.Pow(hour - 12.5, 2) / 8) + rnd.NextDouble() * 15))
                    Next
                    area.AxisY.CustomLabels.Add(day + 0.5, day + 1.5, days(day), 0)
                Next
                area.AxisY.IsReversed = True
                SftChart1.Titles.Add("Calls by Hour and Day")
                area.AxisX.Title = "Hour"

            Case Else
                ' the line, column, bar and area types, stacked or not
                Dim years() As String = {"2024", "2025", "2026"}
                For k As Integer = 0 To years.Length - 1
                    Dim s As SeriesClass = AddSeries(years(k), type)
                    For i As Integer = 0 To 5
                        s.Points.AddXY(months(i), Math.Round(40 + 30 * Math.Sin(i / 2.0 + k) + rnd.NextDouble() * 25))
                    Next
                Next
                SftChart1.Titles.Add("Sales by Month")
        End Select
    End Sub

    ' Options

    Private Sub ApplyOptions()
        Dim area As ChartAreaClass = SftChart1.ChartAreas(0)
        area.Area3DStyle.Enable3D = Check3D.Checked
        area.IsUserZoomEnabled = CheckZoom.Checked
        If Not CheckZoom.Checked Then
            area.AxisX.ScaleView.ZoomReset(0)
            area.AxisY.ScaleView.ZoomReset(0)
        End If
        area.Crosshair.Enabled = CheckCrosshair.Checked
        SftChart1.Legends(0).Visible = CheckLegend.Checked
        SftChart1.AutoToolTips = CheckToolTips.Checked
        SftChart1.Animation = CheckAnimation.Checked
        For Each s As SeriesClass In SftChart1.Series
            s.IsValueShownAsLabel = CheckLabels.Checked
            s.MarkerStyle = If(CheckMarkers.Checked, MarkerStyleEnum.Circle, MarkerStyleEnum.None)
        Next
    End Sub

    Private Sub Option_CheckedChanged(ByVal sender As Object, ByVal e As EventArgs) Handles Check3D.CheckedChanged, CheckLabels.CheckedChanged, CheckMarkers.CheckedChanged,
            CheckLegend.CheckedChanged, CheckToolTips.CheckedChanged, CheckZoom.CheckedChanged, CheckCrosshair.CheckedChanged, CheckAnimation.CheckedChanged
        ApplyOptions()
    End Sub

    Private Sub ComboPalette_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles ComboPalette.SelectedIndexChanged
        SftChart1.Palette = CType(ComboPalette.SelectedItem, ChartColorPaletteEnum)
    End Sub

    Private Sub ComboDarkMode_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles ComboDarkMode.SelectedIndexChanged
        SftChart1.DarkMode = CType(ComboDarkMode.SelectedItem, DarkModeEnum)
    End Sub

    Private Sub ComboHighContrast_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles ComboHighContrast.SelectedIndexChanged
        SftChart1.HighContrastMode = CType(ComboHighContrast.SelectedItem, HighContrastModeEnum)
    End Sub

    ' Output

    ' The chart prints on one page in light colors, laid out for the printer the user chooses.
    Private Sub ButtonPreview_Click(ByVal sender As Object, ByVal e As EventArgs) Handles ButtonPreview.Click
        SftChart1.ShowPrintPreview()
    End Sub

    Private Sub ButtonSave_Click(ByVal sender As Object, ByVal e As EventArgs) Handles ButtonSave.Click
        Using dialog As New SaveFileDialog()
            dialog.Filter = "PNG image (*.png)|*.png|JPEG image (*.jpg)|*.jpg|SVG drawing (*.svg)|*.svg|PDF document (*.pdf)|*.pdf|Enhanced metafile (*.emf)|*.emf"
            dialog.FileName = "Chart"
            If dialog.ShowDialog(Me) <> DialogResult.OK Then
                Return
            End If
            Dim formats() As ChartImageFormatEnum = {ChartImageFormatEnum.Png, ChartImageFormatEnum.Jpeg, ChartImageFormatEnum.Svg, ChartImageFormatEnum.Pdf, ChartImageFormatEnum.EmfDual}
            Try
                SftChart1.SaveImage(dialog.FileName, formats(dialog.FilterIndex - 1))
            Catch ex As Exception When TypeOf ex Is IOException OrElse TypeOf ex Is UnauthorizedAccessException
                MessageBox.Show(Me, "The chart could not be saved." & vbCrLf & vbCrLf & ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try
        End Using
    End Sub

    ' a bitmap and an enhanced metafile, unless another program keeps the clipboard open
    Private Sub ButtonCopy_Click(ByVal sender As Object, ByVal e As EventArgs) Handles ButtonCopy.Click
        Try
            SftChart1.CopyToClipboard()
        Catch ex As ExternalException
            MessageBox.Show(Me, "The chart could not be copied." & vbCrLf & vbCrLf & ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    ' the values of all series in a table, as screen readers can read them
    Private Sub ButtonTable_Click(ByVal sender As Object, ByVal e As EventArgs) Handles ButtonTable.Click
        SftChart1.ShowDataTable()
    End Sub


    ' Windows Forms on .NET Framework lays out a form that opens on a monitor whose scaling differs from the primary monitor's
    ' for the primary monitor and never scales it; the message it missed makes it scale for the monitor the window is on.
    Protected Overrides Sub OnLoad(e As EventArgs)
        MyBase.OnLoad(e)
        Dim dpi As Integer = CInt(GetDpiForWindow(Handle))
        If dpi <> DeviceDpi Then
            Dim factor As Single = dpi / CSng(DeviceDpi)
            Dim bounds As New RECT With {.left = Me.Left, .top = Me.Top, .right = Me.Left + CInt(Math.Round(Me.Width * factor)), .bottom = Me.Top + CInt(Math.Round(Me.Height * factor))}
            SendMessage(Handle, WM_DPICHANGED, New IntPtr(dpi << 16 Or dpi), bounds)
        End If
    End Sub

    Private Const WM_DPICHANGED As Integer = &H2E0
    <StructLayout(LayoutKind.Sequential)>
    Private Structure RECT
        Public left, top, right, bottom As Integer
    End Structure
    <DllImport("user32.dll")>
    Private Shared Function GetDpiForWindow(hwnd As IntPtr) As UInteger
    End Function
    <DllImport("user32.dll")>
    Private Shared Function SendMessage(hwnd As IntPtr, msg As Integer, wParam As IntPtr, ByRef lParam As RECT) As IntPtr
    End Function
End Class
