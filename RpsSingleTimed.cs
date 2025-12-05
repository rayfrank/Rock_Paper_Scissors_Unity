using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class RpsSingleTimed : MonoBehaviour
{
    [Header("UI Refs")]
    public Image playerImage;
    public Image cpuImage;
    public TMP_Text resultText;
    public TMP_Text timerText;
    public TMP_Text playerScoreText;
    public TMP_Text cpuScoreText;
    public TMP_Text matchText;

    [Header("Buttons")]
    public Button rockButton;
    public Button paperButton;
    public Button scissorsButton;

    [Header("Sprites")]
    public Sprite rockSprite;
    public Sprite paperSprite;
    public Sprite scissorsSprite;
    public Sprite hiddenSprite;

    [Header("Timing")]
    public float beatSeconds = 0.7f;
    public float postRevealPause = 1.2f;

    // state
    bool acceptingInput = false;
    bool roundRunning = false;
    bool matchOver = false;
    Hand? queuedPlayerPick = null;
    int playerWins = 0, cpuWins = 0;
    const int targetWins = 2;

    void Awake()
    {
        // Hook buttons programmatically (no Inspector OnClick needed)
        if (rockButton) rockButton.onClick.AddListener(() => OnPick(0));
        if (paperButton) paperButton.onClick.AddListener(() => OnPick(1));
        if (scissorsButton) scissorsButton.onClick.AddListener(() => OnPick(2));
    }

    void Start()
    {
        UpdateScoreUI();
        StartRound();
    }

    void OnPick(int handIndex)
    {
        if (!acceptingInput || matchOver) return;
        queuedPlayerPick = (Hand)handIndex;
        // quick visual tap feedback
        resultText.text = "Locked!";
    }

    public void StartRound()
    {
        if (roundRunning || matchOver) return;
        StartCoroutine(RoundLoop());
    }

    IEnumerator RoundLoop()
    {
        roundRunning = true;
        queuedPlayerPick = null;
        acceptingInput = false;

        // reset
        playerImage.sprite = hiddenSprite;
        cpuImage.sprite = hiddenSprite;
        resultText.text = "";
        timerText.text = "Get Ready…";

        // ensure buttons are interactable
        SetButtonsInteractable(true);

        yield return new WaitForSeconds(beatSeconds);

        // chant (input allowed here)
        acceptingInput = true;
        yield return Chant("ROCK");
        yield return Chant("PAPER");
        yield return Chant("SCISSORS");

        acceptingInput = false;
        timerText.text = "SHOOT!";

        bool timedOut = !queuedPlayerPick.HasValue;
        Hand player = timedOut ? (Hand)0 : queuedPlayerPick.Value;
        Hand cpu = (Hand)Random.Range(0, 3);

        if (!timedOut) playerImage.sprite = SpriteOf(player);
        cpuImage.sprite = SpriteOf(cpu);

        if (timedOut) { resultText.text = "Timeout! You Lose this round."; cpuWins++; }
        else
        {
            int r = RpsRules.Result(player, cpu);
            if (r == 0) resultText.text = "Draw!";
            else if (r > 0) { resultText.text = "You Win this round!"; playerWins++; }
            else { resultText.text = "You Lose this round."; cpuWins++; }
        }
        UpdateScoreUI();

        // end of match?
        if (playerWins >= targetWins || cpuWins >= targetWins)
        {
            matchOver = true;
            timerText.text = "";
            matchText.text = playerWins > cpuWins ? "YOU WIN THE MATCH!" : "CPU WINS THE MATCH";
            SetButtonsInteractable(false);
            roundRunning = false;
            yield break;
        }

        yield return new WaitForSeconds(postRevealPause);
        timerText.text = "Next round…";
        yield return new WaitForSeconds(beatSeconds);

        roundRunning = false;
        StartRound();
    }

    IEnumerator Chant(string word)
    {
        timerText.text = word;
        yield return new WaitForSeconds(beatSeconds);
    }

    void SetButtonsInteractable(bool v)
    {
        if (rockButton) rockButton.interactable = v;
        if (paperButton) paperButton.interactable = v;
        if (scissorsButton) scissorsButton.interactable = v;
    }

    Sprite SpriteOf(Hand h) => h switch
    {
        Hand.Rock => rockSprite,
        Hand.Paper => paperSprite,
        _ => scissorsSprite
    };

    void UpdateScoreUI()
    {
        if (playerScoreText) playerScoreText.text = $"You: {playerWins}";
        if (cpuScoreText) cpuScoreText.text = $"CPU: {cpuWins}";
    }

    public void ResetMatch()
    {
        StopAllCoroutines();
        playerWins = cpuWins = 0;
        matchOver = false;
        roundRunning = false;
        resultText.text = "";
        matchText.text = "";
        UpdateScoreUI();

        playerImage.sprite = hiddenSprite;
        cpuImage.sprite = hiddenSprite;
        timerText.text = "Get Ready…";

        SetButtonsInteractable(true);
        StartRound();
    }
}