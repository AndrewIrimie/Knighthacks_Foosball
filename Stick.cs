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


    int test = 0;
    int max = 20;
    float testPush = 0;
    [Range(0.0f, 0.5f)]
    public float pushSpeed;
    private bool forwarding = true;
    // Start is called before the first frame update
    void Start()
    {
        originalHorizontal = transform.position.x;
    }

    // Update is called once per frame
    void Update()
    {
        //if(test == max)
        //{
        //    test = 0;
        //    Spin(true);
        //    Push(testPush);
        //    testPush += forwarding ? pushSpeed : -pushSpeed;
        //    if(testPush >= maxHorizontal)
        //    {
        //        forwarding = false;
        //        testPush = maxHorizontal;
        //    }
        //    if (testPush <= minHorizontal)
        //    {
        //        forwarding = true;
        //        testPush = minHorizontal;
        //    }
        //}
        //else
        //{
        //    test++;
        //}
    }

    public void Push(float amount)
    {
        currentHorizontal = GetHorizontal(amount);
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
    private float GetHorizontal(float input)
    {
        return (input / 40) * (maxHorizontal - minHorizontal);
    }


    public void Spin(bool forward, float spinMultiplier)
    {
        if (forward) spinAmount *= -1;
        Vector3 rotation = new(0, 0, -spinAmount * spinMultiplier);
        transform.Rotate(rotation);
    }
}
