using UnityEngine;

public class Perigo : MonoBehaviour
{
    public bool alternar;
    public float tempo = 2f;

    private Collider2D colisor;
    private SpriteRenderer sprite;
    private float cronometro;
    private bool ativo = true;

    void Start()
    {
        colisor = GetComponent<Collider2D>();
        sprite = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (!alternar)
        {
            return;
        }

        cronometro += Time.deltaTime;
        if (cronometro >= tempo)
        {
            cronometro = 0f;
            ativo = !ativo;

            if (colisor != null)
            {
                colisor.enabled = ativo;
            }
            if (sprite != null)
            {
                sprite.enabled = ativo;
            }
        }
    }

    void OnTriggerEnter2D(Collider2D outro)
    {
        if (ativo && outro.gameObject.tag == "Player" && GameManager.instancia != null)
        {
            GameManager.instancia.Morrer();
        }
    }
}
