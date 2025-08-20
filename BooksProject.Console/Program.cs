// See https://aka.ms/new-console-template for more information

using BooksProject.Models.Ling;
using BooksProject.Models.MockData;

Console.WriteLine("Hello, World!");

var students = StudentData.GetStudents();
var candidates = Where.GetScholarshipCandidates(students);
Console.WriteLine("ScholarshipCandidates:");

foreach (var student  in candidates)
{
    Console.WriteLine($"- {student.Name} Average: {student.Marks.Average()}");
}



Console.WriteLine("Ejercicio con ANY");
var numbers = new List<int> {1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11,-3, 12, 13, 14, 15};
var numbers2 = new List<int> {1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15};

Console.WriteLine("Lista 1");
Console.WriteLine($"Hay numeros negativos? {Any.isAnyNumberNegative(numbers)}");

Console.WriteLine("Lista 2");
Console.WriteLine($"Hay numeros negativos? {Any.isAnyNumberNegative(numbers2)}");


Console.WriteLine("Gatos mayor a 2k:");
var listaPets = PetData.GetPets();
Console.WriteLine($" Hay gatos obesos: {Any.gatoMayorA2(listaPets)}");


var petsName = listaPets
    .Select(p => p.Name)
    .ToList();

foreach (var petName in petsName)
{
    Console.WriteLine(petName);
}
    