namespace Lab2.Task5_Builder;

public class EnemyBuilder : ICharacterBuilder
{
    private Character _character = new() { Role = "Ворог" };

    public ICharacterBuilder SetName(string name)
    {
        _character.Name = name;
        return this;
    }

    public ICharacterBuilder SetHeight(int height)
    {
        _character.Height = height;
        return this;
    }

    public ICharacterBuilder SetBuild(string build)
    {
        _character.Build = build;
        return this;
    }

    public ICharacterBuilder SetHairColor(string hairColor)
    {
        _character.HairColor = hairColor;
        return this;
    }

    public ICharacterBuilder SetEyeColor(string eyeColor)
    {
        _character.EyeColor = eyeColor;
        return this;
    }

    public ICharacterBuilder SetClothing(string clothing)
    {
        _character.Clothing = clothing;
        return this;
    }

    public ICharacterBuilder AddInventory(string item)
    {
        _character.Inventory.Add(item);
        return this;
    }

    public ICharacterBuilder AddDeed(string deed)
    {
        _character.EvilDeeds.Add(deed);
        return this;
    }

    public EnemyBuilder DoEvilDeed(string deed)
    {
        _character.EvilDeeds.Add(deed);
        return this;
    }

    public EnemyBuilder SetDarkCurse(string curse)
    {
        _character.SpecialAbility = curse;
        return this;
    }

    public Character Build()
    {
        var result = _character;
        _character = new Character { Role = "Ворог" };
        return result;
    }
}
