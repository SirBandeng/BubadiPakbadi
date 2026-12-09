using UnityEngine;
using UnityEngine.SceneManagement;
using HorrorSchool.AI;
using HorrorSchool.Events;
using HorrorSchool.Exceptions;
using HorrorSchool.Player;
using HorrorSchool.UI;

namespace HorrorSchool.Interaction
{
    public class EndingTrigger : MonoBehaviour, IInteractable
    {
        [Header("Ending Settings")]
        [SerializeField] private GameObject endingPanel;
        [SerializeField] private GameObject promptUI;
        [SerializeField] private string promptText = "Keluar Gerbang Sekolah [E]";
        [SerializeField] private string[] lockedDialogLines = { "Aku belum menemukan arsip rahasia di dalam sekolah..." };

        public bool CanInteract => true;
        public string PromptText => promptText;

        private void Awake()
        {
            if (promptUI != null)
            {
                promptUI.SetActive(false);
            }
        }

        public void ShowPrompt(bool show)
        {
            if (promptUI != null)
            {
                promptUI.SetActive(show);
            }
        }

        public void ValidateEscapeRequirement()
        {
            if (!ArchiveClimaxTrigger.IsArchiveClimaxDone)
            {
                throw new PrematureEndingException("ArchiveClimaxDone");
            }
        }

        public void Interact(PlayerController player)
        {
            try
            {
                ValidateEscapeRequirement();

                // Hentikan pengejaran Kuntilanak agar tidak menangkap pemain saat layar Ending terbuka
                ArchiveClimaxTrigger.SetChaseActive(false);
                KuntilanakAI activeGhost = FindFirstObjectByType<KuntilanakAI>();
                if (activeGhost != null)
                {
                    activeGhost.StopChase();
                }

                ShowPrompt(false);

                if (player != null)
                {
                    player.SetMovementEnabled(false);
                }

                if (endingPanel != null)
                {
                    endingPanel.SetActive(true);
                }
            }
            catch (PrematureEndingException ex)
            {
                Debug.LogWarning($"[BusinessRule] {ex.Message} (Flag wajib: {ex.RequiredStoryFlag})");

                if (DialogueManager.Instance != null)
                {
                    DialogueManager.Instance.StartDialogue(lockedDialogLines);
                }
            }
        }

        public void OnClickBackToTitle()
        {
            try
            {
                Time.timeScale = 1f;
                ArchiveClimaxTrigger.ResetClimaxState();
                SceneManager.LoadScene("Scene_MainMenu");
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"[SceneLoadError] Gagal kembali ke menu utama: {ex.Message}");
            }
        }
    }
}