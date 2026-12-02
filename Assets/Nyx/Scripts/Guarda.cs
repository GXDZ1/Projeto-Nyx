using UnityEngine;

public class Guarda : MonoBehaviour
{
    public float velocidade = 2f;
    public float pontoA;
    public float pontoB;
    public int vida = 3;
    public SpriteRenderer sprite;

    bool indoParaB = true;

    void Start()
    {
        if (sprite == null)
            sprite = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (Mathf.Abs(pontoB - pontoA) < 0.1f)
            return;

        float destinoX = indoParaB ? pontoB : pontoA;
        Vector2 destino = new Vector2(destinoX, transform.position.y);

        transform.position = Vector2.MoveTowards(transform.position, destino, velocidade * Time.deltaTime);

        if (sprite != null)
            sprite.flipX = destinoX < transform.position.x;

        if (Mathf.Abs(transform.position.x - destinoX) < 0.1f)
            indoParaB = !indoParaB;
    }

    public void LevarDano()
    {
        vida--;
        if (vida <= 0)
            gameObject.SetActive(false);
    }

    void OnTriggerEnter2D(Collider2D outro)
    {
        if (outro.GetComponent<Jogador>() != null && GameManager.instancia != null)
            GameManager.instancia.Morrer();
    }

    void OnCollisionEnter2D(Collision2D colisao)
    {
        if (colisao.gameObject.GetComponent<Jogador>() != null && GameManager.instancia != null)
            GameManager.instancia.Morrer();
    }
}
