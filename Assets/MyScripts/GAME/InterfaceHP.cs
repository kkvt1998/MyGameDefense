using UnityEngine;

public interface interfaceHP
{
    bool IsDead { get; }

    Transform GetTransform();

    void TakeDamage(float damage);
}