
using GeneratedMonolith.Models;
using GeneratedMonolith.Repositories;
using System.Collections.Generic;


namespace GeneratedMonolith.Services
{
    public class Entity2Service : IEntity2Service
    {
        private readonly IEntity2Repository _repo;
        public Entity2Service(IEntity2Repository repo)
        {
            _repo = repo;
        }

        public Entity2? GetById(int id) => _repo.GetById(id);

        public IEnumerable<Entity2> GetAll() => _repo.GetAll();

        public void Create(Entity2 entity) => _repo.Add(entity);

        public void Update(Entity2 entity) => _repo.Update(entity);

        public void Delete(int id) => _repo.Delete(id);
    }
}
