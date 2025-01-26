using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "DealProvider", menuName = "Scriptable Objects/DealProvider")]
public class DealProvider : ScriptableObject
{
    [SerializeField]
    private List<Deal> _deals;

    public List<Deal> GetAllDeals()
    {
        List<Deal> deals = new List<Deal>();

        foreach (Deal deal in _deals)
        {
            deals.Add(new Deal(deal));
        }

        return deals;
    }
}
