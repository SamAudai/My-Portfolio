using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repository
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        private readonly PortfolioDbContext _context;
        private readonly DbSet<T> _dbSet;

        public GenericRepository(PortfolioDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }

        
        public IReadOnlyList<T> GetAll() => _dbSet.ToList();

        public T GetById(object id) => _dbSet.Find(id) ?? throw new NotImplementedException("Not Found Element!");

        public void Insert(T entity) => _dbSet.Add(entity);

        public void Update(T entity) => _dbSet.Update(entity);

        public void Delete(object id) => _dbSet.Remove(GetById(id));
    }
}
