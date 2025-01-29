using System;
using UnityEngine;

public interface IStatsPanelController
{
    public void Init(IStatsView view);
}
public class StatsPanelController : IStatsPanelController
{
    private readonly IGameManager _gameManager;

    private IStatsView _statsView;
    public StatsPanelController(IGameManager gameManager)
    {
        _gameManager = gameManager;
    }

    public void Init(IStatsView view)
    {
        _statsView = view;
        TimeSpan timer = _gameManager.GameTimer.LeftoverTime;

        UpdateMoneyStatsText(_gameManager.CurrentMoney);
        UpdateTimeStatsText(timer.Minutes, timer.Seconds);

        _gameManager.OnMoneyChange += UpdateMoneyStatsText;
        _gameManager.GameTimer.OnTimeChanged += UpdateTimeStatsText;
    }

    private void UpdateMoneyStatsText(int currentMoney)
    {
        string moneyText = currentMoney.ToString() +"$/" + _gameManager.MoneyGoal + "$";
        _statsView.SetMoneyText(moneyText);
    }

    private void UpdateTimeStatsText(int minutes, int seconds)
    {
        string timeText = string.Format("{0:D2}:{1:D2}", minutes, seconds);
        _statsView.SetTimerText(timeText);
    }
}
