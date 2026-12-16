using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public abstract class Enemies 
{
    public abstract void MoveTowardMC();
    public abstract void Atack(MainCharacterClass mc);
}