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
            Network network = new Network();
            network.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
