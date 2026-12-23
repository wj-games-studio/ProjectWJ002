using UnityEngine;
public sealed class CompanyOfficeExit : MonoBehaviour
{
    public CompanyToiletDirector director;
    public CharacterController player;
    void OnTriggerEnter(Collider other) { if (other==player && director!=null) director.BeginSearch(); }
}
