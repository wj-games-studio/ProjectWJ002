using UnityEngine;
[RequireComponent(typeof(TextMesh))]
public sealed class SchoolRoomLabel : MonoBehaviour
{
    static Font sharedFont;
    void Awake(){if(sharedFont==null)sharedFont=Font.CreateDynamicFontFromOSFont(new[]{"Yu Gothic","Meiryo","Arial Unicode MS"},36);var t=GetComponent<TextMesh>();t.font=sharedFont;t.GetComponent<Renderer>().material=sharedFont.material;}
}
