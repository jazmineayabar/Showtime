using System;
using UnityEngine;
using UnityEngine.InputSystem;

// Controls the countdown, shared drill timing, marcher movement, and audio.
public class DrillManager : MonoBehaviour
{
    public DrillMarcher[] marchers;

    public float bpm;
    public int countsPerMove;

    // CurrentMove uses indices 0–2; Progress runs from 0 to 1 per move.
    public int CurrentMove { get; private set; }
    public float Progress { get; private set; }
    public bool IsRunning { get; private set; }
    public bool MenuOpen { get; set; }

    // Scoring and UI scripts listen for these drill events.
    public event Action<int> MoveCompleted;
    public event Action DrillFinished;
    public event Action DrillReset;

    float elapsed;
    int completedMoves;

    public TMPro.TextMeshProUGUI countdownText;
    public GameObject countdownCircle;
    public float countdownDuration = 3f; // Unused: countdown timing uses BPM.

    bool isCountingDown;
    float countdownTimer;

    public AudioSource backgroundMusic;
    public AudioClip drillSong;

    public AudioSource metronome;
    public AudioClip metronomeClick;
    public int countdownBeats = 3;

    int beatsRemaining;
    float beatDuration;
    float metronomeTimer;

    // Initialize marchers and clear the drill state when the scene starts.
    void Start()
    {
        ResetDrill();
    }

    // Handle controls, advance timing, and update all marchers.
    void Update()
    {
        if (MenuOpen)
            return;

        Keyboard keyboard = Keyboard.current;

        if (keyboard != null && keyboard.rKey.wasPressedThisFrame)
        {
            ResetDrill();
            return;
        }

        if (keyboard != null &&
            keyboard.enterKey.wasPressedThisFrame &&
            !IsRunning)
        {
            BeginDrill();
        }

        // Run the count-in before enabling movement and starting music.
        if (isCountingDown)
        {
            countdownTimer -= Time.deltaTime;

            if (countdownTimer <= 0f)
            {
                countdownTimer += beatDuration;
                beatsRemaining--;

                if (beatsRemaining > 0)
                {
                    int displayedCount =
                        countdownBeats - beatsRemaining + 1;

                    if (countdownText != null)
                        countdownText.text = displayedCount.ToString();

                    if (metronome != null && metronomeClick != null)
                        metronome.PlayOneShot(metronomeClick);
                }
                else
                {
                    isCountingDown = false;

                    if (countdownText != null)
                        countdownText.text = "GO!";

                    // Briefly show GO, then hide the countdown display.
                    Invoke(nameof(HideCountdown), 0.3f);

                    IsRunning = true;
                    metronomeTimer = 0f;

                    if (metronome != null && metronomeClick != null)
                        metronome.PlayOneShot(metronomeClick);

                    if (backgroundMusic != null)
                    {
                        backgroundMusic.clip = drillSong;
                        backgroundMusic.Play();
                    }
                }
            }

            return;
        }

        if (!IsRunning)
            return;

        // Keep the metronome clicking at the configured tempo.
        beatDuration = 60f / bpm;
        metronomeTimer += Time.deltaTime;

        while (metronomeTimer >= beatDuration)
        {
            metronomeTimer -= beatDuration;

            if (metronome != null && metronomeClick != null)
            {
                metronome.PlayOneShot(metronomeClick);
            }
        }

        float moveDuration = countsPerMove * 60f / bpm;
        elapsed += Time.deltaTime;

        // Notify scorers of completed moves before advancing the move index.
        while (completedMoves < 3 &&
               elapsed >= (completedMoves + 1) * moveDuration)
        {
            MoveCompleted?.Invoke(completedMoves);
            completedMoves++;
        }

        bool finished = completedMoves == 3;

        CurrentMove = Mathf.Min(
            Mathf.FloorToInt(elapsed / moveDuration), 2
        );

        // Hold the final formation at full progress when the drill ends.
        Progress = finished
            ? 1f
            : (elapsed - CurrentMove * moveDuration) / moveDuration;

        foreach (DrillMarcher marcher in marchers)
        {
            marcher.ApplyMove(CurrentMove, Progress);
        }

        if (finished)
        {
            IsRunning = false;
            backgroundMusic.Stop();
            DrillFinished?.Invoke();
        }
    }

    // Restore starting positions, stop audio, and tell listeners to reset.
    void ResetDrill()
    {
        elapsed = 0;
        completedMoves = 0;
        CurrentMove = 0;
        Progress = 0;
        IsRunning = false;
        isCountingDown = false;
        countdownTimer = 0;
        beatsRemaining = 0;

        // Prevent a previous countdown from hiding a newly started one.
        CancelInvoke(nameof(HideCountdown));
        HideCountdown();

        foreach (DrillMarcher marcher in marchers)
        {
            marcher.PlaceAtStart();
        }

        if (backgroundMusic != null)
        {
            backgroundMusic.Stop();
        }

        DrillReset?.Invoke();
    }

    // Keep Inspector timing settings positive.
    void OnValidate()
    {
        bpm = Mathf.Max(1f, bpm);
        countsPerMove = Mathf.Max(1, countsPerMove);
    }

    // Start a fresh count-in unless the drill or a menu is already active.
    public void BeginDrill()
    {
        if (IsRunning || isCountingDown || MenuOpen)
            return;

        ResetDrill();

        if (countdownCircle != null)
            countdownCircle.SetActive(true);

        beatDuration = 60f / Mathf.Max(1f, bpm);
        countdownTimer = beatDuration;
        beatsRemaining = Mathf.Max(1, countdownBeats);
        isCountingDown = true;

        if (countdownText != null)
            countdownText.text = "1";

        if (metronome != null && metronomeClick != null)
            metronome.PlayOneShot(metronomeClick);
    }

    // Clear the countdown text and its background circle.
    void HideCountdown()
    {
        if (countdownText != null)
            countdownText.text = "";

        if (countdownCircle != null)
            countdownCircle.SetActive(false);
    }
}