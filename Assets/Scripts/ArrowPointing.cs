using System;
using UnityEngine;
using DG.Tweening;

public class ArrowPointing : MonoBehaviour
{
    [SerializeField] Movement movement;

    private float _angleOffset = -90;

    private void OnEnable()
    {
        movement.DesiredDirectionChanged += OnDesiredDirectionChanged;
    }

    private void OnDisable()
    {
        movement.DesiredDirectionChanged -= OnDesiredDirectionChanged;
    }

    private void OnDesiredDirectionChanged()
    {
        float angle = Mathf.Atan2(movement.DesiredDirection.y, movement.DesiredDirection.x) * Mathf.Rad2Deg;
        transform.DORotate(new Vector3(0, 0, angle + + _angleOffset), 0.3f);
        //transform.rotation = Quaternion.AngleAxis(angle + _angleOffset, Vector3.forward);
    }
}
