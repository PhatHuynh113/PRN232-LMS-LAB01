using Microsoft.EntityFrameworkCore;
using PRN232.LMS.Repositories;
using PRN232.LMS.Repositories.Data;
using PRN232.LMS.Repositories.Entities;
using PRN232.LMS.Repositories.Interfaces;
using PRN232.LMS.Repositories.Repositories;
using PRN232.LMS.Services;
using PRN232.LMS.Services.Interfaces;
using PRN232.LMS.Services.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);

    // CẬP NHẬT TẠI ĐÂY: Kiểm tra nếu có file XML thì mới map vào Swagger
    if (File.Exists(xmlPath))
    {
        c.IncludeXmlComments(xmlPath);
    }
});

// Configure Dependency Injection
builder.Services.AddDbContext<Prn232LmsContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 4. DI (Repositories & Services)
builder.Services.AddScoped<IStudentRepository, StudentRepository>();
builder.Services.AddScoped<ISemesterRepository, SemesterRepository>();
builder.Services.AddScoped<ISubjectRepository, SubjectRepository>();
builder.Services.AddScoped<ICourseRepository, CourseRepository>();
builder.Services.AddScoped<IEnrollmentRepository, EnrollmentRepository>();

builder.Services.AddScoped<IStudentService, StudentService>();
builder.Services.AddScoped<ISemesterService, SemesterService>();
builder.Services.AddScoped<ISubjectService, SubjectService>();
builder.Services.AddScoped<ICourseService, CourseService>();
builder.Services.AddScoped<IEnrollmentService, EnrollmentService>();

var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<Prn232LmsContext>();
    try
    {
        // Kiểm tra kết nối trước khi tạo
        if (dbContext.Database.CanConnect())
        {
            dbContext.Database.EnsureCreated();
        }
    }
    catch (Exception ex)
    {
        // Log lỗi ra console thay vì làm chết chương trình
        Console.WriteLine($"Không thể kết nối DB: {ex.Message}");
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment() || true) // Always enable swagger for this lab
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// CẬP NHẬT TẠI ĐÂY: Comment bỏ dòng này để Docker không tự động ép chuyển hướng HTTPS lỗi
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();
// Chèn đoạn này vào cuối file Program.cs (trước app.Run())
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<Prn232LmsContext>();
    context.Database.EnsureCreated(); // Dòng này sẽ tự động tạo Database tên LmsDb và các bảng bên trong Docker cho bạn nếu nó chưa có
}

app.Run();