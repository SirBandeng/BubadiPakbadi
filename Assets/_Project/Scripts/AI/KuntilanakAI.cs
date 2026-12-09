using System.Collections;
using UnityEngine;
using HorrorSchool.Events;

namespace HorrorSchool.AI
{
    public class KuntilanakAI : GhostBase
    {
        [Header("Kuntilanak Visual & Audio")]
        [SerializeField] private AudioSource chaseAudio;
        [SerializeField] private float hoverAmplitude = 0.15f;
        [SerializeField] private float hoverFrequency = 3.5f;

        [Header("Cross-Scene Chase Settings")]
        [SerializeField] private bool resumeChaseAcrossScenes = true;
        [SerializeField] private float spawnDelayOnSceneEnter = 0.75f;
        [SerializeField] private GameObject doorSpawnPoint;

        private SpriteRenderer spriteRenderer;
        private float startY;

        protected override void Start()
        {
            base.Start();
            spriteRenderer = GetComponent<SpriteRenderer>();
            startY = transform.position.y;

            if (resumeChaseAcrossScenes && ArchiveClimaxTrigger.IsChaseActive && !isChasing)
            {
                StartCoroutine(ResumeChaseAfterSceneTransition());
            }
            else if (!isChasing)
            {
                // Sembunyikan Kuntilanak jika mode kejar-kejaran belum aktif
                gameObject.SetActive(false);
            }
        }

        private IEnumerator ResumeChaseAfterSceneTransition()
        {
            if (spriteRenderer != null) spriteRenderer.enabled = false;

            if (doorSpawnPoint != null)
            {
                transform.position = doorSpawnPoint.transform.position;
                startY = transform.position.y;
            }

            yield return new WaitForSeconds(spawnDelayOnSceneEnter);

            if (spriteRenderer != null) spriteRenderer.enabled = true;
            StartChase();
        }

        public override void StartChase()
        {
            base.StartChase();
            if (spriteRenderer != null) spriteRenderer.enabled = true;

            if (chaseAudio != null && !chaseAudio.isPlaying)
            {
                chaseAudio.Play();
            }
        }

        protected override void ExecuteChase()
        {
            float direction = Mathf.Sign(playerTransform.position.x - transform.position.x);
            float newX = transform.position.x + direction * chaseSpeed * Time.deltaTime;
            float newY = startY + Mathf.Sin(Time.time * hoverFrequency) * hoverAmplitude;

            transform.position = new Vector3(newX, newY, transform.position.z);

            if (spriteRenderer != null && direction != 0)
            {
                spriteRenderer.flipX = direction < 0;
            }
        }
    }
}