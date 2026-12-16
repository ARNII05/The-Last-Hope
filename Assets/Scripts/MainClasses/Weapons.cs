using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public abstract class Weapons
{
    public abstract float doDmg();
    public abstract string showName();
    public abstract void reduceHp(MeeleEnemyClass charClass,float dmgDealt);
    public abstract void killEnemy(GameObject GO);
}

public class Katana : Weapons
{
    float dmg = 100, atqkSpd;

    public override float doDmg()
    {
        return dmg;
    }

    public override void killEnemy(GameObject GO)
    {
        throw new System.NotImplementedException();
    }

    public override void reduceHp(MeeleEnemyClass charClass,float dmgDealt)
    {
        charClass.ReduceHp(dmgDealt);
    }

    public override string showName()
    {
        return "Actual weapon: Katana";
    }
}