using JetBrains.Annotations;
using NUnit.Framework;
using UnityEngine;

public class LiveSystemTests
{
    [Test]
    public void LoseLife_ReducesLivesByOne()
    {
        var lives = new LivesSystem(3);
        lives.LoseLife();
        Assert.AreEqual(2, lives.Lives);
    }
}
