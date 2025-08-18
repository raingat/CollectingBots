using UnityEngine;
using DG.Tweening;

public class Bot : MonoBehaviour
{
    [SerializeField] private float _travelSpeed;
    [SerializeField] private float _deliverySpeed;

    [SerializeField] private float _timeRotate;

    private Transform _collectionPoint;

    private Resource _currentResource;

    public void SetCollectionPoint(Transform point)
    {
        _collectionPoint = point;
    }

    public void CollectResource(Resource resource)
    {
        _currentResource = resource;

        Vector3 positionResource = resource.transform.position;

        CalculateWalkTime(positionResource, out float timeWalkToResource, out float timeWalkToWarehouse);

        DeliverResource(positionResource, resource, timeWalkToResource, timeWalkToWarehouse);
    }

    public Resource GiveAwayResource()
    {
        Resource resource = _currentResource;

        resource.transform.SetParent(null);

        _currentResource = null;

        return resource;
    }

    private void DeliverResource(Vector3 positionResource, Resource resource, float timeWalkToResource, float timeWalkToWarehouse)
    {
        Sequence _sequence = DOTween.Sequence();

        Tween rotateToTargetTween = transform
            .DOLookAt(positionResource, _timeRotate);

        Tween moveToTargetTween = transform
            .DOMove(positionResource, timeWalkToResource)
            .SetEase(Ease.Linear)
            .OnComplete(() => resource.transform.SetParent(transform));

        Tween rotateToWarehouse = transform
            .DOLookAt(_collectionPoint.position, _timeRotate);

        Tween moveToWarehouse = transform
            .DOMove(_collectionPoint.position, timeWalkToWarehouse)
            .SetEase(Ease.Linear);

        _sequence.Append(rotateToTargetTween);
        _sequence.Append(moveToTargetTween);
        _sequence.Append(rotateToWarehouse);
        _sequence.Append(moveToWarehouse);
    }

    private void CalculateWalkTime(Vector3 positionResource, out float timeWalkToResource, out float timeWalkToWarehouse)
    {
        timeWalkToResource = (transform.position - positionResource).magnitude / _travelSpeed;

        timeWalkToWarehouse = (positionResource - _collectionPoint.position).magnitude / _deliverySpeed;
    }
}
