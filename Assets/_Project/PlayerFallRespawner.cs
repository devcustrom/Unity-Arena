using UnityEngine;

namespace ArenaSurvival.Player
{
    /// <summary>
    /// Возвращает Player в точку появления,
    /// если он упал ниже заданного уровня.
    /// </summary>
    public sealed class PlayerFallRespawner : MonoBehaviour
    {
        [Header("References")]
        [SerializeField]
        private Transform spawnPoint;

        [Header("Fall Settings")]
        [SerializeField]
        private float fallThreshold = -10f;

        private void Awake()
        {
            if (spawnPoint == null)
            {
                GameObject spawn = GameObject.Find("PlayerSpawnPoint");

                if (spawn != null)
                {
                    spawnPoint = spawn.transform;
                }
            }
        }

        public void SetSpawnPoint(Transform point)
        {
            spawnPoint = point;
        }

        private void Update()
        {
            if (transform.position.y < fallThreshold)
            {
                Respawn();
            }
        }

        private void Respawn()
        {
            if (spawnPoint != null)
            {
                transform.position = spawnPoint.position;
            }
            else
            {
                transform.position = Vector3.zero;
            }

            // Сбрасываем скорость CharacterController
            var controller = GetComponent<CharacterController>();
            if (controller != null)
            {
                controller.enabled = false;
                controller.enabled = true;
            }
        }
    }
}
