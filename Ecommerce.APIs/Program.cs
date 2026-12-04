
using Ecommerce.APIs.Extensions;
using Ecommerce.APIs.MiddleWares;
using Ecommerce.APIs.Response;
using Ecommerce.Core;
using Ecommerce.Core.Mapping;
using Ecommerce.Core.Services.Contruct;
using Ecommerce.Repository;
using Ecommerce.Repository.Data;
using Ecommerce.Repository.Data.Contexts;
using Ecommerce.Repository.UserData.Contexts;
using Ecommerce.Service.Services.Brands;
using Ecommerce.Service.Services.Categories;
using Ecommerce.Service.Services.Products;
using Ecommerce.Service.Services.ProductTypes;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client.NativeInterop;

namespace Ecommerce.APIs
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddApplicationServices(builder.Configuration);
            // Add services to the container.
            #region I Make Refactoring For These builder
            //builder.Services.AddControllers();
            //builder.Services.AddEndpointsApiExplorer();
            //builder.Services.AddSwaggerGen(c =>
            //{
            //    c.CustomSchemaIds(type => type.FullName);
            //});

            #region
            //   builder.Services.AddSwaggerGen();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            //builder.Services.AddOpenApi();
            //builder.Services.AddEndpointsApiExplorer();
            //builder.Services.AddSwaggerGen();
            #endregion
            //builder.Services.AddDbContext<EcommerceDbContext>
            // (option => option.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
            //);
            //builder.Services.AddScoped<IProductService, ProductService>();
            //builder.Services.AddScoped<IProductTypeService, ProductTypeService>();
            //builder.Services.AddScoped<IBrandService, BrandService>();
            //builder.Services.AddScoped<ICategoryService, CategoryService>();
            //builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            //builder.Services.AddAutoMapper(M => M.AddProfile(new MappingProfile(builder.Configuration)));
#endregion
            //    private IActionResult HandleValidationError(ActionContext context)
            //{
            //    return new BadRequestObjectResult(
            //        new ApiValidationRequest(400, "badRequest")
            //    );
            //}
            #region ValidationError 400 BadRequest
            builder.Services.Configure<ApiBehaviorOptions>(settings =>
            {
                //    options.InvalidModelStateResponseFactory = HandleValidationError;
                settings.InvalidModelStateResponseFactory = (context) =>
                {
                    var Errors = context.ModelState.Where(Resp => Resp.Value.Errors.Count() > 0)
                          .SelectMany(Rs => Rs.Value.Errors).Select(Error => Error.ErrorMessage).ToArray();
                    var Response = new ApiValidationRequest() { Errors = Errors };

                    return new BadRequestObjectResult(Response);

                };

            });
            #endregion

            var app = builder.Build();
            var scope = app.Services.CreateScope();
            var Context = scope.ServiceProvider.GetRequiredService<EcommerceDbContext>();
            var UserContext = scope.ServiceProvider.GetRequiredService<UserDbContext>();
            var LoggerFactory = scope.ServiceProvider.GetRequiredService<ILoggerFactory>();
            try
            {
            await Context.Database.MigrateAsync();
            await UserContext.Database.MigrateAsync();
            await StoreDbContextSeed.SeedAsync(Context);
    

            }
            catch (Exception ex) {
                LoggerFactory.CreateLogger<Program>().LogError(ex, "There are Problem During Apply Migration");
            }

            app.UseMiddleware<ExceptionMiddleWare>();
            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
                app.MapGet("/", () => Results.Redirect("/swagger"));

            }

            #region NotFound Route Or EndPoint
            app.UseStatusCodePagesWithReExecute("/error/{0}");
            #endregion
            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.UseStaticFiles();
            app.Run();
        }
    }
}
