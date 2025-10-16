
using GeneratedMonolith.Models;
using System.Collections.Generic;
namespace GeneratedMonolith.Services
{
    public interface IEntity1Service
    {
        Entity1? GetById(int id);
        IEnumerable<Entity1> GetAll();
        void Create(Entity1 entity);
        void Update(Entity1 entity);
        void Delete(int id);
    }
}
