using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Self : Targetting {
    public override void Setup(Targetable self) {
        targets.Clear();
        //Adds self to target list
        targets.Add(self);
    }
}
