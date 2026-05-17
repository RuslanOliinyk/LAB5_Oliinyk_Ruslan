using System;

interface IAttackStrategy
{
    void Attack();
}

class PhysicalAttack : IAttackStrategy
{
    public void Attack()
    {
        Console.WriteLine("Фізична атака завдала 50 одиниць шкоди.");
    }
}

class MagicAttack : IAttackStrategy
{
    public void Attack()
    {
        Console.WriteLine("Магічна атака завдала 70 одиниць шкоди.");
    }
}

class PoisonAttack : IAttackStrategy
{
    public void Attack()
    {
        Console.WriteLine("Отруйна атака завдала 30 одиниць шкоди з часом.");
    }
}

class CharacterContext
{
    private IAttackStrategy _strategy;

    public void SetStrategy(IAttackStrategy strategy)
    {
        _strategy = strategy;
    }

    public void ExecuteAttack()
    {
        _strategy.Attack();
    }
}