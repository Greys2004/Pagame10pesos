using System.Globalization;
using BooksProject.Models.Entities;

namespace BooksProject.Models.Ling;

public class Any
{
    //Usando LINQ, implementa el método IsAnyNumberNegative que verifique
//si en la colección de números existe algún número menor que 0.

    public static bool isAnyNumberNegative(List<int> numbers)
    {
    //     foreach (var number in numbers)
    //     {
    //         if (number < 0)
    //         {
    //             return true;
    //         }
    //     }
    //     return false;
        return numbers.Any(n => n < 0);
        
    }
    
    
    
    
    
    //Usando LINQ, implementa el método AreThereAnyBigCats, el cual verificará
    //si en la colección de Mascotas (Pets) existe algún gato que pese más de 2 kilos.
    public static bool gatoMayorA2(List<Pet> pets)
    {
        return pets.Any(p => p.PetType == PetType.Cat && p.Weight > 2f);
    }
}