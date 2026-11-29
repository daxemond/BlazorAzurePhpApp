using BlazorAzurePhpApp.Components;
using System.Diagnostics;
using System.Text;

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


app.MapMethods("/{filename}.php", new[] { "GET", "POST" },
    async (HttpContext context, string filename, IWebHostEnvironment env) =>
    {
        var root = env.ContentRootPath;
        var phpDir = Path.Combine(root, "php");
        var phpExe = Path.Combine(root, "php_bin", "php-cgi.exe");
        var scriptPath = Path.GetFullPath(Path.Combine(phpDir, filename + ".php"));

        if (!scriptPath.StartsWith(phpDir + Path.DirectorySeparatorChar))
        {

            context.Response.StatusCode = 400;
            return;
        }

        if (!File.Exists(phpExe) || !File.Exists(scriptPath))
        {
            context.Response.StatusCode = 404;
            context.Response.ContentType = "text/plain; charset=UTF-8";
            await context.Response.WriteAsync(
                $"PHP exe exists:  {File.Exists(phpExe)}\n" +
                $"PHP exe path:    {phpExe}\n\n" +
                $"Script exists:   {File.Exists(scriptPath)}\n" +
                $"Script path:     {scriptPath}\n\n" +
                $"ContentRootPath: {env.ContentRootPath}\n" +
                $"CurrentDir:      {Directory.GetCurrentDirectory()}\n" +
                $"BaseDirectory:   {AppContext.BaseDirectory}");
            return;
        }

        var psi = new ProcessStartInfo
        {
            FileName = phpExe,
            WorkingDirectory = Path.GetDirectoryName(scriptPath)!,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            RedirectStandardInput = true,
            UseShellExecute = false
        };

        psi.Environment["REDIRECT_STATUS"] = "200";
        psi.Environment["GATEWAY_INTERFACE"] = "CGI/1.1";
        psi.Environment["SCRIPT_FILENAME"] = scriptPath;
        psi.Environment["REQUEST_METHOD"] = context.Request.Method;
        psi.Environment["QUERY_STRING"] = context.Request.QueryString.Value?.TrimStart('?') ?? "";
        psi.Environment["CONTENT_TYPE"] = context.Request.ContentType ?? "";
        psi.Environment["CONTENT_LENGTH"] = (context.Request.ContentLength ?? 0).ToString();
        if (context.Request.Headers.TryGetValue("Cookie", out var cookie))
            psi.Environment["HTTP_COOKIE"] = cookie.ToString();

        using var process = Process.Start(psi)!;

        if (context.Request.ContentLength > 0)
            await context.Request.Body.CopyToAsync(process.StandardInput.BaseStream);
        process.StandardInput.Close();

        // read stdout as raw bytes
        using var ms = new MemoryStream();
        var stdoutTask = process.StandardOutput.BaseStream.CopyToAsync(ms);
        var stderrTask = process.StandardError.ReadToEndAsync();
        await process.WaitForExitAsync();
        await stdoutTask;
        var error = await stderrTask;

        if (!string.IsNullOrWhiteSpace(error))
            app.Logger.LogError("PHP stderr: {Error}", error);

        var bytes = ms.ToArray();

        // find end of headers: \r\n\r\n or \n\n
        int headerEnd = -1, bodyStart = -1;
        for (int i = 0; i < bytes.Length - 1; i++)
        {
            if (i + 3 < bytes.Length &&
                bytes[i] == '\r' && bytes[i + 1] == '\n' &&
                bytes[i + 2] == '\r' && bytes[i + 3] == '\n')
            {
                headerEnd = i; bodyStart = i + 4; break;
            }
            if (bytes[i] == '\n' && bytes[i + 1] == '\n')
            {
                headerEnd = i; bodyStart = i + 2; break;
            }
        }

        // no headers found: treat everything as an HTML body
        if (headerEnd < 0)
        {
            context.Response.ContentType = "text/html; charset=UTF-8";
            await context.Response.Body.WriteAsync(bytes);
            return;
        }

        var headerText = Encoding.ASCII.GetString(bytes, 0, headerEnd);
        string? contentType = null;

        foreach (var line in headerText.Split('\n', StringSplitOptions.RemoveEmptyEntries))
        {
            var trimmed = line.TrimEnd('\r');
            var idx = trimmed.IndexOf(':');
            if (idx <= 0) continue;

            var name = trimmed[..idx].Trim();
            var value = trimmed[(idx + 1)..].Trim();

            if (name.Equals("Content-Type", StringComparison.OrdinalIgnoreCase))
            {
                contentType = value;
            }
            else if (name.Equals("Status", StringComparison.OrdinalIgnoreCase))
            {
                if (int.TryParse(value.Split(' ')[0], out var code))
                    context.Response.StatusCode = code;
            }
            else if (name.Equals("Content-Length", StringComparison.OrdinalIgnoreCase) ||
                     name.Equals("Transfer-Encoding", StringComparison.OrdinalIgnoreCase))
            {
                // let ASP.NET Core manage these
            }
            else
            {
                // Append (not assign) so multiple Set-Cookie headers survive
                context.Response.Headers.Append(name, value);
            }
        }

        // PHP's own default when a script sets no Content-Type
        context.Response.ContentType = contentType ?? "text/html; charset=UTF-8";

        await context.Response.Body.WriteAsync(bytes.AsMemory(bodyStart));
    });
app.Run();
