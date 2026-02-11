namespace SchoolManagementSystem
{
    using System;
    using System.Collections.Generic;

    public class StudentManager
    {
        // List to store student records
        private List<Student> _students;

        // Constructor to initialize the student list
        public StudentManager()
        {
            _students = new List<Student>()
            {
                new Student("Alice", 20),
                new Student("Bob", 22),
                new Student("Charlie", 21),
                new Student("Diana", 23),
                new Student("Ethan", 20)
            };
        }
        // Method to add a new student
        public void AddStudent(string name, int age)
        {
            Student newStudent = new Student(name, age);
            _students.Add(newStudent);
        }
        // Method to search for students by name
        public void SearchStudentsByName(string name)
        {
            List<Student> foundStudents = _students.FindAll(s => s.Name.IndexOf(name, StringComparison.OrdinalIgnoreCase) >= 0);
            if (foundStudents.Count == 0)
            {
                Console.WriteLine("No students found with that name.");
            }else
            {
                Console.WriteLine("Search Results:");
                foreach (var student in foundStudents)
                {
                    Console.WriteLine(student.GetDetails());
                }
            }
        }       
        // Method to remove a student by ID
        public void RemoveStudent(string studentId)
        {
                Student? studentToRemove = _students.Find(s => s.Id == studentId);
                if (studentToRemove != null)
                {
                        _students.Remove(studentToRemove);
                        Console.WriteLine("Student removed successfully.");
                }
                else
                {
                        Console.WriteLine("Student with the given ID not found.");
                }
        }
        // update student by ID
        public void UpdateStudent(string studentId, string newName, int newAge)
        {
                Student? studentToUpdate = _students.Find(s => s.Id == studentId);
                if (studentToUpdate != null)
                {
                        // Using reflection to set private properties
                        var nameProp = typeof(Student).GetProperty("Name");
                        var ageProp = typeof(Student).GetProperty("Age");
                        if (nameProp != null && ageProp != null)
                        {
                                nameProp.SetValue(studentToUpdate, newName);
                                ageProp.SetValue(studentToUpdate, newAge);
                                Console.WriteLine("Student updated successfully.");
                        }
                }
                else
                {
                        Console.WriteLine("Student with the given ID not found.");
                }
        }
        // Method to display all students
        public void DisplayAllStudents()
        {
                if (_students.Count == 0)
            {
                Console.WriteLine("No students available.");
                return;
            }else
            {
                Console.WriteLine("Student List:");
                foreach (var student in _students)
                {
                        Console.WriteLine(student.GetDetails());
                }
            }
        }
    }
}