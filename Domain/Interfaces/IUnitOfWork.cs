namespace Domain.Interfaces
{
    public interface IUnitOfWork<T> where T : class
    {
        IGenericRepository<T> Entity { get; }  //يجب تحديد المستودع الذي ستتعامل معه وحدة العمل
        void SaveChange();
    }
}
