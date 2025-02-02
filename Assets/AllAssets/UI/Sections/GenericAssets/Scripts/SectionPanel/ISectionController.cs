public interface ISectionController<TModel> where TModel : BaseSectionModel
{
    public void Init(ISectionView view, TModel model);
}
