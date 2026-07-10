using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private GameObject _target;
    [SerializeField] private float _followSpeed = 1f;
    [SerializeField] private float _rotationSpeed = 1f;

    private Vector3 _offset;
    // Start is called before the first frame update
    void Start()
    {
        _offset = transform.position - _target.transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 desiredPosition = _target.transform.position + _target.transform.forward * _offset.z + _target.transform.up*_offset.y + _target.transform.right*_offset.x;
        Vector3 smoothnessPossition = Vector3.Lerp(transform.position, desiredPosition, _followSpeed * Time.deltaTime);
        transform.position = smoothnessPossition;
        //Quaternion desiredRotation = Quaternion.LookRotation(_target.transform.position - transform.position, Vector3.up);
        //transform.rotation = Quaternion.Slerp(transform.rotation, desiredRotation, _rotationSpeed * Time.deltaTime);
    }
}
