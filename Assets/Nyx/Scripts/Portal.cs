using UnityEngine;

public class Portal : MonoBehaviour
{
    public Portal outroPortal;
    public Vector2 direcaoSaida = Vector2.up;

    private bool podeTeleportar = true;

    public void BloquearTemporariamente()
    {
        podeTeleportar = false;
        Invoke("LiberarPortal", 0.5f);
    }

    void LiberarPortal()
    {
        podeTeleportar = true;
    }

    void OnTriggerEnter2D(Collider2D outro)
    {
        if (!podeTeleportar || outroPortal == null || !outroPortal.gameObject.activeSelf)
        {
            return;
        }

        if (outro.gameObject.tag == "Player")
        {
            Jogador jogador = outro.GetComponent<Jogador>();
            if (jogador == null)
            {
                return;
            }

            BloquearTemporariamente();
            outroPortal.BloquearTemporariamente();

            Vector2 destino = (Vector2)outroPortal.transform.position + outroPortal.direcaoSaida * 1.35f;
            jogador.transform.position = destino;

            if (jogador.rig != null)
            {
                jogador.rig.linearVelocity = outroPortal.direcaoSaida * 4.5f;
            }
        }
    }
}
