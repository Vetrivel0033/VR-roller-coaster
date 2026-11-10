using UnityEngine;

public class PistolShooter : MonoBehaviour
{
    public GameObject bullet;
    public Transform muzzle;

    void Update()
    {
        if (OVRInput.GetDown(OVRInput.RawButton.RIndexTrigger))
            Instantiate(bullet,muzzle.position,muzzle.rotation);
    }
}