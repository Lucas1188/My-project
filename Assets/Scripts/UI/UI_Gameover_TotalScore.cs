using UnityEngine;

public class UI_Gameover_TotalScore : UITitleDynamic
{
    public static string key = "totalScoreGameover";
    private int totalScore;
    public void Start()
    {
        ScoringManager.Instance.GetScore(TimeScoring.key);
        WriteContent(totalScore.ToString());
    }
    // Update is called once per frame
}
