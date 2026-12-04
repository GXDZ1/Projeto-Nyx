using UnityEngine;

public class Guarda : MonoBehaviour
{
    public float velocidade = 2f;
    public float pontoA;
    public float pontoB;
    public int vida = 3;
    public SpriteRenderer sprite;

    private bool indoParaB = true;

    void Start()
    {
        if (sprite == null)
        {
            sprite = GetComponent<SpriteRenderer>();
        }
    }

    void Update()
    {
        if (Mathf.Abs(pontoB - pontoA) < 0.1f)
        {
            return;
        }

        float destinoX = pontoA;
        if (indoParaB)
        {
            destinoX = pontoB;
        }

        Vector2 destino = new Vector2(destinoX, transform.position.y);
        transform.position = Vector2.MoveTowards(transform.position, destino, velocidade * Time.deltaTime);

        if (sprite != null)
        {
            sprite.flipX = destinoX < transform.position.x;
        }

        if (Mathf.Abs(transform.position.x - destinoX) < 0.1f)
        {
            indoParaB = !indoParaB;
        }
    }

    public void LevarDano()
    {
        if (sprite != null)
        {
            sprite.color = new Color(1, 0, 0, 1);
            Invoke("Normalizar", 0.5f);
        }

        vida--;
        if (vida <= 0)
        {
            Destroy(gameObject);
        }
    }

    void Normalizar()
    {
        if (sprite != null)
        {
            sprite.color = new Color(1, 1, 1, 1);
        }
    }

    void OnTriggerEnter2D(Collider2D outro)
    {
        if (outro.gameObject.tag == "Player" && GameManager.instancia != null)
        {
            GameManager.instancia.Morrer();
        }
    }

    void OnCollisionEnter2D(Collision2D colisao)
    {
        if (colisao.gameObject.tag == "Player" && GameManager.instancia != null)
        {
            GameManager.instancia.Morrer();
        }
    }
}
