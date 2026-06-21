using Microsoft.EntityFrameworkCore;
using Axiom.DataAccessLayer.Abstract;
using Axiom.DataAccessLayer.Concreate;
using Axiom.DataAccessLayer.RepositoryDesignPattern;
using Axiom.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Axiom.DataAccessLayer.EntityFramework
{
    public class EfCarDal : GenericRepository<Car>, ICarDal
    {
        public EfCarDal(AxiomContext context) : base(context)
        {
        }
        public List<Car> GetCarsByCategoryId(int id)
        {
            using var context = new AxiomContext(); // Context adını kontrol et
            return context.Cars
                          .Where(x => x.CategoryId == id)
                          .Include(x => x.Category) // Kategori bilgilerini de görmek istersen
                          .ToList();
        }
        public async Task<List<Car>> GetAllCarWithCategoryAsync()
        {
            var context = new AxiomContext();
            var values= await context.Cars.Include(x => x.Category).ToListAsync();
            return values;
        }
    }
}
