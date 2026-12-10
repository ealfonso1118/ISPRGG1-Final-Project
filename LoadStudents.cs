using System;
using System.Collections.Generic;
using System.IO;

namespace Finals_ISPRGG1
{

    internal static class LoadStudents
    {

        public static void Run(List<Dictionary<string, string>> studentList, Dictionary<string, string> studentID)
        {

            Console.WriteLine("Load Student Records.\n");

            Console.Write("Enter file name: ");
            string loadFileName = (Console.ReadLine() ?? string.Empty).Trim();

            if (string.IsNullOrWhiteSpace(loadFileName))
            {

                Console.WriteLine("\nFile name cannot be empty.");
            }
            else
            {

                string filePath = loadFileName.EndsWith(".txt", StringComparison.OrdinalIgnoreCase)
                    ? loadFileName
                    : loadFileName + ".txt";

                int loadedCount = 0;
                int malformedCount = 0;
                int duplicateCount = 0;

                try
                {

                    using (StreamReader reader = new StreamReader(filePath))
                    {

                        string? line;

                        while ((line = reader.ReadLine()) != null)
                        {

                            if (string.IsNullOrWhiteSpace(line))
                            {

                                continue;
                            }

                            string[] studentData = line.Split(',');

                            if (studentData.Length != 5)
                            {

                                malformedCount++;
                                continue;
                            }

                            string lastName = studentData[0].Trim();
                            string firstName = studentData[1].Trim();
                            string middleName = studentData[2].Trim();
                            string course = studentData[3].Trim();
                            string id = studentData[4].Trim();

                            if (studentID.ContainsKey(id))
                            {

                                duplicateCount++;
                                continue;
                            }

                            Dictionary<string, string> student = new Dictionary<string, string>();

                            student["lastName"] = lastName;
                            student["firstName"] = firstName;
                            student["middleName"] = middleName;
                            student["Course"] = course;
                            student["ID"] = id;

                            studentList.Add(student);
                            studentID[id] = $"{lastName}, {firstName} {middleName} - {course}";
                            loadedCount++;
                        }
                    }

                    Console.WriteLine("\nStudent records successfully loaded!");
                    Console.WriteLine("Total records loaded: " + loadedCount);

                    if (malformedCount > 0)
                    {

                        Console.WriteLine("Skipped malformed lines: " + malformedCount);
                    }

                    if (duplicateCount > 0)
                    {

                        Console.WriteLine("Skipped duplicate IDs: " + duplicateCount);
                    }
                }
                catch (FileNotFoundException)
                {

                    Console.WriteLine("\nFile not found!");
                }
                catch (Exception)
                {

                    Console.WriteLine("\nError loading student records.");
                }
            }

            Console.Write("Press any key to continue...");
            Console.ReadKey();
            Console.Clear();
        }
    }
}
