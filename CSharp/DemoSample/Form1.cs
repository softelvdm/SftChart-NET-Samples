using System;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

using Softelvdm.SftChartNET;
using Softelvdm.SftChartNET.Controls;

namespace DemoSample {
    public partial class Form1 : Form {

        private static readonly string[] months = { "Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec" };

        public Form1() {
            InitializeComponent();
            FillCombo(comboPalette, typeof(ChartColorPaletteEnum), sftChart1.Palette);
            FillCombo(comboDarkMode, typeof(DarkModeEnum), sftChart1.DarkMode);
            FillCombo(comboHighContrast, typeof(HighContrastModeEnum), sftChart1.HighContrastMode);
            FillCombo(comboType, typeof(ChartTypeEnum), ChartTypeEnum.Column);
        }

        // On the .NET Framework, a ComboBox in a container keeps its old font when the window moves to a monitor with another
        // scale. Setting another font and then the inherited one again makes it use the new one.
        private void Form1_DpiChanged(object sender, DpiChangedEventArgs e) {
            BeginInvoke(new MethodInvoker(delegate {
                foreach (ComboBox c in groupOptions.Controls.OfType<ComboBox>()) {
                    using (System.Drawing.Font other = new System.Drawing.Font(Font.FontFamily, Font.Size + 1, Font.Style, Font.Unit)) {
                        c.Font = other;
                        c.Font = null;
                    }
                }
            }));
        }

        private void FillCombo(ComboBox combo, Type enumType, object current) {
            foreach (object value in Enum.GetValues(enumType))
                combo.Items.Add(value);
            combo.SelectedItem = current;
        }

        // Chart types

        private void comboType_SelectedIndexChanged(object sender, EventArgs e) {
            ChartTypeEnum type = (ChartTypeEnum)comboType.SelectedItem;
            DescriptionAttribute description = (DescriptionAttribute)Attribute.GetCustomAttribute(typeof(ChartTypeEnum).GetField(type.ToString()), typeof(DescriptionAttribute));
            labelDescription.Text = description != null ? description.Description : "";
            Fill(type);
            ApplyOptions();
        }

        private SeriesClass AddSeries(string name, ChartTypeEnum type) {
            SeriesClass s = sftChart1.Series.Add(name);
            s.ChartType = type;
            return s;
        }

