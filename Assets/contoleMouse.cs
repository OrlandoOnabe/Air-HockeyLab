using UnityEngine;

public class controleMouse : MonoBehaviour
{
    public float speed;
    public Rigidbody2D rb2d;

    void Start()
    {

    }

    void Update()
    {
        Vector3 playerPos = transform.position;
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        Vector3 dir = mousePos - playerPos;
        dir.Normalize();

        Vector3 speedVec = dir * speed;

        var vel = rb2d.linearVelocity;
        vel.x = speedVec.x;
        vel.y = speedVec.y;
        rb2d.linearVelocity = vel;

        


        if (transform.position.y > 0f)
        {
            transform.position = new Vector3(
                transform.position.x,
                0,
                transform.position.z
            );
        }


        if (transform.position.y < -8f)
        {
            transform.position = new Vector3(
                transform.position.x,
                -5,
                transform.position.z
            );
        }



        if (transform.position.x > 5.0f){
            transform.position = new Vector3(
                5.0f,
                transform.position.y,
                transform.position.z
                    );
                }


        if (transform.position.x < -5.0f)
            {
            transform.position = new Vector3(
                -5.0f,
                transform.position.y,
                transform.position.z
                    );
            }
    }
}