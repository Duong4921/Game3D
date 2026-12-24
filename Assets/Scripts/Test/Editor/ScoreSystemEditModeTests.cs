using NUnit.Framework;
using UnityEngine;

public class ScoreSystemEditModeTests
{
    private ScoreSystem scoreSystem;
    private GameObject tempObject;

    [SetUp]
    public void SetUp()
    {
        tempObject = new GameObject("ScoreSystem");
        scoreSystem = tempObject.AddComponent<ScoreSystem>();
    }
    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(tempObject);
    }
    [Test]
    public void CalculateScore_Base100Multiplier2_Returns200()
    {
        Debug.Log("[EditMode] Bắt đầu test: CalculateScore với Base=10, Multiplier=2");
        int score = scoreSystem.CalculateScore(100,2);
        Debug.Log($"[EditMode] Kết quả tính toán: {score}. Đang kiểm tra với kết quả mong đợi là 200...");
        Assert.AreEqual(200, score, "Sai kết quả: 100 * 2 phải bằng 200");
        Debug.Log("[EditMode] Test thành công!");
    }

    [Test]
    public void CalculateScore_Base50Multiplier3_Returns150()
    {
        Debug.Log("[EditMode] Bắt đầu test: CalculateScore với Base=5, Multiplier=2.0");
        int score = scoreSystem.CalculateScore(50, 3);
        Debug.Log($"[EditMode] Kết quả tính toán: {score}. Đang kiểm tra với kết quả mong đợi là 150...");
        Assert.AreEqual(150, score, "Sai kết quả: 50 * 3 phải bằng 10");
        Debug.Log("[EditMode] Test thành công!");
    }

    [TestCase(100, 2, 200)]
    [TestCase(50, 3, 150)]
    public void CalculateScore_WithParameters(int baseScore, int multiplier, int expectedOutput)
    {
        Debug.Log($"[EditMode] TestCase: Base={baseScore}, Multi={multiplier}. Kết quả mong đợi={expectedOutput}");
        int score = scoreSystem.CalculateScore(baseScore, multiplier);
        Assert.AreEqual(expectedOutput, score);
        Debug.Log($"[EditMode] TestCase thành công với kết quả trả về là {score}!");
    }
}
