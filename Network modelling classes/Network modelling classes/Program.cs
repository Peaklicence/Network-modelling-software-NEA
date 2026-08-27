using System;

// when ip is returned, it is not working
// when a new node is made, ip is changed for all nodes, don't know why


namespace NetworkClasses
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Network network = new Network();

            Interface(network);
        }

        static void Interface(Network network)
        {
            // Change this later for a non command line interface
            while (true)
            {
                Console.WriteLine("\n$");
                string input = Console.ReadLine();
                if (input.Length < 7)
                {
                    Console.WriteLine("invalid command");
                }
                else
                {
                    string command = input.Substring(0, 3);
                    string addOrRemove = input.Substring(4, 3);
                    string inputInfo;
                    if (input.Length > 7)
                    { inputInfo = input.Substring(8, input.Length - 8); }
                    else { inputInfo = "default"; }
                    switch (command)
                    {
                        case "add": CheckAdd(addOrRemove,inputInfo, network); break;
                        case "sub": CheckSub(addOrRemove,inputInfo, network); break;
                        default: Console.WriteLine("invalid command"); break;
                    }
                }
            }
        }

        static void CheckAdd(string addOrRemove,string nodeType, Network network)
        {
            switch (addOrRemove)
            {
                case "nod": AddNode(network, nodeType); break;
                case "con": AddConnection(network); break;
                default : Console.WriteLine("invalid command"); break;
            }
        }
        static void CheckSub(string addOrRemove, string inputInfo, Network network)
        {
            switch (addOrRemove)
            {
                case "nod": RemoveNode(network, inputInfo); break;
                case "con": RemoveConnection(network); break;
                default: Console.WriteLine("invalid command"); break;
            }
        }

        static void AddNode(Network network, string nodeType)
        {
            network.AddNode(nodeType);
            network.DisplayNodes();
        }
        static void RemoveNode(Network network, string inputInfo)
        {

            if (inputInfo == "default")
            {
                do
                {
                    Console.WriteLine("enter a node to remove");
                    inputInfo = Console.ReadLine();
                } while (inputInfo != null);
            }
            Convert.ToInt32(inputInfo);
            Node node = network.FindNode($"0.0.0.{inputInfo}");
            int[] IP = node.GetIP();
            network.RemoveNode(IP);
            network.DisplayNodes();
        }
        static void AddConnection(Network network)
        {
            Console.WriteLine("add connection");
        }
        static void RemoveConnection(Network network)
        {
            Console.WriteLine("remove connection");
        }
    }
}