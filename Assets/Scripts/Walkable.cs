using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public class Walkable : MonoBehaviour
{
    public List<GamePath> possiblePaths = new List<GamePath>();
    [Space]
    public Transform previousBlock;
    [Space]
    
    [Header("Booleans")]
    public bool isStair = false;
    public bool isLadder = false;
    public bool movingGround = false;
    
    [Header("Offsets")]
    public float walkPointOffset = 0.5f;
    public float stairOffset = .1f;
    public float ladderOffset = 0.5f;
    
    public Vector3 GetWalkPoint() {
        float stair = isStair ? stairOffset : 0;
        float ladder = isLadder ? ladderOffset : 0;
        
        return transform.position + transform.up * walkPointOffset - transform.up * stair - transform.right * ladder - transform.up * ladder;

    }

    private void OnDrawGizmos() {
        Gizmos.color = Color.green;
        // float stair = isStair ? .4f : 0;
        Gizmos.DrawSphere(GetWalkPoint(), .1f);

        foreach (GamePath path in possiblePaths) {
            if (path.target == null) 
                return;
            Gizmos.color = path.active ? Color.black : Color.clear;
            Gizmos.DrawLine(GetWalkPoint(), path.target.GetComponent<Walkable>().GetWalkPoint());
        }
    }
}

[System.Serializable]
public class GamePath {
    public Transform target;
    public bool active = true;
}