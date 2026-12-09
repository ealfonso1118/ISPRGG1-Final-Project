using System;

namespace Finals_ISPRGG1;

public class DeleteStudent
{
    public static void Run(List<Dictionary<string, string>> students, Dictionary<string, string> studentID)
    {
        Console.WriteLine("Delete a Student.\n");

        Console.Write("Enter the ID number of the student you want to delete: ");
        string id = Console.ReadLine();

        if (studentID.ContainsKey(id))
        {
            studentID.Remove(id);
            students.RemoveAll(student => student.ContainsKey("ID") && student["ID"] == id);
            Console.WriteLine($"Student with ID {id} has been deleted.");
        }
        else
        {
            Console.WriteLine("Student not found.");
        }
    }
}
