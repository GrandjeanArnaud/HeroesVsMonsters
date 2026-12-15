namespace HvMEntities;

public abstract class Entity<TRace> where TRace : Enum
{
    protected string name { get; set;}
    protected bool isHero { get; set;}
    protected int strength { get; set;}
    protected int endurance { get; set;}
    protected TRace race { get ; set;}
    protected Tuple<int, int> position { get; set;}
    protected int pv { get; set;}
    
    protected void TakeDamage(int damage)
    {
        pv -= damage;
    }
    
}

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
        this.name = name;
        this.strength = strength;
        this.endurance = endurance;
        this.race = race;
        this.position = position;
        this.pv = endurance * 4;
        this.isHero = true;
        this.equipments = new List<Equipment>();
    }

    private List<Equipment> equipments { get; set; }

    public int getFullStrength()
    {
        int totalStrength = strength;
        foreach (var equipment in equipments)
        {
            if (equipment is Weapon weapon)
            {
                totalStrength += weapon.damage;
            }
        }
        return totalStrength;
    }

    public void Equip(Equipment equipment)
    {
        //TODO// Check if the equipment is already equipped and if the new equipment is better
        if (equipments.Contains(equipment))
        {
            Console.WriteLine($"{equipment.type} is already equipped.");
            return;
        }
        equipments.Add(equipment);
    }

}


public enum MonsterRace
{
    Wolf,
    Orc,
    Dragonets 
}

public class Monster : Entity<MonsterRace>
{
    public Monster(string name, int strength, int endurance, MonsterRace race, Tuple<int, int> position)
    {
        this.name = name;
        this.strength = strength;
        this.endurance = endurance;
        this.race = race;
        switch (race)
        {
            case MonsterRace.Wolf:
                break;
            case MonsterRace.Orc:
                this.strength += 1;
                break;
            case MonsterRace.Dragonets:
                this.endurance += 1;
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(race), race, null);
        }
  
        this.position = position;
        this.pv = endurance * 4;
        this.isHero = false;
    }  

}

