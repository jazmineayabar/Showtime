using System.Collections;
using System.Collections.Generic;
using UnityEngine; 

public class MarchingNote : MonoBehaviour
{
    public AudioClip[] sounds;

    public float expectedProgress;

    public DrillManager drillManager;
    public MusicNoteScorer musicScorer;
    public int roundIndex;

    public bool IsMissed { get; private set; }
    bool wasPlayed;

    AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (IsMissed || wasPlayed ||
            drillManager == null || musicScorer == null)
            return;

        // This note belongs to a round that already ended.
        if (drillManager.CurrentMove > roundIndex)
        {
            MarkMissed();
            return;
        }

        if (!drillManager.IsRunning ||
            drillManager.CurrentMove != roundIndex)
            return;

        float moveDuration =
            drillManager.countsPerMove * 60f / drillManager.bpm;

        float secondsLate =
            (drillManager.Progress - expectedProgress)
            * moveDuration;

        if (secondsLate > musicScorer.timingWindow)
            MarkMissed();
    }

    void MarkMissed()
    {
        IsMissed = true;

        SpriteRenderer sprite = GetComponent<SpriteRenderer>();

        if (sprite != null)
            sprite.color = new Color32(255, 80, 80, 255);

        Collider2D trigger = GetComponent<Collider2D>();

        if (trigger != null)
            trigger.enabled = false;
    }

    public void PlayNote()
    {
        if (IsMissed || wasPlayed)
            return;

        wasPlayed = true;

        if (sounds.Length > 0 && audioSource != null)
        {
            AudioClip sound = sounds[Random.Range(0, sounds.Length)];

            if (sound != null)
            {
                GetComponent<SpriteRenderer>().enabled = false;
                GetComponent<Collider2D>().enabled = false;

                audioSource.PlayOneShot(sound);
                Destroy(gameObject, 1.5f);
                return;
            }
        }

        Destroy(gameObject);
    }
}
