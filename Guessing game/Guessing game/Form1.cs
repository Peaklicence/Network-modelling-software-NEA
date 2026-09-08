namespace Guessing_game
{
    public partial class GuessingGame : Form
    {
        Random random = new Random();
        private int Answer;
        private int NumberOfGuesses = 0;
        private int RemainingGuesses = 10;
        public GuessingGame()
        {
            this.Answer = random.Next(0, 100);
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void btnGuess_Click(object sender, EventArgs e)
        {
            if (this.RemainingGuesses > 0)
            {
                int input;
                try
                {
                    input = int.Parse(txtGuess.Text);
                    this.NumberOfGuesses++;
                    this.RemainingGuesses--;
                    if (input == this.Answer)
                    {
                        lbxGuessesList.Items.Add($"Guess {NumberOfGuesses}: {input}: Correct");
                        MessageBox.Show("Correct");
                        this.RemainingGuesses = 0;
                    }
                    else if (input < this.Answer) { lbxGuessesList.Items.Add($"Guess {NumberOfGuesses}: {input}: Higher"); }
                    else if (input > this.Answer) { lbxGuessesList.Items.Add($"Guess {NumberOfGuesses}: {input}: Lower"); }
                    lblNumberOfGuesses.Text = $"Number of guesses left: {this.RemainingGuesses}";
                    txtGuess.Text = "";
                }
                catch (Exception)
                {
                    MessageBox.Show("Invalid input.");
                }
            }
            else { MessageBox.Show("Out of guesses"); }

        }

        private void txtAnswer_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnNewGame_Click(object sender, EventArgs e)
        {
            this.Answer = random.Next(0, 100);
            this.NumberOfGuesses = 0;
            this.RemainingGuesses = 10;
            lbxGuessesList.Items.Clear();
        }

        private void lbxGuessesList_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
