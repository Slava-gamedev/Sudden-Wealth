using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using UnityEngine;

public class GameTimer
{
    public Action<int, int> OnTimeChanged;
    public Action OnTimerEnd;
    public TimeSpan LeftoverTime { get; private set; }
    private const int _updateMilisecondsInterval = 1000;
    private CancellationTokenSource _tokenSource;
    private DateTime _startTime;

    public GameTimer(int seconds)
    {
        LeftoverTime = new TimeSpan(0, 0, seconds);
        _startTime = DateTime.Now;
    }

    public GameTimer(int minutes, int seconds)
    {
        LeftoverTime = new TimeSpan(0, minutes, seconds);
        _startTime = DateTime.Now;
    }

    public void StartTimer()
    {
        _tokenSource = new CancellationTokenSource();
        RunTimer(_tokenSource.Token).Forget();
    }

    public void StopTimer()
    {
        _tokenSource?.Cancel();
        _tokenSource?.Dispose();
        _tokenSource = null;
    }

    private async UniTaskVoid RunTimer(CancellationToken token)
    {
        try
        {
            while (true)
            {
                token.ThrowIfCancellationRequested();
                HandleTimerTime();

                await UniTask.Delay(_updateMilisecondsInterval, cancellationToken: token);
            }
        }
        catch (OperationCanceledException)
        {
            Debug.Log("Stopped timer");
        }
    }

    private void HandleTimerTime()
    {
        TimeSpan elapsed = DateTime.Now - _startTime;
        LeftoverTime = LeftoverTime - elapsed;
        _startTime = DateTime.Now;

        OnTimeChanged?.Invoke(LeftoverTime.Minutes, LeftoverTime.Seconds);

        if (LeftoverTime.TotalSeconds <= 0)
        {
            StopTimer();
            OnTimerEnd?.Invoke();
        }
    }
}
