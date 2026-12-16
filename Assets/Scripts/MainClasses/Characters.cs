using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public abstract class CharactersClass
{
    public CharactersClass()
    {
        
    }

    public abstract void ReduceHp(float dmgDealt);
    public abstract void KillMySelf();

    public abstract void Atack(MeeleEnemyClass charClass);
}