using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ball : MonoBehaviour
{

    [HideInInspector]
    public float initialForward;
    [HideInInspector]
    public float initalSideways;

    private Rigidbody rb;

    private Vector3 originalSpawn;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        originalSpawn = transform.position;
        InitialVelocity();
    }

    

    // Update is called once per frame
    void Update()
    {
        
    }

    public void InitialVelocity()
    {
        rb.velocity = Vector3.zero;
        transform.position = originalSpawn;
        float forward = (Random.value > 0.5f ? initialForward : -initialForward) * Mathf.Max(Random.value, 0.5f);
        float sideways = (Random.value > 0.5f ? initalSideways : -initalSideways) * Mathf.Max(Random.value, 0.5f);
        rb.AddForce(new(forward, 0, sideways), ForceMode.Impulse);
    }
}
