using Formula.DataAccess.Interfaces;
using project_001.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Formula.DataAccess.UnitOfWork
{
    public interface IUnitOfWork
    {
        ICategoryRepository Category { get; set; }
        IProductRepository Product { get; set; }
        void Save();
    }
}
