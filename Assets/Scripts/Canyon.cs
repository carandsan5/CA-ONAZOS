using UnityEngine;

public class Canyon : MonoBehaviour
{
    Transform target;

    private void Start()
    {
        target = GameObject.Find("CRUZ").transform;
    }

    private void Update()
    {
        transform.LookAt(target);
    }
}
