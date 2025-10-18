using Formula.DataAccess.Interfaces;
using Formula.DataAccess.Repositories;
using project_001.Data;
using project_001.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Formula.DataAccess.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _db;
        public ICategoryRepository Category { get; set; }
        public IProductRepository Product { get; set; }

        public UnitOfWork(ApplicationDbContext db,ICategoryRepository categoryRepository,IProductRepository productRepository)
        {
            _db = db;
            Category = categoryRepository;
            Product = productRepository;
        }

        public void Save()
        {
            _db.SaveChanges();
        }
    }
}
