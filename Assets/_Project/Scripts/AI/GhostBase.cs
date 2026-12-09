using UnityEngine;
using HorrorSchool.Interaction;

namespace HorrorSchool.AI
{
    public abstract class GhostBase : MonoBehaviour
    {
        [Header("Base Ghost Settings")]
        [SerializeField] protected string ghostName = "Kuntilanak";
        [SerializeField] protected float chaseSpeed = 3.8f;
        [SerializeField] protected float catchDistance = 1.0f;

        protected Transform playerTransform;
        protected bool isChasing = false;

        protected virtual void Start()
        {
            FindPlayerReference();
        }

        protected void FindPlayerReference()
        {
            if (playerTransform != null) return;

            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                playerTransform = playerObj.transform;
            }
        }

        protected virtual void Update()
        {
            if (!isChasing) return;

            if (playerTransform == null)
            {
                FindPlayerReference();
                if (playerTransform == null) return;
            }

            ExecuteChase();
            CheckPlayerCaught();
        }

        public virtual void StartChase()
        {
            gameObject.SetActive(true);
            isChasing = true;
        }

        public virtual void StopChase()
        {
            isChasing = false;
        }

        protected abstract void ExecuteChase();

        protected virtual void CheckPlayerCaught()
        {
            float distanceX = Mathf.Abs(playerTransform.position.x - transform.position.x);
            if (distanceX <= catchDistance)
            {
                if (playerTransform.TryGetComponent<IHazardReceiver>(out var target) && target.IsAlive)
                {
                    StopChase();
                    target.OnCaughtByGhost(ghostName);
                }
            }
        }
    }
}