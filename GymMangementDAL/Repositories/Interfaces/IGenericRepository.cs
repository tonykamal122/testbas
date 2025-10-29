using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GymMangementDAL.Entities;

namespace GymMangementDAL.Repositories.Interfaces
{
    public interface IGenericRepository<TEntity> where TEntity : BaseEntity, new()
    {
        //GETALL
        IEnumerable<TEntity> GetAll(Func<TEntity, bool>? condition = null);
        //GetById
        TEntity? GetById(int Id);
        //Add
        void Add(TEntity TEntity);
        //update
        void Update(TEntity TEntity);
        //delete
        void Delete(int Id);
        public void Delete(TEntity entity);
    }
}