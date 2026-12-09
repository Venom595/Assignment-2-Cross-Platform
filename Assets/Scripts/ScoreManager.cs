using UnityEngine;

public class ScoreManager
{
    public int Score { get; private set; }

    public void AddCoin()
    {
        Score++;
    }
}
