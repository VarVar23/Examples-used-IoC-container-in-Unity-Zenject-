using UnityEngine;

internal class Target
{
    private Source _source;

    public Target(Source source)
    {
        _source = source;
        Debug.Log(_source.Data);
    }
}