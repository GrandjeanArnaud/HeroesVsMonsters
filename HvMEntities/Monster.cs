namespace HvMEntities;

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
        this.Name = name;
        this.Strength = strength;
        this.Endurance = endurance;
        this.Race = race;
        switch (race)
        {
            case MonsterRace.Wolf:
                break;
            case MonsterRace.Orc:
                this.Strength += 1;
                break;
            case MonsterRace.Dragonets:
                this.Endurance += 1;
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(race), race, null);
        }
  
        this.Position = position;
        this.PV = endurance * 4;
        this.IsHero = false;
    }  

}

