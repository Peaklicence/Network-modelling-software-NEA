namespace Guessing_game
{
    partial class GuessingGame
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtGuess = new TextBox();
            lblNumberOfGuesses = new Label();
            btnGuess = new Button();
            lblYourGusses = new Label();
            lbxGuessesList = new ListBox();
            btnNewGame = new Button();
            checkedListBox1 = new CheckedListBox();
            SuspendLayout();
            // 
            // txtGuess
            // 
            txtGuess.Location = new Point(81, 132);
            txtGuess.Name = "txtGuess";
            txtGuess.Size = new Size(150, 31);
            txtGuess.TabIndex = 0;
            txtGuess.TextChanged += textBox1_TextChanged;
            txtGuess.KeyPress += txtAnswer_KeyPress;
            // 
            // lblNumberOfGuesses
            // 
            lblNumberOfGuesses.AutoSize = true;
            lblNumberOfGuesses.Location = new Point(81, 90);
            lblNumberOfGuesses.Name = "lblNumberOfGuesses";
            lblNumberOfGuesses.Size = new Size(226, 25);
            lblNumberOfGuesses.TabIndex = 1;
            lblNumberOfGuesses.Text = "Number of guesses left: 10";
            lblNumberOfGuesses.Click += label1_Click;
            // 
            // btnGuess
            // 
            btnGuess.Location = new Point(237, 129);
            btnGuess.Name = "btnGuess";
            btnGuess.Size = new Size(74, 34);
            btnGuess.TabIndex = 2;
            btnGuess.Text = "Guess";
            btnGuess.UseVisualStyleBackColor = true;
            btnGuess.Click += btnGuess_Click;
            // 
            // lblYourGusses
            // 
            lblYourGusses.AutoSize = true;
            lblYourGusses.Location = new Point(81, 210);
            lblYourGusses.Name = "lblYourGusses";
            lblYourGusses.Size = new Size(116, 25);
            lblYourGusses.TabIndex = 3;
            lblYourGusses.Text = "Your Guesses";
            lblYourGusses.Click += label1_Click_1;
            // 
            // lbxGuessesList
            // 
            lbxGuessesList.FormattingEnabled = true;
            lbxGuessesList.ItemHeight = 25;
            lbxGuessesList.Location = new Point(81, 238);
            lbxGuessesList.Name = "lbxGuessesList";
            lbxGuessesList.Size = new Size(180, 129);
            lbxGuessesList.TabIndex = 4;
            // 
            // btnNewGame
            // 
            btnNewGame.Location = new Point(530, 74);
            btnNewGame.Name = "btnNewGame";
            btnNewGame.Size = new Size(112, 34);
            btnNewGame.TabIndex = 5;
            btnNewGame.Text = "New Game";
            btnNewGame.UseVisualStyleBackColor = true;
            btnNewGame.Click += btnNewGame_Click;
            // 
            // checkedListBox1
            // 
            checkedListBox1.FormattingEnabled = true;
            checkedListBox1.Location = new Point(493, 239);
            checkedListBox1.Name = "checkedListBox1";
            checkedListBox1.Size = new Size(180, 144);
            checkedListBox1.TabIndex = 6;
            // 
            // GuessingGame
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(checkedListBox1);
            Controls.Add(btnNewGame);
            Controls.Add(lbxGuessesList);
            Controls.Add(lblYourGusses);
            Controls.Add(btnGuess);
            Controls.Add(lblNumberOfGuesses);
            Controls.Add(txtGuess);
            Name = "GuessingGame";
            Text = "The Guessing Game";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtGuess;
        private Label lblNumberOfGuesses;
        private Button btnGuess;
        private Label lblYourGusses;
        private ListBox lbxGuessesList;
        private Button btnNewGame;
        private CheckedListBox checkedListBox1;
    }
}
