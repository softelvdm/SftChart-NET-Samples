Imports System.Collections
Imports System.Linq
Imports System.Reflection
Imports System.Runtime.InteropServices
Imports Softelvdm.SftChartNET

Public Class Form1

    ' the note the user can move, resize and edit
    Private note As RectangleAnnotationClass

    Private strLastEvent As String = ""
    Private fLastEventDup As Boolean = False

    Public Sub New()
        InitializeComponent()

        ' The title, the two series and the cursor and zoom settings come from the designer, the values and the annotations from here.
        Dim months() As String = {"Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"}
        Dim rnd As New Random(5)
        Dim sales As SeriesClass = SftChart1.Series("Sales")
        Dim target As SeriesClass = SftChart1.Series("Target")
        For i As Integer = 0 To months.Length - 1
            sales.Points.AddXY(months(i), Math.Round(60 + 25 * Math.Sin(i / 2.0) + rnd.NextDouble() * 20))
            target.Points.AddXY(months(i), 60 + i * 2)
        Next

        ' a callout at the best month, whose text can be edited with a double-click
        Dim best As DataPointClass = sales.Points.OrderByDescending(Function(p) p.YValues(0)).First()
        Dim callout As New CalloutAnnotationClass()
        callout.Text = "Best month"
        callout.AnchorDataPoint = best
        callout.AllowSelecting = True
        callout.AllowTextEditing = True
        SftChart1.Annotations.Add(callout)

        ' a note placed in percent of the chart
        note = New RectangleAnnotationClass()
        note.Text = "Drag me"
        note.X = 3
        note.Y = 12
        note.Width = 14
        note.Height = 9
        note.AllowSelecting = True
        note.AllowMoving = True
        note.AllowResizing = True
        note.AllowTextEditing = True
        SftChart1.Annotations.Add(note)
    End Sub

    ' This is a small helper routine to show all properties and fields of an object
    Private Sub DumpValues(ByVal title As String, ByVal o As Object, Optional ByVal extra As String = "")

        Dim s As String = extra

        If strLastEvent = title Then
            If Not fLastEventDup Then
                s = "Additional " + title + " events ... now suppressed"
                fLastEventDup = True
            Else
                Return
            End If
        Else
            strLastEvent = title
            fLastEventDup = False

            Dim api() As PropertyInfo = o.GetType().GetProperties()
            For Each pi As PropertyInfo In api
                s += pi.Name + "=" + Describe(pi.GetValue(o, New Object() {})) + " "
            Next
            Dim afi() As FieldInfo = o.GetType().GetFields()
            For Each fi As FieldInfo In afi
                s += fi.Name + "=" + Describe(fi.GetValue(o)) + " "
            Next
        End If

        Dim item As ListViewItem = ListView1.Items.Add(New ListViewItem(New String() {title, s}))
        ListView1.SelectedItems.Clear()
        item.Selected = True
        item.EnsureVisible()
    End Sub

    ' Chart elements show their names, data points their category and values.
    Private Function Describe(ByVal value As Object) As String
        If value Is Nothing Then
            Return "null"
        ElseIf TypeOf value Is String Then
            Return CStr(value)
        ElseIf TypeOf value Is ChartPointClass Then
            Dim point As ChartPointClass = CType(value, ChartPointClass)
            Return point.Series.Name & "[" & point.Index & "]"
        ElseIf TypeOf value Is DataPointClass Then
            Dim p As DataPointClass = CType(value, DataPointClass)
            Return If(p.AxisLabel <> "", p.AxisLabel, p.XValue.ToString()) & ": " & String.Join(", ", p.YValues.Select(Function(y) y.ToString()))
        ElseIf TypeOf value Is AxisClass Then
            Return CType(value, AxisClass).Name
        ElseIf TypeOf value Is AnnotationClass Then
            Return value.GetType().Name
        ElseIf TypeOf value Is ChartNamedElementClass Then
            Return CType(value, ChartNamedElementClass).Name
        ElseIf TypeOf value Is ChartGraphicsClass Then
            Return "(graphics)"
        ElseIf TypeOf value Is IEnumerable Then
            Return "{" & String.Join(", ", CType(value, IEnumerable).Cast(Of Object)().Select(Function(v) Describe(v))) & "}"
        End If
        Return value.ToString()
    End Function

    Private Sub ButtonClear_Click(ByVal sender As Object, ByVal e As EventArgs) Handles ButtonClear.Click
        ListView1.Items.Clear()
        strLastEvent = ""
        fLastEventDup = False
    End Sub

    ' Pointing

    ' HitTest tells what is at a position: a point, a legend item, an axis, a title and so on.
    Private Sub SftChart1_MouseClick(ByVal sender As Object, ByVal e As MouseEventArgs) Handles SftChart1.MouseClick
        DumpValues("SftChart1.MouseClick", SftChart1.HitTest(e.X, e.Y), "X=" & e.X & " Y=" & e.Y & " ")
    End Sub

    Private Sub SftChart1_SelectionChanged(ByVal sender As Object, ByVal e As EventArgs) Handles SftChart1.SelectionChanged
        DumpValues("SftChart1.SelectionChanged", e, "SelectedPoints=" & Describe(SftChart1.SelectedPoints) & " ")
    End Sub

    Private Sub SftChart1_FocusedPointChanged(ByVal sender As Object, ByVal e As EventArgs) Handles SftChart1.FocusedPointChanged
        DumpValues("SftChart1.FocusedPointChanged", e, "FocusedPoint=" & Describe(SftChart1.FocusedPoint) & " ")
    End Sub

    Private Sub SftChart1_LegendItemToggling(ByVal sender As Object, ByVal e As LegendItemTogglingEventArgs) Handles SftChart1.LegendItemToggling
        If CheckRefuseHiding.Checked AndAlso e.Series.Name = "Target" AndAlso e.Series.Enabled Then
            e.Cancel = True
            DumpValues("SftChart1.LegendItemToggling (canceled)", e)
        Else
            DumpValues("SftChart1.LegendItemToggling", e)
        End If
    End Sub

    Private Sub SftChart1_GetToolTipText(ByVal sender As Object, ByVal e As ChartToolTipEventArgs) Handles SftChart1.GetToolTipText
        ' DumpValues("SftChart1.GetToolTipText", e)  ' deliberately suppressed, it occurs as the mouse moves
        If CheckToolTips.Checked AndAlso e.HitTestResult.DataPoint IsNot Nothing Then
            Dim p As DataPointClass = e.HitTestResult.DataPoint
            e.Title = e.HitTestResult.Series.Name
            e.Text = p.AxisLabel & ": " & p.YValues(0).ToString("N0") & " units"
        End If
    End Sub

    ' Zooming, scrolling and the cursor

    Private Sub SftChart1_AxisViewChanging(ByVal sender As Object, ByVal e As ViewEventArgs) Handles SftChart1.AxisViewChanging
        DumpValues("SftChart1.AxisViewChanging", e)

        ' e.Cancel = True would keep the view as it is
    End Sub

    Private Sub SftChart1_AxisViewChanged(ByVal sender As Object, ByVal e As ViewEventArgs) Handles SftChart1.AxisViewChanged
        DumpValues("SftChart1.AxisViewChanged", e)
    End Sub

    Private Sub SftChart1_AxisScrollBarClicked(ByVal sender As Object, ByVal e As ScrollBarEventArgs) Handles SftChart1.AxisScrollBarClicked
        DumpValues("SftChart1.AxisScrollBarClicked", e)
    End Sub

    Private Sub SftChart1_CursorPositionChanging(ByVal sender As Object, ByVal e As CursorEventArgs) Handles SftChart1.CursorPositionChanging
        DumpValues("SftChart1.CursorPositionChanging", e)
    End Sub

    Private Sub SftChart1_CursorPositionChanged(ByVal sender As Object, ByVal e As CursorEventArgs) Handles SftChart1.CursorPositionChanged
        DumpValues("SftChart1.CursorPositionChanged", e)
    End Sub

    Private Sub SftChart1_SelectionRangeChanging(ByVal sender As Object, ByVal e As CursorEventArgs) Handles SftChart1.SelectionRangeChanging
        DumpValues("SftChart1.SelectionRangeChanging", e)
    End Sub

    Private Sub SftChart1_SelectionRangeChanged(ByVal sender As Object, ByVal e As CursorEventArgs) Handles SftChart1.SelectionRangeChanged
        DumpValues("SftChart1.SelectionRangeChanged", e)
    End Sub

    ' Annotations

    Private Sub SftChart1_AnnotationSelectionChanged(ByVal sender As Object, ByVal e As AnnotationEventArgs) Handles SftChart1.AnnotationSelectionChanged
        DumpValues("SftChart1.AnnotationSelectionChanged", e, "IsSelected=" & e.Annotation.IsSelected & " ")
    End Sub

    ' The new position is in the annotation's units, here percent of the chart, and can be changed.
    Private Sub SftChart1_AnnotationPositionChanging(ByVal sender As Object, ByVal e As AnnotationPositionChangingEventArgs) Handles SftChart1.AnnotationPositionChanging
        If CheckKeepNote.Checked AndAlso e.Annotation Is note Then
            e.NewLocationX = Math.Max(0, Math.Min(100 - e.NewSizeWidth, e.NewLocationX))
            e.NewLocationY = Math.Max(0, Math.Min(100 - e.NewSizeHeight, e.NewLocationY))
        End If
        DumpValues("SftChart1.AnnotationPositionChanging", e)
    End Sub

    Private Sub SftChart1_AnnotationPositionChanged(ByVal sender As Object, ByVal e As AnnotationEventArgs) Handles SftChart1.AnnotationPositionChanged
        DumpValues("SftChart1.AnnotationPositionChanged", e, "X=" & e.Annotation.X.ToString("0.#") & " Y=" & e.Annotation.Y.ToString("0.#") & " ")
    End Sub

    Private Sub SftChart1_AnnotationTextChanged(ByVal sender As Object, ByVal e As AnnotationEventArgs) Handles SftChart1.AnnotationTextChanged
        DumpValues("SftChart1.AnnotationTextChanged", e, "Text=" & CType(e.Annotation, TextAnnotationClass).Text & " ")
    End Sub

    ' Painting

    ' Customize comes before each new layout, a place to change the chart from the data it holds.
    Private Sub SftChart1_Customize(ByVal sender As Object, ByVal e As EventArgs) Handles SftChart1.Customize
        DumpValues("SftChart1.Customize", e)
    End Sub

    Private Sub SftChart1_PrePaint(ByVal sender As Object, ByVal e As ChartPaintEventArgs) Handles SftChart1.PrePaint
        If CheckPaint.Checked Then
            DumpValues("SftChart1.PrePaint", e)
        End If
    End Sub

    ' e.ChartGraphics draws over the element just painted: after the chart area, a line at the average of the sales.
    Private Sub SftChart1_PostPaint(ByVal sender As Object, ByVal e As ChartPaintEventArgs) Handles SftChart1.PostPaint
        If CheckPaint.Checked Then
            DumpValues("SftChart1.PostPaint", e)
        End If
        Dim area As ChartAreaClass = TryCast(e.ChartElement, ChartAreaClass)
        Dim sales As SeriesClass = SftChart1.Series("Sales")
        If area Is Nothing OrElse sales.Points.Count = 0 OrElse Not sales.Enabled Then
            Return
        End If
        Dim y As Single = e.ChartGraphics.ValueToPixel(area.AxisY, sales.Points.Average(Function(p) p.YValues(0)))
        Dim plot As RectangleF = e.ChartGraphics.GetPlotArea(area)
        Dim size As SizeF = e.ChartGraphics.MeasureString("Average", SftChart1.Font)
        e.ChartGraphics.DrawLine(Color.Firebrick, 2, New PointF(plot.Left, y), New PointF(plot.Right, y))
        e.ChartGraphics.DrawString("Average", SftChart1.Font, Color.Firebrick, New PointF(plot.Right - size.Width - 4, y - size.Height))
    End Sub

    ' Focus

    Private Sub SftChart1_Enter(ByVal sender As Object, ByVal e As EventArgs) Handles SftChart1.Enter
        DumpValues("SftChart1.Enter", e)
    End Sub

    Private Sub SftChart1_Leave(ByVal sender As Object, ByVal e As EventArgs) Handles SftChart1.Leave
        DumpValues("SftChart1.Leave", e)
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
