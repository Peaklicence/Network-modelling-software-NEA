using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Frontend_network_builder
{
    public partial class Network : Form
    {
        private Label test = new Label();
        private bool itemPickedUp = false;

        private Button btnNodes = new Button();
        private Button btnConnections = new Button();
        private Button btnSave = new Button();
        private Button btnLoad = new Button();
        private Button btnHelp = new Button();
        private Button btnExit = new Button();
        private Button btnCloseMenu = new Button();

        private int menuButtonWidth = 250;
        private int menuButtonHeight = 50;
        private int menuButtonSpacing = 0;
        
        public Network()
        {
            InitializeComponent();
        }

        private void mnuMainMenu_Opening(object sender, CancelEventArgs e)
        {

        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            btnMenu.Hide();
            Controls.Remove(btnMenu);
            InitialiseButton(btnNodes, 0, "Nodes"); btnNodes.Click += NodesClick;
            InitialiseButton(btnConnections, 1, "Connections"); btnConnections.Click += ConnectionsClick;
            InitialiseButton(btnSave, 2, "Save"); btnSave.Click += SaveClick;
            InitialiseButton(btnLoad, 3, "Load"); btnLoad.Click += LoadClick;
            InitialiseButton(btnHelp, 4, "Help"); btnHelp.Click += HelpClick;
            InitialiseButton(btnExit, 5, "Exit"); btnExit.Click += ExitClick;
            InitialiseButton(btnCloseMenu, 6, "Close menu"); btnCloseMenu.Click += CloseMenuClick;

        }

        private void mnuAddDefault_Click(object sender, EventArgs e)
        {
        }

        private void DragAndDrop(object? sender, EventArgs e)
        {
        }

        private void InitialiseButton(Button button, int position, string text)
        {
            button.Text = text;
            button.Width = menuButtonWidth;
            button.Height = menuButtonHeight;
            button.Left = menuButtonSpacing;
            button.Top = position*(menuButtonHeight+menuButtonSpacing) + menuButtonSpacing;
            Controls.Add(button);
            button.Show();
        }

        private void HideButton(Button button)
        {
            Controls.Remove(button);
            button.Hide();
        }

        private void NodesClick(object? sender, EventArgs e)
        {

        }
        private void ConnectionsClick(object? sender, EventArgs e)
        {

        }
        private void SaveClick(object? sender, EventArgs e)
        {

        }
        private void LoadClick(object? sender, EventArgs e)
        {

        }
        private void HelpClick(object? sender, EventArgs e)
        {
            Help helpTab = new Help();
            helpTab.Show();
        }
        private void ExitClick(object? sender, EventArgs e)
        {
            this.Close();
        }
        private void CloseMenuClick(object? sender, EventArgs e)
        {
            Controls.Add(btnMenu);
            btnMenu.Show();
            HideButton(btnNodes);
            HideButton(btnConnections);
            HideButton(btnSave);
            HideButton(btnLoad);
            HideButton(btnHelp);
            HideButton(btnExit);
            HideButton(btnCloseMenu);
        }
    }
}
