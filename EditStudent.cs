using System;
using System.Collections.Generic;

namespace Finals_ISPRGG1
{

    internal static class EditStudent
    {

        public static void Run(List<Dictionary<string, string>> studentList, Dictionary<string, string> studentID)
        {

            Console.WriteLine("Edit a Student.\n");

            Console.Write("Enter Student ID: ");
            string searchID = (Console.ReadLine() ?? string.Empty).Trim();

            bool found = false;

            for (int i = 0; i < studentList.Count; i++)
            {

                if (studentList[i]["ID"] == searchID)
                {

                    found = true;

                    Console.WriteLine("\nStudent Found!");
                    Console.WriteLine("Last Name: " + studentList[i]["lastName"]);
                    Console.WriteLine("First Name: " + studentList[i]["firstName"]);
                    Console.WriteLine("Middle Name: " + studentList[i]["middleName"]);
                    Console.WriteLine("Course: " + studentList[i]["Course"]);
                    Console.WriteLine("ID: " + studentList[i]["ID"]);
                    Console.WriteLine("\nEnter New Information.");

                    string lastName;
                    while (true)
                    {

                        Console.Write("Last Name: ");
                        lastName = (Console.ReadLine() ?? string.Empty).Trim();

                        if (!string.IsNullOrWhiteSpace(lastName) && lastName.Length <= 20)
                        {

                            break;
                        }

                        Console.WriteLine("Maximum of 20 characters only. Try again.");
                    }

                    string firstName;
                    while (true)
                    {

                        Console.Write("First Name: ");
                        firstName = (Console.ReadLine() ?? string.Empty).Trim();

                        if (!string.IsNullOrWhiteSpace(firstName) && firstName.Length <= 20)
                        {

                            break;
                        }

                        Console.WriteLine("Maximum of 20 characters only. Try again.");
                    }

                    string middleName;
                    while (true)
                    {

                        Console.Write("Middle Name: ");
                        middleName = (Console.ReadLine() ?? string.Empty).Trim();

                        if (!string.IsNullOrWhiteSpace(middleName) && middleName.Length <= 20)
                        {

                            break;
                        }

                        Console.WriteLine("Maximum of 20 characters only. Try again.");
                    }

                    string course;
                    while (true)
                    {

                        Console.Write("Course: ");
                        course = (Console.ReadLine() ?? string.Empty).Trim();

                        if (!string.IsNullOrWhiteSpace(course) && course.Length <= 20)
                        {

                            break;
                        }

                        Console.WriteLine("Maximum of 20 characters only. Try again.");
                    }


                    studentList[i]["lastName"] = lastName;
                    studentList[i]["firstName"] = firstName;
                    studentList[i]["middleName"] = middleName;
                    studentList[i]["Course"] = course;

                    string id = studentList[i]["ID"];
                    studentID[id] = $"{lastName}, {firstName} {middleName} - {course}";

                    Console.WriteLine("\nStudent information successfully updated!");

                    break;
                }
            }

            if (!found)
            {

                Console.WriteLine("\nStudent not found!");
            }

            Console.Write("Press any key to continue...");
            Console.ReadKey();
            Console.Clear();
        }
    }
}
