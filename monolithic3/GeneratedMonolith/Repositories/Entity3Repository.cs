
using GeneratedMonolith.Models;
using System.Collections.Generic;
namespace GeneratedMonolith.Repositories
{
    public class Entity3Repository : IEntity3Repository
    {
        private readonly List<Entity3> _store = new();

        public Entity3? GetById(int id) => _store.Find(e => e.Id == id);

        public IEnumerable<Entity3> GetAll() => _store;

        public void Add(Entity3 entity) => _store.Add(entity);

        public void Update(Entity3 entity)
        {
            var existing = GetById(entity.Id);
            if (existing != null)
            {
                existing.Name = entity.Name;
            }
        }

        public void Delete(int id)
        {
            var existing = GetById(id);
            if (existing != null)
                _store.Remove(existing);
        }
    }
}
