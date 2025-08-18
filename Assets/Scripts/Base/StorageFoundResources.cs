using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(Scanner))]
public class StorageFoundResources : MonoBehaviour
{
    private Scanner _scanner;

    private List<Resource> _resources = new();
    private Queue<Resource> _findResources = new();

    private void Awake()
    {
        _scanner = GetComponent<Scanner>();
    }

    private void OnEnable()
    {
        _scanner.ResourceFound += AddResourceInQueue;
    }

    private void OnDisable()
    {
        _scanner.ResourceFound -= AddResourceInQueue;
    }

    public Resource GetResource()
    {
        if (_findResources.Count == 0)
        {
            return null;
        }

        Resource resource = _findResources.Dequeue();

        if (_resources.Contains(resource))
        {
            return null;
        }
        else
        {
            _resources.Add(resource);

            return resource;
        }
    }

    private void AddResourceInQueue(Resource resource)
    {
        if (_resources.Contains(resource) == false && _findResources.Contains(resource) == false)
        {
            _findResources.Enqueue(resource);

            resource.Collected += RemoveResource;
        }
    }

    private void RemoveResource(Resource resource)
    {
        resource.Collected -= RemoveResource;

        _resources.Remove(resource);
    }
}
