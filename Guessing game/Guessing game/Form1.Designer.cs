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
            components = new System.ComponentModel.Container();
            txtGuess = new TextBox();
            lblNumberOfGuesses = new Label();
            btnGuess = new Button();
            lblYourGusses = new Label();
            lbxGuessesList = new ListBox();
            btnNewGame = new Button();
            lstHumanOrComputer = new CheckedListBox();
            contextMenuStrip1 = new ContextMenuStrip(components);
            mnuGameMenu = new MenuStrip();
            gameToolStripMenuItem = new ToolStripMenuItem();
            mnuNewGame = new ToolStripMenuItem();
            mnuOpenGame = new ToolStripMenuItem();
            mnuSaveGame = new ToolStripMenuItem();
            mnuExitGame = new ToolStripMenuItem();
            newToolStripMenuItem = new ToolStripMenuItem();
            mnuGameMenu.SuspendLayout();
            SuspendLayout();
            // 
            // txtGuess
            // 
            txtGuess.Location = new Point(227, 304);
            txtGuess.Name = "txtGuess";
            txtGuess.Size = new Size(150, 31);
            txtGuess.TabIndex = 0;
            txtGuess.TextChanged += textBox1_TextChanged;
            txtGuess.KeyPress += txtAnswer_KeyPress;
            // 
            // lblNumberOfGuesses
            // 
            lblNumberOfGuesses.AutoSize = true;
            lblNumberOfGuesses.Location = new Point(227, 266);
            lblNumberOfGuesses.Name = "lblNumberOfGuesses";
            lblNumberOfGuesses.Size = new Size(226, 25);
            lblNumberOfGuesses.TabIndex = 1;
            lblNumberOfGuesses.Text = "Number of guesses left: 10";
            lblNumberOfGuesses.Click += label1_Click;
            // 
            // btnGuess
            // 
            btnGuess.Location = new Point(379, 302);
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
            lblYourGusses.Location = new Point(227, 383);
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
            lbxGuessesList.Location = new Point(227, 424);
            lbxGuessesList.Name = "lbxGuessesList";
            lbxGuessesList.Size = new Size(180, 254);
            lbxGuessesList.TabIndex = 4;
            lbxGuessesList.SelectedIndexChanged += lbxGuessesList_SelectedIndexChanged;
            // 
            // btnNewGame
            // 
            btnNewGame.Location = new Point(849, 285);
            btnNewGame.Name = "btnNewGame";
            btnNewGame.Size = new Size(112, 34);
            btnNewGame.TabIndex = 5;
            btnNewGame.Text = "New Game";
            btnNewGame.UseVisualStyleBackColor = true;
            btnNewGame.Click += btnNewGame_Click;
            // 
            // lstHumanOrComputer
            // 
            lstHumanOrComputer.FormattingEnabled = true;
            lstHumanOrComputer.Location = new Point(815, 424);
            lstHumanOrComputer.Name = "lstHumanOrComputer";
            lstHumanOrComputer.Size = new Size(180, 144);
            lstHumanOrComputer.TabIndex = 6;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(24, 24);
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // mnuGameMenu
            // 
            mnuGameMenu.ImageScalingSize = new Size(24, 24);
            mnuGameMenu.Items.AddRange(new ToolStripItem[] { gameToolStripMenuItem });
            mnuGameMenu.Location = new Point(0, 0);
            mnuGameMenu.Name = "mnuGameMenu";
            mnuGameMenu.Size = new Size(1055, 33);
            mnuGameMenu.TabIndex = 7;
            mnuGameMenu.Text = "menuStrip1";
            // 
            // gameToolStripMenuItem
            // 
            gameToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { mnuNewGame, mnuOpenGame, mnuSaveGame, mnuExitGame });
            gameToolStripMenuItem.Name = "gameToolStripMenuItem";
            gameToolStripMenuItem.Size = new Size(74, 29);
            gameToolStripMenuItem.Text = "Game";
            // 
            // mnuNewGame
            // 
            mnuNewGame.DropDownItems.AddRange(new ToolStripItem[] { newToolStripMenuItem });
            mnuNewGame.Name = "mnuNewGame";
            mnuNewGame.Size = new Size(270, 34);
            mnuNewGame.Text = "New";
            // 
            // mnuOpenGame
            // 
            mnuOpenGame.Name = "mnuOpenGame";
            mnuOpenGame.Size = new Size(270, 34);
            mnuOpenGame.Text = "Open";
            // 
            // mnuSaveGame
            // 
            mnuSaveGame.Name = "mnuSaveGame";
            mnuSaveGame.Size = new Size(270, 34);
            mnuSaveGame.Text = "Save";
            // 
            // mnuExitGame
            // 
            mnuExitGame.Name = "mnuExitGame";
            mnuExitGame.Size = new Size(270, 34);
            mnuExitGame.Text = "Exit";
            // 
            // newToolStripMenuItem
            // 
            newToolStripMenuItem.Name = "newToolStripMenuItem";
            newToolStripMenuItem.Size = new Size(270, 34);
            newToolStripMenuItem.Text = "New";
            // 
            // GuessingGame
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1055, 724);
            Controls.Add(mnuGameMenu);
            Controls.Add(lstHumanOrComputer);
            Controls.Add(btnNewGame);
            Controls.Add(lbxGuessesList);
            Controls.Add(lblYourGusses);
            Controls.Add(btnGuess);
            Controls.Add(lblNumberOfGuesses);
            Controls.Add(txtGuess);
            MainMenuStrip = mnuGameMenu;
            Name = "GuessingGame";
            Text = "The Guessing Game";
            Load += Form1_Load;
            mnuGameMenu.ResumeLayout(false);
            mnuGameMenu.PerformLayout();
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
        private CheckedListBox lstHumanOrComputer;
        private ContextMenuStrip contextMenuStrip1;
        private MenuStrip mnuGameMenu;
        private ToolStripMenuItem gameToolStripMenuItem;
        private ToolStripMenuItem mnuNewGame;
        private ToolStripMenuItem newToolStripMenuItem;
        private ToolStripMenuItem mnuOpenGame;
        private ToolStripMenuItem mnuSaveGame;
        private ToolStripMenuItem mnuExitGame;
    }
}
