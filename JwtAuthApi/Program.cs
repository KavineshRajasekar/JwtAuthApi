using JwtAuthApi.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System;
using System.Text;
using System.Xml.Linq;

var builder = WebApplication.CreateBuilder(args);

//Enables: API Controllers
builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();

//Creates Swagger UI.
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1",
        new OpenApiInfo
        {
            Title = "JwtAuthApi API Documentation",
            Version = "v1"
        });

    options.AddSecurityDefinition("Bearer",
        new OpenApiSecurityScheme
        {
            Name = "Authorization",
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            In = ParameterLocation.Header,
            Description = "Enter JWT Token"
        });

    options.AddSecurityRequirement(
        new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecurityScheme
                {
                    Reference =
                        new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                },

                Array.Empty<string>()
            }
        });
});

//Database Connection Enables: JWT Authentication
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

//JWT Authentication
builder.Services.AddAuthentication(
    JwtBearerDefaults.AuthenticationScheme)

.AddJwtBearer(options =>
{
    //Token Validation
    options.TokenValidationParameters =
        new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            //Secret Key Used for: Encrypting token
            IssuerSigningKey =
                new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(
                        builder.Configuration["Jwt:Key"]))
        };
});

//Middleware Checks token and Checks whether user allowed.
builder.Services.AddAuthorization();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReact",
        policy =>
        {
            policy.WithOrigins("http://localhost:5173").AllowAnyHeader().AllowAnyMethod().AllowCredentials();
        });
});

var app = builder.Build();

app.UseSwagger();

app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseCors("AllowReact");

app.UseAuthentication();

app.UseAuthorization();

//Activates API routes.
app.MapControllers();

//Starts API server.
app.Run();

//==============================================================React Command To install the Project=====================================================================//
/*
Open VS Code:
    code .

Check Node Installed:
    -- node - v

Verify Folder:
    -- cd "D:\Interviews For C# and SQL"
    -- pwd

Create React TypeScript Project:
    -- npm create vite@latest jwt-react-app -- --template react-ts
    -- Ok to proceed? (y) Type: y

Open Project Folder:
    -- cd jwt-react-app

Install Required Packages:
    -- npm install

Install Axios + Router:
    -- npm install axios react-router-dom

Start React Project:
    -- npm run dev

Install React Router:
    -- npm install react-router-dom

Install Prime React:
    -- npm install primereact primeicons primeflex
JWT-Decode Package:
    -- npm install jwt-decode
*/