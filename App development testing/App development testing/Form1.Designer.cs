namespace App_development_testing
{
    partial class MainForm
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
            LVLFirstNumber = new Label();
            LVLSecondNumber = new Label();
            txtFirstNumber = new TextBox();
            txtSecondNumber = new TextBox();
            LVLAnswer = new Label();
            txtAnswer = new TextBox();
            btnAnswer = new Button();
            SuspendLayout();
            // 
            // LVLFirstNumber
            // 
            LVLFirstNumber.AutoSize = true;
            LVLFirstNumber.Location = new Point(246, 146);
            LVLFirstNumber.Name = "LVLFirstNumber";
            LVLFirstNumber.Size = new Size(112, 25);
            LVLFirstNumber.TabIndex = 0;
            LVLFirstNumber.Text = "First number";
            LVLFirstNumber.Click += label1_Click;
            // 
            // LVLSecondNumber
            // 
            LVLSecondNumber.AutoSize = true;
            LVLSecondNumber.Location = new Point(246, 196);
            LVLSecondNumber.Name = "LVLSecondNumber";
            LVLSecondNumber.Size = new Size(138, 25);
            LVLSecondNumber.TabIndex = 1;
            LVLSecondNumber.Text = "Second number";
            // 
            // txtFirstNumber
            // 
            txtFirstNumber.Location = new Point(426, 146);
            txtFirstNumber.Name = "txtFirstNumber";
            txtFirstNumber.Size = new Size(150, 31);
            txtFirstNumber.TabIndex = 2;
            txtFirstNumber.TextChanged += txtFirstNumber_TextChanged;
            txtFirstNumber.KeyPress += txtFirstNumber_KeyPress;
            // 
            // txtSecondNumber
            // 
            txtSecondNumber.Location = new Point(426, 190);
            txtSecondNumber.Name = "txtSecondNumber";
            txtSecondNumber.Size = new Size(150, 31);
            txtSecondNumber.TabIndex = 3;
            txtSecondNumber.TextChanged += txtSecondNumber_TextChanged;
            txtSecondNumber.KeyPress += txtSecondNumber_KeyPress;
            // 
            // LVLAnswer
            // 
            LVLAnswer.AutoSize = true;
            LVLAnswer.Location = new Point(246, 273);
            LVLAnswer.Name = "LVLAnswer";
            LVLAnswer.Size = new Size(70, 25);
            LVLAnswer.TabIndex = 4;
            LVLAnswer.Text = "Answer";
            // 
            // txtAnswer
            // 
            txtAnswer.Location = new Point(426, 267);
            txtAnswer.Name = "txtAnswer";
            txtAnswer.ReadOnly = true;
            txtAnswer.Size = new Size(150, 31);
            txtAnswer.TabIndex = 5;
            // 
            // btnAnswer
            // 
            btnAnswer.Location = new Point(676, 141);
            btnAnswer.Name = "btnAnswer";
            btnAnswer.Size = new Size(112, 97);
            btnAnswer.TabIndex = 6;
            btnAnswer.Text = "Calculate answer";
            btnAnswer.UseVisualStyleBackColor = true;
            btnAnswer.Click += btnAnswer_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnAnswer);
            Controls.Add(txtAnswer);
            Controls.Add(LVLAnswer);
            Controls.Add(txtSecondNumber);
            Controls.Add(txtFirstNumber);
            Controls.Add(LVLSecondNumber);
            Controls.Add(LVLFirstNumber);
            Name = "MainForm";
            Text = "Calculator";
            Load += Calculator_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label LVLFirstNumber;
        private Label LVLSecondNumber;
        private TextBox txtFirstNumber;
        private TextBox txtSecondNumber;
        private Label LVLAnswer;
        private TextBox txtAnswer;
        private Button btnAnswer;
    }
}
