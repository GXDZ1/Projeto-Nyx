using UnityEngine;

namespace Nyx
{
    public class SpriteLoop : MonoBehaviour
    {
        public SpriteRenderer target;
        public Sprite[] frames;
        public float fps = 6f;

        void Update()
        {
            if (target == null || frames == null || frames.Length == 0)
            {
                return;
            }

            int indice = (int)(Time.time * fps) % frames.Length;
            target.sprite = frames[indice];
        }
    }
}
