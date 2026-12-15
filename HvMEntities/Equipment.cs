using System;

namespace HvMEntities;

public abstract class Equipment
{
    protected EquipmentRarity rarity { get; set;}
    public EquipmentType type { get; set;}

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
    public int damage { get; set;}

    public Weapon(int damage, EquipmentRarity rarity)
    {
        this.damage = damage;
        this.rarity = rarity;
        this.type = EquipmentType.Weapon;
    }
}

public class Armor : Equipment
{
    private int defense { get; set;}
    
    public Armor(int defense, EquipmentRarity rarity)
    {
        this.defense = defense;
        this.rarity = rarity;
        this.type = EquipmentType.Armor;
    }
}