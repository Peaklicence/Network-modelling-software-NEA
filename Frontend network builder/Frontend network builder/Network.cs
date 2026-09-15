using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Frontend_network_builder
{
    public partial class Network : Form
    {
        private Label test = new Label();
        private bool itemPickedUp = false;
        public Network()
        {
            InitializeComponent();
        }

        private void mnuMainMenu_Opening(object sender, CancelEventArgs e)
        {

        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            mnuMainMenu.Show(this, 0, 0);
        }

        private void mnuAddDefault_Click(object sender, EventArgs e)
        {
            test.Text = "Test";
            test.Left = Cursor.Position.X;
            test.Top = Cursor.Position.Y;
            test.Click += DragAndDrop;
            Controls.Add(test);
        }

        private void DragAndDrop(object? sender, EventArgs e)
        {
            bool mouseDown = true;
            //while (mouseDown)
            {
                test.Left = Cursor.Position.X;
                test.Top = Cursor.Position.Y;

                if (e.Equals(!mouseDown))
                {
                    mouseDown = false;
                }
            }
        }
    }
}
