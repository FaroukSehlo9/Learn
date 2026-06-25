using Learn.Api.ActionFilter;
using Learn.Api.Middleware;
using Learn.API.ActionFilter;
using Learn.API.Middleware;
using Learn.Application.IService;
using Learn.Application.Mapping;
using Learn.Application.Services;
using Learn.Domain.IRepositories;
using Learn.Domain.IRepositories.Base;
using Learn.Domain.IService;
using Learn.InfraStructure.Presistance;
using Learn.InfraStructure.Reposatories;
using Learn.InfraStructure.Reposatories.Base;
using MagicBroom.APIServices.ActionFilter;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Globalization;
using System.Text;

namespace Learn.Api
{
      public class Startup
    {
        
        public Startup(IConfiguration configuration)
        {

            Configuration = configuration;
        }


        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            

            var key = Encoding.ASCII.GetBytes(Configuration["JwtSettings:key"].ToString());
            services.AddAuthentication(auth =>
            {
                auth.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                auth.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
                auth.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(x =>
            {
                x.SaveToken = true;
                x.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = Configuration["JwtSettings:Issuer"],
                    ValidAudience = Configuration["JwtSettings:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ClockSkew = TimeSpan.Zero
                };
            })
            // تم عمل تعليق لـ BasicAuthenticationHandler
             .AddScheme<AuthenticationSchemeOptions, BasicAuthenticationHandler>("BasicAuthentication", null);


            services.AddCors(options => options.AddPolicy("DemoCorsPolicy", build =>
            {

                build.WithOrigins(
                                // App:CorsOrigins in appsettings.json can contain more than one address separated by comma.
                                Configuration["App:CorsOrigins"].ToString()
                                .Split(",", StringSplitOptions.RemoveEmptyEntries)
                               //.Select(o => o.RemovePostFix("/"))
                               .ToArray()
                       )
                       .AllowAnyHeader()
                       .AllowAnyMethod()
                       .AllowCredentials();
            }));


            #region First method  add section from cofigration 
            ////in this method get craete new object from section in appsettings.json and add it to services as singleton
            //var attachmentoption =Configuration.GetSection("Attachments").Get<AttachmentOption>(); 
            //services.AddSingleton(attachmentoption);
            #endregion

            #region Second method  add section from cofigration 
            //// in this method bind take object for this reason we create one and then path to section in appsettings.json and bind it to this object and add it to services as singleton
            //var attachmentoption = new AttachmentOption();
            //Configuration.GetSection("Attachments").Bind(attachmentoption);
            //services.AddSingleton(attachmentoption);
            #endregion
            #region Third  method using optin  add section from cofigration 
            
            services.Configure<AttachmentOption>(Configuration.GetSection("Attachments"));
            #endregion

            //services.AddControllers();
            services.AddDbContext<DBContext>(
                 m => m.UseSqlServer(Configuration.GetConnectionString("DefaultConnection")));
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "Learn.API", Version = "v1" });

                c.ResolveConflictingActions(apiDescriptions => apiDescriptions.First());
                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Description = "JWT Authorization header using the Bearer scheme. \r\n\r\n Enter 'Bearer' [space] and then your token in the text input below.\r\n\r\nExample: \"Bearer 12345abcdef\"",
                    Name = "Authorization",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "Bearer"
                });
                // تم عمل تعليق لـ Basic Auth في Swagger
               
                c.AddSecurityDefinition("Basic", new OpenApiSecurityScheme
                {
                    Type = SecuritySchemeType.Http,
                    Scheme = "basic",
                    Description = "Input your user and password"
                });
                
                c.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type=ReferenceType.SecurityScheme,
                                Id="Bearer"
                            }
                        },
                        new string[]{}
                    }
                });
            });

            services.AddSession(options =>
            {
                // Set a short timeout for easy testing.
                options.IdleTimeout = TimeSpan.FromHours(10);
                options.Cookie.HttpOnly = true;
                // Make the session cookie essential
                options.Cookie.IsEssential = true;
            });
            //services.AddSwaggerGen(options =>
            //{
            //    options.MapType<TimeSpan>(() => new OpenApiSchema
            //    {
            //        Type = "string",
            //        Example = new OpenApiString("00:00:00")
            //    });
            //});
           /* services.AddSingleton<IFileProvider>(
                    new PhysicalFileProvider(
                    Path.Combine(Directory.GetCurrentDirectory(), "wwwroot")));
*/
            //services.AddAutoMapper(typeof(Startup));
            //services.AddMediatR(typeof(CreateEmployeeHandler).GetTypeInfo().Assembly);
            services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IEmailService, EmailService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IProductsService, ProductsService>();
            services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

            //services.AddAutoMapper(typeof(MappingUserProfile));
            #region Localization
            services.AddControllersWithViews();
            services.AddLocalization(opt =>
            {
                opt.ResourcesPath = "";
            });
            services.TryAddSingleton<IHttpContextAccessor, HttpContextAccessor>();
            services.AddTransient<BaseActionFilter>();
            services.AddTransient<PatientBaseFilter>();



            services.Configure<RequestLocalizationOptions>(options =>
            {
                var supportedCultures = new List<CultureInfo>
                    {
                        new CultureInfo("en-US"),
                        new CultureInfo("ar")
                    };

                options.DefaultRequestCulture = new RequestCulture("en-US");
                options.SupportedCultures = supportedCultures;
                options.SupportedUICultures = supportedCultures;
            });

            #endregion

           
        }




        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {

                app.UseDeveloperExceptionPage();
            }
            
            app.UseSwagger();

            #region Localization Middleware
            var options = app.ApplicationServices.GetService<IOptions<RequestLocalizationOptions>>();
            app.UseRequestLocalization(options.Value);
            #endregion


            app.UseStaticFiles();
            app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Learn.API v1"));


            using (var scope = app.ApplicationServices.GetRequiredService<IServiceScopeFactory>().CreateScope())
            {
                using var context = scope.ServiceProvider.GetService<DBContext>();
                context.Database.Migrate();
            }
            /*DBContext dbcontext = app.ApplicationServices.GetRequiredService<DBContext>();
            dbcontext.Database.EnsureCreated();*/
            /*  using (var scope = app.ApplicationServices.CreateScope())
              {
                  var dbContext = scope.ServiceProvider.GetRequiredService<DBContext>();
                  // use context
                  dbContext.Database.EnsureCreated(); 
              }*/
            var supportedCultures = new[]
                    {
                        new CultureInfo("en-US"),
                        new CultureInfo("ar")
            };

            var localizationOptions = new RequestLocalizationOptions
            {
                DefaultRequestCulture = new RequestCulture("ar"),
                SupportedCultures = supportedCultures,
                SupportedUICultures = supportedCultures,
                // you can change the list of providers, if you don't want the default behavior
                // e.g. the following line enables to pick up culture ONLY from cookies
                RequestCultureProviders = new[] { new CookieRequestCultureProvider() }
            };

            app.UseRequestLocalization(localizationOptions);
            app.UseRequestLocalization();
            app.UseHttpsRedirection();
         
            app.UseRouting();
            app.UseCors("DemoCorsPolicy");
            app.UseAuthentication();
            app.UseAuthorization();
            app.UseSession();
            app.UseMiddleware<RateLimitingMiddleware>();
            app.UseMiddleware<ErrorHandlerMiddleware>();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
    }
}



