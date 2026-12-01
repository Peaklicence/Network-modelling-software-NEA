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
        private PictureBox MenuDiagram = new PictureBox();
        private PictureBox DraggingNodes = new PictureBox();
        private PictureBox AddingConnections = new PictureBox();
        private PictureBox DeletingNodesAndConnections = new PictureBox();
        private PictureBox MinimumSpanningTree = new PictureBox();
        private PictureBox PacketsAndPacketPaths = new PictureBox();
        public Help()
        {
            InitializeComponent();
            this.Width = 1625;
            this.Height = 1000;
            this.MaximizeBox = false;
            this.Text = "Help";
            MenuDiagram = InitialisePictureBox(MenuDiagram, 0, 20, 800, 900, "MenuDiagramImage.bmp");
            DraggingNodes = InitialisePictureBox(DraggingNodes, 800, 20, 400, 300, "DraggingNodesImage.bmp");
            AddingConnections = InitialisePictureBox(AddingConnections, 800, 320, 400, 300, "AddingConnectionsImage.bmp");
            DeletingNodesAndConnections = InitialisePictureBox(DeletingNodesAndConnections, 800, 620, 400, 300, "DeletingNodesAndConnectionsImage.bmp");
            MinimumSpanningTree = InitialisePictureBox(MinimumSpanningTree, 1200, 20, 400, 450, "MinimumSpanningTreeImage.bmp");
            PacketsAndPacketPaths = InitialisePictureBox(PacketsAndPacketPaths, 1200, 470, 400, 450, "PacketsAndPacketPathsImage.bmp");
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private PictureBox InitialisePictureBox(PictureBox pictureBox, int left, int top, int width, int height, string imageFilePath)
        {
            pictureBox.Left = left;
            pictureBox.Top = top;
            pictureBox.Width = width;
            pictureBox.Height = height;
            pictureBox.Image = Image.FromFile(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Network images", imageFilePath));
            pictureBox.Show();
            Controls.Add(pictureBox);
            pictureBox.BorderStyle = BorderStyle.FixedSingle;
            return pictureBox;
        }
    }
}
