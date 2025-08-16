using UnityEngine;
using System.Collections.Generic;
using System;

public class Base : MonoBehaviour
{
    [SerializeField] private GenericSpawner<Bot> _spawner;

    [SerializeField] private Warehouse _warehouse;

    [SerializeField] private Scanner _scanner;

    [SerializeField] private int _maxBotCount;

    private int _currentCountBot;

    private Queue<Bot> _enableBot = new();
    private Queue<Resource> _enableResource = new();

    public event Action<Resource> ResourceHandled;

    private void Start()
    {
        CreateBot(_maxBotCount);
    }

    private void Update()
    {
        Work();
    }

    private void OnEnable()
    {
        _scanner.ResourceFound += AddResourceToQueue;
    }

    private void OnDisable()
    {
        _scanner.ResourceFound -= AddResourceToQueue;
    }

    private void Work()
    {
        if (_enableResource.Count != 0 && _enableBot.Count != 0)
        {
            Bot bot = _enableBot.Dequeue();
            Resource resource = _enableResource.Dequeue();

            bot.ResourceDelivered += HandleDelivery;

            bot.CollectResource(resource);
        }
    }

    private void HandleDelivery(Bot bot, Resource resource)
    {
        bot.ResourceDelivered -= HandleDelivery;

        _enableBot.Enqueue(bot);

        ResourceHandled?.Invoke(resource);
    }

    private void CreateBot(int count)
    {
        for (int i = 0; i < count; i++)
        {
            if (_currentCountBot < _maxBotCount)
            {
                Bot bot = _spawner.Spawn();

                bot.SetWarehouse(_warehouse.transform);

                _enableBot.Enqueue(bot);

                _currentCountBot++;
            }
        }
    }

    private void AddResourceToQueue(Resource resource)
    {
        _enableResource.Enqueue(resource);
    }
}
