using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DodmgScript : MonoBehaviour
{
    public List<MeeleEnemyClass> enemiesInTrigger = new();
    public bool isTrigger = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        MeeleEnemyClass enemy = collision.GetComponentInParent<MeeleEnemyClass>();

        if (enemy != null && !enemiesInTrigger.Contains(enemy))
        {
            enemiesInTrigger.Add(enemy);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        MeeleEnemyClass enemy = collision.GetComponentInParent<MeeleEnemyClass>();

        if (enemy != null)
        {
            enemiesInTrigger.Remove(enemy);
        }
    }

    private void Update()
    {
        enemiesInTrigger.RemoveAll(enemy => enemy == null);
        isTrigger = enemiesInTrigger.Count > 0;
    }
}
