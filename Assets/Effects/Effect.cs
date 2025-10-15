using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public abstract class Effect {

    public abstract void Run(Targetable target);

    public virtual void Refresh() {

    }

}
