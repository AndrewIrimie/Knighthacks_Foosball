using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
public class MesaController : MonoBehaviour
{
    [SerializeField]
    private Ball ball;

    [SerializeField]
    private bool restart;

    [SerializeField]
    private Goal blueGoal;
    [SerializeField]
    private Goal redGoal;

    [SerializeField]
    private int goalsForBlue;
    [SerializeField]
    private int goalsForRed;

    private FoosballReceiver reciever;
    private float[] prevSpin = {0, 0, 0, 0};

    [SerializeField]
    private Stick[] sticks;

    [SerializeField]
    private TMP_Text text;


    // Start is called before the first frame update
    void Start()
    {
        reciever = GetComponent<FoosballReceiver>();
    }

    // Update is called once per frame
    void Update()
    {
        for(int i = 0; i < 4; i++)
        {
            UpdateStick(i);
        }

        if (redGoal.goalScored)
        {
            redGoal.goalScored = false;
            GoalScored(true);
        }
        if (blueGoal.goalScored)
        {
            blueGoal.goalScored = false;
            GoalScored(false);
        }
        if (restart)
        {
            restart = false;
            ball.InitialVelocity();
        }
    }

    void UpdateStick(int stickNum)
    {
        if (stickNum > 3) return;
        float rot = 0;
        float pull = 0;
        switch (stickNum)
        {
            case 0:
                rot = reciever.rot0;
                pull = reciever.pull0;
                break;
            case 1:
                rot = reciever.rot1;
                pull = reciever.pull1;
                break;
            case 2:
                rot = reciever.rot2;
                pull = reciever.pull2;
                break;
            case 3:
                rot = reciever.pull3;
                pull = reciever.rot3;
                break;

        }
        int third = stickNum == 3 ? -1 : 1;

        if (rot > prevSpin[stickNum])
        {
            sticks[stickNum].Spin(true, 1 * third);
        }
        else if (rot < prevSpin[stickNum])
        {
            sticks[stickNum].Spin(false, 1 * third);
        }
        prevSpin[stickNum] = rot;


        sticks[stickNum].Push(pull, false);
    }

    void GoalScored(bool blue)
    {
        if (blue) goalsForBlue++;
        else goalsForRed++;
        ball.InitialVelocity();
        text.text = goalsForBlue + "-" + goalsForRed;
    }
}
