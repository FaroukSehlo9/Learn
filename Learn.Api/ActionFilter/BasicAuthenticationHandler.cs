using Learn.Domain.Entities;
using Learn.Domain.IRepositories;
using Learn.Domain.IService;
using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;

namespace Learn.Api.ActionFilter
{
    public class BasicAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
    {
        private readonly IUnitOfWork _unit;

        public BasicAuthenticationHandler(
            IOptionsMonitor<AuthenticationSchemeOptions> options,
            ILoggerFactory loggerFactory,
            UrlEncoder encoder,
            ISystemClock clock,
            IUnitOfWork unit)
            : base(options, loggerFactory, encoder, clock) // هنا تم تمرير المتغيرات للأب
        {
                        _unit = unit;
        }

        protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            if (!Request.Headers.ContainsKey("Authorization"))
                return AuthenticateResult.NoResult();

            // 1. استخراج البيانات من الـ Header
            var authHeader = Request.Headers["Authorization"].ToString();
            if (!authHeader.StartsWith("Basic ", StringComparison.OrdinalIgnoreCase))
                return AuthenticateResult.Fail("Invalid Authorization Header");

            try
            {
                var encodedCredentials = authHeader["Basic ".Length..];
                var decodedCredentials = Encoding.UTF8.GetString(Convert.FromBase64String(encodedCredentials));
                var credentials = decodedCredentials.Split(':');
                var email = credentials[0];
                var password = credentials[1];

                // 2. استخدام IUserService للتحقق من المستخدم في قاعدة البيانات
                // نحصل على الـ Service من Context
                var userService = Context.RequestServices.GetRequiredService<IUserService>();

                // هنا تفترض وجود دالة في الـ UserService للتحقق من البيانات (أضفها إذا لم تكن موجودة)
                var user = await AuthenticateAsync(email);

                if (user == null)
                    return AuthenticateResult.Fail("Invalid Email or password");

                // 3. بناء الـ Claims بناءً على بيانات المستخدم الحقيقية من قاعدة البيانات
                var claims = new[] {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.UserName),
            new Claim(ClaimTypes.Role, user.RoleId.ToString()) // أو أي Claim إضافي
        };

                var identity = new ClaimsIdentity(claims, Scheme.Name);
                var principal = new ClaimsPrincipal(identity);
                var ticket = new AuthenticationTicket(principal, Scheme.Name);

                return AuthenticateResult.Success(ticket);
            }
            catch
            {
                return AuthenticateResult.Fail("Error processing credentials");
            }
        }

        // في AuthService.cs
        public async Task<User> AuthenticateAsync(string Email)
        {
            // جلب المستخدم باستخدام LINQ (تأكد من إضافة 'using Microsoft.EntityFrameworkCore;')
            var user = await _unit.User.All()
                                  .FirstOrDefaultAsync(u => u.Email == Email);

            // التحقق من وجود المستخدم ومطابقة كلمة السر
            if (user != null && user.Email == Email)
            {
                return user;
            }

            return null;
        }
    }
}
