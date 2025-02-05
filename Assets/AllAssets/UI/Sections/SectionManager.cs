using UnityEngine;

public interface ISectionManager
{
    public void Init(Transform parent);
    public void TransferDealToInvestments(Deal deal);
    public void StopCurrentInvestments();
}

public class SectionManager : ISectionManager
{
    private readonly ISectionPanelFactory _sectionFactory;

    private IEmailSectionController _emailSectionController;
    private IInvestmentsSectionController _investmentsSectionController;

    public SectionManager(ISectionPanelFactory sectionFactory)
    {
        _sectionFactory = sectionFactory;
    }

    public void Init(Transform parent)
    {
        _emailSectionController = _sectionFactory.CreateEmailSection(parent);
        _investmentsSectionController = _sectionFactory.CreateInvestmentsSection(parent);
    }

    public void TransferDealToInvestments(Deal deal)
    {
        _investmentsSectionController.TransferDeal(deal);
    }

    public void StopCurrentInvestments()
    {
        _investmentsSectionController.StopTimers();
    }
}
