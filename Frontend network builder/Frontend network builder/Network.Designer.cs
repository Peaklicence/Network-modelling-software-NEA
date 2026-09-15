namespace Frontend_network_builder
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
            components = new System.ComponentModel.Container();
            mnuMainMenu = new ContextMenuStrip(components);
            mnuNodesTab = new ToolStripMenuItem();
            mnuAddDefault = new ToolStripMenuItem();
            mnuAddServer = new ToolStripMenuItem();
            mnuAddRouter = new ToolStripMenuItem();
            mnuAddWAP = new ToolStripMenuItem();
            mnuConnectionsTab = new ToolStripMenuItem();
            mnuAddConnection = new ToolStripMenuItem();
            mnuAddWirelessConnection = new ToolStripMenuItem();
            mnuHelpTab = new ToolStripMenuItem();
            mnuSaveTab = new ToolStripMenuItem();
            mnuExitButton = new ToolStripMenuItem();
            btnMenu = new Button();
            mnuMainMenu.SuspendLayout();
            SuspendLayout();
            // 
            // mnuMainMenu
            // 
            mnuMainMenu.AllowDrop = true;
            mnuMainMenu.ImageScalingSize = new Size(24, 24);
            mnuMainMenu.Items.AddRange(new ToolStripItem[] { mnuNodesTab, mnuConnectionsTab, mnuHelpTab, mnuSaveTab, mnuExitButton });
            mnuMainMenu.Name = "mnuMainMenu";
            mnuMainMenu.RenderMode = ToolStripRenderMode.Professional;
            mnuMainMenu.ShowCheckMargin = true;
            mnuMainMenu.Size = new Size(205, 164);
            mnuMainMenu.TabStop = true;
            mnuMainMenu.Tag = "";
            mnuMainMenu.Text = "Menu";
            mnuMainMenu.Opening += mnuMainMenu_Opening;
            // 
            // mnuNodesTab
            // 
            mnuNodesTab.DropDownItems.AddRange(new ToolStripItem[] { mnuAddDefault, mnuAddServer, mnuAddRouter, mnuAddWAP });
            mnuNodesTab.Name = "mnuNodesTab";
            mnuNodesTab.Size = new Size(204, 32);
            mnuNodesTab.Text = "Nodes";
            // 
            // mnuAddDefault
            // 
            mnuAddDefault.Name = "mnuAddDefault";
            mnuAddDefault.Size = new Size(217, 34);
            mnuAddDefault.Text = "Default node";
            mnuAddDefault.Click += mnuAddDefault_Click;
            // 
            // mnuAddServer
            // 
            mnuAddServer.Name = "mnuAddServer";
            mnuAddServer.Size = new Size(217, 34);
            mnuAddServer.Text = "Server Node";
            // 
            // mnuAddRouter
            // 
            mnuAddRouter.Name = "mnuAddRouter";
            mnuAddRouter.Size = new Size(217, 34);
            mnuAddRouter.Text = "Router";
            // 
            // mnuAddWAP
            // 
            mnuAddWAP.Name = "mnuAddWAP";
            mnuAddWAP.Size = new Size(217, 34);
            mnuAddWAP.Text = "WAP";
            // 
            // mnuConnectionsTab
            // 
            mnuConnectionsTab.DropDownItems.AddRange(new ToolStripItem[] { mnuAddConnection, mnuAddWirelessConnection });
            mnuConnectionsTab.Name = "mnuConnectionsTab";
            mnuConnectionsTab.Size = new Size(204, 32);
            mnuConnectionsTab.Text = "Connections";
            // 
            // mnuAddConnection
            // 
            mnuAddConnection.Name = "mnuAddConnection";
            mnuAddConnection.Size = new Size(274, 34);
            mnuAddConnection.Text = "Connection";
            // 
            // mnuAddWirelessConnection
            // 
            mnuAddWirelessConnection.Name = "mnuAddWirelessConnection";
            mnuAddWirelessConnection.Size = new Size(274, 34);
            mnuAddWirelessConnection.Text = "Wireless Connection";
            // 
            // mnuHelpTab
            // 
            mnuHelpTab.Name = "mnuHelpTab";
            mnuHelpTab.Size = new Size(204, 32);
            mnuHelpTab.Text = "Help";
            // 
            // mnuSaveTab
            // 
            mnuSaveTab.Name = "mnuSaveTab";
            mnuSaveTab.Size = new Size(204, 32);
            mnuSaveTab.Text = "Save";
            // 
            // mnuExitButton
            // 
            mnuExitButton.Name = "mnuExitButton";
            mnuExitButton.Size = new Size(204, 32);
            mnuExitButton.Text = "Exit";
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
            // Network
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1098, 702);
            Controls.Add(btnMenu);
            Name = "Network";
            Text = "Network";
            mnuMainMenu.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private ToolStripMenuItem mnuNodesTab;
        private ToolStripMenuItem mnuConnectionsTab;
        private ToolStripMenuItem mnuHelpTab;
        private ToolStripMenuItem mnuSaveTab;
        private ToolStripMenuItem mnuExitButton;
        private ContextMenuStrip mnuMainMenu;
        private Button btnMenu;
        private ToolStripMenuItem mnuAddDefault;
        private ToolStripMenuItem mnuAddServer;
        private ToolStripMenuItem mnuAddRouter;
        private ToolStripMenuItem mnuAddWAP;
        private ToolStripMenuItem mnuAddConnection;
        private ToolStripMenuItem mnuAddWirelessConnection;
    }
}