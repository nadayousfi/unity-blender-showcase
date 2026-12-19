using UnityEngine;

public class CrystalCollectible : MonoBehaviour
{
    [SerializeField] private float rotationSpeed = 90f;
    [SerializeField] private float bobHeight = 0.2f;
    [SerializeField] private float bobSpeed = 2f;
    private Vector3 startPosition;

    private void Start() => startPosition = transform.position;

    private void Update()
    {
        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime, Space.World);
        Vector3 p = startPosition;
        p.y += Mathf.Sin(Time.time * bobSpeed) * bobHeight;
        transform.position = p;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        CrystalGameManager.Instance?.CollectCrystal();
        Destroy(gameObject);
    }
}