using BooksProject.Models.Entities;

namespace BooksProject.Models.MockData;

public class PetData
{
    public static List<Pet> GetPets() => new List<Pet>()
    {
        new Pet { Id = 1, Name = "Peter", PetType = PetType.Dog, Weight = 8f },
        new Pet { Id = 2, Name = "Milo", PetType = PetType.Cat, Weight = 4.5f },
        new Pet { Id = 3, Name = "Rocky", PetType = PetType.Dog, Weight = 12.3f },
        new Pet { Id = 4, Name = "Luna", PetType = PetType.Cat, Weight = 3.8f },
        new Pet { Id = 5, Name = "Coco", PetType = PetType.Bird, Weight = 0.5f },
        new Pet { Id = 6, Name = "Nemo", PetType = PetType.Fish, Weight = 0.1f },
        new Pet { Id = 7, Name = "Bunny", PetType = PetType.Rabbit, Weight = 2.2f },
        new Pet { Id = 8, Name = "Max", PetType = PetType.Dog, Weight = 10f },
        new Pet { Id = 9, Name = "Chloe", PetType = PetType.Cat, Weight = 5.2f },
        new Pet { Id = 10, Name = "Kiwi", PetType = PetType.Bird, Weight = 0.3f },
        new Pet { Id = 11, Name = "Goldie", PetType = PetType.Fish, Weight = 0.2f },
        new Pet { Id = 12, Name = "Thumper", PetType = PetType.Rabbit, Weight = 1.9f },
        new Pet { Id = 13, Name = "Zeus", PetType = PetType.Dog, Weight = 20f },
        new Pet { Id = 14, Name = "Misty", PetType = PetType.Cat, Weight = 4.7f },
        new Pet { Id = 15, Name = "Polly", PetType = PetType.Bird, Weight = 0.6f }
    };
}