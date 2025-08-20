using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace BotClick
{


    public partial class Form1 : Form
    {
        [DllImport("user32.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.StdCall)]
        public static extern void mouse_event(int dwFlags, int dx, int dy, int cButtons, int dwExtraInfo);

        [DllImport("user32")]
        public static extern int SetCursorPos(int x, int y);
        [DllImport("user32")]
        public static extern bool GetCursorPos(out Point lppoint);
        [DllImport("user32")]
        public static extern int GetAsyncKeyState(Keys vkeys);

        [DllImport("user32")]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool SetForegroundWindow(IntPtr hWnd);

        [DllImport("user32", EntryPoint = "FindWindow", SetLastError = true)]
        public static extern IntPtr FindWindow(IntPtr ZeroOnly, string lblWindowsName);



        #region Fields
        private const int MOUSEEVENTF_LEFTDOWN = 0x0002; /* left button down */
        private const int MOUSEEVENTF_LEFTUP = 0x0004; /* left button up */


        //private const int MOUSEEVENTF_MOVE = 0x0001; /* mouse move */
        //private const int MOUSEEVENTF_RIGHTDOWN = 0x0008; /* right button down */
        //private const int MOUSEEVENTF_RIGHTUP = 0x0010; /* right button up */
        //private const int MOUSEEVENTF_MIDDLEDOWN = 0x0020; /* middle button down */
        //private const int MOUSEEVENTF_MIDDLEUP = 0x0040; /* middle button up */
        //private const int MOUSEEVENTF_XDOWN = 0x0080; /* x button down */
        //private const int MOUSEEVENTF_XUP = 0x0100; /* x button down */
        //private const int MOUSEEVENTF_WHEEL = 0x0800; /* wheel button rolled */
        //private const int MOUSEEVENTF_VIRTUALDESK = 0x4000; /* map to entire virtual desktop */
        //private const int MOUSEEVENTF_ABSOLUTE = 0x8000; /* absolute move */


        #endregion


        public Form1()
        {
            InitializeComponent();
            this.KeyPreview = true;
            this.KeyPress += new KeyPressEventHandler(Form1_KeyPress);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            timer1.Start();
        }


        private void timer1_Tick(object sender, EventArgs e)
        {
            Point curser = new Point();
            GetCursorPos(out curser);
            int x = curser.X;
            int y = curser.Y;
            lblPointX.Text = x.ToString();
            lblPointY.Text = y.ToString();
        }



        public void DoMouseClick()
        {


            int x = Convert.ToInt32(txtpointX.Text);
            int y = Convert.ToInt32(txtPointY.Text);
            IntPtr pointter = FindWindow(new IntPtr(0), txtTitleName.Text);
            SetForegroundWindow(pointter);
            SetCursorPos(x, y);


            mouse_event(MOUSEEVENTF_LEFTDOWN | MOUSEEVENTF_LEFTUP, x, y, 0, 0);


            pointter = FindWindow(new IntPtr(0), "Form1");
            SetCursorPos(200, 200);
            SetForegroundWindow(pointter);
            Application.DoEvents();


        }

        private void button1_Click(object sender, EventArgs e)
        {

            lblStatus.Text = "Start";
            timer3.Start();
        }

        private void timer3_Tick(object sender, EventArgs e)
        {
            DoMouseClick();

        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {

                txtpointX.Text = lblPointX.Text;
                txtPointY.Text = lblPointY.Text;
                lblStatus.Text = "Start";
                timer3.Enabled = true;
                timer3.Start();
            }



            if (e.KeyCode == Keys.F5)
            {
                if (timer3.Enabled == true)
                {
                    lblStatus.Text = "Stop";
                    timer3.Enabled = false;
                    timer3.Stop();
                }


            }
        }

        private void Form1_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void Form1_MouseClick(object sender, MouseEventArgs e)
        {

            if (e.Button == System.Windows.Forms.MouseButtons.Right)
            {
                if (timer3.Enabled == true)
                {
                    lblStatus.Text = "Stop";
                    timer3.Enabled = false;
                    timer3.Stop();
                }
            }
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            if (timRefreshUrl.Enabled == true)
            {
                lblloadStatus.Text = "Stop";
                timRefreshUrl.Enabled = false;
                timRefreshUrl.Stop();
            }
            else
            {
                lblloadStatus.Text = "Start";
                timRefreshUrl.Enabled = true;
                timRefreshUrl.Start();
            }

        }


        public delegate void SayHiDelegate(int countPage);
        private void timRefreshUrl_Tick(object sender, EventArgs e)
        {
            Thread t = new Thread(new ThreadStart(SayHiThread));
            t.IsBackground = true;
            t.Start();
        }


        private void SayHiThread()
        {
            Invoke(new SayHiDelegate(SayHi), new object[] { 1 });
            //  lblCount.Text = Convert.ToString(Convert.ToInt64(lblCount.Text) + 1);
        }

        private void SayHi(int countPage)
        {
            webBrowser1.ScriptErrorsSuppressed = true;
            webBrowser1.Navigate(txtUrl.Text);
            webBrowser1.Refresh();

            webBrowser2.ScriptErrorsSuppressed = true;
            webBrowser2.Navigate(txtUrl.Text);
            webBrowser2.Refresh();




            webBrowser3.ScriptErrorsSuppressed = true;
            webBrowser3.Navigate(txtUrl.Text);
            webBrowser3.Refresh();

            webBrowser4.ScriptErrorsSuppressed = true;
            webBrowser4.Navigate(txtUrl.Text);
            webBrowser4.Refresh();

            webBrowser5.ScriptErrorsSuppressed = true;
            webBrowser5.Navigate(txtUrl.Text);
            webBrowser5.Refresh();

            webBrowser6.ScriptErrorsSuppressed = true;
            webBrowser6.Navigate(txtUrl.Text);
            webBrowser6.Refresh();

            webBrowser7.ScriptErrorsSuppressed = true;
            webBrowser7.Navigate(txtUrl.Text);
            webBrowser7.Refresh();


            lblCount.Text = Convert.ToString(Convert.ToInt64(lblCount.Text) + countPage);
        }


        private void btnGo_Click(object sender, EventArgs e)
        {
            webBrowser1.Navigate(txtUrl.Text);
            webBrowser1.Refresh();

        }

        private void webBrowser1_NewWindow(object sender, CancelEventArgs e)
        {

        }

        private void webBrowser1_LocationChanged(object sender, EventArgs e)
        {
            txtUrl.Text = webBrowser1.Url.ToString();
        }

        private void webBrowser1_Navigated(object sender, WebBrowserNavigatedEventArgs e)
        {
            txtUrl.Text = webBrowser1.Url.AbsoluteUri;
        }





    }
}


