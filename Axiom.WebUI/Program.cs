using Axiom.BusinessLayer.Abstract;
using Axiom.BusinessLayer.Concreate;
using Axiom.BusinessLayer.Concrete;
using Axiom.DataAccessLayer.Abstract;
using Axiom.DataAccessLayer.Concreate;
using Axiom.DataAccessLayer.EntityFramework;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// --- DAL (Data Access Layer) Servisleri ---
builder.Services.AddScoped<ICategoryDal, EfCategoryDal>();
builder.Services.AddScoped<ICarDal, EfCarDal>();
builder.Services.AddScoped<IBranchDal, EfBranchDal>();
builder.Services.AddScoped<IBrandDal, EfBrandDal>();
builder.Services.AddScoped<ICarModelDal, EfCarModelDal>();
builder.Services.AddScoped<ICustomerDal, EfCustomerDal>();
builder.Services.AddScoped<IRentalDal, EfRentalDal>();
builder.Services.AddScoped<IOurFeatureDal, EfOurFeatureDal>();
builder.Services.AddScoped<IAwardDal, EfAwardDal>();
builder.Services.AddScoped<ILatestNewDal, EfLatestNewDal>();
builder.Services.AddScoped<ITestimonialDal, EfTestimonialDal>();
builder.Services.AddScoped<IFAQDal, EfFAQDal>();
builder.Services.AddScoped<IContactDal, EfContactDal>();

// --- Business Layer Servisleri ---
builder.Services.AddScoped<ICategoryService, CategoryManager>();
builder.Services.AddScoped<ICarService, CarManager>();
builder.Services.AddScoped<IBranchService, BranchManager>();
builder.Services.AddScoped<IBrandService, BrandManager>();
builder.Services.AddScoped<ICarModelService, CarModelManager>();
builder.Services.AddScoped<ICustomerService, CustomerManager>();
builder.Services.AddScoped<IRentalService, RentalManager>();
builder.Services.AddScoped<IOurFeatureService, OurFeatureManager>();
builder.Services.AddScoped<IAwardService, AwardManager>();
builder.Services.AddScoped<ILatestNewService, LatestNewManager>();
builder.Services.AddScoped<ITestimonialService, TestimonialManager>();
builder.Services.AddScoped<IFAQService, FAQManager>();
builder.Services.AddScoped<IContactService, ContactManager>();

// Veritaban� ve Di�er Yap�land�rmalar
builder.Services.AddDbContext<AxiomContext>();
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
builder.Services.AddControllersWithViews();

var app = builder.Build();

// --- Middleware Yap�land�rmas� ---

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// 404 ve Di�er Hata Kodlar� ��in Y�nlendirme
// Not: Bu sat�r StaticFiles'dan �nce veya hemen sonra olabilir.
app.UseStatusCodePagesWithReExecute("/ErrorPage/Index/", "?code={0}");

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// Route Yap�land�rmas�
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();