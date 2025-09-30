using System.Drawing;

class GameCharacter
{
    public string name;
    public int health;
    public int level;
    public void ShowInfo()
    {
        Console.WriteLine($"Имя: {name}, здоровье: {health}, уровень: {level}");
    }
    //конструктор без параметров
    public GameCharacter()
    {
        name = "Ёжик";
        health = 13;
        level = 3;
    }

    //конструктор с именем
    public GameCharacter(string nameHero, int levelHero)
    {
        name = nameHero;
        health = 12;
        level = levelHero;
    }

}