namespace Lab2.Task5_Builder;

public class CharacterDirector
{
    public Character CreateDreamHero(HeroBuilder builder)
    {
        return builder
            .SetHeroBlessing("Щит світла")
            .DoGoodDeed("Захистив село від розбійників")
            .DoGoodDeed("Вивів караван із засідки")
            .SetName("Артур")
            .SetHeight(182)
            .SetBuild("Спортивна")
            .SetHairColor("Русяве")
            .SetEyeColor("Сірі")
            .SetClothing("Сталевий нагрудник і шкіряний плащ")
            .AddInventory("Дворучний меч")
            .AddInventory("Аптечка з травами")
            .AddInventory("Факел")
            .AddDeed("Повернув вкрадену реліквію")
            .Build();
    }

    public Character CreateArchEnemy(EnemyBuilder builder)
    {
        return builder
            .SetDarkCurse("Висмоктування сили")
            .DoEvilDeed("Спалив прикордонний табір")
            .DoEvilDeed("Захопив стару вежу")
            .SetName("Мордред")
            .SetHeight(194)
            .SetBuild("Кремезна")
            .SetHairColor("Чорне")
            .SetEyeColor("Червоні")
            .SetClothing("Темна кольчуга з капюшоном")
            .AddInventory("Кістяний посох")
            .AddInventory("Кинджал")
            .AddDeed("Отруїв колодязь у місті")
            .Build();
    }
}
