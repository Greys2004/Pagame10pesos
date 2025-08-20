namespace BooksProject.Models.Entities;

public class Pet
{
    public int Id { get; set; }
    public string Name { get; set; }
    public float Weight { get; set; }
    public PetType PetType { get; set; }
}

public enum PetType
{
    Cat,
    Dog,
    Fish,
    Bird,
    Rabbit
}