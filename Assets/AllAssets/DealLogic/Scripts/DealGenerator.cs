using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;


public interface IDealGenerator
{
    public event Action<Deal> OnDealGenerated;
    public void Init();
    public void StartGeneratingDeals();
    public void StopGeneratingDeals();
}

public class DealGenerator : IDealGenerator
{
    public event Action<Deal> OnDealGenerated;
    private readonly DealProvider _dealProvider;
    private const int _interval = 20000;
    private List<Deal> _AllDeals;
    private CancellationTokenSource _tokenSource;

    public DealGenerator(DealProvider dealProvider)
    {
        _dealProvider = dealProvider;
    }

    public void Init()
    {
        _AllDeals = _dealProvider.GetAllDeals();
    }

    public void StartGeneratingDeals()
    {
        _tokenSource = new CancellationTokenSource();
        KeepGeneratingDeals(_tokenSource.Token).Forget();
    }

    public void StopGeneratingDeals()
    {
        _tokenSource?.Cancel();
        _tokenSource?.Dispose();
        _tokenSource = null;
    }

    private async UniTaskVoid KeepGeneratingDeals(CancellationToken token)
    {
        try
        {
            while (true)
            {
                token.ThrowIfCancellationRequested();

                HandleDealGeneration();

                await UniTask.Delay(_interval, cancellationToken: token);
            }
        }
        catch (OperationCanceledException)
        {
            Debug.Log("Stopped generating deals");
        }
    }

    private void HandleDealGeneration()
    {
        if (GenerateDeal(out Deal deal))
        {
            Debug.Log("Generated a deal");
            OnDealGenerated?.Invoke(deal);
        }
        else
        {
            Debug.Log("No deals left to generate");
            StopGeneratingDeals();
        }
    }


    private bool GenerateDeal(out Deal deal)
    {
        if (_AllDeals.Count > 0)
        {
            deal = _AllDeals[0];
            _AllDeals.RemoveAt(0);
            return true;
        }
        else
        {
            deal = null;
            return false;
        }
    }
}
