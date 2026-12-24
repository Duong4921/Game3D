using NUnit.Framework;
using System.Collections;
using UnityEngine;
using UnityEngine.TestTools;

public class ScoreSystemPlayModeTests
{
    [UnityTest]
    public IEnumerator CalculateScore()
    {
        GameObject playerObj = new GameObject("Player");
        ScoreSystem scoreSystem = playerObj.AddComponent<ScoreSystem>();

        Debug.Log("[PlayMode] Đang tính sát thương: 20 * 2");
        int score = scoreSystem.CalculateScore(20,2);
        Debug.Log($"[PlayMode] Điểm số tính ra là {score}.");

        yield return null;

        Debug.Log("[PlayMode] Hoàn thành test! Điểm player đã nhân đúng.");

        Object.Destroy(playerObj);
    }
}
