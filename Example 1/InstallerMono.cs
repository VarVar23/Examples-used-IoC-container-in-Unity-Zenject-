using Zenject;

internal class InstallerMono : MonoInstaller
{
    public override void InstallBindings()
    {
        Container.Bind<SourceMono>().FromComponentInHierarchy().AsSingle();
    }
}