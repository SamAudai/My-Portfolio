using Domain.Interfaces;
using Infrastructure.Data;
using Infrastructure.Repository;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.UnitOfWork
{
    public class UnitOfWork<T>(PortfolioDbContext context) : IUnitOfWork<T> where T : class
    {
        private readonly PortfolioDbContext _context = context;
        private IGenericRepository<T>? _entity;

        public IGenericRepository<T> Entity => _entity ?? new GenericRepository<T>(_context);

        public void SaveChange() => _context.SaveChanges();
    }
}
