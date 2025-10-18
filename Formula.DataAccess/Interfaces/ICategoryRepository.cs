using project_001.IRepositories;
using project_001.Models;

namespace project_001.Interfaces
{
    public interface ICategoryRepository : IRepository<Category>
    {
        void Update(Category obj);
    }
}
