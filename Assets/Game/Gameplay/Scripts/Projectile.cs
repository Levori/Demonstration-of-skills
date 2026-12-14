using System;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    private bool _isFlying;
    private Vector3 _startPosition;
    private Vector3 _targetPosition;
    private Vector3 _startVelocity;
    private Vector3 _gravity;
    private float _flightTime;
    private float _launchTime;
    private Action<Projectile> _onLanded;

    public void Initialize(Vector3 velocity, Vector3 gravity, float flightTime, Vector3 targetPosition, Action<Projectile> onLanded = null)
    {
        _startPosition = transform.position;
        _targetPosition = targetPosition;
        _startVelocity = velocity;
        _gravity = gravity;
        _flightTime = flightTime;
        _launchTime = Time.time;
        _onLanded = onLanded;
        _isFlying = true;
    }

    private void Update()
    {
        if (!_isFlying)
            return;

        var elapsed = Time.time - _launchTime;
        
        if (elapsed >= _flightTime)
        {
            transform.position = _targetPosition;
            _isFlying = false;
            var onLanded = _onLanded;
            _onLanded = null;
            onLanded?.Invoke(this);
            return;
        }

        transform.position = _startPosition + _startVelocity * elapsed + _gravity * (0.5f * elapsed * elapsed);
    }

    private void OnDisable()
    {
        _isFlying = false;
        _onLanded = null;
    }
}
