using System;
using System.Collections.Generic;
using System.IO;

namespace Finals_ISPRGG1
{

    internal static class SaveStudents
    {

        public static void Run(List<Dictionary<string, string>> studentList)
        {

            Console.WriteLine("Save Student Records.\n");

            Console.Write("Enter file name: ");
            string fileName = (Console.ReadLine() ?? string.Empty).Trim();

            if (string.IsNullOrWhiteSpace(fileName))
            {

                Console.WriteLine("\nFile name cannot be empty.");
            }
            else
            {

                string filePath = fileName.EndsWith(".txt", StringComparison.OrdinalIgnoreCase)
                    ? fileName
                    : fileName + ".txt";

                try
                {

                    using (StreamWriter writer = new StreamWriter(filePath))
                    {

                        foreach (Dictionary<string, string> student in studentList)
                        {

                            writer.WriteLine(
                                student["lastName"] + "," +
                                student["firstName"] + "," +
                                student["middleName"] + "," +
                                student["Course"] + ", " +
                                student["ID"]
                            );
                        }
                    }

                    Console.WriteLine("\nStudent records successfully saved!");
                    Console.WriteLine("Total records saved: " + studentList.Count);
                }
                catch (Exception)
                {

                    Console.WriteLine("\nError saving student records.");
                }
            }

            Console.Write("Press any key to continue...");
            Console.ReadKey();
            Console.Clear();
        }
    }
}
