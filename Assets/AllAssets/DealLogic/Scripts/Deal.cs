using System;

[Serializable]
public class DealTextInfo
{
    public string DealTitle;
    public string ShortDescription;
    public string LongDescription;
    public string DealAuthor;
    public string Response;
}

[Serializable]
public class DealFinancialInfo
{
    public int DownPayment;
    public int SecondsToPayment;
    public int ProfitPercentage;
}

[Serializable]
public class Deal
{
    public bool WasRead { get; set; }
    public bool CollectedRevenue { get; set; }

    public DealTextInfo TextInfo;
    public DealFinancialInfo FinancialInfo;
    public bool IsScam;
    

    public Deal()
    {
        
    }

    public Deal(Deal deal)
    {
        this.FinancialInfo = new();
        this.FinancialInfo.DownPayment = deal.FinancialInfo.DownPayment;
        this.FinancialInfo.ProfitPercentage = deal.FinancialInfo.ProfitPercentage;
        this.FinancialInfo.SecondsToPayment = deal.FinancialInfo.SecondsToPayment;

        this.TextInfo = new();
        this.TextInfo.DealTitle = deal.TextInfo.DealTitle;
        this.TextInfo.ShortDescription = deal.TextInfo.ShortDescription;
        this.TextInfo.DealAuthor = deal.TextInfo.DealAuthor;    
        this.TextInfo.LongDescription = deal.TextInfo.LongDescription;
        this.TextInfo.Response = deal.TextInfo.Response;
        this.WasRead = deal.WasRead;
        this.IsScam = deal.IsScam;
        this.CollectedRevenue = deal.CollectedRevenue;
    }
}