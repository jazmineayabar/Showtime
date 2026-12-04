using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class DrillManager : MonoBehaviour
{
    public DrillMarcher[] marchers;

    public float bpm;
    public int countsPerMove;

    public int CurrentMove { get; private set; }
    public float Progress { get; private set; }
    public bool IsRunning { get; private set; }
    public bool MenuOpen { get; set; }

    public event Action<int> MoveCompleted;
    public event Action DrillFinished;
    public event Action DrillReset;
    
    float elapsed;
    int completedMoves;

    public TMPro.TextMeshProUGUI countdownText;
    public GameObject countdownCircle;
    public float countdownDuration = 3f;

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

    void Start()
    {
        ResetDrill();
    }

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

                    // Clear GO shortly after marching starts.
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

        // Announce each move that has just ended.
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

        CancelInvoke(nameof(HideCountdown));

        HideCountdown();

        foreach (DrillMarcher marcher in marchers)
        {
            marcher.PlaceAtStart();
        }
        
        if (backgroundMusic != null){
        backgroundMusic.Stop();
        }
        

        DrillReset?.Invoke();
        
    }

    void OnValidate()
    {
        bpm = Mathf.Max(1f, bpm);
        countsPerMove = Mathf.Max(1, countsPerMove);
    }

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

    void HideCountdown()
    {
        if (countdownText != null)
            countdownText.text = "";

        if (countdownCircle != null)
            countdownCircle.SetActive(false);
    }
}