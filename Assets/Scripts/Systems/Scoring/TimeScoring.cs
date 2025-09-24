using System;
using UnityEngine;
/// <summary>
/// Sorry not sorry about the delta score
/// </summary>
public class TimeScoring : MonoBehaviour, IScoreProducer
{
    public static readonly string key = "TimeScore";
    public double LevelTime = 400.0;
    private int secondsSent = 0; 
    private float RoundStartTime = 0; 
    public int PointsPerSecond = 1;
    public int GameOver()
    {
        this.enabled = false;
        return PointsPerSecond * (int)GameManager.Instance.GetRoundTime().TotalSeconds;
    }
    private ScoringManager _scoringManager;
    private ScoringManager.PushUpdateScore _pushUpdateScoredelegate;
    public string RegisterProducer(ScoringManager scoringManager, ScoringManager.PushUpdateScore pushUpdateScore_delegate)
    {
        _scoringManager = scoringManager;
        _pushUpdateScoredelegate = pushUpdateScore_delegate;
        return key;
    }

    public bool ShouldPollEveryFrame()
    {
        return false;
    }
    public void Update()
    {
        var time = (int)(LevelTime - Time.time + RoundStartTime);
        if (time < secondsSent)
        {
            //Debug.Log($"new {time}, old: {secondsSent}");
            _pushUpdateScoredelegate(TimeScoring.key, time - secondsSent);
            secondsSent = time;
        }
        if (time <= 0)
        {
            GameManager.Instance.InvokeGameOver(this, "Timed Out");
        }
    }

    public int UpdateScore()
    {
        return 0;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        ScoringManager.Instance.RegisterProducer(this);
        _pushUpdateScoredelegate(TimeScoring.key, (int)LevelTime);
        secondsSent = (int)LevelTime;
        GameManager.Instance.OnGameOver -= () => _pushUpdateScoredelegate(key, GameOver());
        GameManager.Instance.OnGameOver += () => _pushUpdateScoredelegate(key, GameOver());
        GameManager.Instance.OnGameStart -= () => { RoundStartTime = Time.time; Debug.Log("GameStart Time"); };
        GameManager.Instance.OnGameStart += () => { RoundStartTime = Time.time; Debug.Log("GameStart Time"); };
    }
}
