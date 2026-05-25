using AutoMapper;
using Core.Mapping;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Dal.RepositoryDal;
using Core.IDal;
using Core.IBll;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Hosting;
using Dal;

var builder = WebApplication.CreateBuilder(args);

// Registers IMapper and scans the assembly that contains MyProfile for Profile classes.
// Do NOT use AddScoped<IMapper, MyProfile>() — MyProfile is a Profile, not IMapper.
builder.Services.AddAutoMapper(cfg => { }, typeof(MyProfile));
builder.Services.AddDbContext<ProtectedSpacesDB>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ProtectedSpacesDB")));
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<Core.IDal.IRepository_BuildingType, Dal.RepositoryDal.MyBuildingTypeRepository>();
builder.Services.AddMemoryCache();

builder.Services.AddScoped<Core.IBll.IBuildingTypeService, Bll.BuildingTypeService>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
