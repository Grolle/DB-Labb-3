
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace Labb_3_Anropa_Databas.Controllers;

public class InputHandler : IDisposable
{
    public Action<string>? OnInput;
    private bool listening;
    private readonly object listenLock = new();

    public void ListenForInput() => StartListen();
    private CancellationTokenSource? cts;
    private void StartListen()
    {
        lock (listenLock)
        {
            if (listening) return;
            listening = true;
        }
        DisposeToken();
        cts = new();
        var token = cts.Token;
        new Thread(() => Listen(token))//behövde köra en foreground thread på denna så programmet inte avslutas direkt när det startas innan användaren hinner ge input.
        {
            IsBackground = false
        }.Start();
    }

    private void Listen(CancellationToken token)
    {
        string input = Console.ReadLine() ?? "";

        lock (listenLock)
        {
            listening = false;
        }

        if (token.IsCancellationRequested)
            return;

        OnInput?.Invoke(input);
    }

    private void DisposeToken()
    {
        if (cts != null)
        {
            cts.Cancel();
            cts.Dispose();
            cts = null;
        }
    }

    public void Dispose()
    {
        DisposeToken();
    }
}
