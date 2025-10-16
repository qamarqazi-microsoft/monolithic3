
using GeneratedMonolith.Models;
using System.Collections.Generic;
namespace GeneratedMonolith.Repositories
{
    public class Entity2Repository : IEntity2Repository
    {
        private readonly List<Entity2> _store = new();

        public Entity2? GetById(int id) => _store.Find(e => e.Id == id);

        public IEnumerable<Entity2> GetAll() => _store;

        public void Add(Entity2 entity) => _store.Add(entity);

        public void Update(Entity2 entity)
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
