using System;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public List<PathCondition> pathConditions;
    public List<Transform> pivots;

    public Transform[] objectsToHide;

    public PlayerController player;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        if (instance == null) {
            instance = this;
        }
    }

    // Update is called once per frame
    void Update()
    {
        foreach (PathCondition pc in pathConditions) {
            int count = 0;
            
            for (int i = 0; i < pc.conditions.Count; i++) {
                if (pc.conditions[i].conditionObject.eulerAngles == pc.conditions[i].eulerAngle) {
                    count += 1;
                }
            }

            foreach (SinglePath sp in pc.paths) {
                sp.block.possiblePaths[sp.index].active = (count == pc.conditions.Count);
            }
        }

        if (player.walking) {
            return;
        }
    }


}

public class PathCondition {
    public string pathConditionName;
    public List<Condition> conditions;
    public List<SinglePath> paths;
}

public class Condition {
    public Transform conditionObject;
    public Vector3 eulerAngle;
}

public class SinglePath {
    public Walkable block;
    public int index; 
}