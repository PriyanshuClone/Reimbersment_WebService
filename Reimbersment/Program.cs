
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Reimbersment.Data;
using Reimbersment.IRepository;
using Reimbersment.Repository;

namespace Reimbersment
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);


            builder.Services.AddControllers();
            builder.Services.AddHttpContextAccessor();

            // -------------------- DB CONTEXT --------------------

            builder.Services.AddDbContextFactory<ReimbersmentDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("ReimbersmentConnection"));
                options.ReplaceService<IModelCacheKeyFactory, CustomModelCacheKeyFactory>();
            });
            // -------------------- TENANT --------------------

            builder.Services.AddScoped<ITenantProvider, TenantProvider>();
            builder.Services.AddScoped<IUserProvider, UserProvider>();
            builder.Services.AddScoped<ITenantDbContextFactory, TenantDbContextFactory>();




            // Add services to the container.
            builder.Services.AddAuthorization();

            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // MediatR
            builder.Services.AddMediatR(typeof(Program));

            // -------------------- APP SERVICES --------------------
            builder.Services.AddScoped<IReimbersmentRepo,ReimbersmentRepo>();


            // AutoMapper
            builder.Services.AddAutoMapper(typeof(Program).Assembly);


            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseCors(option => option.AllowAnyOrigin()
                                        .AllowAnyHeader()
                                         .AllowAnyMethod());


            app.UseHttpsRedirection();

            app.UseAuthorization();
            app.MapControllers();

            app.Run();
        }
    }
}
