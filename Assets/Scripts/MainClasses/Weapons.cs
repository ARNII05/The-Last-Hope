using UnityEngine;

public abstract class Weapons
{
    public abstract float doDmg();
    public abstract string showName();
    public abstract void reduceHp(MeeleEnemyClass charClass, float dmgDealt);
}

public class Katana : Weapons
{
    private readonly float dmg = 100f;

    public override float doDmg()
    {
        return dmg;
    }

    public override void reduceHp(MeeleEnemyClass charClass, float dmgDealt)
    {
        if (charClass != null && dmgDealt > 0f)
            charClass.ReduceHp(dmgDealt);
    }

    public override string showName()
    {
        return "Actual weapon: Katana";
    }
}