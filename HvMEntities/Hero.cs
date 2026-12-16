namespace HvMEntities;

public enum HeroRace
{
    Human,
    Elf,
    Dwarf
}

public class Hero : Entity<HeroRace>
{
    public Hero(string name, int strength, int endurance, HeroRace race, Tuple<int, int> position)
    {
        this.Name = name;
        this.Strength = strength;
        this.Endurance = endurance;
        this.Race = race;
        this.Position = position;
        this.PV = endurance * 4;
        this.IsHero = true;
        this.Equipments = new List<Equipment>();
        this.NotUsedEquipments = new List<Equipment>();
    }

    private List<Equipment> Equipments { get; set; }
    private List<Equipment> NotUsedEquipments { get; set; }

    public int GetFullStrength()
    {
        int totalStrength = Strength;
        foreach (var equipment in Equipments)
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
        foreach (var equipment in Equipments)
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
        if (Equipments.Contains(equipment))
        {
            NotUsedEquipments.Add(equipment);
            Console.WriteLine($"Same {equipment.Type} is already equipped.");
            return;
        }

        switch (equipment)
        {
            case Weapon weapon:
                EquipIfBetter(weapon, item => item.Damage, "weapon", "damage");
                break;
            case Equipment nonWeapon when nonWeapon is not Weapon:
                EquipIfBetter(nonWeapon, item => item.Defense, nonWeapon.Type.ToString(), "defense");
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
        var existingEquipment = Equipments
            .OfType<TEquipment>()
            .FirstOrDefault(item => item.Type == equipment.Type);

        if (existingEquipment == null)
        {
            Equipments.Add(equipment);
            Console.WriteLine($"Equipped new {equipmentName} with {valueName} {getValue(equipment)}.");
            return;
        }

        var newValue = getValue(equipment);
        var existingValue = getValue(existingEquipment);
        if (newValue > existingValue)
        {
            Equipments.Remove(existingEquipment);
            NotUsedEquipments.Add(existingEquipment);
            Equipments.Add(equipment);
            Console.WriteLine($"Equipped new {equipmentName} with {valueName} {newValue}.");
            return;
        }

        NotUsedEquipments.Add(equipment);
        Console.WriteLine($"New {equipmentName} with {valueName} {newValue} is not better than the existing {equipmentName} with {valueName} {existingValue}.");
    }
}