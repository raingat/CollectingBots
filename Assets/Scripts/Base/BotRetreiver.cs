using System;
using UnityEngine;

public class BotRetreiver : MonoBehaviour
{
    public event Action<Bot> BotCome;

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out Bot bot))
            BotCome?.Invoke(bot);
    }
}
