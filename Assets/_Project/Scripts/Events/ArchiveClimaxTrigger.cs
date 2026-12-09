using System.Collections;
using UnityEngine;
using HorrorSchool.AI;
using HorrorSchool.Core;
using HorrorSchool.Player;

namespace HorrorSchool.Events
{
    [RequireComponent(typeof(Collider2D))]
    public class ArchiveClimaxTrigger : MonoBehaviour
    {
        public static bool IsArchiveClimaxDone { get; private set; } = false;
        public static bool IsChaseActive { get; private set; } = false;

        [Header("Climax Event Settings")]
        [SerializeField] private KuntilanakAI kuntilanak;
        [SerializeField] private AudioSource jumpscareSound;
        [SerializeField] private GameObject jumpscareScreenFlash;
        [SerializeField] private string climaxStateFlag = "ArchiveClimaxDone";

        private bool hasTriggered = false;

        private void Start()
        {
            if (IsArchiveClimaxDone)
            {
                hasTriggered = true;
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (hasTriggered) return;

            if (other.TryGetComponent<PlayerController>(out _))
            {
                hasTriggered = true;
                StartCoroutine(RunClimaxRoutine());
            }
        }

        private IEnumerator RunClimaxRoutine()
        {
            if (jumpscareSound != null) jumpscareSound.Play();
            if (jumpscareScreenFlash != null) jumpscareScreenFlash.SetActive(true);

            yield return new WaitForSeconds(0.25f);

            if (jumpscareScreenFlash != null) jumpscareScreenFlash.SetActive(false);

            IsArchiveClimaxDone = true;
            IsChaseActive = true;

            if (GameStateManager.Instance != null)
            {
                GameStateManager.Instance.SetFlag(climaxStateFlag);
            }

            if (kuntilanak != null)
            {
                kuntilanak.StartChase();
            }
        }

        public static void SetChaseActive(bool active)
        {
            IsChaseActive = active;
        }

        public static void ResetClimaxState()
        {
            IsArchiveClimaxDone = false;
            IsChaseActive = false;
        }
    }
}