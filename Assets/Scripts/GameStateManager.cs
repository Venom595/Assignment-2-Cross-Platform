using UnityEngine;

public class GameStateManager
{
    private readonly int totalCoins;
    private int coinsCollected;

    public bool IsWon {  get; private set; }

    public GameStateManager(int totalCoins)
    {
        this.totalCoins = totalCoins;
    }

    public void CoinCollected()
    {
        coinsCollected++;

        if (coinsCollected >= totalCoins)
        {
            IsWon = true;
        }
    }

}
