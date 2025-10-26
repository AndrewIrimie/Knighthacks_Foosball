using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RedBot : MonoBehaviour
{
    [SerializeField]
    private Transform ball;

    [SerializeField]
    private Stick[] sticks;

    [SerializeField]
    private Transform[] goalie;
    [SerializeField]
    private Transform[] defense;
    [SerializeField]
    private Transform[] midfield;
    [SerializeField]
    private Transform[] attack;

    int delay = 0;
    [SerializeField]
    [Range(1, 500)]
     private int slow = 100;


    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        int activeStick = GetActiveStick();
        SpinIfClose(activeStick);
        AllignWithBall(activeStick);
        //if (delay >= slow)
        //{
        //    //AllignWithBall(0);
        //    //AllignWithBall(1);
        //    //AllignWithBall(2);
        //    //AllignWithBall(3);
        //    AllignWithBall(activeStick);

        //    delay = 0;
        //}
        //delay++;
    }

    float DistanceFromBall(Transform pos)
    {
        return Vector3.Distance(pos.position, ball.position);
    }
    float XDistanceFromBall(Transform pos)
    {
        return pos.position.x - ball.position.x;
    }

    float ZDistanceFromBall(Transform pos)
    {
        return ball.position.z - pos.position.z;
    }

    int GetActiveStick()
    {
        float lowestDistance = 10000000;
        int lowestIndex = 0;
        for(int i = 0; i < sticks.Length; i++)
        {
            float dist = ZDistanceFromBall(sticks[i].transform);
            if(dist < -0.05)
            {
                continue;
            }
            else if(dist < lowestDistance)
            {
                lowestDistance = dist;
                lowestIndex = i;
            }
        }
        return lowestIndex;
    }

    void AllignWithBall(int stick)
    {
        Transform[] players;
        switch (stick)
        {
            case 0:
                players = goalie;
                break;
            case 1:
                players = defense;
                break;
            case 2:
                players = midfield;
                break;
            case 3:
                players = attack;
                break;
            default:
                players = goalie;
                break;
        }
        float smallestDist = 100000;
        int smallestIndex = 0;
        for(int i = 0; i < players.Length; i++)
        {
            float dist = Mathf.Abs(XDistanceFromBall(players[i]));
            if (dist < smallestDist)
            {
                smallestDist = dist;
                smallestIndex = i;
            }
        }
        float xDist = XDistanceFromBall(players[smallestIndex]);
        int dirMove = xDist > 0 ? -1 : 1;
        //if (xDist < 0.005) dirMove = 0;
        float pushAmount = dirMove + ((sticks[0].currentHorizontal * 40) / (sticks[stick].maxHorizontal - sticks[stick].minHorizontal));
        sticks[stick].Push(pushAmount, true);

    }
    void SpinIfClose(int stick)
    {
        Transform[] players;
        switch (stick)
        {
            case 0:
                players = goalie;
                break;
            case 1:
                players = defense;
                break;
            case 2:
                players = midfield;
                break;
            case 3:
                players = attack;
                break;
            default:
                players = goalie;
                break;
        }
        float smallestDist = 100000;
        int smallestIndex = 0;
        for (int i = 0; i < players.Length; i++)
        {
            float dist = Mathf.Abs(DistanceFromBall(players[i]));
            if (dist < smallestDist)
            {
                smallestDist = dist;
                smallestIndex = i;
            }
        }
        if (ZDistanceFromBall(players[smallestIndex].transform) < 0.4f)
        {
            sticks[stick].Spin(false, 20f * Time.deltaTime);
        }
    }
}
