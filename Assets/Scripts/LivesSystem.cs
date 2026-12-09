using UnityEngine;

public class LivesSystem
{
    public int Lives { get; private set; }

    public LivesSystem(int startingLives)
    {
        Lives = startingLives;
    }

    public void LoseLife()
    {
        if (Lives > 0)
        {
            Lives--;
        }
        
    }
}
