using Microsoft.VisualBasic.Devices;

namespace Netowork_Modeller
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.Text = "Menu";
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
        }

        private void btnNewNetwork_Click(object sender, EventArgs e)
        {
            //Debug.WriteLine("Debug button press test");
            Network network = new Network();
            this.Hide();
            network.ShowDialog();
            this.Show();
        }

        private void btnLoadNetwork_Click(object sender, EventArgs e)
        {
            Network network = new Network();
            this.Hide();
            network.LoadNetwork();
            network.ShowDialog();
            this.Show();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
