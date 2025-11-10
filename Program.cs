class Animal
{
    public string food = "еда";
    public string location = "место";
    public virtual void makeNoise()
    {
        Console.WriteLine("Животное издает звук");
    }
    public virtual void eat()
    {
        Console.WriteLine("Животное кушает");
    }
    public virtual void sleep()
    {
        Console.WriteLine("Животное спит");
    }
}
class Dog : Animal
{
    public Dog(string food, string location)
    {
        base.food = "корм";
        base.location = "лежанка";
        string kysaet = "кусать";
    }
    public override void makeNoise()
    {
        Console.WriteLine("Гав-гав-гав");
    }
    public override void eat()
    {
        Console.WriteLine("Собака кушает");
    }
    public override void sleep()
    {
        Console.WriteLine("Собака спит");
    }
}
class Cat : Animal
{
    public Cat(string food, string location)
    {
        base.food = "китикет";
        base.location = "диван";
        string zarapat = "царапать";
    }
    public override void makeNoise()
    {
        Console.WriteLine("мяу-мяу-мяу");
    }
    public override void eat()
    {
        Console.WriteLine("Кот кушает");
    }
    public override void sleep()
    {
        Console.WriteLine("Кот спит");
    }
}
class Horse : Animal
{
    public Horse(string food, string location)
    {
        base.food = "морковка";
        base.location = "стойло";
        string sbas = "сбрасывать с седла";
    }
    public override void makeNoise()
    {
        Console.WriteLine("иииха");
    }
    public override void eat()
    {
        Console.WriteLine("Лошадь кушает траву");
    }
    public override void sleep()
    {
        Console.WriteLine("Лошадь спит");
    }
}
class Veterinar
{
    public void treatAnimal(Animal animal)
    {
        Console.WriteLine($"Еда для этого животного {animal.food}");
        Console.WriteLine($"Место для этого животного {animal.location}");
    }
}