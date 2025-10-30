using System;
using System.IO;

namespace ExceptionsAssignment_25
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string fileName = PromptNonEmpty("Enter the file name (path allowed): ");

            // Check if the file exists
            if (File.Exists(fileName))
            {
                string content = ReadFile(fileName);
                Console.WriteLine("\nFile content:");
                Console.WriteLine(content);
            }
            // Otherwise, create a new one
            else
            {
                Console.WriteLine("File not found.");

                bool create = AskYesNo("Do you want to create a new file? (yes/no): ");
                if (create)
                {
                    // RISK AREA: the value might be null, so it's a good idea to check for null before writing to the file
                    string? contentToWrite = Prompt("Enter the text that will be saved into the new file: ");

                    bool wasWriteSuccess = WriteFile(fileName, contentToWrite);

                    // Notification to the user if not successful
                    Console.WriteLine($"File '{fileName}' has been created and saved.");
                }
                else
                {
                    Console.WriteLine("File was not created.");
                }
            }

            Console.WriteLine("Program has ended.");
        }

        /// <summary>
        /// Displays a message and returns user input
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        private static string? Prompt(string message)
        {
            Console.Write(message);
            return Console.ReadLine();
        }

        private static string PromptNonEmpty(string message)
        {
            while (true)
            {
                string? input = Prompt(message);
                if (!string.IsNullOrWhiteSpace(input))
                    return input;

                Console.WriteLine("Error: Value cannot be empty. Please try again.");
            }
        }

        private static bool AskYesNo(string message)
        {
            while (true)
            {
                // Trim removes extra spaces
                string answer = (Prompt(message) ?? "").Trim().ToLowerInvariant();

                // Another way to write if-statements without using && or ||
                if (answer is "y" or "yes" or "k" or "kyllä")
                    return true;
                if (answer is "n" or "no" or "ei")
                    return false;

                Console.WriteLine("Please answer in the form yes/no (y/n, kyllä/ei).");
            }
        }

        /// <summary>
        /// Reads a file from a given path
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        private static string ReadFile(string path)
        {
            // RISK AREA: This may throw errors such as FileNotFound, UnauthorizedAccess, IOException
            return File.ReadAllText(path);
        }

        /// <summary>
        /// Writes to a file
        /// </summary>
        /// <param name="path">Where to write</param>
        /// <param name="content">What to write</param>
        private static bool WriteFile(string path, string content)
        {
            // RISK AREA: This may throw errors such as DirectoryNotFound, UnauthorizedAccess, IOException
            File.WriteAllText(path, content);

            return true;
        }
    }
}
