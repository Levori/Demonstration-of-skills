using UnityEngine;

public class MovementExample : MonoBehaviour
{
    [SerializeField] private float _distanceReached = 0.1f; 
    [SerializeField] private float _speed = 5f;
    
    public Transform Target { get; set; }

    private void Update()
    {
        if (Target == null || Vector3.Distance(transform.position, Target.position) < _distanceReached)
            return;
            
        transform.LookAt(Target);
        transform.position = Vector3.MoveTowards(transform.position, Target.position, _speed * Time.deltaTime);
    }
}
