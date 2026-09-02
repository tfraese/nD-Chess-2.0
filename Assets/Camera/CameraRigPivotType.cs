using UnityEngine;
using UnityEngine.InputSystem;

public class CameraRigPivotType : CameraRig
{
	private Transform pivot;

	private InputActionAsset inputAsset;
	private InputAction _orbitAction;
	private InputAction _enableOrbitAction;
	private InputAction _panAction;
	private InputAction _enablePanAction;

	bool orbitPanMutex = true;
	bool requireEnablePan = true;

	bool isOrbitMouse = true;
	bool isPanMouse = true;

	private void Start()
	{
		// get all the input from our custom control binds
		inputAsset = ControlBindManager.instance.GetInputActionAsset();
		_orbitAction = inputAsset.FindAction("Orbit");
		_enableOrbitAction = inputAsset.FindAction("Enable Orbit");
		_panAction = inputAsset.FindAction("Pan");
		_enablePanAction = inputAsset.FindAction("Enable Pan");
	}

	public override void HandleMouseInput()
	{
		// perform some safety checks, then get the pivot from the child transforms
		if (this.transform.childCount == 0) return;

		// pivot needs to be first child of the main camera rig. We know it exists
		// because we checked above, and any child will have a transform.
		if (pivot == null) pivot = this.transform.GetChild(0);

		// perform a safety check on the main camera as well. We will be manipulating
		// the camera's position directly for now.
		Camera mainCamera = Camera.main;
		if (mainCamera == null) return;

		// Control binding safety check
		if (ControlBindManager.instance == null) return;
		ControlBindManager input = ControlBindManager.instance;


		// get mouse values. Scroll is stored in y component
		Vector2 orbitData = Vector2.zero;
		bool enableOrbitData = false;
		Vector2 panData = Vector2.zero;
		bool enablePanData = false;


		if (_orbitAction != null) orbitData = _orbitAction.ReadValue<Vector2>();
		if (_enableOrbitAction != null) enableOrbitData = _enableOrbitAction.ReadValue<float>() > 0.2f;
		if (_panAction != null) panData = _panAction.ReadValue<Vector2>();
		if (_enablePanAction != null) enablePanData = _enablePanAction.ReadValue<float>() > 0.2f;


		// basically on mouse and keyboard, pan and orbit are mutually exclusive
		// since they read from the same instance. Only orbit if we aren't
		// panning, but skip that if we aren't mutually exclusive
		bool isOrbit = enableOrbitData && (!orbitPanMutex || !enablePanData);
		
		// on controller sometimes we might not need to have a modifier to pan.
		// TODO: There's gotta be a better way to do this
		bool isPan = (enablePanData && (!isPanMouse || enableOrbitData) ) || !requireEnablePan;


		Debug.Log($"pan Data: {panData}");
		Debug.Log($"orbit Data: {orbitData}");
		Debug.Log($"enable Orbit Data: {enableOrbitData}");
		Debug.Log($"enable Pan Data: {enablePanData}");
		Debug.Log($"is Orbit: {isOrbit}");
		Debug.Log($"is Pan: {isPan}");



		if ((isPan && isPanMouse) || (isOrbit && isOrbitMouse))
		{
			Cursor.lockState = CursorLockMode.Locked;
			Cursor.visible = false;
		}
		else
		{
			Cursor.lockState = CursorLockMode.None;
			Cursor.visible = true;
		}
		if (isOrbit)
		{
			pivot.transform.Rotate(0, orbitData.x * rotationSensitivity.x * rotationSensitivityScale, 0, Space.World);
			pivot.transform.Rotate(-orbitData.y * rotationSensitivity.y * rotationSensitivityScale, 0, 0, Space.Self);
		}
		if (isPan)
		{
			float sensitivity = panSensitivity * panSensitivityScale * Time.deltaTime;
			Vector3 camRight = Camera.main.transform.right;
			Vector3 camUp = Camera.main.transform.up;
			targetPivot.transform.Translate(-camRight * panData.x * sensitivity + -camUp * panData.y * sensitivity, Space.World);
		}


	}
}
