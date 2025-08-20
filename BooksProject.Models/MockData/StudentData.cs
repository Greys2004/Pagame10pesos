using BooksProject.Models.Entities;

namespace BooksProject.Models.MockData;

public static class StudentData
{
    public static List<Student> GetStudents() => new List<Student>
    {
        new Student { Name = "Cathy",  Marks = new List<int> { 9, 8, 10 } },
        new Student { Name = "Martin", Marks = new List<int> { 10, 9, 10, 10 } },
        new Student { Name = "Bethy",  Marks = new List<int> { 6, 5, 10, 10 } },
        new Student { Name = "Alex",   Marks = new List<int> { 10, 9, 10 } },
        new Student { Name = "Sophie", Marks = new List<int> { 6, 6, 6 } },
        new Student { Name = "David",  Marks = new List<int> { 10, 10, 10, 10 } },
        new Student { Name = "Emma",   Marks = new List<int> { 9, 3, 3, 4 } },
        new Student { Name = "John",   Marks = new List<int> { 9, 10, 10 } },
        new Student { Name = "Liam",   Marks = new List<int> { 9, 10, 7, 6 } },
        new Student { Name = "Olivia", Marks = new List<int> { 9, 8, 3 } }
    };
}