        // Each chart type gets data of the kind it shows: values by category, pairs of values, prices, samples or a grid.
        private void Fill(ChartTypeEnum type) {
            ChartAreaClass area = sftChart1.ChartAreas[0];
            sftChart1.Series.Clear();
            sftChart1.Titles.Clear();
            area.AxisX.Title = "";
            area.AxisY.Title = "";
            area.AxisY.IsReversed = false;
            area.AxisY.CustomLabels.Clear();
            Random rnd = new Random(7);
            switch (type) {
                case ChartTypeEnum.Pie:
                case ChartTypeEnum.Doughnut: {
                        SeriesClass s = AddSeries("Sales", type);
                        string[] regions = { "North", "South", "East", "West", "Central" };
                        double[] shares = { 38, 24, 17, 13, 8 };
                        for (int i = 0; i < regions.Length; ++i)
                            s.Points.AddXY(regions[i], shares[i]);
                        sftChart1.Titles.Add("Sales by Region");
                        break;
                    }
                case ChartTypeEnum.Funnel:
                case ChartTypeEnum.Pyramid: {
                        SeriesClass s = AddSeries("Customers", type);
                        s.Label = "#AXISLABEL: #VALY{N0}";
                        string[] stages = { "Visits", "Leads", "Offers", "Orders", "Repeat orders" };
                        double[] counts = { 5000, 2600, 1300, 700, 260 };
                        for (int i = 0; i < stages.Length; ++i)
                            s.Points.AddXY(stages[i], counts[i]);
                        sftChart1.Titles.Add("Sales Funnel");
                        break;
                    }
                case ChartTypeEnum.Point:
                    for (int k = 0; k < 2; ++k) {
                        SeriesClass s = AddSeries(k == 0 ? "Plant A" : "Plant B", type);
                        for (int i = 0; i < 60; ++i) {
                            double hours = 10 + rnd.NextDouble() * 30;
                            s.Points.AddXY(hours, 20 + hours * (1.2 + k * 0.4) + (rnd.NextDouble() - 0.5) * 18);
                        }
                    }
                    sftChart1.Titles.Add("Output by Hours Worked");
                    area.AxisX.Title = "Hours";
                    area.AxisY.Title = "Units";
                    break;
                case ChartTypeEnum.Bubble: {
                        string[] products = { "Product A", "Product B", "Product C" };
                        foreach (string product in products) {
                            SeriesClass s = AddSeries(product, type);
                            for (int i = 0; i < 6; ++i)
                                s.Points.AddXY(Math.Round(2 + rnd.NextDouble() * 18, 1), Math.Round(5 + rnd.NextDouble() * 40, 1), Math.Round(1 + rnd.NextDouble() * 9));
                        }
                        sftChart1.Titles.Add("Growth, Market Share and Revenue");
                        area.AxisX.Title = "Growth (%)";
                        area.AxisY.Title = "Market share (%)";
                        break;
                    }
                case ChartTypeEnum.Range:
                case ChartTypeEnum.SplineRange:
                case ChartTypeEnum.RangeColumn: {
                        SeriesClass s = AddSeries("Temperature", type);
                        for (int i = 0; i < 12; ++i) {
                            double mid = 12 + 10 * Math.Sin((i - 3) / 12.0 * 2 * Math.PI);
                            s.Points.AddXY(months[i], Math.Round(mid - 4 - rnd.NextDouble() * 2, 1), Math.Round(mid + 4 + rnd.NextDouble() * 2, 1));
                        }
                        sftChart1.Titles.Add("Daily Low and High Temperatures");
                        area.AxisY.Title = "Celsius";
                        break;
                    }
                case ChartTypeEnum.RangeBar: {
                        SeriesClass s = AddSeries("Tasks", type);
                        s.YValueType = ChartValueTypeEnum.Date;
                        string[] tasks = { "Design", "Build", "Test", "Document", "Release" };
                        DateTime start = new DateTime(2026, 1, 5);
                        for (int i = 0; i < tasks.Length; ++i)
                            s.Points.AddXY(tasks[i], start.AddDays(i * 9).ToOADate(), start.AddDays(i * 9 + 12).ToOADate());
                        sftChart1.Titles.Add("Project Plan");
                        break;
                    }
                case ChartTypeEnum.Stock:
                case ChartTypeEnum.Candlestick:
                case ChartTypeEnum.Renko:
                case ChartTypeEnum.ThreeLineBreak:
                case ChartTypeEnum.Kagi:
                case ChartTypeEnum.PointAndFigure: {
                        // high, low, open and close of each day
                        SeriesClass s = AddSeries("Price", type);
                        int days = type == ChartTypeEnum.Stock || type == ChartTypeEnum.Candlestick ? 60 : 200;
                        double close = 100;
                        DateTime day = new DateTime(2026, 3, 2);
                        for (int i = 0; i < days; ++i, day = day.AddDays(1)) {
                            double open = close + (rnd.NextDouble() - 0.5) * 2;
                            close = open + (rnd.NextDouble() - 0.48) * 4;
                            s.Points.AddXY(day, Math.Max(open, close) + rnd.NextDouble() * 1.5, Math.Min(open, close) - rnd.NextDouble() * 1.5, open, close);
                        }
                        sftChart1.Titles.Add("Share Price");
                        break;
                    }
                case ChartTypeEnum.Radar: {
                        string[] qualities = { "Speed", "Power", "Range", "Comfort", "Price", "Safety" };
                        for (int k = 0; k < 2; ++k) {
                            SeriesClass s = AddSeries(k == 0 ? "Model A" : "Model B", type);
                            s.Circular.DrawingStyle = k == 0 ? CircularDrawingStyleEnum.Area : CircularDrawingStyleEnum.Line;
                            s.BorderWidth = 2;
                            foreach (string quality in qualities)
                                s.Points.AddXY(quality, Math.Round(3 + rnd.NextDouble() * 7, 1));
                        }
                        sftChart1.Titles.Add("Two Models Compared");
                        break;
                    }
                case ChartTypeEnum.Polar: {
                        SeriesClass s = AddSeries("Signal", type);
                        s.BorderWidth = 2;
                        for (int angle = 0; angle < 360; angle += 5)
                            s.Points.AddXY(angle, Math.Round(Math.Abs(Math.Sin(3 * angle * Math.PI / 180)) * 10, 2));
                        sftChart1.Titles.Add("Antenna Pattern");
                        break;
                    }
                case ChartTypeEnum.ErrorBar: {
                        // the error bars stand on columns of the mean values; each has the mean, the lower and the upper value
                        SeriesClass mean = AddSeries("Mean", ChartTypeEnum.Column);
                        SeriesClass errors = AddSeries("Error", type);
                        for (int i = 0; i < 6; ++i) {
                            double v = Math.Round(30 + rnd.NextDouble() * 50, 1), error = Math.Round(3 + rnd.NextDouble() * 8, 1);
                            mean.Points.AddXY(months[i], v);
                            errors.Points.AddXY(months[i], v, v - error, v + error);
                        }
                        sftChart1.Titles.Add("Measurements with Their Error");
                        break;
                    }
                case ChartTypeEnum.BoxPlot: {
                        // each point holds the samples of a group; the chart finds the quartiles, whiskers and outliers
                        SeriesClass s = AddSeries("Delivery times", type);
                        s.BoxPlot.FromSamples = true;
                        for (int i = 0; i < 5; ++i) {
                            double[] samples = new double[40];
                            for (int j = 0; j < samples.Length; ++j)
                                samples[j] = Math.Round(20 + i * 6 + (rnd.NextDouble() + rnd.NextDouble() + rnd.NextDouble() - 1.5) * 12 + (j == 0 ? 25 : 0), 1);
                            s.Points.AddXY("Week " + (i + 1), samples);
                        }
                        sftChart1.Titles.Add("Delivery Times by Week");
                        area.AxisY.Title = "Hours";
                        break;
                    }
                case ChartTypeEnum.Waterfall: {
                        SeriesClass s = AddSeries("Cash", type);
                        string[] steps = { "Start", "Sales", "Costs", "Taxes", "Other", "End" };
                        double[] amounts = { 120, 80, -60, -25, 15, 0 };
                        for (int i = 0; i < steps.Length; ++i)
                            s.Points.AddXY(steps[i], amounts[i]);
                        s.Points[steps.Length - 1].IsTotal = true;
                        sftChart1.Titles.Add("Cash Flow");
                        break;
                    }
                case ChartTypeEnum.Histogram: {
                        // the chart counts how many of the values fall into each interval
                        SeriesClass s = AddSeries("Heights", type);
                        double[] heights = new double[2000];
                        for (int i = 0; i < heights.Length; ++i)
                            heights[i] = 170 + (rnd.NextDouble() + rnd.NextDouble() + rnd.NextDouble() + rnd.NextDouble() - 2) * 20;
                        s.SetYValues(heights);
                        sftChart1.Titles.Add("Heights of 2,000 People");
                        area.AxisX.Title = "Centimeters";
                        break;
                    }
                case ChartTypeEnum.Pareto: {
                        SeriesClass s = AddSeries("Defects", type);
                        string[] causes = { "Scratches", "Dents", "Paint", "Wiring", "Labels", "Other" };
                        double[] defects = { 18, 64, 9, 31, 5, 12 };
                        for (int i = 0; i < causes.Length; ++i)
                            s.Points.AddXY(causes[i], defects[i]);
                        sftChart1.Titles.Add("Defects by Cause");
                        break;
                    }
                case ChartTypeEnum.Heatmap: {
                        // X is the hour, Y the day and the value the cell's color
                        SeriesClass s = AddSeries("Calls", type);
                        s.Heatmap.ShowValues = true;
                        s.LabelFormat = "N0";
                        string[] days = { "Mon", "Tue", "Wed", "Thu", "Fri" };
                        for (int day = 0; day < days.Length; ++day) {
                            for (int hour = 8; hour <= 17; ++hour)
                                s.Points.AddXY(hour, day + 1, Math.Round(20 + 60 * Math.Exp(-Math.Pow(hour - 12.5, 2) / 8) + rnd.NextDouble() * 15));
                            area.AxisY.CustomLabels.Add(day + 0.5, day + 1.5, days[day], 0);
                        }
                        area.AxisY.IsReversed = true;
                        sftChart1.Titles.Add("Calls by Hour and Day");
                        area.AxisX.Title = "Hour";
                        break;
                    }
                default: {
                        // the line, column, bar and area types, stacked or not
                        string[] years = { "2024", "2025", "2026" };
                        for (int k = 0; k < years.Length; ++k) {
                            SeriesClass s = AddSeries(years[k], type);
                            for (int i = 0; i < 6; ++i)
                                s.Points.AddXY(months[i], Math.Round(40 + 30 * Math.Sin(i / 2.0 + k) + rnd.NextDouble() * 25));
                        }
                        sftChart1.Titles.Add("Sales by Month");
                        break;
                    }
            }
        }

