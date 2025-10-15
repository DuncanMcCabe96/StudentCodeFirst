using System;
using System.Data.Entity;

namespace StudentCodeFirst
{
    // Main Program
    class Program
    {
        static void Main(string[] args)
        {
            using (var context = new SchoolContext())
            {
                // Create and add a new student
                var student = new Student
                {
                    StudentName = "John Doe",
                    DateOfBirth = new DateTime(2000, 1, 15),
                    Height = 5.8m,
                    Weight = 150.5f
                };

                context.Students.Add(student);
                context.SaveChanges();

                Console.WriteLine("Student added successfully!");
                Console.WriteLine($"Student ID: {student.StudentId}");
                Console.WriteLine($"Student Name: {student.StudentName}");
            }

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }

    // Domain Entity Class
    public class Student
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public decimal Height { get; set; }
        public float Weight { get; set; }
    }

    // DbContext Class
    public class SchoolContext : DbContext
    {
        public SchoolContext() : base()
        {
        }

        public DbSet<Student> Students { get; set; }
    }
}