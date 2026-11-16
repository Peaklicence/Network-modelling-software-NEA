using System.Diagnostics;

namespace Frontend_network_builder
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnNewNetwork_Click(object sender, EventArgs e)
        {
            //Debug.WriteLine("Debug button press test");
            Network network = new Network();
            this.Hide();
            network.ShowDialog();
            this.Show();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
