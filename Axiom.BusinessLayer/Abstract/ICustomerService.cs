using Axiom.DtoLayer.CustomerDtos;
using Axiom.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Axiom.BusinessLayer.Abstract
{
    public interface ICustomerService
    {
        Task<List<ResultCustomerDto>> TGetListAsync();
        Task<GetCustomerByIdDto> TGetByIdAsync(int id);
        Task TInsertAsync(CreateCustomerDto dto);
        Task TUpdateAsync(UpdateCustomerDto dto);
        Task TDeleteAsync(int id);
    }
}
