using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
//[CreateAssetMenu(fileName = "Move", menuName = "Effect/Move")]
public class Move : Effect
{
    public enum MoveType {
        Static,
        AttackDirection
    }


    public MoveType moveType;
    public Vector3 staticDirection = Vector3.up;

    private Vector3 direction;
    public override void Run(Targetable target) {
        target.transform.position += staticDirection;
    }

    public override void Refresh() {
        if (moveType == MoveType.Static) {
            direction = staticDirection;
        } else if (moveType == MoveType.AttackDirection) {

        }
    }

}
