
using GeneratedMonolith.Models;
using System.Collections.Generic;
namespace GeneratedMonolith.Repositories
{
    public class Entity1Repository : IEntity1Repository
    {
        private readonly List<Entity1> _store = new();

        public Entity1? GetById(int id) => _store.Find(e => e.Id == id);

        public IEnumerable<Entity1> GetAll() => _store;

        public void Add(Entity1 entity) => _store.Add(entity);

        public void Update(Entity1 entity)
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
