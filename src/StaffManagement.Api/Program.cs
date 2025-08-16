using StaffManagement.Domain.Utils;
using StaffManagement.Api.Modules;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.AddWebHost();
builder.Services.AddApplicationService(builder.Configuration);

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.DefaultModelsExpandDepth(-1);
    });
}
else
{
    app.UseExceptionHandler("/Error");
    app.UseForwardedHeaders();
    app.UseHsts();
}

var localizationOptions = new RequestLocalizationOptions
{
    DefaultRequestCulture = new Microsoft.AspNetCore.Localization.RequestCulture(SXLocalizeUtil.CambodiaCulture),
    SupportedCultures = SXLocalizeUtil.SupportCultures,
    SupportedUICultures = SXLocalizeUtil.SupportCultures
};

app.UseRequestLocalization(localizationOptions);

app.UseCors("AllowAll");
app.UseHttpsRedirection();
app.UseRouting();
app.MapHealthChecks("api/healthcheck");
app.UseAuthentication();
app.UseAuthorization();
app.UseForwardedHeaders();
app.MapControllers();

app.Run();
