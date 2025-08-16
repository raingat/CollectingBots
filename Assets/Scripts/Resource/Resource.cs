using System;
using UnityEngine;

public class Resource : MonoBehaviour
{
    public event Action<Resource> Collected;

    public bool IsFound { get; private set; }

    private void OnEnable()
    {
        IsFound = false;
    }

    public void Find()
    {
        if (IsFound == false)
            IsFound = true;
    }

    public void Collect()
    {
        Collected?.Invoke(this);
    }
}
