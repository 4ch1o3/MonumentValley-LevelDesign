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
    
    [Header("Offsets")]
    public float walkPointOffset = 1.05f;
    public float stairOffset = .1f;
    public float ladderOffset = 1.05f;
    
    public Vector3 GetWalkPoint() {
        float stair = isStair ? stairOffset : 0;
        float ladder = isLadder ? ladderOffset : 0;

        return transform.position + transform.forward * walkPointOffset - transform.forward * stair - transform.forward * ladder - transform.right * ladder;
        // return transform.position + transform.up * walkPointOffset - transform.up * stair;

    }

    private void OnDrawGizmos() {
        Gizmos.color = Color.green;
        // float stair = isStair ? .4f : 0;
        Gizmos.DrawSphere(GetWalkPoint(), .1f);

    }
}

[System.Serializable]
public class GamePath {
    public Transform target;
    public bool active = true;
}