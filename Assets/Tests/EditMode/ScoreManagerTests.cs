using NUnit.Framework;

public class ScoreManagerTests
{
    [Test]
    public void AddCoin_IncreasesScoreByOne()
    {
        var score = new ScoreManager();
        score.AddCoin();
        Assert.AreEqual(1, score.Score);
    }
}