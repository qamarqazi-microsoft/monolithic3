
using GeneratedMonolith.Models;
using System.Collections.Generic;
namespace GeneratedMonolith.Services
{
    public interface IEntity3Service
    {
        Entity3? GetById(int id);
        IEnumerable<Entity3> GetAll();
        void Create(Entity3 entity);
        void Update(Entity3 entity);
        void Delete(int id);
    }
}
