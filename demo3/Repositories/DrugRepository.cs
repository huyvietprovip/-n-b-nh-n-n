using demo3.Models;

namespace demo3.Repositories
{
    public class DrugRepository : IDrugRepository
    {
        private readonly ApplicationDbContext _db;

        public DrugRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public IEnumerable<Drug> GetAll() => _db.Drugs.ToList();

        public Drug? GetById(int id) => _db.Drugs.Find(id);

        public void Add(Drug drug) => _db.Drugs.Add(drug);

        public void Update(Drug drug) => _db.Drugs.Update(drug);

        public void Delete(int id)
        {
            var drug = _db.Drugs.Find(id);
            if (drug != null)
            {
                _db.Drugs.Remove(drug);
            }
        }

        public void Save() => _db.SaveChanges();
    }
}