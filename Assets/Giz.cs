using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Giz : MonoBehaviour
{
    [SerializeField] private float _radius;
    [SerializeField] private Color _color;

    private void OnDrawGizmos()
    {
        Gizmos.color = _color;
        Gizmos.DrawWireSphere(transform.position, _radius);
    }


}
