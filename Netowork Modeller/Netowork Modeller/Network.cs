using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Netowork_Modeller
{
    public partial class Network : Form
    {

        private Network_Backend network = new Network_Backend();

        private Label test = new Label();
        private bool itemPickedUp = false;

        private Button btnNodes = new Button();
        private PictureBox btnDefaultNode = new PictureBox();
        private PictureBox btnServerNode = new PictureBox();
        private PictureBox btnRouterNode = new PictureBox();
        private PictureBox btnWAPNode = new PictureBox();
        private Button btnNodesBack = new Button();

        private Button btnConnections = new Button();
        private PictureBox btnDefaultConnection = new PictureBox();
        private PictureBox btnFastConnection = new PictureBox();
        private Button btnConnectionsBack = new Button();

        private Button btnSave = new Button();
        private Button btnLoad = new Button();
        private Button btnHelp = new Button();
        private Button btnExit = new Button();
        private Button btnCloseMenu = new Button();

        private const int menuButtonWidth = 250;
        private const int menuButtonHeight = 50;
        private const int menuButtonSpacing = 0;

        private bool dragging;
        public Network()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            dragging = false;
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            btnMenu.Hide();
            Controls.Remove(btnMenu);
            ShowMenu();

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
            button.Top = position * (menuButtonHeight + menuButtonSpacing) + menuButtonSpacing;
            Controls.Add(button);
            button.Show();
            button.BringToFront();
        }

        private void InitialiseImageButton(PictureBox imageButton, int position)
        {
            imageButton.BorderStyle = BorderStyle.FixedSingle;
            imageButton.Width = menuButtonWidth;
            imageButton.Height = menuButtonWidth;
            imageButton.Left = menuButtonSpacing;
            imageButton.Top = position * (menuButtonWidth + menuButtonSpacing) + menuButtonSpacing;
            Controls.Add(imageButton);
            imageButton.Show();
            imageButton.BringToFront();
            //targetControl.AllowDrop = true;
        }

        private void HideButton(Button button)
        {
            Controls.Remove(button);
            button.Hide();
        }

        private void HideImageButton(PictureBox imageButton)
        {
            Controls.Remove(imageButton);
            imageButton.Hide();
        }

        private void NodesClick(object? sender, EventArgs e)
        {
            HideMenu();
            InitialiseImageButton(btnDefaultNode, 0); btnDefaultNode.Click += DefaultNodeMouseDown;
            InitialiseImageButton(btnServerNode, 1); btnServerNode.Click += ServerNodeClick;
            InitialiseImageButton(btnRouterNode, 2); btnRouterNode.Click += RouterNodeClick;
            InitialiseImageButton(btnWAPNode, 3); btnWAPNode.Click += WAPNodeClick;
            InitialiseButton(btnNodesBack, 20, "Back"); btnNodesBack.Click += NodesBackClick;
        }

        private void ConnectionsClick(object? sender, EventArgs e)
        {
            HideMenu();
            InitialiseImageButton(btnDefaultConnection, 0); btnDefaultConnection.Click += DefaultConnectionClick;
            InitialiseImageButton(btnFastConnection, 1); btnFastConnection.Click += FastConnectionClick;
            InitialiseButton(btnConnectionsBack, 10, "Back"); btnConnectionsBack.Click += ConnectionsBackClick;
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
            HideMenu();
        }

        private void DefaultNodeMouseDown(object? sender, EventArgs e)
        {
            Node newNode = AddNode("default");
            newNode.DoDragDrop(newNode, DragDropEffects.Move);
        }
        private void ServerNodeClick(object? sender, EventArgs e)
        {
            Node newNode = AddNode("default");
        }
        private void RouterNodeClick(object? sender, EventArgs e)
        {
            Node newNode = AddNode("default");
        }
        private void WAPNodeClick(object? sender, EventArgs e)
        {

        }

        private void NodesBackClick(object? sender, EventArgs e)
        {
            HideImageButton(btnDefaultNode);
            HideImageButton(btnServerNode);
            HideImageButton(btnRouterNode);
            HideImageButton(btnWAPNode);
            HideButton(btnNodesBack);
            ShowMenu();
        }

        private void DefaultConnectionClick(object? sender, EventArgs e)
        {

        }
        private void FastConnectionClick(object? sender, EventArgs e)
        {

        }
        private void ConnectionsBackClick(object? sender, EventArgs e)
        {
            HideImageButton(btnDefaultConnection);
            HideImageButton(btnFastConnection);
            HideButton(btnConnectionsBack);
            ShowMenu();
        }

        private void HideMenu()
        {
            HideButton(btnNodes);
            HideButton(btnConnections);
            HideButton(btnSave);
            HideButton(btnLoad);
            HideButton(btnHelp);
            HideButton(btnExit);
            HideButton(btnCloseMenu);
        }
        private void ShowMenu()
        {
            InitialiseButton(btnNodes, 0, "Nodes"); btnNodes.Click += NodesClick;
            InitialiseButton(btnConnections, 1, "Connections"); btnConnections.Click += ConnectionsClick;
            InitialiseButton(btnSave, 2, "Save"); btnSave.Click += SaveClick;
            InitialiseButton(btnLoad, 3, "Load"); btnLoad.Click += LoadClick;
            InitialiseButton(btnHelp, 4, "Help"); btnHelp.Click += HelpClick;
            InitialiseButton(btnExit, 5, "Exit"); btnExit.Click += ExitClick;
            InitialiseButton(btnCloseMenu, 6, "Close menu"); btnCloseMenu.Click += CloseMenuClick;
        }

        private Node AddNode(string nodeType)
        {
            Node newNode = network.AddNode(nodeType, Cursor.Position.X, Cursor.Position.Y);
            Controls.Add(newNode);
            newNode.Show();
            newNode.BringToFront();
            newNode.MouseDown += NodeMouseDown;
            newNode.MouseMove += NodeMouseMove;
            newNode.MouseUp += NodeMouseUp;

            return newNode;
        }

        private void NodeMouseDown(object? sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                dragging = true;
            }
        }
        private void NodeMouseMove(object? sender, MouseEventArgs e)
        {
            if (dragging)
            {
                Control node = sender as Control;
                if (node != null)
                {
                    Point nodePoint = new Point(Cursor.Position.X - 50, Cursor.Position.Y - 50);
                    node.Location = nodePoint;
                }
            }
        }
        private void NodeMouseUp(object? sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                dragging = false;
            }
        }
    }
}
