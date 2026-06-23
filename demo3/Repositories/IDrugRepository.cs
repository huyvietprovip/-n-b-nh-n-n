using demo3.Models;

namespace demo3.Repositories
{
    public interface IDrugRepository
    {
        IEnumerable<Drug> GetAll();
        Drug? GetById(int id);
        void Add(Drug drug);
        void Update(Drug drug);
        void Delete(int id);
        void Save();
    }
}