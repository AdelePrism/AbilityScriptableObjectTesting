using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
//[CreateAssetMenu(fileName = "Damage", menuName = "Effect/Damage")]
public class ChangeHealth : Effect {

    
    [Tooltip("Change in health of the target, positive is damage, negative is healing")]
    public int change = 1;

    public bool canCrit = true;

    [Range(0, 100)]
    [Tooltip("Crit Chance in percentage")]
    public float critChance = 5;

    public override void Run(Targetable target)  {
        target.health -= change;
    }
}
