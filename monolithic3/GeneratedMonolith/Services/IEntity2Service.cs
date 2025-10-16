
using GeneratedMonolith.Models;
using System.Collections.Generic;
namespace GeneratedMonolith.Services
{
    public interface IEntity2Service
    {
        Entity2? GetById(int id);
        IEnumerable<Entity2> GetAll();
        void Create(Entity2 entity);
        void Update(Entity2 entity);
        void Delete(int id);
    }
}
