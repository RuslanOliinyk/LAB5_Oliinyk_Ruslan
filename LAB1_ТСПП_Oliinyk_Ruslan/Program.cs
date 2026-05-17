class Program
{
    static void Main()
    {
        CharacterFactory knightFactory = new KnightFactory();
        Character knight = knightFactory.CreateCharacter();
        knight.Attack();

        CharacterFactory elfFactory = new ElfFactory();
        Character elf = elfFactory.CreateCharacter();
        elf.Attack();

        CharacterFactory orcFactory = new OrcFactory();
        Character orc = orcFactory.CreateCharacter();
        orc.Attack();

        Item sword = new Item("Меч");
        Item shield = new Item("Щит");

        ItemGroup armorSet = new ItemGroup("Комплект броні");
        armorSet.Add(sword);
        armorSet.Add(shield);

        armorSet.Show();

        CharacterContext context = new CharacterContext();

        context.SetStrategy(new PhysicalAttack());
        context.ExecuteAttack();

        context.SetStrategy(new MagicAttack());
        context.ExecuteAttack();

        context.SetStrategy(new PoisonAttack());
        context.ExecuteAttack();
    }
}