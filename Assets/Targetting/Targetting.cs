using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public abstract class Targetting {

    [HideInInspector] public List<Targetable> targets;

    public abstract void Setup(Targetable self);

    public void AddTargets(List<Targetable> totalTargets) {
        foreach (Targetable target in targets) {
            totalTargets.Add(target);
        }
    }
}
