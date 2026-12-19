using System;
using UnityEngine;

/// <summary>Animates a crystal and notifies listeners when it is collected.</summary>
public sealed class CrystalCollectible : MonoBehaviour
{
    /// <summary>Raised once when a player collects a crystal.</summary>
    public static event Action<CrystalCollectible> Collected;

    [Header("Animation")]
    [SerializeField, Min(0f)] private float rotationSpeed = 90f;
    [SerializeField, Min(0f)] private float bobHeight = 0.2f;
    [SerializeField, Min(0f)] private float bobSpeed = 2f;

    private Vector3 initialPosition;
    private bool isCollected;

    private void Start()
    {
        initialPosition = transform.position;
    }

    private void Update()
    {
        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime, Space.World);

        Vector3 animatedPosition = initialPosition;
        animatedPosition.y += Mathf.Sin(Time.time * bobSpeed) * bobHeight;
        transform.position = animatedPosition;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isCollected || !other.CompareTag("Player"))
        {
            return;
        }

        isCollected = true;
        Collected?.Invoke(this);
        Destroy(gameObject);
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        rotationSpeed = Mathf.Max(0f, rotationSpeed);
        bobHeight = Mathf.Max(0f, bobHeight);
        bobSpeed = Mathf.Max(0f, bobSpeed);
    }
#endif
}
