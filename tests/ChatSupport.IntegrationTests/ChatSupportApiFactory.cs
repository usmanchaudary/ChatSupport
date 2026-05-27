using ChatSupport.Application.Coordination;
using ChatSupport.Application.Sessions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace ChatSupport.IntegrationTests;

public sealed class ChatSupportApiFactory : WebApplicationFactory<Program>
{
    protected override IHost CreateHost(IHostBuilder builder)
    {
        builder.UseEnvironment(Environments.Development);
        return base.CreateHost(builder);
    }

    public T GetService<T>() where T : notnull
        => Services.GetRequiredService<T>();

    public void TickCoordinator() => GetService<ChatCoordinator>().Tick();
    public void TickMonitor() => GetService<SessionMonitor>().Tick();
}
