using System;
using System.Collections.Generic;
using System.IO;

namespace HW_01_BSEF23M039
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int input;
            StudentRecords records = new StudentRecords();

            do
            {
                Console.WriteLine("1. Add Student");
                Console.WriteLine("2. View Students");
                Console.WriteLine("3. Exit");
                Console.Write("Enter choice: ");

                // Read input safely
                if (!int.TryParse(Console.ReadLine(), out input))
                {
                    Console.WriteLine("Invalid input, try again.");
                    continue;
                }

                if (input == 1)
                {
                    Console.Write("\nStudent Id: ");
                    int id = int.Parse(Console.ReadLine());

                    Console.Write("Student Name: ");
                    string name = Console.ReadLine();

                    Console.Write("Age: ");
                    int age = int.Parse(Console.ReadLine());

                    Console.Write("Department: ");
                    string department = Console.ReadLine();

                    Student s = new Student(id, name, age, department);
                    records.SaveStudent(s);

                    Console.WriteLine("Student Saved!\n\n");
                }
                else if (input == 2)
                {
                    List<Student> students = records.GetStudents();
                    Console.WriteLine("All Students:");
                    foreach (var s in students)
                    {
                        Console.WriteLine("---------");
                        Console.WriteLine(s);
                        Console.WriteLine("---------");
                    }
                    Console.WriteLine();
                }

            } while (input != 3);

            Console.WriteLine("Exiting...");
        }
    }
}
