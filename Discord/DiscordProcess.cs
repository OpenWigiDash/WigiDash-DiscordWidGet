using System.Diagnostics;

namespace WigiDash.DiscordWidget.Discord;

/// <summary>
/// O app do Discord desta sessão do Windows. O Discord só cria o pipe discord-ipc-N ao abrir: se abriu enquanto o
/// Discord de outra conta do Windows estava com o pipe, fica sem pipe até reiniciar, mesmo depois que o outro fecha.
/// </summary>
public static class DiscordProcess
{
    // Estável, PTB e Canary.
    private static readonly string[] Names = ["Discord", "DiscordPTB", "DiscordCanary"];

    /// <summary>Há um Discord aberto nesta sessão do Windows (a desta conta).</summary>
    public static bool IsRunningInThisSession()
    {
        var session = Process.GetCurrentProcess().SessionId;
        return Names.Any(name => Mine(name, session).Any());
    }

    /// <summary>
    /// Fecha o Discord desta sessão e abre de novo pelo Update.exe (como o atalho do menu Iniciar faz).
    /// Devolve false se não achou um Discord aberto aqui.
    /// </summary>
    public static async Task<bool> RestartAsync(CancellationToken cancellationToken = default)
    {
        var session = Process.GetCurrentProcess().SessionId;
        foreach (var name in Names)
        {
            var processes = Mine(name, session).ToList();
            if (processes.Count == 0)
                continue;
            var path = processes.Select(PathOf).FirstOrDefault(p => p is not null);
            foreach (var process in processes)
            {
                try
                {
                    process.Kill(entireProcessTree: true);
                }
                catch (Exception ex) when (ex is InvalidOperationException or System.ComponentModel.Win32Exception)
                {
                    // Já saiu.
                }
            }
            foreach (var process in processes)
            {
                using (process)
                {
                    try
                    {
                        await process.WaitForExitAsync(cancellationToken).WaitAsync(TimeSpan.FromSeconds(10), cancellationToken)
                            .ConfigureAwait(false);
                    }
                    catch (Exception ex) when (ex is TimeoutException or InvalidOperationException)
                    {
                    }
                }
            }
            if (path is null)
                return false;
            Start(path, name);
            return true;
        }
        return false;
    }

    private static IEnumerable<Process> Mine(string name, int session) =>
        Process.GetProcessesByName(name).Where(p =>
        {
            try
            {
                return p.SessionId == session;
            }
            catch (InvalidOperationException)
            {
                return false;
            }
        });

    private static string? PathOf(Process process)
    {
        try
        {
            return process.MainModule?.FileName;
        }
        catch (Exception ex) when (ex is InvalidOperationException or System.ComponentModel.Win32Exception)
        {
            return null;
        }
    }

    // ...\Discord\app-1.0.9xxx\Discord.exe: o Update.exe fica em ...\Discord e abre a versão mais nova.
    private static void Start(string exePath, string name)
    {
        var appDir = Path.GetDirectoryName(exePath);
        var update = appDir is null ? null : Path.Combine(Path.GetDirectoryName(appDir) ?? appDir, "Update.exe");
        var start = update is not null && File.Exists(update)
            ? new ProcessStartInfo(update, $"--processStart {name}.exe") { UseShellExecute = false }
            : new ProcessStartInfo(exePath) { UseShellExecute = false };
        Process.Start(start)?.Dispose();
    }
}
