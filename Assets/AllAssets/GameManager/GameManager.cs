using System;
using UnityEngine;

public interface IGameManager
{
    public int MoneyGoal { get; }
    public event Action<int> OnMoneyChange;
    public int CurrentMoney { get; }
    public GameTimer GameTimer { get; }

    public void Init();
    public void ReduceMoney(int moneyChange);
    public void IncreaseMoney(int moneyChange);
}
public class GameManager : IGameManager
{
    public event Action<int> OnMoneyChange;
    public int MoneyGoal { get; private set; }
    public int CurrentMoney { get; private set; }
    public GameTimer GameTimer { get; private set; }
    private const int StartingMoneyGoal = 1500000;
    private const int _initialTimeInMinutes = 5;
    private readonly ISectionManager _sectionManager;

    public GameManager(ISectionManager sectionManager)
    {
        _sectionManager = sectionManager;
    }

    public void Init()
    {
        CurrentMoney = 1000000;
        MoneyGoal = StartingMoneyGoal;
        GameTimer = new GameTimer(_initialTimeInMinutes,0);
        SubscribeToEvents();
        GameTimer.StartTimer();
    }

    public void ReduceMoney(int moneyChange)
    {
        CurrentMoney -= moneyChange;
        OnMoneyChange?.Invoke(CurrentMoney);
    }

    public void IncreaseMoney(int moneyChange)
    {
        CurrentMoney += moneyChange;
        OnMoneyChange?.Invoke(CurrentMoney);
    }

    private void SubscribeToEvents()
    {
        GameTimer.OnTimerEnd += OnTimerEnd;
        OnMoneyChange += CheckMoneyChange;
    }
    
    private void OnTimerEnd()
    {
        _sectionManager.StopCurrentInvestments();
        if(CurrentMoney < MoneyGoal)
        {
            OnLose();
        }
    }

    private void CheckMoneyChange(int money)
    {
        if(money >= MoneyGoal)
        {
            OnWin();
        }
    }

    private void OnLose()
    {
        Debug.Log("You LOST the game");
    }

    private void OnWin()
    {
        Debug.Log("You WON the game");
    }
}

