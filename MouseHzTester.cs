using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.Diagnostics;
using System.Collections.Generic;

namespace MouseHz
{
    public class RawInputMouseForm : Form
    {
        [DllImport("user32.dll")]
        static extern bool RegisterRawInputDevices(RAWINPUTDEVICE[] pRawInputDevices, uint uiNumDevices, uint cbSize);
        
        [StructLayout(LayoutKind.Sequential)]
        internal struct RAWINPUTDEVICE
        {
            public ushort usUsagePage;
            public ushort usUsage;
            public uint dwFlags;
            public IntPtr hwndTarget;
        }

        private const int WM_INPUT = 0x00FF;
        private Label hzLabel;
        private Label peakLabel;
        private Queue<long> timestamps = new Queue<long>();
        private Timer updateTimer;
        private int peakHz = 0;
        private Stopwatch stopwatch = new Stopwatch();

        public RawInputMouseForm()
        {
            this.Text = "Mouse Hz Tester (Native)";
            this.Size = new Size(500, 350);
            this.BackColor = Color.FromArgb(15, 23, 42); 
            this.ForeColor = Color.FromArgb(248, 250, 252);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            Label titleLabel = new Label();
            titleLabel.Text = "Mouse Polling Rate (Native)";
            titleLabel.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            titleLabel.ForeColor = Color.FromArgb(226, 232, 240);
            titleLabel.AutoSize = false;
            titleLabel.Height = 50;
            titleLabel.TextAlign = ContentAlignment.MiddleCenter;
            titleLabel.Dock = DockStyle.Top;
            this.Controls.Add(titleLabel);

            hzLabel = new Label();
            hzLabel.Text = "0";
            hzLabel.Font = new Font("Segoe UI", 72, FontStyle.Bold);
            hzLabel.ForeColor = Color.FromArgb(56, 189, 248);
            hzLabel.AutoSize = false;
            hzLabel.TextAlign = ContentAlignment.MiddleCenter;
            hzLabel.Dock = DockStyle.Fill;
            this.Controls.Add(hzLabel);

            peakLabel = new Label();
            peakLabel.Text = "Peak: 0 Hz | Mueve el ratón en la pantalla";
            peakLabel.Font = new Font("Segoe UI", 12, FontStyle.Regular);
            peakLabel.ForeColor = Color.FromArgb(148, 163, 184);
            peakLabel.AutoSize = false;
            peakLabel.Height = 50;
            peakLabel.TextAlign = ContentAlignment.MiddleCenter;
            peakLabel.Dock = DockStyle.Bottom;
            this.Controls.Add(peakLabel);

            stopwatch.Start();

            // Register Raw Input for Mouse
            RAWINPUTDEVICE[] rid = new RAWINPUTDEVICE[1];
            rid[0].usUsagePage = 0x01; // Desktop
            rid[0].usUsage = 0x02;     // Mouse
            rid[0].dwFlags = 0x00000000; 
            rid[0].hwndTarget = this.Handle;

            RegisterRawInputDevices(rid, (uint)rid.Length, (uint)Marshal.SizeOf(typeof(RAWINPUTDEVICE)));

            updateTimer = new Timer();
            updateTimer.Interval = 15; // smooth updating (~60fps)
            updateTimer.Tick += UpdateTimer_Tick;
            updateTimer.Start();
        }

        private void UpdateTimer_Tick(object sender, EventArgs e)
        {
            long now = stopwatch.ElapsedMilliseconds;
            
            // Retener eventos del último segundo (1000 ms)
            while (timestamps.Count > 0 && (now - timestamps.Peek() > 1000))
            {
                timestamps.Dequeue();
            }

            int currentHz = timestamps.Count;
            hzLabel.Text = currentHz.ToString();

            if (currentHz > peakHz)
            {
                peakHz = currentHz;
                peakLabel.Text = string.Format("Peak: {0} Hz | Mueve el ratón en la pantalla", peakHz);
                
                if (currentHz > 100) {
                    hzLabel.ForeColor = Color.FromArgb(74, 222, 128); // Green effect
                }
            }
            else
            {
                hzLabel.ForeColor = Color.FromArgb(56, 189, 248); // Blue
            }
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_INPUT)
            {
                timestamps.Enqueue(stopwatch.ElapsedMilliseconds);
            }
            base.WndProc(ref m);
        }

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new RawInputMouseForm());
        }
    }
}
