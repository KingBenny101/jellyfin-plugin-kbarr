using System;
using System.IO;
using System.Text;
using MediaBrowser.Controller;
using MediaBrowser.Controller.Plugins;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace Jellyfin.Plugin.Kbarr;

public class Registrator : IPluginServiceRegistrator
{
    public void RegisterServices(IServiceCollection services, IServerApplicationHost host)
        => services.AddTransient<IStartupFilter, ScriptFilter>();
}

public class ScriptFilter : IStartupFilter
{
    public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next) => app =>
    {
        app.Use(async (ctx, nxt) =>
        {
            var path = ctx.Request.Path.Value ?? string.Empty;
            if (!HttpMethods.IsGet(ctx.Request.Method)
                || !(path.EndsWith("/web/", StringComparison.OrdinalIgnoreCase)
                     || path.EndsWith("/web/index.html", StringComparison.OrdinalIgnoreCase)))
            {
                await nxt();
                return;
            }

            // Force a full, uncompressed response we can edit
            ctx.Request.Headers.Remove("Accept-Encoding");
            ctx.Request.Headers.Remove("If-Modified-Since");
            ctx.Request.Headers.Remove("If-None-Match");

            var original = ctx.Response.Body;
            using var buffer = new MemoryStream();
            ctx.Response.Body = buffer;
            try { await nxt(); }
            finally { ctx.Response.Body = original; }

            var bytes = buffer.ToArray();
            if (ctx.Response.StatusCode == 200)
            {
                var html = Encoding.UTF8.GetString(bytes)
                    .Replace("</body>", "<script defer src=\"../Kbarr/ClientScript\"></script></body>");
                bytes = Encoding.UTF8.GetBytes(html);
                ctx.Response.ContentLength = bytes.Length;
            }

            if (bytes.Length > 0) await original.WriteAsync(bytes);
        });
        next(app);
    };
}