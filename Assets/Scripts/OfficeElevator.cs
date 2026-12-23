using UnityEngine;

// Prototype elevator: E opens the floor selector, 1-9 and 0 choose floors 1-10.
public sealed class OfficeElevator : MonoBehaviour
{
    public Transform player;
    public float floorHeight = 4f;
    public float interactionDistance = 2.4f;
    public float floorOneHeight = 0f;
    public bool onlyOnOwnFloor;
    private bool choosing;
    private GUIStyle style;
    private Font font;
    private void Awake()
    {
        if (player == null) { var walker = FindFirstObjectByType<StationWalker>(); if (walker != null) player = walker.transform; }
    }
    public bool IsPlayerNearby()
    {
        if (player == null) return false;
        if (onlyOnOwnFloor && Mathf.Abs(player.position.y - transform.position.y) > 1.5f) return false;
        Vector2 delta = new Vector2(player.position.x - transform.position.x, player.position.z - transform.position.z);
        return delta.sqrMagnitude <= interactionDistance * interactionDistance;
    }
    private void Update()
    {
        if (!IsPlayerNearby()) { choosing = false; return; }
        if (Input.GetKeyDown(KeyCode.E)) choosing = !choosing;
        if (!choosing) return;
        for (int i = 0; i <= 9; i++) if (Input.GetKeyDown(KeyCode.Alpha0 + i)) { GoToFloor(i == 0 ? 10 : i); break; }
    }
    public void GoToFloor(int floor)
    {
        Transport(player, floor);
        choosing = false;
    }
    public void Transport(Transform traveller, int floor)
    {
        if (traveller == null || floor < 1 || floor > 10) return;
        var cc = traveller.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;
        Vector3 exit = transform.position - transform.forward * 1.3f;
        exit.y = floorOneHeight + (floor - 1) * floorHeight + .06f;
        traveller.position = exit;
        if (cc != null) cc.enabled = true;
    }
    private void OnGUI()
    {
        if (!IsPlayerNearby()) return;
        if (style == null) { font=Font.CreateDynamicFontFromOSFont(new[]{"Yu Gothic","Meiryo"},18); style=new GUIStyle(GUI.skin.box){font=font,fontSize=18,alignment=TextAnchor.MiddleCenter}; style.normal.textColor=Color.white; }
        string message=choosing ? "行き先：1〜9、0＝10階\nE：閉じる" : "E：エレベーター";
        GUI.Box(new Rect((Screen.width-340)*.5f,Screen.height-100,340,70),message,style);
    }
}


