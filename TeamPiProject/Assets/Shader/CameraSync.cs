using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraSync : MonoBehaviour
{
    private Camera _camera;
    [SerializeField] private Camera _target;

	private void Awake()
	{
		_camera = GetComponent<Camera>(); 
	}

	private void Update()
	{
		_camera.fieldOfView = _target.fieldOfView;
		_camera.transform.position = _target.transform.position;
		_camera.transform.rotation = _target.transform.rotation;
	}
}
