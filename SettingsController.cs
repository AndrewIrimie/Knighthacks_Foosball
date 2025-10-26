using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SettingsController : MonoBehaviour
{
    [SerializeField]
    private bool updateSettings = false;

    [SerializeField]
    private Stick[] sticks;

    [SerializeField]
    [Range(10f, 50f)]
    private float spinAmount = 0;


    [SerializeField]
    private Ball ball;

    [SerializeField]
    [Range(0f, 10f)]
    private float forwardForce;

    [SerializeField]
    [Range(0f, 10f)]
    private float sidewaysForce;

    private void Awake()
    {
        SetSettings();
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (updateSettings)
        {
            UpdateSettings();
        }
    }

    private void UpdateSettings()
    {
        ball.initialForward = forwardForce;
        ball.initalSideways = sidewaysForce;
        for (int i = 0; i < sticks.Length; i++)
        {
            sticks[i].spinAmount = spinAmount;
        }
    }
    private void SetSettings()
    {
        ball.initialForward = forwardForce;
        ball.initalSideways = sidewaysForce;
        for (int i = 0; i < sticks.Length; i++)
        {
            sticks[i].spinAmount = spinAmount;
        }
    }
}
