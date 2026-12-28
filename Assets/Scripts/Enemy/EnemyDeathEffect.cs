using System;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Enemy
{
    public class EnemyDeathEffect : MonoBehaviour
    {

        [SerializeField] private GameObject _gearPrefab;

        [SerializeField] [Range(1,10)] private int _gearCount = 4;
        [SerializeField] private float _explosionForce = 5f;
        [SerializeField] private float _upwardForce = 3f;
        [SerializeField] private float _spawnRadius = 0.3f;



        internal void Play(Vector3 position)
        {
            for (int i = 0; i < _gearCount; i++)
            {
                Vector3 spawnPosition = position + Random.insideUnitSphere * _spawnRadius;
                
                GameObject gear = Instantiate(_gearPrefab, spawnPosition, Random.rotation);
                
                Rigidbody rb = gear.GetComponent<Rigidbody>();

                if (rb == null)
                {
                    continue;
                }
                
                Vector3 direction = Random.insideUnitSphere;
                direction.y = Mathf.Abs(direction.y);
                
                direction.Normalize();
                
                Vector3 force = direction * _explosionForce;
                force.y += _upwardForce;

                rb.AddForce(force, ForceMode.Impulse);

                rb.AddTorque(
                    Random.insideUnitSphere * 5f,
                    ForceMode.Impulse
                );
            }
        }
    }
}
