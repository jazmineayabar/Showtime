using UnityEngine;

// Generates evenly spaced notes along the player's planned drill route.
public class NoteGenerator : MonoBehaviour
{
    public GameObject notePrefab;

    public DrillManager drillManager;
    public MusicNoteScorer musicScorer;

    public int numberOfNotes = 8;

    // Replace existing notes with a new set between two drill dots.
    public void GenerateNotes(Vector3 start, Vector3 end)
    {
        // Disable old notes immediately while waiting for their destruction.
        foreach (Transform child in transform)
        {
            child.gameObject.SetActive(false);
            Destroy(child.gameObject);
        }

        if (numberOfNotes <= 0 || notePrefab == null)
            return;

        // Keep positions on the original gameplay plane.
        start.z = 0;
        end.z = 0;

        for (int i = 0; i < numberOfNotes; i++)
        {
            // Place notes halfway through equal route segments,
            // avoiding hit times exactly at the round boundaries.
            float progress =
                (i + 0.5f) / numberOfNotes;

            Vector3 position = Vector3.Lerp(
                start,
                end,
                progress
            );

            GameObject newNote = Instantiate(
                notePrefab,
                position,
                Quaternion.identity,
                transform
            );

            // Assign timing and round references for scoring and expiration.
            MarchingNote note =
                newNote.GetComponent<MarchingNote>();

            note.expectedProgress = progress;
            note.drillManager = drillManager;
            note.musicScorer = musicScorer;
            note.roundIndex = drillManager.CurrentMove;
        }
    }
}