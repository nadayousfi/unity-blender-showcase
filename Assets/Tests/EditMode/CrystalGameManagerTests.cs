#if UNITY_EDITOR
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

/// <summary>Verifies score initialization and collection event handling.</summary>
public sealed class CrystalGameManagerTests
{
    private GameObject managerObject;
    private CrystalGameManager gameManager;

    [SetUp]
    public void SetUp()
    {
        managerObject = new GameObject("Test Game Manager");
        gameManager = managerObject.AddComponent<CrystalGameManager>();
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(managerObject);
    }

    [Test]
    public void ScoreStartsAtZero()
    {
        Assert.That(gameManager.Score, Is.Zero);
    }

    [Test]
    public void CollectingCrystalIncrementsScoreAndRaisesScoreChanged()
    {
        int observedScore = -1;
        gameManager.ScoreChanged += score => observedScore = score;

        GameObject crystalObject = new GameObject("Test Crystal");
        CrystalCollectible crystal = crystalObject.AddComponent<CrystalCollectible>();

        MethodInfo handler = typeof(CrystalGameManager).GetMethod(
            "HandleCrystalCollected",
            BindingFlags.Instance | BindingFlags.NonPublic);

        Assert.That(handler, Is.Not.Null);
        handler.Invoke(gameManager, new object[] { crystal });

        Assert.That(gameManager.Score, Is.EqualTo(1));
        Assert.That(observedScore, Is.EqualTo(1));

        Object.DestroyImmediate(crystalObject);
    }
}
#endif
