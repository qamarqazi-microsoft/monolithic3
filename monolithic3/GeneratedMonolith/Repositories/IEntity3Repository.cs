
using GeneratedMonolith.Models;
using System.Collections.Generic;
namespace GeneratedMonolith.Repositories
{
    public interface IEntity3Repository
    {
        Entity3? GetById(int id);
        IEnumerable<Entity3> GetAll();
        void Add(Entity3 entity);
        void Update(Entity3 entity);
        void Delete(int id);
    }
}
