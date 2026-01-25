using AutoMapper;
using HCML.Data.Models;
using HCML.Structure.ViewModels;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Aims.DataPersistence;
using HCML.Data.Repositories;

namespace Aims.Application.Repositories
{
    //public interface IGenericRepository<TEntity> where TEntity : class
    //{
    //    string ConnectionString { get; }

    //    void Delete(object id);
    //    void Delete(TEntity entityToDelete);
    //    IEnumerable<TEntity> Get(Expression<Func<TEntity, bool>> filter = null, Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy = null, string includeProperties = "");
    //    TEntity GetById(object id);
    //    Task<TEntity> GetByIdAsync(int? id);
    //    void Insert(TEntity entity);
    //    void Insert(TEntity[] entity);
    //    void Update(TEntity entityToUpdate);
    //}

    public class GenericRepository<TEntity> : IRawSqlRepository where TEntity : class
    {
        internal DbSet<TEntity> dbSet;
        internal AimsDb Context;
        internal IMapper? Mapper;

        public string ConnectionString { get; private set; }


        // public GenericRepository(IDbContextFactory dbcontext, IMapper mapper)
        // {
        //     this.Context = dbcontext;
        //     dbSet = Context.Set<TEntity>();
        //     this.Mapper=mapper;
        // }

        public GenericRepository(AimsDb dbcontext, IMapper mapper)
        {
            this.Context = dbcontext;
            dbSet = Context.Set<TEntity>();
            this.Mapper = mapper;
            ConnectionString = Context.Database.GetDbConnection().ConnectionString;
        }

        public GenericRepository(AimsDb dbcontext)
        {
            this.Context = dbcontext;
            dbSet = Context.Set<TEntity>();
        }

        public virtual IEnumerable<TEntity> Get(
           Expression<Func<TEntity, bool>>? filter = null,
           Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy = null,
           string includeProperties = "")
        {
            IQueryable<TEntity> query = dbSet;

            if (filter != null)
            {
                query = query.Where(filter);
            }

            foreach (var includeProperty in includeProperties.Split
                (new[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
            {
                query = query.Include(includeProperty);
            }

            if (orderBy != null)
            {
                return orderBy(query).ToList();
            }
            else
            {
                return query.ToList();
            }
        }

        public virtual TEntity GetById(object id)
        {
            return dbSet.Find(id);
        }

        public virtual Task<TEntity> GetByIdAsync(int? id)
        {
            return dbSet.FindAsync(id).AsTask();
        }

        public virtual void Insert(TEntity entity)
        {
            dbSet.Add(entity);
        }
        public virtual void Insert(TEntity[] entity)
        {
            dbSet.AddRange(entity);
        }

        public virtual void Delete(object id)
        {
            TEntity entityToDelete = dbSet.Find(id);
            Delete(entityToDelete);
        }

        public virtual void Delete(TEntity entityToDelete)
        {
            if (Context.Entry(entityToDelete).State == EntityState.Detached)
            {
                dbSet.Attach(entityToDelete);
            }
            dbSet.Remove(entityToDelete);
        }

        public virtual void Update(TEntity entityToUpdate)
        {
            dbSet.Attach(entityToUpdate);
            Context.Entry(entityToUpdate).State = EntityState.Modified;
        }


    }

}