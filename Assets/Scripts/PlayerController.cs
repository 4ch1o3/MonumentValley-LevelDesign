using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using DG.Tweening;

public class PlayerController : MonoBehaviour
{
    public Transform currentCube;
    public Transform clickedCube;
    public List<Transform> finalPath = new List<Transform>();
    public bool walking = false;

    void Start()
    {
        RayCastDown();
        Debug.Log("start");
    }
    
    void Update() {
        RayCastDown();

        if (currentCube.GetComponent<Walkable>().movingGround) {
            transform.parent = currentCube.parent;
        }
        else {
            transform.parent = null;
        }
    
        if (Input.GetMouseButtonDown(0)) {
            Ray mouseRay = Camera.main.ScreenPointToRay(Input.mousePosition); RaycastHit mouseHit;

            if (Physics.Raycast(mouseRay, out mouseHit)) {
                if (mouseHit.transform.GetComponent<Walkable>() != null) {
                    clickedCube = mouseHit.transform;
                    FindPath();
                }
            }
        }
    }
    
    public void RayCastDown() {
        Ray playerRay = new Ray(transform.GetChild(0).position, -transform.up);
        RaycastHit playerHit;

        if (Physics.Raycast(playerRay, out playerHit)) {
            if (playerHit.transform.GetComponent<Walkable>() != null) {
                currentCube = playerHit.transform;
            }
        }
    }

    void FindPath() {
        List<Transform> nextCubes = new List<Transform>();
        List<Transform> pastCubes = new List<Transform>();

        foreach(GamePath path in currentCube.GetComponent<Walkable>().possiblePaths) {
            if (path.active) {
                nextCubes.Add(path.target);
                path.target.GetComponent<Walkable>().previousBlock = currentCube;
            }
            // Debug.Log("nextCubes=" + nextCubes.Last());
            // Debug.Log("current Cube=" + currentCube);
            // Debug.Log("previousBlock of " + currentCube + ": " + path.target.GetComponent<Walkable>().previousBlock);
        }
        pastCubes.Add(currentCube);

        ExploreCube(nextCubes, pastCubes);
        BuildPath();
    }

    void ExploreCube(List<Transform> nextCubes, List<Transform> visitedCubes) {
        Transform current = nextCubes.First();
        nextCubes.Remove(current);

        if (current == clickedCube) {
            return;
        }

        foreach (GamePath path in current.GetComponent<Walkable>().possiblePaths) {
            if (!visitedCubes.Contains(path.target) && path.active) {
                nextCubes.Add(path.target);
                path.target.GetComponent<Walkable>().previousBlock = current;
            }
        }
        visitedCubes.Add(current);

        if (nextCubes.Any()) {
            ExploreCube(nextCubes, visitedCubes);
        }
        else {
            Clear();
        }
    }

    void BuildPath() {
        Transform cube = clickedCube;
        while (cube != currentCube) {
            finalPath.Add(cube);
            if (cube.GetComponent<Walkable>().previousBlock != null)
                cube = cube.GetComponent<Walkable>().previousBlock;
            else {
                Clear();
                return;
            }
        }

        finalPath.Insert(0, clickedCube);

        // FollowPath();
        FollowPathDOTween();        

    }

    void FollowPathDOTween() {
        Sequence s = DOTween.Sequence();
        walking = true;

        for (int i = finalPath.Count - 1; i > 0; i--) {
            s.Append(transform.DOMove(finalPath[i].GetComponent<Walkable>().GetWalkPoint(), .1f).SetEase(Ease.Linear));
        }

        
        s.AppendCallback(() => Clear());
    }

    // TODO: fix movement to follow path position, add lerp
    // void FollowPath() {
    //     Vector3 currentPos = currentCube.GetComponent<Walkable>().GetWalkPoint();

    //     for(int i = finalPath.Count - 1; i > 0; i--) {

            
    //         transform.position += finalPath[i].GetComponent<Walkable>().GetWalkPoint();
    //         Debug.Log(finalPath[i].GetComponent<Walkable>().GetWalkPoint());
    //         Debug.Log(currentPos);
            
    //     }
    // }

    // TODO: fix clear
    void Clear() {
        foreach (Transform t in finalPath) {
            t.GetComponent<Walkable>().previousBlock = null;
        }
        finalPath.Clear();
        walking = false;
    }
}