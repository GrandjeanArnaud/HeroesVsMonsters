namespace HvMEntities;

public abstract class Entity<TRace> where TRace : Enum
{
    protected string Name;
    protected bool IsHero;
    protected int Strength;
    protected int Endurance;
    protected TRace Race { get ; set;}
    protected Tuple<int, int> Position;
    protected int PV;
    
    protected void TakeDamage(int damage)
    {
        PV -= damage;
    }
    protected bool IsDead()
    {
        return PV <= 0;   
    }
}



