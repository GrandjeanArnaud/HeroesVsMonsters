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
        : base(name, race, position)
    {
        ValidateStats(strength, endurance);
        Strength = strength;
        Endurance = endurance;

        switch (race)
        {
            case MonsterRace.Wolf:
                break;
            case MonsterRace.Orc:
                Strength = checked(Strength + 1);
                break;
            case MonsterRace.Dragonets:
                Endurance = checked(Endurance + 1);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(race), race, null);
        }

        PV = checked(Endurance * 4);
    }
}

