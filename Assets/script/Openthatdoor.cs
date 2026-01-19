using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Openthatdoor : MonoBehaviour
{
    [SerializeField] float OpeninZ, CloseinZ, speed;
    [SerializeField] Transform mobileDoor;
    float targetPositionZ;

    // Update is called once per frame
    void OnTriggerEnter(Collider gameObject)
    {
        targetPositionZ = OpeninZ;
        
    }
    private void OnTriggerExit(Collider gameObject)
    {
        targetPositionZ = CloseinZ;
    }
    private void Update()
    { 
        Vector3 target = mobileDoor.transform.position;
        target.z = targetPositionZ;
        mobileDoor.transform.position = Vector3.MoveTowards(mobileDoor.transform.position, target, speed * Time.deltaTime);
    }
}
