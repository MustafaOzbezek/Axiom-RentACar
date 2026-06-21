using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Axiom.DtoLayer.BrandDtos
{
    public class GetBrandByIdDto
    {
        public int BrandId { get; set; }
        public string BrandName { get; set; }
        public string ImageUrl { get; set; }

    }
}
