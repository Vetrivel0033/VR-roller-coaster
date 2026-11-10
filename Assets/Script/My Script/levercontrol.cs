using UnityEngine;
using UnityEngine.Splines;

public class levercontrol : MonoBehaviour
{
    public SplineAnimate CartAnimation;
    public float OnAngle = 85f;

    bool Start = false;

    void Update()
    {
        float leverAngle = transform.localEulerAngles.x;
        if ( leverAngle >= OnAngle && !Start)

        {
            CartAnimation.Play();

            Start = true;
        }
    }
}