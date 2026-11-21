using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

public static class StationSceneBuilder {
    static Material floor, wall, dark, blue, yellow, red, green, metal, glass, white;
    static Material Mat(string name, Color color) { var m = new Material(Shader.Find("Standard")); m.name=name; m.color=color; string path="Assets/Materials/"+name+".mat"; var old=AssetDatabase.LoadAssetAtPath<Material>(path); if(old!=null) { old.color=color; Object.DestroyImmediate(m); return old; } AssetDatabase.CreateAsset(m,path); return m; }
    static GameObject Box(string name, Vector3 pos, Vector3 size, Material mat, bool collision=true) {
        var g=GameObject.CreatePrimitive(PrimitiveType.Cube); g.name=name; g.transform.position=pos; g.transform.localScale=size; g.GetComponent<Renderer>().sharedMaterial=mat;
        if (!collision) Object.DestroyImmediate(g.GetComponent<Collider>()); return g;
    }
    static void Label(string name, string text, Vector3 pos, float size, Color color, float rot=0) {
        var g=new GameObject(name); g.transform.position=pos; g.transform.rotation=Quaternion.Euler(0,rot,0);
        var t=g.AddComponent<TextMesh>(); t.text=text; t.fontSize=64; t.characterSize=size; t.anchor=TextAnchor.MiddleCenter; t.alignment=TextAlignment.Center; t.color=color;
        var font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); if(font != null) { t.font=font; t.GetComponent<MeshRenderer>().sharedMaterial=font.material; }
    }
    // TextMesh faces -Z, so boards face the approaching player.
    static void Sign(string text, float x, float z, float width=7f) {
        Box("Overhead sign",new Vector3(x,3.35f,z),new Vector3(width,0.9f,0.18f),blue,false);
        Label("Sign text",text,new Vector3(x,3.35f,z-0.11f),0.025f,Color.white);
        Box("Sign hanger L",new Vector3(x-width/2+0.4f,4.1f,z),new Vector3(.08f,.7f,.08f),metal,false);
        Box("Sign hanger R",new Vector3(x+width/2-0.4f,4.1f,z),new Vector3(.08f,.7f,.08f),metal,false);
    }
    static void Person(Vector3 a, Vector3 b, Material material) {
        var g=new GameObject("Crossing passenger"); g.transform.position=a;
        var body=GameObject.CreatePrimitive(PrimitiveType.Capsule); body.name="Passenger"; body.transform.SetParent(g.transform,false); body.transform.localPosition=new Vector3(0,1,0); body.transform.localScale=new Vector3(.55f,.9f,.4f); body.GetComponent<Renderer>().sharedMaterial=material; Object.DestroyImmediate(body.GetComponent<Collider>());
        var w=g.AddComponent<CrowdWalker>(); w.a=a; w.b=b;
    }
    [MenuItem("Tools/Build Station Prototype")]
    public static void Build() {
        if (!AssetDatabase.IsValidFolder("Assets/Materials")) AssetDatabase.CreateFolder("Assets", "Materials"); var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        floor=Mat("Floor",new Color(.68f,.70f,.70f)); wall=Mat("Warm white",new Color(.85f,.85f,.80f)); dark=Mat("Dark trim",new Color(.18f,.22f,.25f)); blue=Mat("Station blue",new Color(.04f,.19f,.34f)); yellow=Mat("Tactile yellow",new Color(.95f,.68f,.08f)); red=Mat("Closed red",new Color(.72f,.14f,.12f)); green=Mat("Open green",new Color(.09f,.43f,.28f)); metal=Mat("Metal",new Color(.48f,.53f,.55f)); glass=Mat("Concourse accent",new Color(.34f,.58f,.62f)); white=Mat("White",Color.white);
        RenderSettings.ambientLight=new Color(.65f,.65f,.65f);
        var sun=new GameObject("Directional Light"); var light=sun.AddComponent<Light>(); light.type=LightType.Directional; light.intensity=1.1f; sun.transform.rotation=Quaternion.Euler(48,-30,0);
        Box("Concourse floor",new Vector3(0,-.15f,17),new Vector3(28,.3f,38),floor);
        Box("Upper passage floor",new Vector3(0,-.15f,45.0f),new Vector3(28,.3f,28.0f),floor);
        // Outer enclosure. The central island leaves a return route to its west and a passage to its east.
        Box("West boundary",new Vector3(-14,2,28.0f),new Vector3(.4f,4,60.0f),wall);
        Box("East boundary",new Vector3(14,2,28.0f),new Vector3(.4f,4,60.0f),wall);
        Box("North boundary",new Vector3(0,2,59.0f),new Vector3(28,4,.4f),wall);
        Box("South boundary",new Vector3(0,2,-2),new Vector3(28,4,.4f),wall);
        Box("West island",new Vector3(-6.4f,1.8f,20),new Vector3(1,3.6f,14),wall);
        Box("East island south",new Vector3(6.4f,1.8f,18),new Vector3(1,3.6f,4),wall); Box("East island north",new Vector3(6.4f,1.8f,27),new Vector3(1,3.6f,4),wall);
        // Ticket gates and station identity behind the start.
        for(int i=-2;i<=2;i++) Box("Ticket gate",new Vector3(i*2.1f,.55f,.5f),new Vector3(.42f,1.1f,2.4f),blue);
        Label("Station name","MINATO CENTRAL STATION",new Vector3(0,3.3f,-1.75f),.035f,Color.white,180);
        Box("Tactile main",new Vector3(0,.012f,15),new Vector3(.55f,.024f,27),yellow,false);
        Box("Tactile cross",new Vector3(0,.014f,11),new Vector3(19,.025f,.55f),yellow,false);
        Box("Tactile return",new Vector3(-10,.015f,31.0f),new Vector3(.55f,.025f,40.0f),yellow,false);
        Box("Tactile connector",new Vector3(10,.015f,27),new Vector3(.55f,.025f,17),yellow,false);
        Box("Tactile north",new Vector3(0,.015f,34),new Vector3(20,.025f,.55f),yellow,false);
        // Closed toilet under a solid flight of stairs.
        Box("Closed toilet back",new Vector3(0,1.5f,30),new Vector3(9,3,.4f),wall);
        Box("Closed toilet left",new Vector3(-4.3f,1.5f,28),new Vector3(.4f,3,4),wall);
        Box("Closed toilet right",new Vector3(4.3f,1.5f,28),new Vector3(.4f,3,4),wall);
        Box("Closed toilet door",new Vector3(0,1.1f,26.1f),new Vector3(2.2f,2.2f,.2f),dark);
        Box("Cleaning barrier",new Vector3(0,.65f,24.8f),new Vector3(3.3f,1.3f,.2f),red);
        Label("Closed sign","CLEANING\nCLOSED",new Vector3(0,1.45f,24.67f),.023f,Color.white);
        for(int i=0;i<9;i++) Box("Stair step",new Vector3(0,2.65f+i*.18f,25.7f+i*.52f),new Vector3(8,.2f,.55f),metal);
        Box("Stair landing",new Vector3(0,4.3f,31),new Vector3(8,.3f,2),metal);
        Sign("RETURN  <     TOILET / WC     >  LINK",0,7.5f,8);
        Sign("<  RETURN TO OPEN WC     |     LINK PASSAGE  >",0,19.5f,9);
        Sign("OPEN WC  <    LINK PASSAGE",10,30,6);
        Sign("OPEN WC  AHEAD",-10,25,5);
        Sign("OPEN WC AHEAD",0,33,5);
        // Open restroom: south-facing doorway and open cubicle entrance.
        Box("Restroom back",new Vector3(-10,1.6f,58.0f),new Vector3(7,3.2f,.3f),wall);
        Box("Restroom west",new Vector3(-13.35f,1.6f,55.5f),new Vector3(.3f,3.2f,5),wall);
        Box("Restroom east",new Vector3(-6.65f,1.6f,55.5f),new Vector3(.3f,3.2f,5),wall);
        Box("Restroom front left",new Vector3(-12.4f,1.6f,53.0f),new Vector3(1.6f,3.2f,.3f),wall);
        Box("Restroom front right",new Vector3(-7.6f,1.6f,53.0f),new Vector3(1.6f,3.2f,.3f),wall);
        Box("Open restroom sign",new Vector3(-10,2.65f,52.8f),new Vector3(3.4f,.7f,.15f),green,false);
        Label("Open WC label","WC  OPEN",new Vector3(-10,2.65f,52.7f),.027f,Color.white);
        Box("Cubicle left partition",new Vector3(-11.5f,1.15f,56.5f),new Vector3(.12f,2.3f,2.6f),metal);
        Box("Cubicle right partition",new Vector3(-8.5f,1.15f,56.5f),new Vector3(.12f,2.3f,2.6f),metal);
        Box("Cubicle open door",new Vector3(-8.62f,1.1f,55.2f),new Vector3(.12f,2.2f,1.3f),green);
        Box("Toilet base",new Vector3(-10,.35f,57.2f),new Vector3(.65f,.7f,.9f),white);
        Box("Toilet tank",new Vector3(-10,.75f,57.7f),new Vector3(.8f,.85f,.25f),white);
        Label("Available stall","AVAILABLE",new Vector3(-10,2.35f,55.1f),.02f,new Color(.05f,.4f,.15f));
        for(int i=-2;i<=2;i++) Person(new Vector3(-11+i*.5f,0,10+i*.7f),new Vector3(11+i*.5f,0,10+i*.7f),i%2==0?blue:glass);
        for(int i=0;i<4;i++) { Box("Concourse column",new Vector3(-11+i*7.3f,2.2f,5),new Vector3(.65f,4.4f,.65f),wall); }
        var player=new GameObject("Player - WASD and mouse"); player.transform.position=new Vector3(0,.05f,3); var cc=player.AddComponent<CharacterController>(); cc.height=1.8f; cc.radius=.3f; cc.center=new Vector3(0,.9f,0); player.AddComponent<StationWalker>();
        var cam=new GameObject("Main Camera"); cam.tag="MainCamera"; cam.transform.SetParent(player.transform,false); cam.transform.localPosition=new Vector3(0,1.65f,0); cam.AddComponent<Camera>(); cam.AddComponent<AudioListener>(); StationThirdPersonSetup.ApplyToPlayer(player, cam);
        EditorSceneManager.SaveScene(scene,"Assets/Scenes/StationPrototype.unity");
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene("Assets/Scenes/StationPrototype.unity",true)};
        AssetDatabase.SaveAssets();
        Debug.Log("Station prototype saved");
    }
}