        // Options

        private void ApplyOptions() {
            ChartAreaClass area = sftChart1.ChartAreas[0];
            area.Area3DStyle.Enable3D = check3D.Checked;
            area.IsUserZoomEnabled = checkZoom.Checked;
            if (!checkZoom.Checked) {
                area.AxisX.ScaleView.ZoomReset(0);
                area.AxisY.ScaleView.ZoomReset(0);
            }
            area.Crosshair.Enabled = checkCrosshair.Checked;
            sftChart1.Legends[0].Visible = checkLegend.Checked;
            sftChart1.AutoToolTips = checkToolTips.Checked;
            sftChart1.Animation = checkAnimation.Checked;
            foreach (SeriesClass s in sftChart1.Series) {
                s.IsValueShownAsLabel = checkLabels.Checked;
                s.MarkerStyle = checkMarkers.Checked ? MarkerStyleEnum.Circle : MarkerStyleEnum.None;
            }
        }

        private void option_CheckedChanged(object sender, EventArgs e) {
            ApplyOptions();
        }

        private void comboPalette_SelectedIndexChanged(object sender, EventArgs e) {
            sftChart1.Palette = (ChartColorPaletteEnum)comboPalette.SelectedItem;
        }

        private void comboDarkMode_SelectedIndexChanged(object sender, EventArgs e) {
            sftChart1.DarkMode = (DarkModeEnum)comboDarkMode.SelectedItem;
        }

