using SchoolManagementSystem;
using System.Linq;// query
// See https://aka.ms/new-console-template for more information

// Initialize Student Manager
StudentManager studentManager = new StudentManager();
// main system
Console.WriteLine("Welcome to the Student Management System");

//system menu
while(true)
{
    Console.WriteLine("1. View All Students");
    Console.WriteLine("2. Add New Student");
    Console.WriteLine("3. Search Student by Name");
    Console.WriteLine("4. Delete Student by ID");
    Console.WriteLine("5. update Student by ID");
    Console.WriteLine("6. Exit");
    Console.Write("Select an option: ");
    if(!int.TryParse(Console.ReadLine(), out int input) || input < 1 || input > 6)
    {
        Console.WriteLine("Invalid input. Please enter a number between 1 and 6.");
        continue;
    }

    switch(input)
    {
        case 1:
            Console.WriteLine("Student List:");
            studentManager.DisplayAllStudents();
            break;
        case 2:
                Console.WriteLine("Add New Student:");
                Console.Write("Enter Name: ");
                var name = Console.ReadLine()??"";
                Console.Write("Enter Age: ");
                 if(!int.TryParse(Console.ReadLine(), out int age))
                 {
                        Console.WriteLine("Invalid age input.");
                        continue;
                 }
                studentManager.AddStudent(name, age);
            break;
        case 3:
            Console.Write("Enter Name to search: ");
            var searchName = Console.ReadLine()??"";
            studentManager.SearchStudentsByName(searchName);
            break;
        case 4:
            Console.Write("Enter Student ID to delete: ");
            var studentId = Console.ReadLine()??"";
            studentManager.RemoveStudent(studentId);
            break;
        case 5:
                Console.Write("Enter Student ID to update: ");
                var updateId = Console.ReadLine()??"";
                Console.Write("Enter new Name: ");
                var newName = Console.ReadLine()?? "";
                Console.Write("Enter new Age: ");
                if(!int.TryParse(Console.ReadLine(), out int newAge))
                {
                        Console.WriteLine("Invalid age input.");
                        continue;
                }
                studentManager.UpdateStudent(updateId, newName, newAge);
            break;
        case 6:
            Console.WriteLine("Exiting the system. Goodbye!");
            return;
        default:
            Console.WriteLine("Invalid option. Please try again.");
            break;
    }
}
