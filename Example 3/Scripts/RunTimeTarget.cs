using UnityEngine;
using Zenject;

internal class RunTimeTarget : MonoBehaviour
{
    [Inject] private Source _source;

    internal void Print()
    {
        Debug.Log(_source.Data);
    }
}