namespace HvMEntities;

public abstract class Entity<TRace> where TRace : struct, Enum
{
    protected Entity(string name, TRace race, Tuple<int, int> position)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(position);

        if (!Enum.IsDefined(race))
        {
            throw new ArgumentOutOfRangeException(nameof(race), race, null);
        }

        Name = name;
        Race = race;
        Position = position;
    }

    public string Name { get; }
    public int Strength { get; protected set; }
    public int Endurance { get; protected set; }
    public TRace Race { get; }
    public Tuple<int, int> Position { get; }
    public int PV { get; protected set; }
    public bool IsDead => PV == 0;

    protected static void ValidateStats(int strength, int endurance)
    {
        if (strength < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(strength), strength, "Strength cannot be negative.");
        }

        if (endurance <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(endurance), endurance, "Endurance must be greater than zero.");
        }
    }

    public void TakeDamage(int damage)
    {
        if (damage < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(damage), damage, "Damage cannot be negative.");
        }

        PV = Math.Max(0, PV - damage);
    }
}
