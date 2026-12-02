using UnityEngine;

public class Perigo : MonoBehaviour
{
    public bool alternar;
    public float tempo = 2f;

    Collider2D[] colisores;
    SpriteRenderer[] sprites;
    float cronometro;
    bool ativo = true;

    void Start()
    {
        colisores = GetComponentsInChildren<Collider2D>();
        sprites = GetComponentsInChildren<SpriteRenderer>();
    }

    void Update()
    {
        if (!alternar) return;

        cronometro += Time.deltaTime;
        if (cronometro >= tempo)
        {
            cronometro = 0f;
            ativo = !ativo;
            foreach (Collider2D c in colisores) c.enabled = ativo;
            foreach (SpriteRenderer s in sprites) s.enabled = ativo;
        }
    }

    void OnTriggerEnter2D(Collider2D outro)
    {
        if (ativo && outro.GetComponent<Jogador>() != null && GameManager.instancia != null)
            GameManager.instancia.Morrer();
    }

    void OnTriggerStay2D(Collider2D outro)
    {
        if (ativo && outro.GetComponent<Jogador>() != null && GameManager.instancia != null)
            GameManager.instancia.Morrer();
    }
}
