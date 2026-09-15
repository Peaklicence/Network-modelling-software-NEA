namespace Frontend_network_builder
{
    partial class Form1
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
            lblTitle = new Label();
            btnNewNetwork = new Button();
            btnLoadNetwork = new Button();
            button1 = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 40F);
            lblTitle.Location = new Point(197, 50);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(726, 106);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Network Modelling";
            // 
            // btnNewNetwork
            // 
            btnNewNetwork.Font = new Font("Segoe UI", 20F);
            btnNewNetwork.Location = new Point(410, 225);
            btnNewNetwork.Name = "btnNewNetwork";
            btnNewNetwork.Size = new Size(300, 100);
            btnNewNetwork.TabIndex = 1;
            btnNewNetwork.Text = "New Network";
            btnNewNetwork.UseVisualStyleBackColor = true;
            btnNewNetwork.Click += btnNewNetwork_Click;
            // 
            // btnLoadNetwork
            // 
            btnLoadNetwork.Font = new Font("Segoe UI", 20F);
            btnLoadNetwork.Location = new Point(410, 375);
            btnLoadNetwork.Name = "btnLoadNetwork";
            btnLoadNetwork.Size = new Size(300, 100);
            btnLoadNetwork.TabIndex = 2;
            btnLoadNetwork.Text = "Load Network";
            btnLoadNetwork.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 20F);
            button1.Location = new Point(410, 525);
            button1.Name = "button1";
            button1.Size = new Size(300, 100);
            button1.TabIndex = 3;
            button1.Text = "Exit";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1098, 702);
            Controls.Add(button1);
            Controls.Add(btnLoadNetwork);
            Controls.Add(btnNewNetwork);
            Controls.Add(lblTitle);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Button btnNewNetwork;
        private Button btnLoadNetwork;
        private Button button1;
    }
}
