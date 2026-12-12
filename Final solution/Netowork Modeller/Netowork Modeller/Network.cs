using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Net.WebRequestMethods;

namespace Netowork_Modeller
{
    public partial class Network : Form
    {
        private Network_Backend network = new Network_Backend();

        private Button btnNodes = new Button();
        private PictureBox btnDefaultNode = new PictureBox();
        private PictureBox btnServerNode = new PictureBox();
        private PictureBox btnRouterNode = new PictureBox();
        private Button btnNodesBack = new Button();

        private Button btnDrawConnections = new Button();
        private Button btnSave = new Button();
        private Button btnLoad = new Button();
        private Button btnHelp = new Button();
        private Button btnExit = new Button();
        private Button btnCloseMenu = new Button();

        private const int menuButtonWidth = 250;
        private const int menuButtonHeight = 50;
        private const int menuButtonSpacing = 0;

        private bool dragging = false;

        private bool drawingConnection = false;
        private bool connection = false;
        private Node connectedFrom;
        private int radialPosition;
        private Pen blackPen = new Pen(Color.FromArgb(255, 0, 0, 0));
        private Pen bluePen = new Pen(Color.FromArgb(255, 0, 128, 128));
        private Point[] drawStartPoints;
        private Point[] drawEndPoints;
        private GraphicsPath connectionsToDraw;
        private Point[] bluePenStartPoints;
        private Point[] BluePenEndPoints;
        private GraphicsPath drawBlueConnections;
        private Connection[] currentBluePathConnections = new Connection[0];
        private DataPacket[] packetsInNetwork = new DataPacket[0];
        private DataPacket currentlyHighlightedPacket = null;

        private Button btnPackets = new Button();
        private Button btnPlay = new Button();
        private Button btnPause = new Button();
        private Button btnRun1Cycle = new Button();
        private Button btnPacketsBack = new Button();
        private Button btnMinimumSpanningTree = new Button();
        private bool showingTree = false;
        private System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();

        private SaveFileDialog saveFileMenu = new SaveFileDialog();
        private OpenFileDialog openFileMenu = new OpenFileDialog();

        public Network()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            InitialiseMenus();
            this.MouseMove += ChangeMousePaintPosition;
            this.Paint += PaintConnections;
            this.MouseDown += CancelDrawingConnection;
            drawStartPoints = new Point[0];
            drawEndPoints = new Point[0];
            connectionsToDraw = new GraphicsPath();
            drawBlueConnections = new GraphicsPath();
            bluePen.Width = 3;
            timer.Interval = 50;
            timer.Tick += Run1CycleTick;
            timer.Enabled = false;
        }

