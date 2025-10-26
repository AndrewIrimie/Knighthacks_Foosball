using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Stick : MonoBehaviour
{
    [HideInInspector]
    public float spinAmount = 1;


    public float minHorizontal;
    public float maxHorizontal;
    [HideInInspector]
    public float currentHorizontal = 0;
    private float originalHorizontal;

    [Range(0.0f, 0.5f)]
    public float pushSpeed;
    // Start is called before the first frame update
    void Start()
    {
        originalHorizontal = transform.position.x;
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void Push(float amount, bool ai)
    {
        currentHorizontal = GetHorizontal(amount, ai);
        if(currentHorizontal < minHorizontal)
        {
            currentHorizontal = minHorizontal;
        }
        else if (currentHorizontal > maxHorizontal)
        {
            currentHorizontal = maxHorizontal;
        }
        transform.position = new(originalHorizontal + currentHorizontal, transform.position.y, transform.position.z);
    }
    private float GetHorizontal(float input, bool ai)
    {
        return (input / (ai ? 40 : 5)) * (maxHorizontal - minHorizontal);
    }


    public void Spin(bool forward, float spinMultiplier)
    {
        if (forward) spinAmount *= -1;
        Vector3 rotation = new(0, 0, -spinAmount * spinMultiplier);
        transform.Rotate(rotation);
    }
}
