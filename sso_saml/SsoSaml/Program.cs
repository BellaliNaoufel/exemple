using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Sustainsys.Saml2;
using Sustainsys.Saml2.AspNetCore2;
using Sustainsys.Saml2.Metadata;

var builder = WebApplication.CreateBuilder(args);

var serviceProviderEntityId = builder.Configuration["Saml:ServiceProvider:EntityId"]
    ?? throw new InvalidOperationException("Missing Saml:ServiceProvider:EntityId configuration.");
var identityProviderEntityId = builder.Configuration["Saml:IdentityProvider:EntityId"]
    ?? throw new InvalidOperationException("Missing Saml:IdentityProvider:EntityId configuration.");
var metadataLocation = builder.Configuration["Saml:IdentityProvider:MetadataLocation"]
    ?? throw new InvalidOperationException("Missing Saml:IdentityProvider:MetadataLocation configuration.");

builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = Saml2Defaults.Scheme;
    })
    .AddCookie()
    .AddSaml2(options =>
    {
        options.SPOptions.EntityId = new EntityId(serviceProviderEntityId);
        options.IdentityProviders.Add(new IdentityProvider(
            new EntityId(identityProviderEntityId),
            options.SPOptions)
        {
            MetadataLocation = metadataLocation,
            LoadMetadata = true
        });
    });

builder.Services.AddAuthorization();

var app = builder.Build();

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/", () => Results.Text(
    "SAML SSO sample. Open /login to authenticate, then /me to view your claims."));

app.MapGet("/login", async (HttpContext context) =>
{
    await context.ChallengeAsync(Saml2Defaults.Scheme);
}).AllowAnonymous();

app.MapGet("/me", (HttpContext context) => Results.Ok(new
{
    name = context.User.Identity?.Name,
    claims = context.User.Claims.Select(claim => new { claim.Type, claim.Value })
})).RequireAuthorization();

app.MapPost("/logout", async (HttpContext context) =>
{
    await context.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    return Results.Ok("Local session ended.");
}).RequireAuthorization();

app.Run();
