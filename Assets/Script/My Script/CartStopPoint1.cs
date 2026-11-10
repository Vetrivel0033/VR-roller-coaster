using UnityEngine;
using UnityEngine.Splines;

public class CartStopPoint1 : MonoBehaviour
{
    public SplineAnimate Cart;
    public float StopDistance = 2f;
    bool stop;

    void Update()
    {
        if (stop) return;
        if (Vector3.Distance(Cart.transform.position, transform.position) < StopDistance)
        {
            Cart.Pause();
            stop = true;
        }
    }
}