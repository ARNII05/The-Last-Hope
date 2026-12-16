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
    float dmg = 75, atqkSpd;

    public override float doDmg()
    {
        return dmg;
    }

    public void setDmg(float dmg)
    {
        this.dmg = dmg;
    }

    public override void killEnemy(GameObject GO)
    {
        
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