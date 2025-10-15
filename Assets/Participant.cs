using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Participant : Targetable
{
    List<ScriptableAbility> abilities;

    


    private void OnValidate() {
        foreach (ScriptableAbility ability in abilities) { 
            ability.SetSelf(this); 
        }
    }
}
