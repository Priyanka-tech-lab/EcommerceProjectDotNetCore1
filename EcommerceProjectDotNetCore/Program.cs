using EcommerceProjectDotNetCore.DAL;
using EcommerceProjectDotNetCore.NTier;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();


//___1.Db Connection--------------------------------
//Db Connection - Add Dependency Injection
//only one instance for the whole app
//Login,configuration settings
builder.Services.AddSingleton<DbConnector>();



// ___2. Register N tier Services using dependency injection
builder.Services.AddScoped<CategoryTblServices>();
builder.Services.AddScoped<SubCategoryTblServices>();
builder.Services.AddScoped<ThirdCategoryTblServices>();
builder.Services.AddScoped<BrandTblServices>();
builder.Services.AddControllers();

builder.Services.AddScoped<ICategoryTblServices, CategoryTblServices>();
builder.Services.AddScoped<ISubCategoryTblServices, SubCategoryTblServices>();
builder.Services.AddScoped<IThirdCategoryTblServices, ThirdCategoryTblServices>();
builder.Services.AddScoped<IBrandServices, BrandTblServices>();



var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapRazorPages();
app.MapControllers();

app.Run();
