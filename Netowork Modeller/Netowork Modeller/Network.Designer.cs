namespace Netowork_Modeller
{
    partial class Network
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnMenu = new Button();
            rightClickDelete = new MenuStrip();
            deleteToolStripMenuItem = new ToolStripMenuItem();
            rightClickDelete.SuspendLayout();
            SuspendLayout();
            // 
            // btnMenu
            // 
            btnMenu.Location = new Point(0, 0);
            btnMenu.Name = "btnMenu";
            btnMenu.Size = new Size(112, 34);
            btnMenu.TabIndex = 1;
            btnMenu.Text = "Menu";
            btnMenu.UseVisualStyleBackColor = true;
            btnMenu.Click += btnMenu_Click;
            // 
            // rightClickDelete
            // 
            rightClickDelete.ImageScalingSize = new Size(24, 24);
            rightClickDelete.Items.AddRange(new ToolStripItem[] { deleteToolStripMenuItem });
            rightClickDelete.Location = new Point(0, 0);
            rightClickDelete.Name = "rightClickDelete";
            rightClickDelete.Size = new Size(1098, 33);
            rightClickDelete.TabIndex = 2;
            rightClickDelete.Text = "Delete";
            rightClickDelete.ItemClicked += rightClickDelete_ItemClicked;
            // 
            // deleteToolStripMenuItem
            // 
            deleteToolStripMenuItem.Name = "deleteToolStripMenuItem";
            deleteToolStripMenuItem.Size = new Size(78, 29);
            deleteToolStripMenuItem.Text = "Delete";
            // 
            // Network
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1098, 702);
            Controls.Add(btnMenu);
            Controls.Add(rightClickDelete);
            MainMenuStrip = rightClickDelete;
            Name = "Network";
            Text = "Network";
            rightClickDelete.ResumeLayout(false);
            rightClickDelete.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnMenu;
        private MenuStrip rightClickDelete;
        private ToolStripMenuItem deleteToolStripMenuItem;
    }
}