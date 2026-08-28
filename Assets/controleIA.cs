using UnityEngine;

public class controleIA : MonoBehaviour
{
    public float speed = 5;
    public Rigidbody2D rb2d;

    void Update()
    {
        Vector3 playerPos = transform.position;
        Vector3 puckPos = GameObject.FindGameObjectWithTag("Puck").transform.position;

        Vector3 target;

        // Se o puck estiver no lado da IA, ela persegue
        if (puckPos.y > 0)
        {
            target = puckPos;
        }
        else
        {
            target = new Vector3(puckPos.x, 0, 0);
        }
        Vector3 dir = target - playerPos;

        if (dir.magnitude > 0.1f)
        {
            dir.Normalize();

            Vector3 speedVec = dir * speed;

            var vel = rb2d.linearVelocity;
            vel.x = speedVec.x;
            vel.y = speedVec.y;

            rb2d.linearVelocity = vel;
        }
        else
        {
            rb2d.linearVelocity = Vector2.zero;
        }

        // Limite inferior
        if (transform.position.y < 0f)
        {
            transform.position = new Vector3(
                transform.position.x,
                0,
                transform.position.z
            );
        }

        // Limite superior
        if (transform.position.y > 9f)
        {
            transform.position = new Vector3(
                transform.position.x,
                5,
                transform.position.z
            );
        }

        // Limite lateral direito
        if (transform.position.x > 5.0f)
        {
            transform.position = new Vector3(
                5.0f,
                transform.position.y,
                transform.position.z
            );
        }

        // Limite lateral esquerdo
        if (transform.position.x < -5.0f)
        {
            transform.position = new Vector3(
                -5.0f,
                transform.position.y,
                transform.position.z
            );
        }
    }

    public void ResetarPosicao(Vector2 posicao)
    {
        rb2d.position = posicao;
        rb2d.linearVelocity = Vector2.zero;
        rb2d.angularVelocity = 0f;
    }
}