using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Threading;

namespace sposta_label
{
    public partial class Form1 : Form
    {
        private const int step = 50;

        public Form1()
        {
            InitializeComponent();
            label1.Location = new Point(200, 200);
            label2.Location = new Point(300, 200);
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnSu_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < 200; i++)
            {
                if (label1.Top - step >= 0)
                    label1.Location = new Point(label1.Location.X, label1.Location.Y - 1);

                if (label2.Bottom - step <= this.ClientSize.Height)
                    label2.Location = new Point(label2.Location.X, label2.Location.Y - 1);

                Thread.Sleep(10);
            }
        }

        private void btnGiu_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < 200; i++)
            {
                if (label1.Bottom + step <= this.ClientSize.Height)
                    label1.Location = new Point(label1.Location.X, label1.Location.Y + 1);

                if (label2.Bottom + step <= this.ClientSize.Height)
                    label2.Location = new Point(label2.Location.X, label2.Location.Y + 1);

                Thread.Sleep(10);
            }
        }

        private void btnDx_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < 200; i++)
            {
                if (label1.Right + step <= this.ClientSize.Width)
                    label1.Location = new Point(label1.Location.X + 1, label1.Location.Y);

                if (label2.Right + step <= this.ClientSize.Width)
                    label2.Location = new Point(label2.Location.X + 1, label2.Location.Y);

                Thread.Sleep(10);
            }
        }

        private void btnSx_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < 200; i++)
            {
                if (label1.Left - step >= 0)
                    label1.Location = new Point(label1.Location.X - 1, label1.Location.Y);

                if (label2.Left - step >= 0)
                    label2.Location = new Point(label2.Location.X - 1, label2.Location.Y);

                Thread.Sleep(10);
            }
        }

        private void Form1_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void Form1_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            Point currentPosition = label1.Location;

            switch (e.KeyCode)
            {
                case Keys.Up:
                    btnSu_Click(sender, e);
                    break;
                case Keys.Down:
                    btnGiu_Click(sender, e);
                    break;
                case Keys.Left:
                    btnSx_Click(sender, e);
                    break;
                case Keys.Right:
                    btnDx_Click(sender, e);
                    break;
            }
        }
    }
}
