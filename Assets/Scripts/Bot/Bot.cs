using System;
using UnityEngine;
using DG.Tweening;
using System.Collections;

public class Bot : MonoBehaviour
{
    [SerializeField] private float _travelSpeed;
    [SerializeField] private float _deliverySpeed;

    [SerializeField] private float _timeRotate;

    private float _timeWalkToResource;
    private float _timeWalkToWarehouse;

    private WaitForSeconds travelTime;
    private WaitForSeconds deliveryTime;

    private Transform _warehouse;

    public event Action<Bot, Resource> ResourceDelivered;

    public void SetWarehouse(Transform point)
    {
        _warehouse = point;
    }

    public void CollectResource(Resource resource)
    {
        Vector3 positionResource = resource.transform.position;

        CalculateWalkTime(positionResource);

        PrepareSequenceActions(positionResource);

        StartCoroutine(DeliveryResource(resource));
    }

    private void PrepareSequenceActions(Vector3 positionResource)
    {
        Sequence sequence = DOTween.Sequence();

        sequence.Append(transform.DOLookAt(positionResource, _timeRotate));
        sequence.Append(transform.DOMove(positionResource, _timeWalkToResource).SetEase(Ease.Linear));
        sequence.Append(transform.DOLookAt(_warehouse.position, _timeRotate));
        sequence.Append(transform.DOMove(_warehouse.position, _timeWalkToWarehouse).SetEase(Ease.Linear));
    }

    private void CalculateWalkTime(Vector3 positionResource)
    {
        _timeWalkToResource = (transform.position - positionResource).magnitude / _travelSpeed;

        _timeWalkToWarehouse = (positionResource - _warehouse.position).magnitude / _deliverySpeed;

        float timeToResource = _timeRotate + _timeWalkToResource;
        float timeToWarehouse = _timeRotate + _timeWalkToWarehouse;

        travelTime = new WaitForSeconds(timeToResource);
        deliveryTime = new WaitForSeconds(timeToWarehouse);
    }

    private IEnumerator DeliveryResource(Resource resource)
    {
        yield return travelTime;

        resource.transform.SetParent(transform);

        yield return deliveryTime;

        resource.transform.SetParent(null);
        resource.Collect();

        ResourceDelivered?.Invoke(this, resource);
    }
}
