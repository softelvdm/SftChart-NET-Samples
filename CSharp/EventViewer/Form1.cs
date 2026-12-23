using System;
using System.Collections;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;

using Softelvdm.SftChartNET;

namespace EventViewer {
    public partial class Form1 : Form {

        // the note the user can move, resize and edit
        private RectangleAnnotationClass note;

        public Form1() {
            InitializeComponent();

            // The title, the two series and the cursor and zoom settings come from the designer, the values and the annotations from here.
            string[] months = { "Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec" };
            Random rnd = new Random(5);
            SeriesClass sales = sftChart1.Series["Sales"];
            SeriesClass target = sftChart1.Series["Target"];
            for (int i = 0; i < months.Length; ++i) {
                sales.Points.AddXY(months[i], Math.Round(60 + 25 * Math.Sin(i / 2.0) + rnd.NextDouble() * 20));
                target.Points.AddXY(months[i], 60 + i * 2);
            }

            // a callout at the best month, whose text can be edited with a double-click
            DataPointClass best = sales.Points.OrderByDescending(p => p.YValues[0]).First();
            CalloutAnnotationClass callout = new CalloutAnnotationClass();
            callout.Text = "Best month";
            callout.AnchorDataPoint = best;
            callout.AllowSelecting = true;
            callout.AllowTextEditing = true;
            sftChart1.Annotations.Add(callout);

            // a note placed in percent of the chart
            note = new RectangleAnnotationClass();
            note.Text = "Drag me";
            note.X = 3;
            note.Y = 12;
            note.Width = 14;
            note.Height = 9;
            note.AllowSelecting = true;
            note.AllowMoving = true;
            note.AllowResizing = true;
            note.AllowTextEditing = true;
            sftChart1.Annotations.Add(note);
        }

        private string strLastEvent = "";
        private bool fLastEventDup = false;

        // This is a small helper routine to show all properties and fields of an object
        private void DumpValues(string title, object o, string extra = "") {

            string s = extra;

            if (strLastEvent == title) {
                if (!fLastEventDup) {
                    s = "Additional " + title + " events ... now suppressed";
                    fLastEventDup = true;
                } else
                    return;
            } else {
                strLastEvent = title;
                fLastEventDup = false;

                PropertyInfo[] api = o.GetType().GetProperties();
                foreach (PropertyInfo pi in api)
                    s += pi.Name + "=" + Describe(pi.GetValue(o, new object[] { })) + " ";
                FieldInfo[] afi = o.GetType().GetFields();
                foreach (FieldInfo fi in afi)
                    s += fi.Name + "=" + Describe(fi.GetValue(o)) + " ";
            }

            ListViewItem item = listView1.Items.Add(new ListViewItem(new string[] { title, s }));
            listView1.SelectedItems.Clear();
            item.Selected = true;
            item.EnsureVisible();
        }

        // Chart elements show their names, data points their category and values.
        private string Describe(object value) {
            if (value == null)
                return "null";
            if (value is string)
                return (string)value;
            if (value is ChartPointClass) {
                ChartPointClass point = (ChartPointClass)value;
                return point.Series.Name + "[" + point.Index + "]";
            }
            if (value is DataPointClass) {
                DataPointClass p = (DataPointClass)value;
                return (p.AxisLabel != "" ? p.AxisLabel : p.XValue.ToString()) + ": " + string.Join(", ", p.YValues);
            }
            if (value is AxisClass)
                return ((AxisClass)value).Name;
            if (value is AnnotationClass)
                return value.GetType().Name;
            if (value is ChartNamedElementClass)
                return ((ChartNamedElementClass)value).Name;
            if (value is ChartGraphicsClass)
                return "(graphics)";
            if (value is IEnumerable)
                return "{" + string.Join(", ", ((IEnumerable)value).Cast<object>().Select(Describe)) + "}";
            return value.ToString();
        }

        private void buttonClear_Click(object sender, EventArgs e) {
            listView1.Items.Clear();
            strLastEvent = "";
            fLastEventDup = false;
        }

        // Pointing

        // HitTest tells what is at a position: a point, a legend item, an axis, a title and so on.
        private void sftChart1_MouseClick(object sender, MouseEventArgs e) {
            DumpValues("sftChart1.MouseClick", sftChart1.HitTest(e.X, e.Y), "X=" + e.X + " Y=" + e.Y + " ");
        }

        private void sftChart1_SelectionChanged(object sender, EventArgs e) {
            DumpValues("sftChart1.SelectionChanged", e, "SelectedPoints=" + Describe(sftChart1.SelectedPoints) + " ");
        }

        private void sftChart1_FocusedPointChanged(object sender, EventArgs e) {
            DumpValues("sftChart1.FocusedPointChanged", e, "FocusedPoint=" + Describe(sftChart1.FocusedPoint) + " ");
        }

        private void sftChart1_LegendItemToggling(object sender, LegendItemTogglingEventArgs e) {
            if (checkRefuseHiding.Checked && e.Series.Name == "Target" && e.Series.Enabled) {
                e.Cancel = true;
                DumpValues("sftChart1.LegendItemToggling (canceled)", e);
            } else
                DumpValues("sftChart1.LegendItemToggling", e);
        }

        private void sftChart1_GetToolTipText(object sender, ChartToolTipEventArgs e) {
            // DumpValues("sftChart1.GetToolTipText", e);  // deliberately suppressed, it occurs as the mouse moves
            if (checkToolTips.Checked && e.HitTestResult.DataPoint != null) {
                DataPointClass p = e.HitTestResult.DataPoint;
                e.Title = e.HitTestResult.Series.Name;
                e.Text = p.AxisLabel + ": " + p.YValues[0].ToString("N0") + " units";
            }
        }

