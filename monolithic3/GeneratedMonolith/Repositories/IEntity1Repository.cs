
using GeneratedMonolith.Models;
using System.Collections.Generic;
namespace GeneratedMonolith.Repositories
{
    public interface IEntity1Repository
    {
        Entity1? GetById(int id);
        IEnumerable<Entity1> GetAll();
        void Add(Entity1 entity);
        void Update(Entity1 entity);
        void Delete(int id);
    }
}
