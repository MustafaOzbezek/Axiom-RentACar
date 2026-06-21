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
    public class OurFeatureManager : IOurFeatureService
    {
        private readonly IOurFeatureDal _ourFeatureDal;

        public OurFeatureManager(IOurFeatureDal ourFeatureDal)
        {
            _ourFeatureDal = ourFeatureDal;
        }

        public async Task TDeleteAsync(int id)
        {
            await _ourFeatureDal.DeleteAsync(id);
        }

        public async Task<OurFeature> TGetByIdAsync(int id)
        {
           return await _ourFeatureDal.GetByIdAsync(id);
        }

        public Task<List<OurFeature>> TGetListAsync()
        {
           return _ourFeatureDal.GetListAsync();
        }

        public async Task TInsertAsync(OurFeature entity)
        {
           await _ourFeatureDal.InsertAsync(entity);
        }

        public async Task TUpdateAsync(OurFeature entity)
        {
           await _ourFeatureDal.UpdateAsync(entity);
        }
    }
}