        private void InitialiseMenus()
        {
            InitialiseImageButton(btnDefaultNode, 0); btnDefaultNode.Click += DefaultNodeMouseClick;
            btnDefaultNode.Image = Image.FromFile(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Network images", "Node menu image.bmp"));
            InitialiseImageButton(btnServerNode, 1); btnServerNode.Click += ServerNodeClick;
            btnServerNode.Image = Image.FromFile(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Network images", "Server menu image.bmp"));
            InitialiseImageButton(btnRouterNode, 2); btnRouterNode.Click += RouterNodeClick;
            btnRouterNode.Image = Image.FromFile(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Network images", "Router menu image.bmp"));
            InitialiseButton(btnNodesBack, 15, "Back"); btnNodesBack.Click += NodesBackClick;
            InitialiseButton(btnNodes, 0, "Nodes"); btnNodes.Click += NodesClick;
            InitialiseButton(btnDrawConnections, 1, "Draw connections"); btnDrawConnections.Click += DrawConnectionsClick;
            InitialiseButton(btnMinimumSpanningTree, 2, "Minimum spanning tree"); btnMinimumSpanningTree.Click += ShowMinimumSpanningTree;
            InitialiseButton(btnPackets, 3, "Packets"); btnPackets.Click += PacketsClick;
            InitialiseButton(btnSave, 4, "Save"); btnSave.Click += SaveClick;
            InitialiseButton(btnLoad, 5, "Load"); btnLoad.Click += LoadClick;
            InitialiseButton(btnHelp, 6, "Help"); btnHelp.Click += HelpClick;
            InitialiseButton(btnExit, 7, "Exit"); btnExit.Click += ExitClick;
            InitialiseButton(btnCloseMenu, 8, "Close menu"); btnCloseMenu.Click += CloseMenuClick;
            InitialiseButton(btnPlay, 0, "Play"); btnPlay.Click += PlayClick;
            InitialiseButton(btnPause, 1, "Pause"); btnPause.Click += PauseClick;
            btnPause.BackColor = Color.Teal;
            InitialiseButton(btnRun1Cycle, 2, "Run 1 cycle"); btnRun1Cycle.Click += Run1CycleClick;
            InitialiseButton(btnPacketsBack, 3, "Back"); btnPacketsBack.Click += PacketsBackClick;
        }

        private void btnMenu_Click(object? sender, EventArgs e)
        {
            btnMenu.Hide();
            Controls.Remove(btnMenu);
            ShowMenu();

        }

        private void InitialiseButton(Button button, int position, string text)
        {
            button.Text = text;
            button.Width = menuButtonWidth;
            button.Height = menuButtonHeight;
            button.Left = menuButtonSpacing;
            button.Top = position * (menuButtonHeight + menuButtonSpacing) + menuButtonSpacing;
        }

        private void InitialiseImageButton(PictureBox imageButton, int position)
        {
            imageButton.BorderStyle = BorderStyle.FixedSingle;
            imageButton.Width = menuButtonWidth;
            imageButton.Height = menuButtonWidth;
            imageButton.Left = menuButtonSpacing;
            imageButton.Top = position * (menuButtonWidth + menuButtonSpacing) + menuButtonSpacing;
        }

        private void InitialiseRadialConnection(PictureBox connection, int xPos, int yPos)
        {
            connection.BorderStyle = BorderStyle.FixedSingle;
            connection.Width = 10;
            connection.Height = 10;
            SetRadialConnectionPosition(connection, xPos, yPos);
            Controls.Add(connection);
            connection.BringToFront();
        }

        private void SetRadialConnectionPosition(PictureBox connection, int xPos, int yPos)
        {
            connection.Left = xPos - 5;
            connection.Top = yPos - 5;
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
        private void ShowButton(Button button)
        {
            Controls.Add(button);
            button.Show();
            button.BringToFront();
        }
        private void ShowImageButton(PictureBox imageButton)
        {
            Controls.Add(imageButton);
            imageButton.Show();
            imageButton.BringToFront();
        }

        private void NodesClick(object? sender, EventArgs e)
        {
            HideMenu();
            ShowImageButton(btnDefaultNode);
            ShowImageButton(btnServerNode);
            ShowImageButton(btnRouterNode);
            ShowButton(btnNodesBack);
        }

        private void DrawConnectionsClick(object? sender, EventArgs e)
        {
            if (!connection)
            {
                connection = true;
                btnDrawConnections.BackColor = Color.Teal;
            }
            else
            {
                connection = false;
                drawingConnection = false;
                btnDrawConnections.BackColor = Color.White;
            }
        }
        private void SaveClick(object? sender, EventArgs e)
        {
            TextBox textBoxToWriteFile = new TextBox();
            textBoxToWriteFile.Text = network.GetFileWriteStructure();
            saveFileMenu.InitialDirectory = "C:";
            saveFileMenu.Title = "Save network";
            saveFileMenu.FileName = "";
            saveFileMenu.Filter = "Text Files|*.txt";
            if (saveFileMenu.ShowDialog() == DialogResult.OK)
            {
                System.IO.File.WriteAllText(saveFileMenu.FileName, textBoxToWriteFile.Text);
            }
            Debug.WriteLine($"Text written to file: \n{textBoxToWriteFile.Text}");
        }
        private void LoadClick(object? sender, EventArgs e)
        {
            LoadNetwork();
        }

        public void LoadNetwork()
        {
            if (openFileMenu.ShowDialog() == DialogResult.OK)
            {
                CacheGraphicsPath(connectionsToDraw, [], []);
                CacheGraphicsPath(drawBlueConnections, [], []);
                network.ClearNetwork();
                for (int i = 0; i < packetsInNetwork.Length; i++)
                {
                    packetsInNetwork[i].Dispose();
                }
                Array.Resize(ref packetsInNetwork, 0);
                this.Invalidate();
                var fileReader = new StreamReader(openFileMenu.FileName);
                string networkLoadData = fileReader.ReadToEnd();
                string[] lines = new string[1];
                int lineIndex = 0;
                for (int i = 0; i < networkLoadData.Length; i++)
                {
                    if (networkLoadData[i] == '\n')
                    {
                        Array.Resize(ref lines, lines.Length + 1);
                        lineIndex++;
                    }
                    else
                    {
                        lines[lineIndex] += Convert.ToString(networkLoadData[i]);
                    }
                }
                Array.Resize(ref lines, lines.Length - 1);
                Array.Resize(ref drawStartPoints, 0);
                Array.Resize(ref drawEndPoints, 0);


                bool connectionWasTrue = false;
                if (connection)
                {
                    connectionWasTrue = true;
                }
                else
                {
                    connection = true;
                }

                for (int i = 0; i < lines.Length; i++)
                {
                    Debug.WriteLine("Recovered line:");
                    Debug.WriteLine(Convert.ToString(lines[i]));
                    Debug.WriteLine("");
                    string lineToRead = lines[i];
                    string dataRead = "";
                    if (lineToRead[0] == 'n')
                    {
                        int readIndex = 5;
                        int loadedNodeID = 0;
                        string loadedNodeType = "";
                        int nodeXPos = 0;
                        int nodeYPos = 0;
                        for (int j = 0; j < 4; j++)
                        {
                            while (readIndex < lineToRead.Length && lineToRead[readIndex] != ',')
                            {
                                dataRead += Convert.ToString(lineToRead[readIndex]);
                                readIndex++;
                            }
                            Debug.WriteLine($"Current data read: {dataRead}");
                            switch (j)
                            {
                                case 0: loadedNodeID = Convert.ToInt32(dataRead); break;
                                case 1: loadedNodeType = Convert.ToString(dataRead); break;
                                case 2: nodeXPos = Convert.ToInt32(dataRead); break;
                                case 3: nodeYPos = Convert.ToInt32(dataRead); break;
                            }
                            readIndex++;
                            dataRead = "";
                        }
                        network.SetNodeCurrentID(loadedNodeID);
                        AddNode(loadedNodeType, nodeXPos, nodeYPos);
                    }
                    else if (lineToRead[0] == 'c')
                    {
                        int readIndex = 11;
                        int connectionID = 0;
                        int node1ID = 0;
                        int node2ID = 0;
                        int rotationalIndex1 = 0;
                        int rotationalIndex2 = 0;
                        for (int j = 0; j < 5; j++)
                        {
                            while (readIndex < lineToRead.Length && lineToRead[readIndex] != ',')
                            {
                                dataRead += Convert.ToString(lineToRead[readIndex]);
                                readIndex++;
                            }
                            Debug.WriteLine($"Current data read: {dataRead}");
                            switch (j)
                            {
                                case 0: connectionID = Convert.ToInt32(dataRead); break;
                                case 1: node1ID = Convert.ToInt32(dataRead); break;
                                case 2: node2ID = Convert.ToInt32(dataRead); break;
                                case 3: rotationalIndex1 = Convert.ToInt32(dataRead); break;
                                case 4: rotationalIndex2 = Convert.ToInt32(dataRead); break;
                            }
                            readIndex++;
                            dataRead = "";
                        }
                        network.SetConnectionCurrentID(connectionID);
                        Node[] nodes = network.GetNodes();
                        Node firstNode = null;
                        Node secondNode = null;
                        for (int j = 0; j < nodes.Length; j++)
                        {
                            if (nodes[j].GetID() == node1ID)
                            {
                                firstNode = nodes[j];
                            }
                            else if (nodes[j].GetID() == node2ID)
                            {
                                secondNode = nodes[j];
                            }
                        }
                        if (firstNode != null && secondNode != null)
                        {
                            connectedFrom = firstNode;
                            radialPosition = rotationalIndex1;
                            drawingConnection = true;
                            ConnectionPoint startPoint = firstNode.GetRadialConnectionPoints()[rotationalIndex1];
                            ConnectionPoint endPoint = secondNode.GetRadialConnectionPoints()[rotationalIndex2];
                            startPoint.SetConnectionEnd("start");
                            ResizeDrawPoints(1);
                            SetDrawPoints(drawStartPoints, startPoint);
                            SetConnection(endPoint);
                        }
                    }
                }
                if (!connectionWasTrue)
                {
                    connection = false;
                }
            }
            else
            {
                MessageBox.Show("An error occured opeing that file");
            }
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

        private void PacketsClick(object? sender, EventArgs e)
        {
            HideMenu();
            ShowButton(btnPlay);
            ShowButton(btnPause);
            ShowButton(btnRun1Cycle);
            ShowButton(btnPacketsBack);
        }

        private void PacketsBackClick(object? sender, EventArgs e)
        {
            HideButton(btnPlay);
            HideButton(btnPause);
            HideButton(btnRun1Cycle);
            HideButton(btnPacketsBack);
            ShowMenu();
        }

        private void DefaultNodeMouseClick(object? sender, EventArgs e)
        {
            Node newNode = AddNode("default", MousePosition.X, MousePosition.Y);
            newNode.BringToFront();
        }
        private void ServerNodeClick(object? sender, EventArgs e)
        {
            Node newNode = AddNode("server", MousePosition.X, MousePosition.Y);
            newNode.BringToFront();
        }
        private void RouterNodeClick(object? sender, EventArgs e)
        {
            Node newNode = AddNode("router", MousePosition.X, MousePosition.Y);
            newNode.BringToFront();
        }

        private void NodesBackClick(object? sender, EventArgs e)
        {
            HideImageButton(btnDefaultNode);
            HideImageButton(btnServerNode);
            HideImageButton(btnRouterNode);
            HideButton(btnNodesBack);
            ShowMenu();
        }

        private void HideMenu()
        {
            HideButton(btnNodes);
            HideButton(btnMinimumSpanningTree);
            HideButton(btnDrawConnections);
            HideButton(btnPackets);
            HideButton(btnSave);
            HideButton(btnLoad);
            HideButton(btnHelp);
            HideButton(btnExit);
            HideButton(btnCloseMenu);
        }
        private void ShowMenu()
        {
            ShowButton(btnNodes);
            ShowButton(btnDrawConnections);
            ShowButton(btnMinimumSpanningTree);
            ShowButton(btnPackets);
            ShowButton(btnSave);
            ShowButton(btnLoad);
            ShowButton(btnHelp);
            ShowButton(btnExit);
            ShowButton(btnCloseMenu);
        }

        private Node AddNode(string nodeType, int XPos, int YPos)
        {
            Node newNode = network.AddNode(nodeType, XPos, YPos);
            Controls.Add(newNode);
            newNode.Show();
            newNode.BringToFront();
            newNode.MouseDown += NodeMouseDown;
            newNode.MouseMove += NodeMouseMove;
            newNode.MouseUp += NodeMouseUp;

            int[,] nodeConnections = newNode.GetRadialConnections();
            int connections = nodeConnections.GetLength(1);
            for (int i = 0; i < connections; i++)
            {
                ConnectionPoint newConnection = new ConnectionPoint(i, newNode);
                int xPos = nodeConnections[0, i] + newNode.Location.X;
                int yPos = nodeConnections[1, i] + newNode.Location.Y;
                InitialiseRadialConnection(newConnection, xPos, yPos);
                newNode.AddRadialConnectionPoint(newConnection, i);
                newConnection.MouseDown += ConnectionPointClick;
            }
            CacheMinimumSpanningTree();
            return newNode;
        }

        private void NodeMouseDown(object? sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                dragging = true;
            }
            else if (e.Button == MouseButtons.Right)
            {
                Node node = sender as Node;
                NodeDeleteRightClick(node);
            }
        }
        private void NodeMouseMove(object? sender, MouseEventArgs e)
        {
            if (dragging)
            {
                Control node = sender as Control;
                Node movingNode = sender as Node;
                if (node != null && movingNode != null)
                {
                    node.BringToFront();
                    Point nodePoint = new Point(Cursor.Position.X - 50, Cursor.Position.Y - 82);
                    node.Location = nodePoint;
                    ConnectionPoint[] nodeConnectionPoints = movingNode.GetRadialConnectionPoints();
                    Connection[] connectionsToReWeight = movingNode.GetListOfConnections();
                    movingNode.SetXPos(node.Location.X);
                    movingNode.SetYPos(node.Location.Y);
                    int[,] nodeConnections = movingNode.GetRadialConnections();
                    for (int i = 0; i < nodeConnectionPoints.Length; i++)
                    {
                        int xPos = nodeConnections[0, i] + movingNode.Location.X;
                        int yPos = nodeConnections[1, i] + movingNode.Location.Y;
                        ConnectionPoint movingConnection = nodeConnectionPoints[i];
                        SetRadialConnectionPosition(movingConnection, xPos, yPos);
                        movingConnection.BringToFront();
                        if (movingConnection.GetConnectionStatus())
                        {
                            connectionsToReWeight[i].CalculateWeight();
                            network.ReWeightConnectionInAdjacencyList(connectionsToReWeight[i]);
                            int connectionListPosition = movingConnection.GetConnectionGraphicsListPosition();
                            /*
                            Debug.WriteLine($"Connection hash code: {movingConnection.GetHashCode()}");
                            Debug.WriteLine($"ConnectionListPoistion: {connectionListPosition}");
                            Debug.WriteLine($"Draw start points Length: {drawStartPoints.Length}");
                            Debug.WriteLine($"Draw end points Length: {drawEndPoints.Length}");
                            */
                            switch (movingConnection.GetConnectionEnd())
                            {
                                case "start": DrawCache(drawStartPoints, connectionListPosition, movingConnection); break;
                                case "end": DrawCache(drawEndPoints, connectionListPosition, movingConnection); break;
                            }
                        }
                    }
                    CacheGraphicsPath(connectionsToDraw, drawStartPoints, drawEndPoints);
                    CacheMinimumSpanningTree();
                    CacheBlueConnectionsToDraw();
                    for (int i = 0; i < packetsInNetwork.Length; i++)
                    {
                        if (packetsInNetwork[i] != null)
                        {
                            packetsInNetwork[i].ResetPacketMovements();
                            packetsInNetwork[i].BringToFront();
                        }
                    }
                    this.Invalidate();
                }
            }
        }
        private void NodeMouseUp(object? sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                dragging = false;
                network.PerformDijkstraForAllNodes();
                btnPlay.BringToFront();
                btnPause.BringToFront();
                CacheBlueConnectionsToDraw();
                for (int i = 0; i < packetsInNetwork.Length; i++)
                {
                    if (packetsInNetwork[i] != null)
                    {
                        packetsInNetwork[i].ResetPacketMovements();
                        packetsInNetwork[i].TraverseConnection();
                    }
                }
            }
        }
        private void ConnectionPointClick(object? sender, MouseEventArgs e)
        {
            ConnectionPoint connectionPoint = sender as ConnectionPoint;
            if (connectionPoint != null && e.Button == MouseButtons.Right)
            {
                ConnectionRightClickDelete(connectionPoint);
            }
            else if (connectionPoint != null && e.Button == MouseButtons.Left)
            {
                SetConnection(connectionPoint);
            }
        }

        private void SetConnection(ConnectionPoint connectionPoint)
        {
            if (!connectionPoint.GetConnectionStatus())
            {
                if (drawingConnection && connection)
                {
                    bool isSameNode = false;
                    ConnectionPoint[] connectionPointsToCheck = connectedFrom.GetRadialConnectionPoints();
                    for (int i = 0; i < connectionPointsToCheck.Length; i++)
                    {
                        if (connectionPointsToCheck[i] == connectionPoint)
                        {
                            isSameNode = true;
                            break;
                        }
                    }
                    if (!isSameNode)
                    {
                        network.AddConnection(connectedFrom, connectionPoint.GetParentNode(), radialPosition, connectionPoint.GetRotationalIndex());
                        drawingConnection = false;
                        connectionPoint.SetConnectionEnd("end");
                        ConnectionPoint startPoint = connectedFrom.GetRadialConnectionPoints()[radialPosition];
                        int listPosition = drawStartPoints.Length - 1;
                        startPoint.SetConnectionUse(true);
                        startPoint.SetConnectionGraphicsListPosition(listPosition);
                        connectionPoint.SetConnectionUse(true);
                        connectionPoint.SetConnectionGraphicsListPosition(listPosition);
                        SetDrawPoints(drawEndPoints, connectionPoint);
                        startPoint.BorderStyle = BorderStyle.Fixed3D;
                        connectionPoint.BorderStyle = BorderStyle.Fixed3D;
                        CacheGraphicsPath(connectionsToDraw, drawStartPoints, drawEndPoints);
                        CacheMinimumSpanningTree();
                        this.Invalidate();
                    }
                }
                else
                {
                    if (connection)
                    {
                        drawingConnection = true;
                        connectionPoint.SetConnectionEnd("start");
                        connectedFrom = connectionPoint.GetParentNode();
                        radialPosition = connectionPoint.GetRotationalIndex();
                        ResizeDrawPoints(1);
                        SetDrawPoints(drawStartPoints, connectionPoint);
                    }
                }
            }
        }

        private void SetDrawPoints(Point[] pointList, ConnectionPoint connectionPoint)
        {
            int length = pointList.Length - 1;
            pointList[length].X = connectionPoint.Location.X + 5;
            pointList[length].Y = connectionPoint.Location.Y + 5;
        }

        private void ChangeMousePaintPosition(object? sender, MouseEventArgs e)
        {
            if (drawingConnection)
            {
                drawEndPoints[drawEndPoints.Length - 1] = e.Location;
                CacheGraphicsPath(connectionsToDraw, drawStartPoints, drawEndPoints);
                this.Invalidate();
            }
        }
        private void CacheGraphicsPath(GraphicsPath connections, Point[] startPoints, Point[] endPoints)
        {
            connections.Reset();
            for (int i = 0; i < startPoints.Length; i++)
            {
                connections.StartFigure();
                connections.AddLine(startPoints[i], endPoints[i]);
            }
        }
        private void PaintConnections(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.DrawPath(blackPen, connectionsToDraw);
            if (currentlyHighlightedPacket != null || showingTree)
            {
                g.DrawPath(bluePen, drawBlueConnections);
            }
        }

        private void NodeDeleteRightClick(Node node)
        {
            ConnectionPoint[] connectionPoints = node.GetRadialConnectionPoints();
            for (int i = 0; i < connectionPoints.Length; i++)
            {
                if (connectionPoints[i].GetConnectionStatus() == true)
                {
                    DeleteConnection(connectionPoints[i]);
                }
                connectionPoints[i].Dispose();
            }
            node.RemoveAllConnectionsForDeletion();
            network.RemoveNode(node);
            node.Dispose();
            CacheMinimumSpanningTree();
            CacheGraphicsPath(connectionsToDraw, drawStartPoints, drawEndPoints);
            CacheBlueConnectionsToDraw();
            this.Invalidate();
        }
        private void ConnectionRightClickDelete(ConnectionPoint connectionPoint)
        {
            if (connectionPoint != null && connectionPoint.GetConnectionStatus())
            {
                DeleteConnection(connectionPoint);
                CacheMinimumSpanningTree();
                CacheGraphicsPath(connectionsToDraw, drawStartPoints, drawEndPoints);
                CacheBlueConnectionsToDraw();
                this.Invalidate();
            }
        }

        private void DeleteConnection(ConnectionPoint connectionPoint)
        {
            int connectionListPosition = connectionPoint.GetConnectionGraphicsListPosition();
            Connection[] allConnections = network.GetConnections();
            Connection connectionToRemove = network.GetConnections()[connectionListPosition];
            ConnectionPoint[] connectionPoints = connectionToRemove.GetConnectionPoints();
            ConnectionPoint otherConnectionPoint = connectionPoints[0];
            bool connectionIsBlue = false;
            if (connectionPoints[0] == connectionPoint)
            {
                otherConnectionPoint = connectionPoints[1];
            }
            for (int i = connectionListPosition; i < drawStartPoints.Length - 1; i++)
            {
                int next = i + 1;
                drawStartPoints[i] = drawStartPoints[next];
                drawEndPoints[i] = drawEndPoints[next];
                ConnectionPoint[] nextConnectionPoints = allConnections[next].GetConnectionPoints();
                nextConnectionPoints[0].SetConnectionGraphicsListPosition(i);
                nextConnectionPoints[1].SetConnectionGraphicsListPosition(i);
                /*
                Debug.WriteLine($"Connection 1 hash code {nextConnectionPoints[0].GetHashCode()}");
                Debug.WriteLine($"Connection 2 hash code {nextConnectionPoints[1].GetHashCode()}");
                Debug.WriteLine($"Setting connection list position to: {i}");
                */
            }
            ResizeDrawPoints(-1);
            connectionPoint.SetConnectionUse(false);
            connectionPoint.BorderStyle = BorderStyle.FixedSingle;
            otherConnectionPoint.SetConnectionUse(false);
            otherConnectionPoint.BorderStyle = BorderStyle.FixedSingle;
            network.RemoveConnection(connectionToRemove);
            for (int i = 0; i < currentBluePathConnections.Length; i++)
            {
                if (connectionToRemove.GetConnectionID() == currentBluePathConnections[i].GetConnectionID())
                {
                    connectionIsBlue = true;
                    break;
                }
            }
            if (connectionIsBlue && currentlyHighlightedPacket != null)
            {
                TerminatePacket(currentlyHighlightedPacket);
            }
        }

        private void CancelDrawingConnection(object? sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && drawingConnection == true)
            {
                this.drawingConnection = false;
                ResizeDrawPoints(-1);
                CacheGraphicsPath(connectionsToDraw, drawStartPoints, drawEndPoints);
                this.Invalidate();
            }

        }

        private void ResizeDrawPoints(int ammount)
        {
            Array.Resize(ref drawStartPoints, drawStartPoints.Length + ammount);
            Array.Resize(ref drawEndPoints, drawEndPoints.Length + ammount);
        }

        private void PlayClick(object? sender, EventArgs e)
        {
            if (sender != null)
            {
                btnPlay.BackColor = Color.Teal;
                btnPause.BackColor = Color.White;
                timer.Enabled = true;
            }
        }
        private void PauseClick(object? sender, EventArgs e)
        {
            if (sender != null)
            {
                btnPlay.BackColor = Color.White;
                btnPause.BackColor = Color.Teal;
                timer.Enabled = false;
            }
        }

        private void Run1CycleClick(object? sender, EventArgs e)
        {
            if (sender != null)
            {
                TriggerPacketsCreation();
            }
        }

        private void Run1CycleTick(object? sender, EventArgs e)
        {
            if (sender != null)
            {
                for (int i = 0; i < packetsInNetwork.Length; i++)
                {
                    if (packetsInNetwork[i] == null)
                    {
                        for (int j = i; j < packetsInNetwork.Length - 1; j++)
                        {
                            packetsInNetwork[j] = packetsInNetwork[j + 1];
                        }
                        Array.Resize(ref packetsInNetwork, packetsInNetwork.Length - 1);
                    }
                    DataPacket currentPacket = packetsInNetwork[i];
                    currentPacket.BringToFront();
                    bool packetReachedEndOfCurrentTraversal = currentPacket.TraverseConnection();
                    if (packetReachedEndOfCurrentTraversal)
                    {
                        currentPacket.SetPointsForNextTraversal();
                    }
                }
            }
        }

        private void TriggerPacketsCreation()
        {
            Node[] nodes = network.GetNodes();
            DataPacket[] packets = new DataPacket[0];
            for (int i = 0; i < nodes.Length; i++)
            {
                DataPacket packet = nodes[i].PackPacketPath();
                if (packet != null)
                {
                    Array.Resize(ref packets, packets.Length + 1);
                    packets[packets.Length - 1] = packet;
                    SetPacketControls(packet);
                    packet.SetPointsForNextTraversal();
                }
            }
            int oldLength = packetsInNetwork.Length;
            int packetsIndex = 0;
            Array.Resize(ref packetsInNetwork, packetsInNetwork.Length + packets.Length);
            for (int i = oldLength; i < packetsInNetwork.Length; ++i)
            {
                packetsInNetwork[i] = packets[packetsIndex];
                packetsIndex++;
            }
            
        }

        private void SetPacketControls(DataPacket packet)
        {

            packet.Click += PacketClick;
            Controls.Add(packet);
            packet.Show();
            packet.BringToFront();
        }

        private void PacketClick(object? sender, EventArgs e)
        {
            DataPacket packet = sender as DataPacket;
            if (packet != null)
            {
                try
                {
                    showingTree = false;
                    btnMinimumSpanningTree.BackColor = Color.White;
                    currentlyHighlightedPacket = packet;
                    GetPacketMoveStartAndEnd(packet);
                    CacheGraphicsPath(drawBlueConnections, bluePenStartPoints, BluePenEndPoints);
                }
                catch (Exception i)
                {
                    TerminatePacket(packet);
                }
                this.Invalidate();

            }
        }

        private void GetPacketMoveStartAndEnd(DataPacket packet)
        {
            if (packet != null)
            {
                PacketPathStack pathToDraw = packet.GetWholeStackForDrawPath();
                Node[] path = UnpackPacketPath(pathToDraw);
                int pathLength = path.Length;
                //Debug.WriteLine($"Path length: {pathLength}");
                Array.Resize(ref bluePenStartPoints, pathLength);
                Array.Resize(ref BluePenEndPoints, pathLength);
                Connection[] connectionsToTrace = new Connection[pathLength];
                Connection firstConnection = packet.GetCurrentConnection();
                connectionsToTrace[0] = firstConnection;

                for (int i = 1; i < pathLength; i++)
                {
                    //Debug.WriteLine("Finding connections");
                    Node[] currentConnectionsToNode = path[i-1].GetConnectedNodes();
                    //Debug.WriteLine($"Length of current connections: {currentConnectionsToNode.Length}");
                    //Debug.WriteLine($"Path index node: {path[i].GetID()}");
                    for (int j = 0; j < currentConnectionsToNode.Length; j++)
                    {
                        if (currentConnectionsToNode[j] != null)
                        {
                            //Debug.WriteLine($"Looking for connection, current: {currentConnectionsToNode[j].GetID()}, index: {j}");
                            if (currentConnectionsToNode[j].GetID() == path[i].GetID())
                            {
                                //Debug.WriteLine("Found next connection");
                                //Debug.WriteLine($"currentConnectionsToNode[j]: {currentConnectionsToNode[j].GetID()}");
                                //Debug.WriteLine($"GetListOfConnections()[j]: {path[i].GetListOfConnections()[j].GetConnectionID()}");
                                Connection[] nextConnections = path[i-1].GetListOfConnections();
                                connectionsToTrace[i] = nextConnections[j];
                                //Debug.WriteLine($"Connections to trace [i]: {connectionsToTrace[i].GetConnectionID()}");
                                break;
                            }
                        }
                    }
                }
                currentBluePathConnections = connectionsToTrace;
                CacheBlueConnectionsToDraw();
            }
        }

        private void TerminatePacket(DataPacket packetToTerminate)
        {
            packetToTerminate.TerminatePackage();
            drawBlueConnections.Reset();
            currentlyHighlightedPacket = null;
            this.Invalidate();
        }

        private void CacheBlueConnectionsToDraw()
        {
            try
            {
                Array.Resize(ref bluePenStartPoints, currentBluePathConnections.Length);
                Array.Resize(ref BluePenEndPoints, currentBluePathConnections.Length);
                for (int i = 0; i < currentBluePathConnections.Length; i++)
                {
                    ConnectionPoint[] pointsToConnect = currentBluePathConnections[i].GetConnectionPoints();
                    DrawCache(bluePenStartPoints, i, pointsToConnect[0]);
                    DrawCache(BluePenEndPoints, i, pointsToConnect[1]);
                }
                CacheGraphicsPath(drawBlueConnections, bluePenStartPoints, BluePenEndPoints);
            }
            catch
            {
                TerminatePacket(currentlyHighlightedPacket);
            }
        }

        private Node[] UnpackPacketPath(PacketPathStack pathToDraw)
        {
            Node[] path = new Node[1];
            bool foundEnd = false;
            while (!foundEnd)
            {
                path[path.Length - 1] = pathToDraw.Pop();
                Debug.WriteLine($"");
                if (path[path.Length - 1] != null)
                {
                    //Debug.WriteLine($"Next node in path: {path[path.Length - 1].GetID()}");
                    Array.Resize(ref path, path.Length + 1);
                }
                else if (path[path.Length - 1] == null)
                {
                    //Debug.WriteLine($"Found end of path");
                    foundEnd = true;
                    Array.Resize(ref path, path.Length - 1);
                }
            }
            for (int i = path.Length - 1; i >= 0; i--)
            {
                pathToDraw.Push(path[i]);
            }
            return path;
        }

        private void DrawCache(Point[] pointArrayUsed, int index, ConnectionPoint pointsToConnect)
        {
            pointArrayUsed[index].X = pointsToConnect.Location.X + 5;
            pointArrayUsed[index].Y = pointsToConnect.Location.Y + 5;
        }

        private void ShowMinimumSpanningTree(object? sender, EventArgs e)
        {
            if (sender != null)
            {
                if (!showingTree)
                {
                    showingTree = true;
                    btnMinimumSpanningTree.BackColor = Color.Teal;
                    CacheMinimumSpanningTree();
                    currentlyHighlightedPacket = null;
                    this.Invalidate();
                    /*
                    Debug.WriteLine($"Blue pen start points length: {bluePenStartPoints.Length}");
                    Debug.WriteLine($"Blue pen end points length: {BluePenEndPoints.Length}");

                    int penLength = bluePenStartPoints.Length;
                    for (int i = 0; i < penLength; i++)
                    {
                        Debug.WriteLine($"Next points: {bluePenStartPoints[i].X},{bluePenStartPoints[i].Y} : {BluePenEndPoints[i].X},{BluePenEndPoints[i].Y}");
                    }
                    */
                }
                else
                {
                    //Debug.WriteLine($"Hiding minimum spanning tree");
                    showingTree = false;
                    btnMinimumSpanningTree.BackColor = Color.White;
                    drawBlueConnections.Reset();
                    this.Invalidate();
                }
            }
           
        }
        private void CacheMinimumSpanningTree()
        {
            if (showingTree)
            {
                Connection[] minimumSpanningTreeConnections = new Connection[0];
                Node[] currentlyUsedNodes = new Node[0];
                bool[] visited = new bool[network.GetNodes().Length];
                Connection[] connectionsToDraw = network.PerformPrimsAlgorithm(minimumSpanningTreeConnections, currentlyUsedNodes, visited);
                currentBluePathConnections = connectionsToDraw;
                CacheBlueConnectionsToDraw();
            }
        }
    }
}

