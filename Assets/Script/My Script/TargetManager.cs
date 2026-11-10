using UnityEngine;
using UnityEngine.Splines;

public class TargetManager : MonoBehaviour
{
    public SplineAnimate cart;
    public int TargetNeeded = 3;
    int hits = 0;

    public void TargetHit()
    {
        hits++ ;

        if ( hits >= TargetNeeded )
            cart.Play();

    }
}