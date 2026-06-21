using Axiom.BusinessLayer.Abstract;
using Axiom.DataAccessLayer.Abstract;
using Axiom.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Axiom.BusinessLayer.Concreate
{
    public class RentalManager : IRentalService
    {
        private readonly IRentalDal _rentalDal;

        public RentalManager(IRentalDal rentalDal)
        {
            _rentalDal = rentalDal;
        }

        public async Task TDeleteAsync(int id)
        {
            await _rentalDal.DeleteAsync(id);
        }

        public async Task<Rental> TGetByIdAsync(int id)
        {
         return await _rentalDal.GetByIdAsync(id);
        }

        public async Task<List<Rental>> TGetListAsync()
        {
            return await _rentalDal.GetListAsync();
        }

        public async Task TInsertAsync(Rental entity)
        {
            await _rentalDal.InsertAsync(entity);
        }

        public async Task TUpdateAsync(Rental entity)
        {
            await _rentalDal.UpdateAsync(entity);
        }
    }
}
