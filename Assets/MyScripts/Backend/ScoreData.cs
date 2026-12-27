using UnityEngine;

namespace MyScripts.Backend
{
    [System.Serializable]
    public class ScoreData
    {
        [SerializeField] private int score;
        [SerializeField] private int wavesCompleted;

        public ScoreData(int score, int wavesCompleted)
        {
            this.score = score;
            this.wavesCompleted = wavesCompleted;
        }
    }
}