        // Zooming, scrolling and the cursor

        private void sftChart1_AxisViewChanging(object sender, ViewEventArgs e) {
            DumpValues("sftChart1.AxisViewChanging", e);

            // e.Cancel = true; would keep the view as it is
        }

        private void sftChart1_AxisViewChanged(object sender, ViewEventArgs e) {
            DumpValues("sftChart1.AxisViewChanged", e);
        }

        private void sftChart1_AxisScrollBarClicked(object sender, ScrollBarEventArgs e) {
            DumpValues("sftChart1.AxisScrollBarClicked", e);
        }

        private void sftChart1_CursorPositionChanging(object sender, CursorEventArgs e) {
            DumpValues("sftChart1.CursorPositionChanging", e);
        }

        private void sftChart1_CursorPositionChanged(object sender, CursorEventArgs e) {
            DumpValues("sftChart1.CursorPositionChanged", e);
        }

        private void sftChart1_SelectionRangeChanging(object sender, CursorEventArgs e) {
            DumpValues("sftChart1.SelectionRangeChanging", e);
        }

        private void sftChart1_SelectionRangeChanged(object sender, CursorEventArgs e) {
            DumpValues("sftChart1.SelectionRangeChanged", e);
        }

        // Annotations

        private void sftChart1_AnnotationSelectionChanged(object sender, AnnotationEventArgs e) {
            DumpValues("sftChart1.AnnotationSelectionChanged", e, "IsSelected=" + e.Annotation.IsSelected + " ");
        }

        // The new position is in the annotation's units, here percent of the chart, and can be changed.
        private void sftChart1_AnnotationPositionChanging(object sender, AnnotationPositionChangingEventArgs e) {
            if (checkKeepNote.Checked && e.Annotation == note) {
                e.NewLocationX = Math.Max(0, Math.Min(100 - e.NewSizeWidth, e.NewLocationX));
                e.NewLocationY = Math.Max(0, Math.Min(100 - e.NewSizeHeight, e.NewLocationY));
            }
            DumpValues("sftChart1.AnnotationPositionChanging", e);
        }

        private void sftChart1_AnnotationPositionChanged(object sender, AnnotationEventArgs e) {
            DumpValues("sftChart1.AnnotationPositionChanged", e, "X=" + e.Annotation.X.ToString("0.#") + " Y=" + e.Annotation.Y.ToString("0.#") + " ");
        }

        private void sftChart1_AnnotationTextChanged(object sender, AnnotationEventArgs e) {
            DumpValues("sftChart1.AnnotationTextChanged", e, "Text=" + ((TextAnnotationClass)e.Annotation).Text + " ");
        }

        // Painting

        // Customize comes before each new layout, a place to change the chart from the data it holds.
        private void sftChart1_Customize(object sender, EventArgs e) {
            DumpValues("sftChart1.Customize", e);
        }

        private void sftChart1_PrePaint(object sender, ChartPaintEventArgs e) {
            if (checkPaint.Checked)
                DumpValues("sftChart1.PrePaint", e);
        }

        // e.ChartGraphics draws over the element just painted: after the chart area, a line at the average of the sales.
        private void sftChart1_PostPaint(object sender, ChartPaintEventArgs e) {
            if (checkPaint.Checked)
                DumpValues("sftChart1.PostPaint", e);
            ChartAreaClass area = e.ChartElement as ChartAreaClass;
            SeriesClass sales = sftChart1.Series["Sales"];
            if (area == null || sales.Points.Count == 0 || !sales.Enabled)
                return;
            float y = e.ChartGraphics.ValueToPixel(area.AxisY, sales.Points.Average(p => p.YValues[0]));
            RectangleF plot = e.ChartGraphics.GetPlotArea(area);
            SizeF size = e.ChartGraphics.MeasureString("Average", sftChart1.Font);
            e.ChartGraphics.DrawLine(Color.Firebrick, 2, new PointF(plot.Left, y), new PointF(plot.Right, y));
            e.ChartGraphics.DrawString("Average", sftChart1.Font, Color.Firebrick, new PointF(plot.Right - size.Width - 4, y - size.Height));
        }

        // Focus

        private void sftChart1_Enter(object sender, EventArgs e) {
            DumpValues("sftChart1.Enter", e);
        }

        private void sftChart1_Leave(object sender, EventArgs e) {
            DumpValues("sftChart1.Leave", e);
        }

        // Windows Forms on .NET Framework lays out a form that opens on a monitor whose scaling differs from the primary monitor's
        // for the primary monitor and never scales it; the message it missed makes it scale for the monitor the window is on.
        protected override void OnLoad(EventArgs e) {
            base.OnLoad(e);
            int dpi = (int)GetDpiForWindow(Handle);
            if (dpi != DeviceDpi) {
                float factor = dpi / (float)DeviceDpi;
                RECT bounds = new RECT { left = Left, top = Top, right = Left + (int)Math.Round(Width * factor), bottom = Top + (int)Math.Round(Height * factor) };
                SendMessage(Handle, WM_DPICHANGED, (IntPtr)(dpi << 16 | dpi), ref bounds);
            }
        }

        private const int WM_DPICHANGED = 0x02E0;
        [StructLayout(LayoutKind.Sequential)]
        private struct RECT { public int left, top, right, bottom; }
        [DllImport("user32.dll")]
        private static extern uint GetDpiForWindow(IntPtr hwnd);
        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hwnd, int msg, IntPtr wParam, ref RECT lParam);
    }
}
