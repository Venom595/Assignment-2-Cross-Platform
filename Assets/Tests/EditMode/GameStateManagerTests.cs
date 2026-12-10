using NUnit.Framework;

public class GameStateManagerTests
{
    [Test]
    public void CollectingAllCoina_SetsGameToWon()
    {
        var state = new GameStateManager (2);
        state.CoinCollected();
        state.CoinCollected();
        Assert.IsTrue(state.IsWon);
    }
}
