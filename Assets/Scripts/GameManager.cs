using System;
using System.Collections.Generic;
using System.Diagnostics;
using DG.Tweening;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.WSA;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public List<PathCondition> pathConditions = new List<PathCondition>();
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

        if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.LeftArrow)) {
            int multiplier = Input.GetKey(KeyCode.RightArrow) ? 1 : -1;
            pivots[0].DOComplete();
            pivots[0].DORotate(new Vector3(0, 90 * multiplier, 0), .6f, RotateMode.WorldAxisAdd).SetEase(Ease.OutBack);
        }

        foreach(Transform t in objectsToHide) {
            t.gameObject.SetActive(pivots[0].eulerAngles.y > 45 && pivots[0].eulerAngles.y < 90 + 45);
        }

        if (Input.GetKeyDown(KeyCode.R)) {
            SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().name); // why async?
        }
    }

    public void RotateRightPivot() {
        pivots[1].DOComplete();
        pivots[1].DORotate(new Vector3(0, 0, 90), .6f).SetEase(Ease.OutBack);
    }
}

[System.Serializable] // why serialize??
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