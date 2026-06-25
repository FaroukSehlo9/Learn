using AutoMapper;
using Learn.Application.DTOS.ProductsDTO;
using Learn.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Learn.Application.Mapping
{
    public class MappingProducts :Profile
    {
        public MappingProducts()
        {
            CreateMap<ProductsDto, Products>();
            CreateMap<ProductsInput, Products>();
            CreateMap<ProductsUpdateInput, Products>();
        }
    }
}
