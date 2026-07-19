using UnityEngine;
using Zenject;

internal class TargetMono : MonoBehaviour
{
    private SourceMono _sourceMono;

    [Inject]
    private void Initialize(SourceMono sourceMono)
    {
        _sourceMono = sourceMono;
        Debug.Log(_sourceMono.Data);
    }
}