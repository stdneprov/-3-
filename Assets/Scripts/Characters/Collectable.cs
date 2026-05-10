using UnityEngine;

namespace Characters
{
    public class Collectable : MonoBehaviour
    {

        public int pointValue = 10;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            Destroy(gameObject, 10f);
        }

        void OnTriggerEnter(Collider other)
        {

            if (other.gameObject.layer == LayerMask.NameToLayer("Player"))
            {
                PlayerController player = other.GetComponent<PlayerController>();
                if (player != null)
                {
                    player.AddMagicPoints(pointValue);
                }
                Destroy(gameObject);
            }

        }

        // Update is called once per frame
        void Update()
        {

        }
    }
}

