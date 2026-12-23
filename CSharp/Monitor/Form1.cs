using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

using Softelvdm.SftChartNET;

namespace Monitor {
    public partial class Form1 : Form {

        // the choices of comboWindow in seconds (0 shows everything), comboRate in values per second and comboHistory in values
        private readonly double[] windows = { 10, 30, 60, 300, 0 };
        private readonly int[] rates = { 10, 100, 1000 };
        private readonly int[] histories = { 10000, 100000, 1000000 };

        private SeriesClass temperature, humidity, pressure;
        private bool paused;

        // the simulated sensors
        private readonly Random rnd = new Random(11);
        private DateTime start, next;
        private double temperatureValue = 21, humidityValue = 45, pressureValue = 1013;

        public Form1() {
            InitializeComponent();

            // The series, axes, crosshair and zoom come from the designer.
            temperature = sftChart1.Series["Temperature"];
            humidity = sftChart1.Series["Humidity"];
            pressure = sftChart1.Series["Pressure"];

            // The view of the X axis is a number of seconds that follows the newest values.
            AxisScaleViewClass view = sftChart1.ChartAreas[0].AxisX.ScaleView;
            view.SizeType = IntervalTypeEnum.Seconds;
            view.FollowNewest = true;

            comboWindow.SelectedIndex = 1;
            comboRate.SelectedIndex = 1;
            comboHistory.SelectedIndex = 1;

            start = next = DateTime.Now;
            timer1.Start();
        }

        // New values

        // Each tick adds the values due since the last one, at most a second's worth, so a busy machine skips values instead of falling behind.
        private void timer1_Tick(object sender, EventArgs e) {
            DateTime now = DateTime.Now;
            int rate = rates[comboRate.SelectedIndex];
            TimeSpan step = TimeSpan.FromTicks(TimeSpan.TicksPerSecond / rate);
            if (now - next > TimeSpan.FromSeconds(1))
                next = now - TimeSpan.FromSeconds(1);
            double scale = Math.Sqrt(10.0 / rate);
            for (; next <= now; next += step) {
                double t = (next - start).TotalSeconds;
                temperatureValue += (rnd.NextDouble() - 0.5) * 0.2 * scale + (21 + 2 * Math.Sin(t / 20) - temperatureValue) * 0.02 * scale * scale;
                humidityValue += (rnd.NextDouble() - 0.5) * 0.5 * scale + (45 + 5 * Math.Cos(t / 45) - humidityValue) * 0.02 * scale * scale;
                pressureValue += (rnd.NextDouble() - 0.5) * 0.08 * scale + (1013 - pressureValue) * 0.01 * scale * scale;
                temperature.Append(next, temperatureValue);
                humidity.Append(next, humidityValue);
                pressure.Append(next, pressureValue);
            }
            labelValues.Text = "Temperature: " + temperatureValue.ToString("0.0") + " C      Humidity: " + humidityValue.ToString("0.0") +
                " %      Pressure: " + pressureValue.ToString("0.0") + " hPa";
            labelCount.Text = temperature.ValueCount.ToString("N0") + " values per sensor";
        }

        // Pause and resume

        // While paused, values keep arriving but the view keeps the range it shows, also before the values fill the window or when it shows everything;
        // the scroll bar and the mouse go back through the history.
        private void Pause() {
            AxisScaleViewClass view = sftChart1.ChartAreas[0].AxisX.ScaleView;
            if (paused)
                return;
            paused = true;
            if (view.ViewMaximum > view.ViewMinimum)
                view.Zoom(view.ViewMinimum, view.ViewMaximum - view.ViewMinimum, IntervalTypeEnum.Number, false);
            view.FollowNewest = false;
            buttonPause.Text = "&Resume";
        }

        private void Resume() {
            paused = false;
            ShowWindow();
            buttonPause.Text = "&Pause";
        }

        private void buttonPause_Click(object sender, EventArgs e) {
            if (paused)
                Resume();
            else
                Pause();
        }

        // Zooming or scrolling with the mouse, the keyboard or the scroll bar pauses, so the view the user chose stays.
        private void sftChart1_AxisViewChanging(object sender, ViewEventArgs e) {
            Pause();
        }

        // Options

        private void ShowWindow() {
            AxisScaleViewClass view = sftChart1.ChartAreas[0].AxisX.ScaleView;
            double seconds = windows[comboWindow.SelectedIndex];
            view.Position = double.NaN;
            view.SizeType = IntervalTypeEnum.Seconds;
            view.Size = seconds > 0 ? seconds : double.NaN;
            view.FollowNewest = true;
            sftChart1.ChartAreas[0].AxisY.ScaleView.ZoomReset(0);
        }

        private void comboWindow_SelectedIndexChanged(object sender, EventArgs e) {
            if (paused)
                Resume();
            else
                ShowWindow();
        }

        private void comboRate_SelectedIndexChanged(object sender, EventArgs e) {
            next = DateTime.Now;
        }

        // Append keeps the newest MaxPoints values of each series.
        private void comboHistory_SelectedIndexChanged(object sender, EventArgs e) {
            foreach (SeriesClass s in new SeriesClass[] { temperature, humidity, pressure })
                s.MaxPoints = histories[comboHistory.SelectedIndex];
        }

        // Screen readers hear the newest values every few seconds.
        private void checkAnnounce_CheckedChanged(object sender, EventArgs e) {
            sftChart1.LiveAnnouncements = checkAnnounce.Checked;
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
