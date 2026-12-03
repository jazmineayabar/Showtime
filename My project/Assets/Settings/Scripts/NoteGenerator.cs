using UnityEngine;

public class NoteGenerator : MonoBehaviour
{
    public GameObject notePrefab;

    public DrillManager drillManager;
    public MusicNoteScorer musicScorer;

    public int numberOfNotes = 8;

    public void GenerateNotes(Vector3 start, Vector3 end)
    {
        foreach (Transform child in transform)
        {
            child.gameObject.SetActive(false);
            Destroy(child.gameObject);
        }

        if (numberOfNotes <= 0 || notePrefab == null)
            return;

        start.z = 0;
        end.z = 0;

        for (int i = 0; i < numberOfNotes; i++)
        {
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

            MarchingNote note =
                newNote.GetComponent<MarchingNote>();

            note.expectedProgress = progress;
            note.drillManager = drillManager;
            note.musicScorer = musicScorer;
            note.roundIndex = drillManager.CurrentMove;
        }
    }
}