using AutoMapper;
using Learn.Application.Communications;
using Learn.Application.DTOS.AuthDTO;
using Learn.Application.DTOS.EmailDTO;
using Learn.Application.Helper;
using Learn.Application.Helpers;
using Learn.Application.IService;
using Learn.Application.Models.AuthDTO;
using Learn.Domain.Entities;
using Learn.Domain.IRepositories;
using Learn.Domain.IRepositories.Base;
using Learn.Application.Common.SharedResources;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Localization;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using static Learn.Application.Helpers.CommenEnum;
using Learn.Domain.IService;
namespace Learn.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _unit;
        private readonly IStringLocalizer<GeneralMessages> _localization;
        private readonly IConfiguration _config;
        private readonly IEmailService _EmailService;
        private readonly IUserService _userService;
        private readonly IMapper _mapper;

        public AuthService(IUnitOfWork unit, IStringLocalizer<GeneralMessages> localization, IConfiguration config, IMapper Mapper, IEmailService emailService
            , IUserService userService)
        {
            _unit = unit;
            _localization = localization;
            _config = config;
            _mapper = Mapper;
            _EmailService = emailService;
            _userService = userService;
        }


        //authdone

        public async Task<GeneralResponse<AuthResponse>> Login(AuthRequest request)
        {
            #region CheckIsExist
            var Pass = WebUiUtility.Encrypt(request.Password);
            var User = _unit.User.All().Where(x => x.Email == request.Email && x.Password == Pass).FirstOrDefault();
            if (User == null)
            {

                return new GeneralResponse<AuthResponse>(_localization["UserNotFound"], System.Net.HttpStatusCode.BadRequest);
            }
            #endregion

            string ImagePath = "", FileName = "";
            #region User

            #endregion
            #region Generate JWT
            JwtSecurityToken jwtSecurityToken = await GenerateToken(User, DateTime.UtcNow.AddYears(3));
            AuthResponse response = new AuthResponse
            {
                UserId = User.Id,
                Token = new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken),
                Email = User.Email,
                UserName = User.UserName,
                ImagePath = ImagePath,
                FileName = FileName,

                RoleId = User.RoleId
            };

            #endregion
            return new GeneralResponse<AuthResponse>(response, _localization["LoginSuccessfully"].Value, 0);

        }

        public async Task<GeneralResponse<RegistrationResponse>> Register(RegistrationRequest request)
        {
            //Mapping
            var User = _mapper.Map<RegistrationRequest, User>(request);
            if (!_userService.CheckUser(User, out string message))
            {
                return new GeneralResponse<RegistrationResponse>(_localization[message], System.Net.HttpStatusCode.BadRequest);

            }
            User.RoleId = Convert.ToInt32(RoleType.Doctor);
            User.Password = WebUiUtility.Encrypt(request.Password);
            await _unit.User.AddAsync(User);
            var results = _unit.Save();
            JwtSecurityToken jwtSecurityToken = await GenerateToken(User, DateTime.UtcNow.AddDays(2));

            RegistrationResponse response = new RegistrationResponse
            {
                UserId = User.Id,
                Token = new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken),
                Email = User.Email,
                UserName = User.UserName
            };


            return results >= 1 ?
            new GeneralResponse<RegistrationResponse>(response, _localization["RegistrationSuccessfully"], 0)
            : new GeneralResponse<RegistrationResponse>(_localization["ErrorInRegistration"], System.Net.HttpStatusCode.BadRequest);

        }

       

        private async Task<JwtSecurityToken> GenerateToken(User user, DateTime expiredDate)
        {

            var claims = new[]
               {
                        new Claim("user_id", user.Id.ToString()),
                        new Claim("role_id", ((RoleType)user.RoleId).ToString()),
                        new Claim("Email", user.Email)
                 };



            var _jwtSettings = new JwtSettings(_config);
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Key));

            var jwtSecurityToken = new JwtSecurityToken(
            issuer: _jwtSettings.Issuer,
            audience: _jwtSettings.Audience,
                claims: claims,
                expires: expiredDate,
                signingCredentials: new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256Signature));
            return jwtSecurityToken;
        }
        public string ValidateToken(string accessToken)
        {
            var handler = new JwtSecurityTokenHandler();
            var _jwtSettings = new JwtSettings(_config);
            var parameters = new TokenValidationParameters
            {
                ValidateIssuer = _jwtSettings.ValidateIssuer,
                ValidIssuers = new[] { _jwtSettings.Issuer },
                ValidateIssuerSigningKey = _jwtSettings.ValidateIssuerSigningKey,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(_jwtSettings.Key)),
                ValidAudience = _jwtSettings.Audience,
                ValidateAudience = _jwtSettings.ValidateAudience,
                ValidateLifetime = _jwtSettings.ValidateLifeTime,
            };
            var principal = handler.ValidateToken(accessToken, parameters, out SecurityToken validatedToken);
            if (principal == null)
                throw new SecurityTokenException("Invalid token");
            try
            {
                return ((ClaimsIdentity)principal.Identity).FindFirst("user_id").Value;
            }
            catch (NullReferenceException)
            {
                return null;
            }
            return null;
        }


    }
}
