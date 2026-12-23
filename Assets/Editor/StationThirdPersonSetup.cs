using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class StationThirdPersonSetup {
    public static void ApplyToPlayer(GameObject player, GameObject cam) {
        player.name = "Player";
        var body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        body.name = "Player body"; body.transform.SetParent(player.transform, false);
        body.transform.localPosition = new Vector3(0, .95f, 0); body.transform.localScale = new Vector3(.55f, .75f, .45f);
        Object.DestroyImmediate(body.GetComponent<Collider>());
        var mat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/Closed red.mat");
        if (mat != null) body.GetComponent<Renderer>().sharedMaterial = mat;
        var head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        head.name = "Player head"; head.transform.SetParent(player.transform, false);
        head.transform.localPosition = new Vector3(0, 1.78f, 0); head.transform.localScale = Vector3.one * .4f;
        Object.DestroyImmediate(head.GetComponent<Collider>());
        cam.transform.SetParent(null, true);
        var follow = cam.GetComponent<StationFollowCamera>(); if (follow == null) follow = cam.AddComponent<StationFollowCamera>();
        follow.target = player.transform;
        cam.transform.position = player.transform.position + new Vector3(0, follow.height, -follow.distance);
        cam.transform.rotation = Quaternion.Euler(follow.angle, 0, 0);
        cam.GetComponent<Camera>().fieldOfView = follow.fieldOfView;
    }
    public static void Apply() {
        EditorSceneManager.OpenScene("Assets/Scenes/Unused/StationPrototype.unity");
        var player = GameObject.Find("Player - WASD and mouse");
        if (player == null) throw new System.Exception("Original player not found");
        var cam = GameObject.FindGameObjectWithTag("MainCamera");
        ApplyToPlayer(player, cam);
        EditorSceneManager.MarkSceneDirty(player.scene); EditorSceneManager.SaveOpenScenes(); AssetDatabase.SaveAssets();
        Debug.Log("Third person camera configured");
    }
}



