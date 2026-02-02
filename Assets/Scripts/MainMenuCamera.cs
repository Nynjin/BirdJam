using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainMenuCamera : MonoBehaviour
{
    public float radius = 5f;         // Radius of the circle
    public float speed = 1f;          // Speed in radians per second
    [SerializeField] private Transform target;
    private float angle = 0f;

    void Update()
    {
        angle += speed * Time.deltaTime;

        float x = Mathf.Cos(angle) * radius;
        float z = Mathf.Sin(angle) * radius;

        transform.position = new Vector3(target.position.x + x, transform.position.y, target.position.z + z);
        transform.LookAt(target);
    }
}
