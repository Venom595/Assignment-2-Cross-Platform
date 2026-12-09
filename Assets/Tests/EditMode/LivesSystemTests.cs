using NUnit.Framework;
using UnityEngine;

public class LivesSystemTests
{

    [Test]
    public void LoseLife_ReducesLivesByOne()
    {
        var lives = new LivesSystem(3);
        lives.LoseLife();
        Assert.AreEqual(2, lives.Lives);
    }

    [Test]
    public void LoseLife_NeverGoesBelowZero()
    {
        var lives = new LivesSystem(1);
        lives.LoseLife();
        lives.LoseLife();
        Assert.AreEqual(0, lives.Lives);
    }
}
