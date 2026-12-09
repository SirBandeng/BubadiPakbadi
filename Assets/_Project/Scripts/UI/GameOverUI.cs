using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using HorrorSchool.Events;

namespace HorrorSchool.UI
{
    public class GameOverUI : MonoBehaviour
    {
        public static GameOverUI Instance { get; private set; }

        [Header("UI References")]
        [SerializeField] private GameObject gameOverPanel;
        [SerializeField] private TextMeshProUGUI reasonText;

        private void Awake()
        {
            if (Instance == null) Instance = this;
            else if (Instance != this) Destroy(gameObject);

            if (gameOverPanel != null) gameOverPanel.SetActive(false);
        }

        public void ShowGameOver(string message)
        {
            if (gameOverPanel != null) gameOverPanel.SetActive(true);
            if (reasonText != null) reasonText.text = message;
        }

        public void OnClickRetry()
        {
            Time.timeScale = 1f;

            // Jika klimaks arsip sudah selesai, aktifkan kembali pengejaran saat retry di lorong/halaman
            if (ArchiveClimaxTrigger.IsArchiveClimaxDone)
            {
                ArchiveClimaxTrigger.SetChaseActive(true);
            }

            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        public void OnClickMainMenu()
        {
            Time.timeScale = 1f;
            ArchiveClimaxTrigger.ResetClimaxState();
            SceneManager.LoadScene("Scene_MainMenu");
        }
    }
}