using UnityEngine;
public sealed class CompanyCrowdSpawner : MonoBehaviour
{
    public CompanyToiletDirector director;
    public CompanyEmployee employeeTemplate;
    public Vector3[] initialPositions = {new Vector3(-2,24,4),new Vector3(2,24,4),new Vector3(-3,24,5),new Vector3(3,24,5)};
    void Awake(){director.FirstVacancy+=OnFirstVacancy;for(int i=0;i<4;i++)Spawn(initialPositions[i],7,i<2,false);}
    void OnDestroy(){if(director!=null)director.FirstVacancy-=OnFirstVacancy;}
    void OnFirstVacancy(CompanyRestroomStall stall){var p=stall.door.position;Spawn(new Vector3(p.x-.5f,director.firstFloorHeight+(stall.floor-1)*director.floorHeight+.05f,p.z-1f),stall.floor,false,true);}
    public void ReplaceEmployee(CompanyEmployee previous, CompanyRestroomStall stall)
    {
        bool lift=previous.usesElevator;previous.gameObject.SetActive(false);
        var p=stall.door.position;
        Spawn(new Vector3(p.x-.5f,director.firstFloorHeight+(stall.floor-1)*director.floorHeight+.05f,p.z-1f),stall.floor,lift,true);
        Destroy(previous.gameObject);
    }
    void Spawn(Vector3 p,int floor,bool lift,bool leaving){var employee=Instantiate(employeeTemplate,p,Quaternion.identity);employee.gameObject.name=lift?"Searching employee (elevator)":"Searching employee (stairs)";employee.gameObject.SetActive(true);employee.director=director;var body=employee.GetComponent<CharacterController>();foreach(var other in FindObjectsByType<CompanyEmployee>(FindObjectsSortMode.None)){if(other==employee)continue;var otherBody=other.GetComponent<CharacterController>();if(otherBody)Physics.IgnoreCollision(body,otherBody);}employee.Begin(floor,lift,leaving);}
}




