using AMS.API.Middleware.AMS.API.Middleware;
using Asp.Versioning.ApiExplorer;
using Microsoft.OpenApi.Models;

namespace AMS.API.Middleware
{
    public static class SwaggerConfiguration
    {
        public static void AddSwaggerWithVersioning(this IServiceCollection services, IApiVersionDescriptionProvider provider)
        {
            services.AddSwaggerGen(options =>
            {
                options.OperationFilter<SwaggerFileUploadFilter>();
                // Configure security definitions for JWT Bearer token
                options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    Description = "Input your Bearer token in this format - Bearer {your_token} to access this API",
                });

                options.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer",
                            },
                        }, new List<string>()
                    },
                });

                // Configure Swagger documentation for each API version
                foreach (var description in provider.ApiVersionDescriptions)
                {
                    options.SwaggerDoc(description.GroupName, CreateApiInfo(description));
                }
            });
        }

        public static void UseSwaggerUIWithVersioning(this IApplicationBuilder app, IApiVersionDescriptionProvider provider)
        {
            app.UseSwagger();
            app.UseSwaggerUI(options =>
            {
                // Set up a Swagger endpoint for each API version
                foreach (var description in provider.ApiVersionDescriptions)
                {
                    options.SwaggerEndpoint($"/swagger/{description.GroupName}/swagger.json", description.GroupName.ToUpperInvariant());
                }

                // UI customization
                options.RoutePrefix = "AMS.API"; // Base route for Swagger UI
                //options.DocExpansion(Swashbuckle.AspNetCore.SwaggerUI.DocExpansion.Full); // Collapse sections by default
            });
        }

        
        private static OpenApiInfo CreateApiInfo(ApiVersionDescription description)
        {
            var apiInfo = new OpenApiInfo
            {
                Title = "AMS.API - Asset Management System API",
                Version = description.ApiVersion.ToString(),
                Description = "The Asset Management System (AMS) API provides secure and efficient endpoints to interact with asset-related data and functionalities. " +
                              "Designed for scalability and reliability, the API enables seamless integration with external systems and supports operations such as asset tracking, " +
                              "reporting, and lifecycle management. Comprehensive documentation and robust security measures ensure a smooth developer experience.",
                Contact = new OpenApiContact
                {
                    Email = "mithun.kumar@haierindia.com",
                    Name = "Mithun Kumar",
                    Url = new Uri("mailto:mithun.kumar@haierindia.com")
                },
                License = new OpenApiLicense
                {
                    Name = "MIT License",
                    Url = new Uri("https://opensource.org/licenses/MIT")
                },
                TermsOfService = new Uri("https://www.haierindia.com/terms")
            };

            // Append deprecation notice if applicable
            if (description.IsDeprecated)
            {
                apiInfo.Description += " **Note**: This API version has been deprecated and may no longer be supported in future releases. Please refer to the latest version for improved functionality and support.";
            }

            return apiInfo;
        }

    }

}
