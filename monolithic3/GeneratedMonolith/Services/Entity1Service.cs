
using GeneratedMonolith.Models;
using GeneratedMonolith.Repositories;
using System.Collections.Generic;


namespace GeneratedMonolith.Services
{
    public class Entity1Service : IEntity1Service
    {
        private readonly IEntity1Repository _repo;
        public Entity1Service(IEntity1Repository repo)
        {
            _repo = repo;
        }

        public Entity1? GetById(int id) => _repo.GetById(id);

        public IEnumerable<Entity1> GetAll() => _repo.GetAll();

        public void Create(Entity1 entity) => _repo.Add(entity);

        public void Update(Entity1 entity) => _repo.Update(entity);

        public void Delete(int id) => _repo.Delete(id);
    }
}
