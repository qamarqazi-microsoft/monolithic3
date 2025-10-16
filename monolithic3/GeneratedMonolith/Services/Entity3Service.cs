
using GeneratedMonolith.Models;
using GeneratedMonolith.Repositories;
using System.Collections.Generic;


namespace GeneratedMonolith.Services
{
    public class Entity3Service : IEntity3Service
    {
        private readonly IEntity3Repository _repo;
        public Entity3Service(IEntity3Repository repo)
        {
            _repo = repo;
        }

        public Entity3? GetById(int id) => _repo.GetById(id);

        public IEnumerable<Entity3> GetAll() => _repo.GetAll();

        public void Create(Entity3 entity) => _repo.Add(entity);

        public void Update(Entity3 entity) => _repo.Update(entity);

        public void Delete(int id) => _repo.Delete(id);
    }
}
