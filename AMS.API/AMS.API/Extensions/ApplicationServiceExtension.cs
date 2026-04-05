using AMS.API.Background;
using AMS.API.Middleware;
using AMS.DataAccess.Data;
using AMS.DataAccess.Functions;
using AMS.Model.Dto;
using AMS.Model.Settings;
using AMS.RecurringScheduler.IRepository;
using AMS.RecurringScheduler.Repository;
using AMS.Service.Helper;
using AMS.Service.Helper.Excel;
using AMS.Service.IRepository;
using AMS.Service.IRepository.Logistics;
using AMS.Service.IRepository.Logistics.Dashboard;
using AMS.Service.IRepository.Logistics.Reports;
using AMS.Service.Notifications;
using AMS.Service.Notifications.Logistics;
using AMS.Service.Reports;
using AMS.Service.Repository;
using AMS.Service.Repository.AssetVerification;
using AMS.Service.Repository.Logistics;
using AMS.Service.Repository.Logistics.Dashboard;
using AMS.Service.Repository.Logistics.Reports;
using AMS.Service.Repository.SignalR;
using AMS.API.Helper;
using Asp.Versioning;
using Asp.Versioning.ApiExplorer;
using Hangfire;
using Hangfire.SqlServer;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using System.Security.Claims;

namespace AMS.API.Extensions
{
    public static class ApplicationServiceExtension
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration config)
        {
            #region Application Services

            services.AddSingleton<UserPresenceService>();
            services.AddHostedService<UserPresenceCleanupService>();

            services.AddSignalR();



            services.AddScoped<IMasterDataService, MasterDataService>();
            services.AddScoped<IAppSettingService, AppSettingService>();
            services.AddScoped<IBranchService, BranchService>();
            services.AddScoped<IBrandService, BrandService>();
            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<IDepartmentService, DepartmentService>();
            services.AddScoped<IDesignationService, DesignationService>();
            services.AddScoped<IDivisionService, DivisionService>();
            services.AddScoped<IOrganizationService, OrganizationService>();
            services.AddScoped<IRegionService, RegionService>();
            services.AddScoped<IStateService, StateService>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IMailNotifyService, MailNotifyService>();
            services.AddScoped<ITokenService, TokenService>();
            services.AddScoped<IAssetService, AssetService>();
            services.AddScoped<IModelService, ModelService>();
            services.AddScoped<ITypeService, TypeService>();
            services.AddScoped<IMappingService, MappingService>();
            services.AddScoped<ILocationService, LocationService>();
            services.AddScoped<IMenuService, MenuService>();
            services.AddScoped<IInventoryService, InventoryService>();
            services.AddScoped<IRoleService, RoleService>();
            services.AddScoped<IOwnershipServices, OwnershipServices>();
            services.AddScoped<IReportingService, ReportingService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IVendorsService, VendorsService>();
            services.AddScoped<IAccessoryService, AccessoryService>();
            services.AddScoped<ITransactionService, TransactionService>();
            services.AddScoped<ILicenseInventoryService, LicenseInventoryService>();
            services.AddScoped<IRaiseRequestService, RaiseRequestService>();
            services.AddScoped<IDashboardService, DashboardService>();
            services.AddScoped<IPurchaseOrderService, PurchaseOrderService>();
            services.AddScoped<IDataCardService, DataCardService>();
            services.AddScoped<IGatePassService, GatePassService>();
            services.AddScoped<IWareHouseService, WareHouseService>();
            services.AddScoped<IAssetInventoryVerificationService, AssetInventoryVerificationService>();
            services.AddScoped<IAssetVerificationRepository, AssetVerificationRepository>();
            services.AddScoped<IAssetVerificationService, AssetVerificationService>();
            services.AddScoped<IAssetRepairMaintenanceService, AssetRepairMaintenanceService>();
            services.AddScoped<IAssetLogisticsDashboardService, AssetLogisticsDashboardService>();
            services.AddScoped<IAssetTransferService, AssetTransferService>();
            services.AddScoped<IAssetDisposalService, AssetDisposalService>();
            services.AddScoped<IAmortizationService, AmortizationService>();
            services.AddScoped<IAmortizationReportService, AmortizationReportService>();
            services.AddScoped<IRepairMaintenanceReportService, RepairMaintenanceReportService>();
            services.AddScoped<ILogisticsDashboardService, LogisticDashboardService>();

            services.AddScoped<ITransferReportService, TransferReportService>();
            services.AddScoped<IAssetDisposalReportService, AssetDisposalReportService>();
            services.AddScoped<IAssetProcurementService, AssetProcurementService>();
            services.AddScoped<IGatePassService, GatePassService>();
            services.AddScoped<ISchedulerLicenseRecurring, SchedulerLicenseRecurring>();
            services.AddScoped<ISchedulerMailService, SchedulerMailService>();
            services.AddScoped<IInternalPurchaseRequestService, InternalPurchaseRequestService>();




            #endregion

            #region Utilities
            services.AddScoped<UtilityService>();
            services.AddScoped<BulkInsertUtility>();
            services.AddScoped<GenrateBarQRCode>();
            services.AddScoped<AssetInfo>();
            services.AddScoped<OTPSecurityService>();
            services.AddScoped<RaiseRequestEmailNotifier>();
            services.AddScoped<RepairMaintenanceEmailNotifier>();
            services.AddScoped<TransferEmailNotifier>();
            services.AddScoped<ExcelTemplateValidationService>();
            services.AddScoped<AssetInventoryExportService>();
            services.AddScoped<DisposalEmailNotifier>();
            services.AddScoped<AmortizationNotifier>();
            services.AddScoped<GatePassExportHelper>();
            services.AddScoped<GatePassEmailNotifier>();
            services.AddScoped<InternalPurchaseRequestEmailNotifier>();


            #endregion

            #region Identity Context

            services.AddScoped(provider =>
            {
                var httpContextAccessor = provider.GetRequiredService<IHttpContextAccessor>();
                var user = httpContextAccessor.HttpContext?.User
                           ?? throw new InvalidOperationException("No HttpContext available.");

                return new IdentityContextDto
                {
                    UserId = int.Parse(user.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0"),
                    OrganizationId = int.Parse(user.FindFirst("organizationid")?.Value ?? "0"),
                    DepartmentId = int.Parse(user.FindFirst("departmentid")?.Value ?? "0"),
                    WarehouseId = int.Parse(user.FindFirst("warehouseId")?.Value ?? "0"),
                    Roles =
                    [ .. user.Claims
                .Where(c => c.Type == ClaimTypes.Role
                         || c.Type.Equals("role", StringComparison.OrdinalIgnoreCase))
                .Select(c => c.Value)
                    ]
                };
            });

            #endregion

            #region Framework Services
            services.AddControllers();
            services.AddMemoryCache();
            services.AddHttpContextAccessor();
            services.AddDataProtection();
            services.AddLocalization(options => options.ResourcesPath = "Helper/resource");
            services.AddRouting(options => options.LowercaseUrls = true);
            #endregion

            #region Middleware Configurations
            services.Configure<FormOptions>(options =>
            {
                options.MultipartBodyLengthLimit = 100_000_000; // 100 MB
            });

            services.AddCors(options =>
            {
                options.AddPolicy("AllowMyOrigin", builder =>
                {
                    builder.WithOrigins("http://localhost:4200", "https://ams.haierindia.com", "https://assetstg.haierindia.com", "http://localhost:5173")
                           .AllowAnyMethod()
                           .AllowAnyHeader()
                           .AllowCredentials();
                });
                //options.AddPolicy("AllowMyOrigin", builder =>
                //{
                //    builder.WithOrigins("http://localhost:4200", "https://ams.haierindia.com", "https://assetstg.haierindia.com")
                //           .AllowAnyMethod()
                //           .AllowAnyHeader();
                //});
            });

            services.AddSignalR();
            services.AddAutoMapper(typeof(AutoMapperProfiles).Assembly);

            #endregion

            #region Options and Settings
            services.AddOptions();
            services.Configure<MailSettings>(config.GetSection("MailSettings"));
            services.Configure<JwtSettings>(config.GetSection("JWT"));
            services.Configure<TestingEmailIdentity>(config.GetSection("TestingEmailIdentity"));
            services.Configure<UserPresenceSettings>(config.GetSection("UserPresence"));
            services.Configure<AssetVerificationSettings>(config.GetSection("AssetVerification"));
            #endregion

            #region Versioning and Swagger
            services.AddApiVersioning(options =>
            {
                options.ReportApiVersions = true;
                options.DefaultApiVersion = new ApiVersion(1, 0);
                options.AssumeDefaultVersionWhenUnspecified = true;
                options.ApiVersionReader = ApiVersionReader.Combine(
                    new UrlSegmentApiVersionReader(),
                    new HeaderApiVersionReader("x-api-version"),
                    new MediaTypeApiVersionReader("x-api-version")
                );
            });

            services.AddApiVersioning(options =>
                {
                    options.ReportApiVersions = true;
                    options.DefaultApiVersion = new ApiVersion(1, 0);
                    options.ApiVersionReader = ApiVersionReader.Combine(
                        new UrlSegmentApiVersionReader(),
                        new HeaderApiVersionReader("x-api-version"),
                        new MediaTypeApiVersionReader("x-api-version")
                    );
                })
                .AddApiExplorer(options =>
                {
                    options.GroupNameFormat = "'v'VVV";
                    options.SubstituteApiVersionInUrl = true;
                });

            // Add Swagger with versioning
            services.AddSwaggerWithVersioning(services.BuildServiceProvider().GetRequiredService<IApiVersionDescriptionProvider>());
            #endregion

            #region Database Context
            services.AddDbContext<ApplicationDbContext>(options =>
            {
                options.UseSqlServer(config.GetConnectionString("DefaultConnection"))
                       .LogTo(Console.WriteLine, LogLevel.Information);
            });
            DatabaseFunctions.Configure(connectionString: config.GetConnectionString("DefaultConnection")!,
            commandTimeoutSeconds: 30);
            #endregion

            #region Identity and Time Provider
            services.AddSingleton<System.TimeProvider>(System.TimeProvider.System);
            services.AddIdentityAndAuthentication(config); // Assuming this is a custom extension method
            #endregion

            #region Hangfire
            services.AddHangfire(x => x.UseSqlServerStorage(config.GetConnectionString("DefaultConnection")));
            services.AddHangfireServer();
            #endregion


            #region Licensing
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            #endregion

            return services;
        }



    }

}
