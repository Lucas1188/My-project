using UnityEngine;

public class UI_TimeTitle : UITitleDynamic, IScoreConsumer
{
    private int value_score;
    void Update()
    {
        var c_score = ScoringManager.Instance.GetScore(TimeScoring.key);
        ScoreChanged(0, c_score.CurrentScore);
    }
    void Awake()
    {
        ScoringManager.Instance.RegisterConsumer(this);// Register on start
        GameManager.Instance.OnGameOver += ()=>{this.enabled = false; };
        GameManager.Instance.OnGameRestart += ()=>{this.enabled = true; };
        WriteContent("\n" + string.Format("{0:000000}", value_score));
    }
    public string OnRegisterConsumer()
    {
        return TimeScoring.key;
    }

    public int OnScoreManagerRegistration(ScoringManager scoreManager, bool success)
    {
        return 0;
    }

    public void ScoreChanged(int delta_score, int total_score)
    {
        value_score =total_score;
        WriteContent("\n" + value_score.ToString());
    }
}
