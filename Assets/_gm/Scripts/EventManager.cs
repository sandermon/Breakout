using System;
using UnityEngine;

public class EventManager : MonoBehaviour
{
    // for Detroyed Brick and svore mg
    public static Action<Brick> OnBrickDestroyed;

    // for hit Brick
    public static Action<Brick> OnBrickHit;

    // for the ball to go out 
    public static Action<bool> OutBall;

    //for start game
    public static Action GameStarted;

}
