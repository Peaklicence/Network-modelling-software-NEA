namespace App_development_testing
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void Calculator_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnAnswer_Click(object sender, EventArgs e)
        {
            int number1 = 0; int number2 = 0; int answer = 0;


            try
            {
                number1 = int.Parse(txtFirstNumber.Text);
                number2 = int.Parse(txtSecondNumber.Text);
                answer = number1 + number2;
                txtAnswer.Text = answer.ToString();
            }
            catch (Exception)
            {
                MessageBox.Show("Invalid input.");
            }
        }


        private void txtFirstNumber_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtSecondNumber_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtFirstNumber_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtSecondNumber_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }
    }
}
