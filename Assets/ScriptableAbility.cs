using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;
using static UnityEditor.Progress;

[System.Serializable][CreateAssetMenu(fileName = "Ability")]
public class ScriptableAbility : ScriptableObject {


    private Participant self;
    private List<Targetting> targettings = new List<Targetting>();

    [SerializeReference]
    public List<Targetable> targets = new List<Targetable>();
    
    [SerializeReference]
    public List<Effect> effects = new List<Effect>();

    public void AcivateAbility() {
        foreach (var target in targets) {




        }
    }

    private void DoEffect() {

    }

    private void RefreshTargets() {
        targets = new List<Targetable>();
        foreach (Targetting targetting in targettings) {
            targetting.AddTargets(targets);
        }
    }

    public void SetSelf(Participant theSelf) {
        self = theSelf;
    }

    public void OnValidate() {
        foreach(Effect effect in effects) {
            effect.Refresh();    
        }
    }






}
