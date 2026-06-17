using AutoMapper;
using Learn.Application.Communications;
using Learn.Application.DTOS.UserDTO;
using Learn.Application.Helpers;
using Learn.Domain.Entities;
using Learn.Domain.IRepositories;
using Learn.Domain.IService;
using Learn.Application.Common.SharedResources;
using Microsoft.Extensions.Localization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Learn.Application.Helpers.CommenEnum;


namespace Learn.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IMapper _Imapper;
        private readonly IStringLocalizer<GeneralMessages> _localization;
        private readonly IUnitOfWork _unit;

        public UserService(IMapper imapper, IStringLocalizer<GeneralMessages> localization, IUnitOfWork unitOfWork)
        {
            _Imapper = imapper;
            _localization = localization;
            _unit = unitOfWork;
        }
        public async Task<GeneralResponse<Guid>> Add(UserInput Input, Guid UserId)
        {
            try
            {
                var result = 0;
                var User = _Imapper.Map<UserInput, User>(Input);
                User.CreatedBy = UserId;
                User.CreationDate = DateTime.Now;
                User.Password = WebUiUtility.Encrypt(Input.Password);

                #region CheckValid
                if (!CheckUser(User, out String message))
                {
                    return new GeneralResponse<Guid>(_localization[message], System.Net.HttpStatusCode.BadRequest);
                }
                #endregion

                #region Add
                await _unit.User.AddAsync(User);
                #endregion
                return result >= 1 ? new GeneralResponse<Guid>(User.Id, _localization["AddedSuccesfully"].Value)
            : new GeneralResponse<Guid>(_localization["ErrorInSave"].Value, System.Net.HttpStatusCode.BadRequest);
            }
            catch (Exception ex)
            {

                return new GeneralResponse<Guid>(ex.Message + "-" + ex.InnerException?.Message, System.Net.HttpStatusCode.BadRequest);

            }
        }
        public bool CheckEmail(string Email, Guid? id)
        {

            if (_unit.User.All().Where(x => (!String.IsNullOrEmpty(Email) && x.Email.Equals(Email)) && (id == null || id == Guid.Empty || id != x.Id)).FirstOrDefault() != null)

            { return true; }
            return false;
        }
    

        public bool Checkphone(string phone, Guid? id)
        {

            if (_unit.User.All().Where(x => (!String.IsNullOrEmpty(phone) && x.Phone.Equals(phone)) && (id == null || id == Guid.Empty || id != x.Id)).FirstOrDefault() != null)

            { return true; }
            else if (!WebUiUtility.ValidPhone(phone))
            { return true; }
            return false;
        }
        public bool CheckUser(User User, out string message)
        {
            if (CheckEmail(User.Email, User.Id) && CheckEmail(User.Email, User.Id))
            {
                message = "Email&EmailExists";
                return false;
            }
            else if (CheckEmail(User.Email, User.Id))
            {
                message = "EmailAlreadyExists";
                return false;
            }
            else if (CheckEmail(User.Email, User.Id))
            {
                message = "EmailberAlreadyExists";
                return false;
            }
            else if (Checkphone(User.Phone, User.Id))
            {
                message = "PhoneNumberIsNotValid";
                return false;
            }

            message = "";
            return true;
        }


        public async Task<GeneralResponse<List<UserDto>>> GetAll()
        {
            var result = _unit.User.All().ToList().Select(x => new UserDto
            {
                Id = x.Id,
                UserName = x.UserName,
                Email = x.Email,
                Password = x.Password,
                Phone = x.Phone,
                RoleId = x.RoleId,
                RoleType = x.RoleId != null ? Enum.GetName(typeof(RoleType), x.RoleId) : null,
                BirthDate = x.BirthDate.ToString()

            }).ToList();
            return new GeneralResponse<List<UserDto>>(result, _localization["Succes"].Value, result.Count());
        }

        public async Task<GeneralResponse<UserDto>> GetByIdAsync(Guid Id)
        {
            var result = _unit.User.All().Where(d => d.Id == Id).ToList().Select(x => new UserDto
            {
                Id = x.Id,
                UserName = x.UserName,
                Email = x.Email,
                Password = x.Password,
                Phone = x.Phone,
                RoleId = x.RoleId,
                RoleType = x.RoleId != 0 ? Enum.GetName(typeof(RoleType), x.RoleId) : null,
                BirthDate = x.BirthDate.ToString("mm")

            }).FirstOrDefault();
            return new GeneralResponse<UserDto>(result, _localization["Succes"].Value);
        }
      

        public User GetUserById(Guid UserID)
        {
            var User = _unit.User.All().Where(ex => ex.Id == UserID).FirstOrDefault();
            return User;
        }

        public async Task<GeneralResponse<Guid>> SoftDelete(Guid Id)
        {
            await _unit.User.SoftDelete(Id);
            var results = await _unit.SaveAsync();

            return results >= 1 ? new GeneralResponse<Guid>(Id, _localization["DeletedSuccesfully"].Value) :
                new GeneralResponse<Guid>(_localization["ErrorInDelete"].Value, System.Net.HttpStatusCode.BadRequest);

        }

        public async Task<GeneralResponse<List<Guid>>> SoftRangeDelete(List<Guid> Id)
        {
            await _unit.User.SoftDeleteRangeAsync(Id);

            var results = _unit.Save();

            return results >= 1 ? new GeneralResponse<List<Guid>>(Id, _localization["DeletedSuccesfully"].Value) :
                 new GeneralResponse<List<Guid>>(_localization["ErrorInDelete"].Value, System.Net.HttpStatusCode.BadRequest);

        }

        public async Task<GeneralResponse<Guid>> Update(UserUpdateInput Input, Guid UserId)
        {
            try
            {

                User OldUser = await _unit.User.GetByIdAsync(Input.Id);
                var User = _Imapper.Map<UserUpdateInput, User>(Input, OldUser);
                User.UpdatedBy = UserId;
                User.UpdatedDate = DateTime.Now;

                #region CheckValid
                if (!CheckUser(User, out String message))
                {
                    return new GeneralResponse<Guid>(_localization[message], System.Net.HttpStatusCode.BadRequest);
                }
                #endregion

                await _unit.User.UpdateAsync(User);
                #region Update IMG
                int _enumVal = User.RoleId;
               


                #endregion
                var result = _unit.Save();

                return result >= 1 ? new GeneralResponse<Guid>(User.Id, _localization["UpdatedSuccesfully"].Value)
                : new GeneralResponse<Guid>(_localization["ErrorInSave"].Value, System.Net.HttpStatusCode.BadRequest);
            }
            catch (Exception ex)
            {

                return new GeneralResponse<Guid>(ex.Message + "-" + ex.InnerException?.Message, System.Net.HttpStatusCode.BadRequest);

            }
        }
    }
}