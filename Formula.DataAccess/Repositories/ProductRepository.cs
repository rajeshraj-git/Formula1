using Formula.DataAccess.Interfaces;
using Formula.Models.Models;
using project_001.Data;
using project_001.Interfaces;
using project_001.IRepositories;
using project_001.Models;
using project_001.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Formula.DataAccess.Repositories
{
    public class ProductRepository : Repository<Product>, IProductRepository
    {
        private ApplicationDbContext _db;
        public ProductRepository(ApplicationDbContext db) : base(db) 
        {
            _db = db;
        }

        public void Save()
        {
            _db.SaveChanges();
        }

        public void Update(Product product)
        {
             _db.Products.Update(product);
        }
    }
}
