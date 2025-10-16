
using GeneratedMonolith.Models;
using System.Collections.Generic;
namespace GeneratedMonolith.Repositories
{
    public interface IEntity2Repository
    {
        Entity2? GetById(int id);
        IEnumerable<Entity2> GetAll();
        void Add(Entity2 entity);
        void Update(Entity2 entity);
        void Delete(int id);
    }
}