        private void comboHighContrast_SelectedIndexChanged(object sender, EventArgs e) {
            sftChart1.HighContrastMode = (HighContrastModeEnum)comboHighContrast.SelectedItem;
        }

        // Output

        // The chart prints on one page in light colors, laid out for the printer the user chooses.
        private void buttonPreview_Click(object sender, EventArgs e) {
            sftChart1.ShowPrintPreview();
        }

        private void buttonSave_Click(object sender, EventArgs e) {
            using (SaveFileDialog dialog = new SaveFileDialog()) {
                dialog.Filter = "PNG image (*.png)|*.png|JPEG image (*.jpg)|*.jpg|SVG drawing (*.svg)|*.svg|PDF document (*.pdf)|*.pdf|Enhanced metafile (*.emf)|*.emf";
                dialog.FileName = "Chart";
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;
                ChartImageFormatEnum[] formats = { ChartImageFormatEnum.Png, ChartImageFormatEnum.Jpeg, ChartImageFormatEnum.Svg, ChartImageFormatEnum.Pdf, ChartImageFormatEnum.EmfDual };
                try {
                    sftChart1.SaveImage(dialog.FileName, formats[dialog.FilterIndex - 1]);
                } catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException) {
                    MessageBox.Show(this, "The chart could not be saved.\r\n\r\n" + ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        // a bitmap and an enhanced metafile, unless another program keeps the clipboard open
        private void buttonCopy_Click(object sender, EventArgs e) {
            try {
                sftChart1.CopyToClipboard();
            } catch (ExternalException ex) {
                MessageBox.Show(this, "The chart could not be copied.\r\n\r\n" + ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // the values of all series in a table, as screen readers can read them
        private void buttonTable_Click(object sender, EventArgs e) {
            sftChart1.ShowDataTable();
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
