using System;

namespace Finals_ISPRGG1;

public class DeleteStudent
{
    public static void Run(List<Dictionary<string, string>> students, Dictionary<string, string> studentID)
    {
        Console.WriteLine("Delete a Student.\n");

        Console.Write("Enter the ID number of the student you want to delete: ");
        string id = Console.ReadLine() ?? string.Empty;

        if (studentID.ContainsKey(id))
        {
            string fullInfo = studentID[id];

            Console.WriteLine("\nStudent Found!");
            Console.WriteLine("--------------------------------");
            Console.WriteLine("ID: " + id);
            Console.WriteLine("Name: " + fullInfo);
            Console.WriteLine("--------------------------------");

            Console.Write("\nAre you sure you want to delete this student? (Y/N): ");
            string confirmDelete = Console.ReadLine() ?? string.Empty;

            if (confirmDelete.Trim().ToUpper() == "Y")
            {
                studentID.Remove(id);
                students.RemoveAll(student => student.ContainsKey("ID") && student["ID"] == id);

                Console.WriteLine("\nStudent successfully deleted!");
            }
            else
            {
                Console.WriteLine("\nDeletion cancelled.");
            }
        }
        else
        {
            Console.WriteLine("\nStudent not found!");
        }

        Console.Write("Press any key to continue...");
        Console.ReadKey();
        Console.Clear();
    }
}
