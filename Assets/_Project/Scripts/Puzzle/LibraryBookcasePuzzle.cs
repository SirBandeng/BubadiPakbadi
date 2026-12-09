using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using HorrorSchool.Interaction;
using HorrorSchool.UI;

namespace HorrorSchool.Puzzle
{
    public class LibraryBookcasePuzzle : PuzzleManagerBase
    {
        [Header("Rak Buku Target")]
        [SerializeField] private Transform slidingBookcase;
        [Tooltip("Gunakan X negatif (misal -1.8) agar rak bergeser ke kiri menjauhi MainHall")]
        [SerializeField] private Vector3 solvedPositionOffset = new Vector3(-1.8f, 0f, 0f);
        [SerializeField] private float slideDuration = 1.5f;
        [SerializeField] private bool disableColliderWhenOpened = true;

        [Header("Susunan Simbol di Scene")]
        [SerializeField] private List<InteractiveSymbolObject> symbolsInOrder;
        // Wajib dimasukkan secara urut di Inspector: Index 0=JAM, 1=LILIN, 2=BULAN, 3=KUNCI

        private readonly List<string> inputSequence = new List<string>();
        private Vector3 originalLocalPosition;
        private Vector3 targetLocalPosition;
        private bool isMoving = false;
        private bool positionsInitialized = false;

        private void Awake()
        {
            InitializeBookcasePositions();
        }

        private void OnEnable()
        {
            InteractiveSymbolObject.OnSymbolStateChanged += HandleSymbolPress;
        }

        private void OnDisable()
        {
            InteractiveSymbolObject.OnSymbolStateChanged -= HandleSymbolPress;
        }

        protected override void Start()
        {
            // Pastikan posisi awal & target sudah terhitung SEBELUM base.Start() memanggil OnAlreadySolved()
            InitializeBookcasePositions();
            base.Start();
        }

        private void InitializeBookcasePositions()
        {
            if (positionsInitialized || slidingBookcase == null) return;

            originalLocalPosition = slidingBookcase.localPosition;
            targetLocalPosition = originalLocalPosition + solvedPositionOffset;
            positionsInitialized = true;
        }

        private void HandleSymbolPress(string symbolID, bool isActive)
        {
            if (isSolved || isMoving) return;

            if (isActive)
            {
                inputSequence.Add(symbolID);
                CheckSequence();
            }
            else
            {
                // Jika dinonaktifkan, hapus dari list
                inputSequence.Remove(symbolID);
            }
        }

        private void CheckSequence()
        {
            // 1. Cek apakah panjang input sudah menyamai jumlah simbol kunci (4)
            if (inputSequence.Count < symbolsInOrder.Count) return;

            bool isCorrect = true;
            for (int i = 0; i < symbolsInOrder.Count; i++)
            {
                if (inputSequence[i] != symbolsInOrder[i].SymbolID)
                {
                    isCorrect = false;
                    break;
                }
            }

            if (isCorrect)
            {
                SolvePuzzle();
            }
            else
            {
                // Salah urutan: Reset semua tombol dan kosongkan input
                StartCoroutine(ResetPuzzleSequence());
            }
        }

        private IEnumerator ResetPuzzleSequence()
        {
            if (DialogueManager.Instance != null)
            {
                DialogueManager.Instance.ShowSingleLine("Terdengar suara klik yang aneh... urutannya sepertinya salah.");
            }

            yield return new WaitForSeconds(1.5f);

            inputSequence.Clear();
            foreach (var symbol in symbolsInOrder)
            {
                symbol.ForceDeactivate();
            }
        }

        protected override void OnPuzzleSolved()
        {
            if (DialogueManager.Instance != null)
            {
                DialogueManager.Instance.ShowSingleLine("Terdengar suara mekanisme kayu bergeser! Rak buku rahasia itu terbuka.");
            }
            StartCoroutine(SlideBookcaseRoutine());
        }

        protected override void OnAlreadySolved()
        {
            InitializeBookcasePositions();
            if (slidingBookcase != null)
            {
                slidingBookcase.localPosition = targetLocalPosition;
                DisableBookcaseCollider();
            }
        }

        private IEnumerator SlideBookcaseRoutine()
        {
            InitializeBookcasePositions();
            if (slidingBookcase == null) yield break;

            isMoving = true;
            DisableBookcaseCollider();

            float elapsed = 0f;
            float duration = Mathf.Max(0.1f, slideDuration);
            Vector3 startPos = slidingBookcase.localPosition;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / duration));
                slidingBookcase.localPosition = Vector3.Lerp(startPos, targetLocalPosition, t);
                yield return null;
            }

            slidingBookcase.localPosition = targetLocalPosition;
            isMoving = false;
        }

        private void DisableBookcaseCollider()
        {
            if (!disableColliderWhenOpened || slidingBookcase == null) return;

            if (slidingBookcase.TryGetComponent<Collider2D>(out var col))
            {
                col.enabled = false;
            }
        }
    }
}