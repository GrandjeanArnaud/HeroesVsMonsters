namespace HvMEntities;

public abstract class Equipment
{
    protected Equipment(EquipmentType type, EquipmentRarity rarity, int defense)
    {
        if (!Enum.IsDefined(type))
        {
            throw new ArgumentOutOfRangeException(nameof(type), type, null);
        }

        if (!Enum.IsDefined(rarity))
        {
            throw new ArgumentOutOfRangeException(nameof(rarity), rarity, null);
        }

        if (defense < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(defense), defense, "Defense cannot be negative.");
        }

        Type = type;
        Rarity = rarity;
        Defense = defense;
    }

    public EquipmentType Type { get; }
    public EquipmentRarity Rarity { get; }
    public int Defense { get; }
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
    public int Damage { get; }

    public Weapon(int damage, EquipmentRarity rarity) : base(EquipmentType.Weapon, rarity, 0)
    {
        if (damage < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(damage), damage, "Damage cannot be negative.");
        }

        Damage = damage;
    }
}

public class Armor : Equipment
{
    public Armor(int defense, EquipmentRarity rarity, EquipmentType type = EquipmentType.Armor)
        : base(ValidateType(type), rarity, defense)
    {
    }

    private static EquipmentType ValidateType(EquipmentType type)
    {
        if (type == EquipmentType.Weapon)
        {
            throw new ArgumentOutOfRangeException(nameof(type), type, "Armor cannot use the weapon slot.");
        }

        return type;
    }
}