using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Allies : Targetting {
    public override void Setup(Targetable self) {
        targets.Clear();

        //For all siblings with the targetable component
        for (int i = 0; i < self.transform.parent.childCount; i++) {
            Targetable child = self.transform.parent.GetChild(i).GetComponent<Targetable>();
            if (child != null) {
                //If is an ally, and is not self, add to target list
                if (child.isAlly && child == self) {
                    targets.Add(child);
                }
            }
        }
    }
}
