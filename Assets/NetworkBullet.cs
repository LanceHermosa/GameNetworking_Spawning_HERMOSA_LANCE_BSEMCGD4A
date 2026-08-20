using UnityEngine;
using Unity.Netcode;

public class NetworkBullet : NetworkBehaviour
{
    [SerializeField] private float speed = 25f;
    [SerializeField] private float lifeTime = 3f;
    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public override void OnNetworkSpawn()
    {
        Debug.Log($"BULLET SPAWNED - IsServer: {IsServer}, HasAuthority: {HasAuthority}");

        if (IsServer)
        {
            rb.linearVelocity = transform.forward * speed;
            Invoke(nameof(DespawnBullet), lifeTime);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!IsServer) return;

        Debug.Log($"({NetworkObjectId}) BULLET: Hit: {collision.gameObject.name}");
        DespawnBullet();
    }

    private void DespawnBullet()
    {
        if (IsServer && NetworkObject != null && NetworkObject.IsSpawned)
        {
            NetworkObject.Despawn(true); 
        }
    }
}