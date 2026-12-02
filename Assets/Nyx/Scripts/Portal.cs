using UnityEngine;

public class Portal : MonoBehaviour
{
    public Portal outroPortal;
    public Vector2 direcaoSaida = Vector2.up;

    static float bloqueadoAte;

    void OnTriggerEnter2D(Collider2D outro)
    {
        if (outroPortal == null || !outroPortal.gameObject.activeSelf)
            return;
        if (Time.time < bloqueadoAte)
            return;

        Jogador jogador = outro.GetComponent<Jogador>();
        if (jogador == null)
            return;

        bloqueadoAte = Time.time + 0.5f;
        Vector2 destino = (Vector2)outroPortal.transform.position + outroPortal.direcaoSaida * 1.35f;
        jogador.transform.position = destino;

        if (jogador.rig != null)
            jogador.rig.linearVelocity = outroPortal.direcaoSaida * 4.5f;
    }
}
