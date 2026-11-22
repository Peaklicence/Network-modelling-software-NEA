using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Netowork_Modeller
{
    public partial class Help : Form
    {
        PictureBox MenuDiagram = new PictureBox();
        PictureBox DraggingNodes = new PictureBox();
        PictureBox AddingConnections = new PictureBox();
        PictureBox DeletingNodesAndConnections = new PictureBox();
        PictureBox MinimumSpanningTree = new PictureBox();
        PictureBox PacketsAndPacketPaths = new PictureBox();
        public Help()
        {
            InitializeComponent();
            this.Width = 1600;
            this.Height = 900;
            this.MaximizeBox = false;
            this.Text = "Help";
            MenuDiagram = InitialisePitcureBox(MenuDiagram, 0, 0, 800, 900, "MenuDiagramImage");
            DraggingNodes = InitialisePitcureBox(DraggingNodes, 800, 0, 400, 300, "DraggingNodesImage");
            AddingConnections = InitialisePitcureBox(AddingConnections, 800, 300, 400, 300, "AddingConnectionsImage");
            DeletingNodesAndConnections = InitialisePitcureBox(DeletingNodesAndConnections, 800, 600, 400, 300, "DeletingNodesAndConnectionsInage");
            MinimumSpanningTree = InitialisePitcureBox(MinimumSpanningTree, 1200, 0, 400, 450, "MinimumSpanningTreeImage");
            PacketsAndPacketPaths = InitialisePitcureBox(PacketsAndPacketPaths, 1200, 450, 400, 450, "PacketsAndPacketPathsImage");
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private PictureBox InitialisePitcureBox(PictureBox pictureBox, int left, int top, int width, int height, string imageFilePath)
        {
            // make images for the help tab
            pictureBox.Left = left;
            pictureBox.Top = top;
            pictureBox.Width = width;
            pictureBox.Height = height;
            //pictureBox.Image = Image.FromFile(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Network images", imageFilePath));
            pictureBox.Show();
            Controls.Add(pictureBox);
            pictureBox.BorderStyle = BorderStyle.FixedSingle;
            return pictureBox;
        }
    }
}
