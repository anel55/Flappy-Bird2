using UnityEngine;


public class ScoreTrigger : MonoBehaviour
{
    public int scoreToAdd = 1;
    bool scored;

    void OnTriggerEnter(Collider other)
    {
        if (scored || !other.CompareTag("Player")) return;
        scored = true;

        if (ScoreManager.Instance != null)
            ScoreManager.Instance.AddScore(scoreToAdd);

        var pipe = GetComponentInParent<Pipe3D>();
        if (pipe != null) pipe.FadeOut();

        Destroy(gameObject);
    }
}
