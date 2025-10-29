using System;
using System.Collections.Generic;
using GymMangementDAL.Data.Contexts;
using GymMangementDAL.Entities;
using GymMangementDAL.Repositories.Interfaces;

namespace GymMangementDAL.Repositories.Classes
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly Dictionary<Type, object> repositories = new();
        private readonly GymDbContext dbContext;

        public UnitOfWork(GymDbContext dbContext, ISessionRepository sessionRepository)
        {
            this.dbContext = dbContext;
            this.SessionRepository = sessionRepository;
        }

        public ISessionRepository SessionRepository { get; }

        public IGenericRepository<TEntity> GenericRepository<TEntity>() where TEntity : BaseEntity, new()
        {
               var entityType = typeof(TEntity);
            if (repositories.TryGetValue(entityType, out var repo))
                return (IGenericRepository<TEntity>)repo;

            var newRepo = new GenericRepository<TEntity>(dbContext);
            repositories[entityType] = newRepo;
            return newRepo;
        }
        public int SaveChanges()
        {
            return dbContext.SaveChanges();
        }
    }
}
