using Learn.Application.Communications;
using Learn.Application.DTOS.ProductsDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Learn.Application.IService
{
    public interface IProductsService
    {
        Task<GeneralResponse<List<ProductsDto>>> GetAll();
        Task<GeneralResponse<ProductsDto>> GetByIdAsync(Guid Id);
        Task<GeneralResponse<Guid>> Add(ProductsInput Input);
        Task<GeneralResponse<Guid>> Update(ProductsUpdateInput Input);
        Task<GeneralResponse<List<Guid>>> SoftRangeDelete(List<Guid> Id);
        Task<GeneralResponse<Guid>> SoftDelete(Guid Id);
         
    }
}
