Imports System.Runtime.InteropServices
Imports Softelvdm.SftChartNET

Public Class Form1

    ' the choices of ComboWindow in seconds (0 shows everything), ComboRate in values per second and ComboHistory in values
    Private ReadOnly windows() As Double = {10, 30, 60, 300, 0}
    Private ReadOnly rates() As Integer = {10, 100, 1000}
    Private ReadOnly histories() As Integer = {10000, 100000, 1000000}

    Private temperature, humidity, pressure As SeriesClass
    Private paused As Boolean

    ' the simulated sensors
    Private ReadOnly rnd As New Random(11)
    Private start, nextTime As DateTime
    Private temperatureValue As Double = 21
    Private humidityValue As Double = 45
    Private pressureValue As Double = 1013

    Public Sub New()
        InitializeComponent()

        ' The series, axes, crosshair and zoom come from the designer.
        temperature = SftChart1.Series("Temperature")
        humidity = SftChart1.Series("Humidity")
        pressure = SftChart1.Series("Pressure")

        ' The view of the X axis is a number of seconds that follows the newest values.
        Dim view As AxisScaleViewClass = SftChart1.ChartAreas(0).AxisX.ScaleView
        view.SizeType = IntervalTypeEnum.Seconds
        view.FollowNewest = True

        ComboWindow.SelectedIndex = 1
        ComboRate.SelectedIndex = 1
        ComboHistory.SelectedIndex = 1

        start = DateTime.Now
        nextTime = start
        Timer1.Start()
    End Sub

    ' New values

    ' Each tick adds the values due since the last one, at most a second's worth, so a busy machine skips values instead of falling behind.
    Private Sub Timer1_Tick(ByVal sender As Object, ByVal e As EventArgs) Handles Timer1.Tick
        Dim now As DateTime = DateTime.Now
        Dim rate As Integer = rates(ComboRate.SelectedIndex)
        Dim [step] As TimeSpan = TimeSpan.FromTicks(TimeSpan.TicksPerSecond \ rate)
        If now - nextTime > TimeSpan.FromSeconds(1) Then
            nextTime = now - TimeSpan.FromSeconds(1)
        End If
        Dim scale As Double = Math.Sqrt(10.0 / rate)
        While nextTime <= now
            Dim t As Double = (nextTime - start).TotalSeconds
            temperatureValue += (rnd.NextDouble() - 0.5) * 0.2 * scale + (21 + 2 * Math.Sin(t / 20) - temperatureValue) * 0.02 * scale * scale
            humidityValue += (rnd.NextDouble() - 0.5) * 0.5 * scale + (45 + 5 * Math.Cos(t / 45) - humidityValue) * 0.02 * scale * scale
            pressureValue += (rnd.NextDouble() - 0.5) * 0.08 * scale + (1013 - pressureValue) * 0.01 * scale * scale
            temperature.Append(nextTime, temperatureValue)
            humidity.Append(nextTime, humidityValue)
            pressure.Append(nextTime, pressureValue)
            nextTime += [step]
        End While
        LabelValues.Text = "Temperature: " & temperatureValue.ToString("0.0") & " C      Humidity: " & humidityValue.ToString("0.0") &
            " %      Pressure: " & pressureValue.ToString("0.0") & " hPa"
        LabelCount.Text = temperature.ValueCount.ToString("N0") & " values per sensor"
    End Sub

    ' Pause and resume

    ' While paused, values keep arriving but the view keeps the range it shows, also before the values fill the window or when it shows everything;
    ' the scroll bar and the mouse go back through the history.
    Private Sub Pause()
        Dim view As AxisScaleViewClass = SftChart1.ChartAreas(0).AxisX.ScaleView
        If paused Then
            Return
        End If
        paused = True
        If view.ViewMaximum > view.ViewMinimum Then
            view.Zoom(view.ViewMinimum, view.ViewMaximum - view.ViewMinimum, IntervalTypeEnum.Number, False)
        End If
        view.FollowNewest = False
        ButtonPause.Text = "&Resume"
    End Sub

    Private Sub [Resume]()
        paused = False
        ShowWindow()
        ButtonPause.Text = "&Pause"
    End Sub

    Private Sub ButtonPause_Click(ByVal sender As Object, ByVal e As EventArgs) Handles ButtonPause.Click
        If paused Then
            [Resume]()
        Else
            Pause()
        End If
    End Sub

    ' Zooming or scrolling with the mouse, the keyboard or the scroll bar pauses, so the view the user chose stays.
    Private Sub SftChart1_AxisViewChanging(ByVal sender As Object, ByVal e As ViewEventArgs) Handles SftChart1.AxisViewChanging
        Pause()
    End Sub

    ' Options

    Private Sub ShowWindow()
        Dim view As AxisScaleViewClass = SftChart1.ChartAreas(0).AxisX.ScaleView
        Dim seconds As Double = windows(ComboWindow.SelectedIndex)
        view.Position = Double.NaN
        view.SizeType = IntervalTypeEnum.Seconds
        view.Size = If(seconds > 0, seconds, Double.NaN)
        view.FollowNewest = True
        SftChart1.ChartAreas(0).AxisY.ScaleView.ZoomReset(0)
    End Sub

    Private Sub ComboWindow_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles ComboWindow.SelectedIndexChanged
        If paused Then
            [Resume]()
        Else
            ShowWindow()
        End If
    End Sub

    Private Sub ComboRate_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles ComboRate.SelectedIndexChanged
        nextTime = DateTime.Now
    End Sub

    ' Append keeps the newest MaxPoints values of each series.
    Private Sub ComboHistory_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles ComboHistory.SelectedIndexChanged
        For Each s As SeriesClass In New SeriesClass() {temperature, humidity, pressure}
            s.MaxPoints = histories(ComboHistory.SelectedIndex)
        Next
    End Sub

    ' Screen readers hear the newest values every few seconds.
    Private Sub CheckAnnounce_CheckedChanged(ByVal sender As Object, ByVal e As EventArgs) Handles CheckAnnounce.CheckedChanged
        SftChart1.LiveAnnouncements = CheckAnnounce.Checked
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
