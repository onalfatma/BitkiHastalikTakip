var builder = WebApplication.CreateBuilder(args);

// MVC yapýsýný aktif eder.
builder.Services.AddControllersWithViews();

// Login ve yetki kontrolü için Session servisini aktif eder.
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(60);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// API istekleri için HttpClient servisini hazýrlar.
builder.Services.AddHttpClient();

var app = builder.Build();

// Hata yönetimi ayarlarý.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// Session mutlaka Routing'den sonra aktif edilir.
app.UseSession();

app.UseAuthorization();

// Ana adrese gelen kullanýcýyý login sayfasýna yönlendirir.
app.MapGet("/", context =>
{
    context.Response.Redirect("/Account/Login");
    return Task.CompletedTask;
});

// MVC route yapýsý.
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();