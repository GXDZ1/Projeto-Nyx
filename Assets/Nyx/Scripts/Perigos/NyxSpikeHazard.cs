using UnityEngine;

namespace Nyx
{
    public class NyxSpikeHazard : MonoBehaviour
    {
        public MaintenanceLevel level;

        void OnTriggerEnter2D(Collider2D outro)
        {
            if (level != null && outro.GetComponent<Prisoner>() != null)
            {
                level.Respawn("Você encostou nos espinhos.");
            }
        }
    }
}
