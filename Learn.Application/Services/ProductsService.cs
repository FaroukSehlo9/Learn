using AutoMapper;
using Learn.Application.Common.SharedResources;
using Learn.Application.Communications;
using Learn.Application.DTOS.ProductsDTO;
using Learn.Application.Helpers;
using Learn.Application.IService;
using Learn.Domain.Entities;
using Learn.Domain.IRepositories;
using Microsoft.Extensions.Localization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Learn.Application.Helpers.CommenEnum;

namespace Learn.Application.Services
{
    public class ProductsService : IProductsService
    {

        private readonly IMapper _Imapper;
        private readonly IStringLocalizer<GeneralMessages> _localization;
        private readonly IUnitOfWork _unit;
        public ProductsService(IMapper mapper, IStringLocalizer<GeneralMessages> localization, IUnitOfWork unit)
        {
            _Imapper = mapper;
            _localization = localization;
            _unit = unit;
        }

        public async Task<GeneralResponse<List<ProductsDto>>> GetAll()
        {
            var result = _unit.Products.All().ToList().Select(x => new ProductsDto
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                Price = x.Price,
                Stock = x.Stock
            }).ToList();
            return new GeneralResponse<List<ProductsDto>>(result, _localization["Succes"].Value, result.Count());
        }

        public async Task<GeneralResponse<ProductsDto>> GetByIdAsync(Guid Id)
        {
            var result = _unit.Products.All().Where(d => d.Id == Id).ToList().Select(x => new ProductsDto
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                Price = x.Price,
                Stock = x.Stock
            }).FirstOrDefault();
            return new GeneralResponse<ProductsDto>(result, _localization["Succes"].Value);
        }

        public async Task<GeneralResponse<Guid>> Add(ProductsInput Input)
        {
            try
            {
                var Product = _Imapper.Map<ProductsInput, Products>(Input);
                //Product.CreatedBy = UserId;
                Product.CreationDate = DateTime.Now;
              
                await _unit.Products.AddAsync(Product);
                var result = _unit.Save();
                return result > 0 ? new GeneralResponse<Guid>(Product.Id, _localization["succesfully"].Value)
                     : new GeneralResponse<Guid>(_localization["errorinsave"].Value, System.Net.HttpStatusCode.BadRequest);
            }
            catch (Exception ex)
            {

                return new GeneralResponse<Guid>(ex.Message + "-" + ex.InnerException?.Message, System.Net.HttpStatusCode.BadRequest);

            }
        }


        public async Task<GeneralResponse<Guid>> Update(ProductsUpdateInput Input)
        {
            try
            {
                Products OldProduct = await _unit.Products.GetByIdAsync(Input.Id);
                var Product = _Imapper.Map<ProductsUpdateInput, Products>(Input, OldProduct);
                //Product.UpdatedBy = UserId;
                Product.UpdatedDate = DateTime.Now;
                
                await _unit.Products.UpdateAsync(Product);
                var result = _unit.Save();
                return result >= 1 ? new GeneralResponse<Guid>(Product.Id, _localization["UpdatedSuccesfully"].Value)
                   : new GeneralResponse<Guid>(_localization["ErrorInSave"].Value, System.Net.HttpStatusCode.BadRequest);
            }
            catch (Exception ex)
            {

                return new GeneralResponse<Guid>(ex.Message + "-" + ex.InnerException?.Message, System.Net.HttpStatusCode.BadRequest);

            }
        }



        public async Task<GeneralResponse<Guid>> SoftDelete(Guid Id)
        {
            await _unit.Products.SoftDelete(Id);
            var results = await _unit.SaveAsync();

            return results >= 1 ? new GeneralResponse<Guid>(Id, _localization["DeletedSuccesfully"].Value) :
                new GeneralResponse<Guid>(_localization["ErrorInDelete"].Value, System.Net.HttpStatusCode.BadRequest);

        }

        public async Task<GeneralResponse<List<Guid>>> SoftRangeDelete(List<Guid> Id)
        {
            await _unit.Products.SoftDeleteRangeAsync(Id);

            var results = _unit.Save();

            return results >= 1 ? new GeneralResponse<List<Guid>>(Id, _localization["DeletedSuccesfully"].Value) :
                 new GeneralResponse<List<Guid>>(_localization["ErrorInDelete"].Value, System.Net.HttpStatusCode.BadRequest);

        }
    }
}
