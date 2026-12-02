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
        transform.Translate(direcao * velocidade * Time.deltaTime, Space.World);
    }

    void OnTriggerEnter2D(Collider2D outro)
    {
        if (outro.GetComponent<Jogador>() != null)
            return;

        Guarda guarda = outro.GetComponentInParent<Guarda>();
        if (guarda != null)
        {
            guarda.LevarDano();
            Destroy(gameObject);
            return;
        }

        if (!outro.isTrigger)
            Destroy(gameObject);
    }
}
