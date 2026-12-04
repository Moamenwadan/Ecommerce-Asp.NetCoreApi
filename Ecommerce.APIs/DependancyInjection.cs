
using Ecommerce.Core;
using Ecommerce.Core.Entities;
using Ecommerce.Core.Mapping;
using Ecommerce.Core.Repositories.Contruct;
using Ecommerce.Core.Services.Contruct;
using Ecommerce.Repository;
using Ecommerce.Repository.Data.Contexts;
using Ecommerce.Repository.Repositories;
using Ecommerce.Repository.UserData.Contexts;
using Ecommerce.Service.Services.Brands;
using Ecommerce.Service.Services.Cache;
using Ecommerce.Service.Services.Categories;
using Ecommerce.Service.Services.Products;
using Ecommerce.Service.Services.ProductTypes;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;

namespace Ecommerce.APIs.Extensions;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        AddControllers(services);
        AddSwagger(services);
        AddDatabase(services, configuration);
        AddBusinessServices(services);
        AddAutoMapper(services, configuration);

        return services;
    }

    private static void AddControllers(IServiceCollection services)
    {
        services.AddControllers();
    }

    private static void AddSwagger(IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();

        services.AddSwaggerGen(options =>
        {
            options.CustomSchemaIds(type => type.FullName);
        });
    }

    private static void AddDatabase(
        IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<EcommerceDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection")));

        services.AddSingleton<IConnectionMultiplexer>((connection) =>
        {
         var  ConnectionString = configuration.GetConnectionString("Redis");
         return   ConnectionMultiplexer.Connect(ConnectionString);
        });

        services.AddDbContext<UserDbContext>(options =>
        {
            options.UseSqlServer(configuration.GetConnectionString("UserConnection"));
        });
    }

    private static void AddBusinessServices(IServiceCollection services)
    {
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IProductTypeService, ProductTypeService>();
        services.AddScoped<IBrandService, BrandService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<ICustomerCartRepository, CustomerCartRepository>();
        services.AddScoped<ICache, CacheService>();
        services.AddIdentity<User, IdentityRole>()
            .AddEntityFrameworkStores<UserDbContext>();




    }

    private static void AddAutoMapper(
        IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddAutoMapper(options =>
            options.AddProfile(new MappingProfile(configuration)));
    }
}
