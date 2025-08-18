using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(StorageFoundResources))]
public class Base : MonoBehaviour
{
    [SerializeField] private GenericSpawner<Bot> _spawner;

    [SerializeField] private BotRetreiver _botRetreiver;

    [SerializeField] private int _startBotCount;

    private Warehouse _warehouse;

    private StorageFoundResources _storageFoundResources;

    private int _currentCountBot;

    private Queue<Bot> _enableBot = new();

    private void Awake()
    {
        _warehouse = GetComponent<Warehouse>();
        _storageFoundResources = GetComponent<StorageFoundResources>();
    }

    private void Start()
    {
        CreateBot(_startBotCount);
    }

    private void Update()
    {
        Work();
    }

    private void OnEnable()
    {
        _botRetreiver.BotCome += HandleDelivery;
    }

    private void OnDisable()
    {
        _botRetreiver.BotCome -= HandleDelivery;
    }

    private void Work()
    {
        if (_enableBot.Count == 0)
            return;

        Resource resource = _storageFoundResources.GetResource();

        if (resource == null)
            return;

        Bot bot = _enableBot.Dequeue();

        bot.CollectResource(resource);
    }

    private void HandleDelivery(Bot bot)
    {
        Resource resource = bot.GiveAwayResource();

        _enableBot.Enqueue(bot);

        _warehouse.AddResource(resource);

        _storageFoundResources.RemoveResource(resource);

        resource.Collect();
    }

    private void CreateBot(int count)
    {
        for (int i = 0; i < count; i++)
        {
            if (_currentCountBot < _startBotCount)
            {
                Bot bot = _spawner.Spawn();

                bot.SetCollectionPoint(_botRetreiver.transform);

                _enableBot.Enqueue(bot);

                _currentCountBot++;
            }
        }
    }
}
