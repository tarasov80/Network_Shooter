using System;
using UnityEngine;

public abstract class Gun : MonoBehaviour
{
    public Action shoot;

    [SerializeField] protected Bullet _bulletPrefab;

}
