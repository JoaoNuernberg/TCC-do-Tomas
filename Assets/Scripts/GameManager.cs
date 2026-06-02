using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using DG.Tweening;
using System.Collections;

/// <summary>
/// GameManager — controla vidas, HUD de corações e fluxo de menu/jogo.
///
/// Setup de Canvas:
///   - MenuPanel    → GameObject com tela de início (botão StartGame)
///   - HUDPanel     → GameObject com os corações
///   - O botão Start deve chamar GameManager.Instance.StartGame() no OnClick
///
/// Fluxo:
///   Start → MenuPanel ativo, HUD oculto, player congelado
///   StartGame() → menu some, HUD aparece, player liberado
///   LoseLife() → ao chegar em 0, anima morte do player e volta ao menu
/// </summary>
public class GameManager : MonoBehaviour
{
    // ── Singleton ─────────────────────────────────────────────────────────────
    public static GameManager Instance { get; private set; }

    [Header("Lives")]
    [Min(1)] public int maxLives = 3;

    [Header("HUD – Hearts")]
    public GameObject[] heartObjects;
    public float removeDuration = 0.3f;
    public float addDuration = 0.35f;
    public Ease removeEase = Ease.InBack;
    public Ease addEase = Ease.OutBack;

    [Header("UI Panels")]
    public GameObject menuPanel;        // painel do menu inicial
    public GameObject hudPanel;         // painel dos corações

    [Header("Menu DoTween")]
    public float menuFadeDuration = 0.4f;

    [Header("Game Over")]
    public float deathWaitDuration = 2f; // tempo para ver a animação de morte antes de voltar ao menu

    [Header("Player")]
    public PlayerController player;

    // ── Runtime State ─────────────────────────────────────────────────────────
    public int CurrentLives { get; private set; }
    public bool IsGameOver { get; private set; }
    public bool GameStarted { get; private set; }

    // ── Unity Lifecycle ───────────────────────────────────────────────────────

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    void Start()
    {
        ShowMenu();
    }

    // ── Menu Flow ─────────────────────────────────────────────────────────────

    void ShowMenu()
    {
        IsGameOver = false;
        GameStarted = false;

        // Reseta vidas e corações
        ResetLives();

        // Mostra menu, esconde HUD
        if (menuPanel != null) menuPanel.SetActive(true);
        if (hudPanel != null) hudPanel.SetActive(false);

        // Congela o player
        if (player != null) player.SetFrozen(true);
    }

    /// <summary>Chame este método no OnClick do botão Start.</summary>
    public void StartGame()
    {
        if (GameStarted) return;
        GameStarted = true;

        // Anima saída do menu e entrada do HUD
        if (menuPanel != null)
        {
            CanvasGroup cg = GetOrAddCanvasGroup(menuPanel);
            cg.DOFade(0f, menuFadeDuration).OnComplete(() => menuPanel.SetActive(false));
        }

        if (hudPanel != null)
        {
            hudPanel.SetActive(true);
            CanvasGroup cg = GetOrAddCanvasGroup(hudPanel);
            cg.alpha = 0f;
            cg.DOFade(1f, menuFadeDuration);
        }

        // Libera o player
        if (player != null) player.SetFrozen(false);
    }

    // ── Lives ─────────────────────────────────────────────────────────────────

    public void LoseLife(int amount = 1)
    {
        if (IsGameOver) return;

        for (int i = 0; i < amount; i++)
        {
            if (CurrentLives <= 0) break;
            RemoveHeart(CurrentLives - 1);
            CurrentLives = Mathf.Max(0, CurrentLives - 1);
        }

        if (CurrentLives <= 0)
            StartCoroutine(GameOverSequence());
    }

    public void GainLife(int amount = 1)
    {
        for (int i = 0; i < amount; i++)
        {
            if (CurrentLives >= maxLives) break;
            AddHeart(CurrentLives);
            CurrentLives = Mathf.Min(maxLives, CurrentLives + 1);
        }
    }

    void ResetLives()
    {
        if (heartObjects != null)
            foreach (var h in heartObjects)
                if (h != null) { h.transform.DOKill(); h.SetActive(true); h.transform.localScale = Vector3.one; }

        CurrentLives = maxLives;
    }

    // ── Game Over Sequence ────────────────────────────────────────────────────

    IEnumerator GameOverSequence()
    {
        IsGameOver = true;

        // Espera a animação de morte do player tocar
        yield return new WaitForSeconds(deathWaitDuration);

        // Fade out do HUD
        if (hudPanel != null)
        {
            CanvasGroup cg = GetOrAddCanvasGroup(hudPanel);
            yield return cg.DOFade(0f, menuFadeDuration).WaitForCompletion();
            hudPanel.SetActive(false);
        }

        // Reseta a cena — volta ao estado inicial sem recarregar a build
        ResetScene();
    }

    void ResetScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // ── Heart Animations ──────────────────────────────────────────────────────

    void RemoveHeart(int index)
    {
        if (heartObjects == null || index < 0 || index >= heartObjects.Length) return;
        GameObject heart = heartObjects[index];
        if (heart == null) return;

        heart.transform.DOKill();
        Sequence seq = DOTween.Sequence();
        seq.Append(heart.transform.DOPunchScale(Vector3.one * 0.25f, 0.12f, 5, 0.5f));
        seq.Append(heart.transform.DOScale(Vector3.zero, removeDuration).SetEase(removeEase));
        seq.OnComplete(() => heart.SetActive(false));
    }

    void AddHeart(int index)
    {
        if (heartObjects == null || index < 0 || index >= heartObjects.Length) return;
        GameObject heart = heartObjects[index];
        if (heart == null) return;

        heart.transform.DOKill();
        heart.transform.localScale = Vector3.zero;
        heart.SetActive(true);
        heart.transform.DOScale(Vector3.one, addDuration).SetEase(addEase);
    }

    // ── Helpers ───────────────────────────────────────────────────────────────

    CanvasGroup GetOrAddCanvasGroup(GameObject go)
    {
        CanvasGroup cg = go.GetComponent<CanvasGroup>();
        if (cg == null) cg = go.AddComponent<CanvasGroup>();
        return cg;
    }
}