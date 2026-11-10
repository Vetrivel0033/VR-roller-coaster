using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float BulletSpeed = 15;
    public float BulletDestroyTime = 5;

    void Start()
    {
        Destroy( gameObject, BulletDestroyTime ); //Destroy Bullet 
    }

    void Update()
    {
        transform.Translate( Vector3.forward * BulletSpeed * Time.deltaTime ); // bullet goes forword 
    }
}