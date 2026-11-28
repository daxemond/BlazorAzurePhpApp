using BlazorAzurePhpApp.Components;
using System.Diagnostics;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
//app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.MapMethods("/{filename}.php",
    new[] { "GET", "POST" },
    async (HttpContext context, string filename) =>
    {
        var psi = new ProcessStartInfo
        {
            FileName = "php-bin/php-cgi.exe",
            Arguments = $"-f \"php/{filename}.php\"",
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false
        };

        using var process = Process.Start(psi);

        var output = await process!.StandardOutput.ReadToEndAsync();

        await process.WaitForExitAsync();

        var separator = output.IndexOf("\r\n\r\n");

        if (separator < 0)
        {
            await context.Response.WriteAsync(output);
            return;
        }

        var headerText = output[..separator];
        var body = output[(separator + 4)..];

        foreach (var line in headerText.Split("\r\n"))
        {
            var idx = line.IndexOf(':');

            if (idx <= 0)
                continue;

            var name = line[..idx].Trim();
            var value = line[(idx + 1)..].Trim();

            if (name.Equals("Content-Type",
                StringComparison.OrdinalIgnoreCase))
            {
                context.Response.ContentType = value;
            }
            else if (name.Equals("Status",
                StringComparison.OrdinalIgnoreCase))
            {
                var statusCode = value.Split(' ')[0];

                if (int.TryParse(statusCode, out var code))
                    context.Response.StatusCode = code;
            }
            else
            {
                context.Response.Headers[name] = value;
            }
        }

        await context.Response.WriteAsync(body);
    });

app.Run();
