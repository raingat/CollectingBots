using System.Collections.Generic;
using UnityEngine;

public class BotSpawner : GenericSpawner<Bot>
{
    [SerializeField] private List<Transform> _places;

    [SerializeField] private float _heightSpawn;

    protected override void HandleObject(Bot bot)
    {
        int randomPlace = Random.Range(0, _places.Count);

        bot.transform.position = new Vector3(_places[randomPlace].position.x, _heightSpawn, _places[randomPlace].position.z);

        _places.RemoveAt(randomPlace);
    }
}
