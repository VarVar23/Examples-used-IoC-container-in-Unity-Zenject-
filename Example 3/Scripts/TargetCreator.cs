using System;
using System.Threading;
using System.Threading.Tasks;
using Zenject;

internal class TargetCreator : IInitializable, IDisposable
{
    private CancellationTokenSource _cancellationToken;
    private TargetFactory _factory;
    private bool _isPlay;

    public TargetCreator(TargetFactory factory)
    {
        _factory = factory;
    }

    public void Initialize()
    {
        _cancellationToken = new();
        _isPlay = true;
        GameLoop();
    }

    private async void GameLoop()
    {
        while(_isPlay)
        {
            await Task.Delay(1000, _cancellationToken.Token);
            RunTimeTarget target = _factory.Create();
            target.Print();
        }
    }

    public void Dispose()
    {
        _cancellationToken.Cancel();
        _cancellationToken.Dispose();
        _isPlay = false;
    }
}