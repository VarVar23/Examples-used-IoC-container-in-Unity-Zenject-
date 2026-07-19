using UnityEngine;
using Zenject;

[CreateAssetMenu(fileName = "InstallerSO", menuName = "Installers/InstallerSO")]
internal class InstallerSO : ScriptableObjectInstaller<InstallerSO>
{
    public override void InstallBindings()
    {
        Container.Bind<Source>().AsSingle();
        Container.Bind<Target>().AsSingle().NonLazy();
    }
}