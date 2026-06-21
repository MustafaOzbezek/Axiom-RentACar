using Axiom.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Axiom.BusinessLayer.Abstract
{
    public interface ICarService:IGenericService<Car>
    {
        Task<List<Car>> TGetAllCarWithCategoryAsync();
        List<Car> TGetCarsByCategoryId(int id);
    }
}
