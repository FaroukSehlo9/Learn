using Learn.Application.Communications;
using Learn.Application.DTOS.UserDTO;
using Learn.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Learn.Domain.IService
{
    public interface IUserService
    {
        Task<GeneralResponse<List<UserDto>>> GetAll();
        Task<GeneralResponse<UserDto>> GetByIdAsync(Guid Id);
        Task<GeneralResponse<Guid>> Add(UserInput Input, Guid UserId);
        Task<GeneralResponse<Guid>> Update(UserUpdateInput Input, Guid UserId);
        Task<GeneralResponse<List<Guid>>> SoftRangeDelete(List<Guid> Id);
        Task<GeneralResponse<Guid>> SoftDelete(Guid Id);
        //Validation 
        bool CheckUser(User User, out string message);


        User GetUserById(Guid UserID);
    }
}
