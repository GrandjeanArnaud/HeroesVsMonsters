using System;

namespace HvMEntities;

public abstract class Equipment
{
    protected EquipmentRarity Rarity { get; set;}
    public EquipmentType Type { get; set;}
    public int Defense { get; set; }

}

public enum EquipmentType
{
    Weapon,
    Armor,
    Helmet,
    Boots,
    Shield,
    Cloak,
    Belt,
    ShoulderPads,
    Gloves,
    Ring,
    Accessory
}

public enum EquipmentRarity
{
    Common,
    Uncommon,
    Rare,
    Epic,
    Legendary
}

public class Weapon : Equipment
{
    public int Damage { get; set;}

    public Weapon(int damage, EquipmentRarity rarity)
    {
        this.Damage = damage;
        this.Rarity = rarity;
        this.Type = EquipmentType.Weapon;
    }
}

public class Armor : Equipment
{
    public Armor(int defense, EquipmentRarity rarity, EquipmentType type = EquipmentType.Armor)
    {
        this.Defense = defense;
        this.Rarity = rarity;
        this.Type = type;
    }
}