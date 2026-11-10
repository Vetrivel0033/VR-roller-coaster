using UnityEngine;

public class Target : MonoBehaviour
{
    public TargetManager manager; //It will say the target manger that bullet is hitting
    public Color hitColor = Color.green;
    bool hit = false;

    void OnCollisionEnter(Collision collisionObj)
    {
        if (hit || !collisionObj.gameObject.CompareTag("Bullet")) return;  // if the bullet hit it will check the tag if it is bullet hit will change  to true
        hit = true;

        GetComponentInChildren<Renderer>().material.color=hitColor; // it Change Clour of the Target
        Destroy(collisionObj.gameObject); //Bullet will Destroy 

        manager.TargetHit(); //target manger count number of hit
    }
}