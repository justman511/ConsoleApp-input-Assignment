using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace ConsoleApp_input_Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Prompt the user for input
            Console.WriteLine("Enter a number:");
            // log the number to a file
            string input = Console.ReadLine();
            string filePath = "C:\\Users\\oomol\\OneDrive\\Desktop\\C_Sharp_PROJECT\\output.txt";
            File.WriteAllText(filePath, input);
            Console.WriteLine("Number logged to file.");
            string readInput = File.ReadAllText(filePath);
            Console.WriteLine("Number read from file: " + readInput);
            Console.Read();
        }
    }
}
