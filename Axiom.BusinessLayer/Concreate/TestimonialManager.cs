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
    public class TestimonialManager : ITestimonialService
    {
        private readonly ITestimonialDal _testimonialDal;

        public TestimonialManager(ITestimonialDal testimonialDal)
        {
            _testimonialDal = testimonialDal;
        }

        public async Task TDeleteAsync(int id)
        {
           await _testimonialDal.DeleteAsync(id );
        }

        public async Task<Testimonial> TGetByIdAsync(int id)
        {
           return await _testimonialDal.GetByIdAsync(id);
        }

        public async Task<List<Testimonial>> TGetListAsync()
        {
            return await _testimonialDal.GetListAsync();
        }

        public async Task TInsertAsync(Testimonial entity)
        {
           await _testimonialDal.InsertAsync(entity);
        }

        public async Task TUpdateAsync(Testimonial entity)
        {
           await _testimonialDal.UpdateAsync(entity);
        }
    }
}
