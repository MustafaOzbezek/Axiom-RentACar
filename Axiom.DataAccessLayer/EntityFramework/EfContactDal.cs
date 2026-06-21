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
    public class EfContactDal:GenericRepository<Contact>, IContactDal
    {
        public EfContactDal(AxiomContext context) : base(context)
        {
            
        }
    }
}
