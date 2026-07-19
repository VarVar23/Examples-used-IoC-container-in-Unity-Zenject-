using UnityEngine;
using Zenject;

internal class InstallerMono : MonoInstaller
{
    [SerializeField] private RunTimeTarget _prefab;

    public override void InstallBindings()
    {
        Container.Bind<Source>().AsSingle();
        Container.BindInterfacesAndSelfTo<TargetCreator>().AsSingle();
        Container.BindFactory<RunTimeTarget, TargetFactory>().FromComponentInNewPrefab(_prefab);
    }
}