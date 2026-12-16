using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DodmgScript : MonoBehaviour
{
    public List<MeeleEnemyClass> enemiesInTrigger = new(); 
    public bool isTrigger = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.name.Contains("enemy") && collision.gameObject.TryGetComponent(out MeeleEnemyClass enemy))
        {
            if (!enemiesInTrigger.Contains(enemy)) 
            {
                enemiesInTrigger.Add(enemy);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.name.Contains("enemy") && collision.gameObject.TryGetComponent(out MeeleEnemyClass enemy))
        {
            enemiesInTrigger.Remove(enemy);
        }
    }

    private void Update()
    {
        isTrigger = enemiesInTrigger.Count > 0; 
    }
}
