using UnityEngine;

public class Tiro : MonoBehaviour
{
    public float velocidade = 12f;
    public Vector2 direcao = Vector2.right;

    void Start()
    {
        Destroy(gameObject, 2f);
    }

    void Update()
    {
        Vector3 movimento = new Vector3(direcao.x, direcao.y, 0f) * velocidade * Time.deltaTime;
        transform.position = transform.position + movimento;
    }

    void OnTriggerEnter2D(Collider2D outro)
    {
        if (outro.gameObject.tag == "Player")
        {
            return;
        }

        if (outro.gameObject.tag == "Inimigo")
        {
            Guarda guarda = outro.GetComponent<Guarda>();
            if (guarda != null)
            {
                guarda.LevarDano();
            }
            Destroy(gameObject);
            return;
        }

        if (!outro.isTrigger)
        {
            Destroy(gameObject);
        }
    }
}
