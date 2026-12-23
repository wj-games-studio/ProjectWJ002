using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
public static class StationRouteCheck {
    static void Segment(Vector3 a, Vector3 b) {
        Vector3 d=b-a; RaycastHit hit;
        if(Physics.CapsuleCast(a+Vector3.up*.35f,a+Vector3.up*1.45f,.28f,d.normalized,out hit,d.magnitude))
            throw new System.Exception("Blocked route " + a + " -> " + b + " by " + hit.collider.name);
    }
    public static void Run() {
        EditorSceneManager.OpenScene("Assets/Scenes/Unused/StationPrototype.unity"); Physics.SyncTransforms();
        Segment(new Vector3(0,0,3),new Vector3(0,0,23));
        Segment(new Vector3(0,0,23),new Vector3(0,0,11));
        Segment(new Vector3(0,0,11),new Vector3(-10,0,11));
        Segment(new Vector3(-10,0,11),new Vector3(-10,0,56));
        Segment(new Vector3(0,0,23),new Vector3(10,0,23));
        Segment(new Vector3(10,0,23),new Vector3(10,0,32));
        Segment(new Vector3(10,0,32),new Vector3(-10,0,32));
        Segment(new Vector3(-10,0,32),new Vector3(-10,0,56));
        Debug.Log("Both walking routes pass collision checks");
    }
}
