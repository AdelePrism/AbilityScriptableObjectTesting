using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemies : Targetting {
    public override void Setup(Targetable self) {
        targets.Clear();

        //For all siblings with the targetable component
        for (int i = 0; i < self.transform.parent.childCount; i++) {
            Targetable child = self.transform.parent.GetChild(i).GetComponent<Targetable>();
            if (child != null) {
                //If not an ally, add to target list
                if (!child.isAlly) {
                    targets.Add(child);
                }
            }
        }
    }
}
