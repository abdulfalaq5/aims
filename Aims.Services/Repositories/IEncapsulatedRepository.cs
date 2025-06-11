namespace Aims.Application.Repositories
{
    interface IEncapsulatedRepository<TEntity> where TEntity : class
    {
        public int Create(TEntity model);
        public int Edit(TEntity model);
        public int Remove(int id);

        

    }
}