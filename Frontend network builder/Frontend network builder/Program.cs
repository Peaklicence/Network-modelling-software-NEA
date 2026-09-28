using System;
using System.Diagnostics;

namespace Frontend_network_builder
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            //Debug.WriteLine("Testing debug logs");
            Application.Run(new Form1());
        }
    }
}