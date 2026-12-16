namespace HvMEntities;

public enum HeroRace
{
    Human,
    Elf,
    Dwarf
}

public class Hero : Entity<HeroRace>
{
    private readonly List<Equipment> _equippedEquipments = new();
    private readonly List<Equipment> _unequippedEquipments = new();

    public Hero(string name, int strength, int endurance, HeroRace race, Tuple<int, int> position)
        : base(name, race, position)
    {
        ValidateStats(strength, endurance);
        Strength = strength;
        Endurance = endurance;
        PV = checked(Endurance * 4);
    }

    public IReadOnlyList<Equipment> EquippedEquipments => _equippedEquipments.AsReadOnly();
    public IReadOnlyList<Equipment> UnequippedEquipments => _unequippedEquipments.AsReadOnly();

    public int GetFullStrength()
    {
        int totalStrength = Strength;
        foreach (var equipment in _equippedEquipments)
        {
            if (equipment is Weapon weapon)
            {
                totalStrength += weapon.Damage;
            }
        }
        return totalStrength;
    }

    public int GetFullEndurance()
    {
        int totalEndurance = Endurance;
        foreach (var equipment in _equippedEquipments)
        {
            if (equipment is not Weapon)
            {
                totalEndurance += equipment.Defense;
            }
        }
        return totalEndurance;
    }

    public void Equip(Equipment equipment)
    {
        ArgumentNullException.ThrowIfNull(equipment);

        if (_equippedEquipments.Contains(equipment))
        {
            Console.WriteLine($"Same {equipment.Type} is already equipped.");
            return;
        }

        switch (equipment)
        {
            case Weapon weapon:
                EquipIfBetter(weapon, item => item.Damage, "weapon", "damage");
                break;
            default:
                EquipIfBetter(equipment, item => item.Defense, equipment.Type.ToString(), "defense");
                break;
        }
    }

    private void EquipIfBetter<TEquipment>(
        TEquipment equipment,
        Func<TEquipment, int> getValue,
        string equipmentName,
        string valueName)
        where TEquipment : Equipment
    {
        var existingEquipment = _equippedEquipments
            .OfType<TEquipment>()
            .FirstOrDefault(item => item.Type == equipment.Type);

        if (existingEquipment == null)
        {
            _equippedEquipments.Add(equipment);
            Console.WriteLine($"Equipped new {equipmentName} with {valueName} {getValue(equipment)}.");
            return;
        }

        var newValue = getValue(equipment);
        var existingValue = getValue(existingEquipment);
        if (newValue > existingValue)
        {
            _equippedEquipments.Remove(existingEquipment);
            AddUnequippedEquipment(existingEquipment);
            _equippedEquipments.Add(equipment);
            Console.WriteLine($"Equipped new {equipmentName} with {valueName} {newValue}.");
            return;
        }

        AddUnequippedEquipment(equipment);
        Console.WriteLine($"New {equipmentName} with {valueName} {newValue} is not better than the existing {equipmentName} with {valueName} {existingValue}.");
    }

    private void AddUnequippedEquipment(Equipment equipment)
    {
        if (!_unequippedEquipments.Contains(equipment))
        {
            _unequippedEquipments.Add(equipment);
        }
    }
}