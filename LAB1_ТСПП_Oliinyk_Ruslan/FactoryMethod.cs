using System;

abstract class Character
{
    public abstract void Attack();
}

class Knight : Character
{
    public override void Attack()
    {
        Console.WriteLine("Лицар атакує мечем.");
    }
}

class Elf : Character
{
    public override void Attack()
    {
        Console.WriteLine("Ельф атакує луком.");
    }
}

class Orc : Character
{
    public override void Attack()
    {
        Console.WriteLine("Орк атакує сокирою.");
    }
}

abstract class CharacterFactory
{
    public abstract Character CreateCharacter();
}

class KnightFactory : CharacterFactory
{
    public override Character CreateCharacter()
    {
        return new Knight();
    }
}

class ElfFactory : CharacterFactory
{
    public override Character CreateCharacter()
    {
        return new Elf();
    }
}

class OrcFactory : CharacterFactory
{
    public override Character CreateCharacter()
    {
        return new Orc();
    }
}