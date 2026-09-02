using UnityEngine;
using UnityEngine.InputSystem;

public class CameraRig : MonoBehaviour
{
	[SerializeField] protected GameObject cameraTarget;
	[SerializeField] protected GameObject targetPivot;
	[SerializeField] protected GameObject cameraPivot;

	public Vector2 rotationSensitivity = Vector2.one;
	public float panSensitivity = 1.0f;
	protected float panSensitivityScale = 15.0f;
	protected float rotationSensitivityScale = 1.0f;
	public float cameraSnapiness = 1.0f;
	protected float cameraSnapinessScale = 60.0f;
	public float cameraSnapinessZoom = 1.0f;
	protected float cameraSnapinessZoomScale = 1.0f;
	public float cameraSnapinessRadians = 1.0f;
	protected float cameraSnapinessRadiansScale = 0.2f * 625.0f;

	// TODO: Allow this to be set by the game mode. Singularity games will need
	// smaller zoom outs than large mvtime games
	protected float minZoom = 1.0f;
	protected float maxZoom = 100.0f;

	protected float cameraZoom = 14.0f;

	protected bool isLocked;
	
	private void Awake()
	{

	}
	private void Update()
	{
		HandleMouseInput();
		MoveCameraTowardTarget();
	}
	/// <summary>
	/// Moves and Rotates the camera towards the target to smooth out jitteriness
	/// from user input
	/// </summary>
	public void MoveCameraTowardTarget()
	{
		Camera cam = Camera.main;
		if (cam == null) return;
		if (cameraTarget == null) return;
		if (targetPivot == null) return;

		cam.transform.localPosition = Vector3.MoveTowards(
			cam.transform.localPosition,
			cameraTarget.transform.localPosition, 
			cameraSnapinessZoom * cameraSnapinessZoomScale * Time.deltaTime);

		cameraPivot.transform.position = Vector3.MoveTowards(
			cameraPivot.transform.position,
			targetPivot.transform.position,
			cameraSnapiness * cameraSnapinessScale * Time.deltaTime);

		cameraPivot.transform.rotation = Quaternion.RotateTowards(
			cameraPivot.transform.rotation,
			cameraTarget.transform.rotation,
			cameraSnapinessRadians * cameraSnapinessRadiansScale * Time.deltaTime);
    }
	/// <summary>
	/// Virtual function for children class to handle mouse input specifically.
	/// Handles pan + zoom for Pivot Type, and orientation + speed for FPS type
	/// </summary>
	public virtual void HandleMouseInput()
	{	
	}
	/// <summary>
	/// Handles awsd equivalents as well as up and down. Should return if control
	/// manager is null
	/// </summary>
	public virtual void HandleTranslationInput()
	{
	}
	/// <summary>
	/// Handles functional inputs like focus, move to a players last move, etc.
	/// Should return if control manager is null
	/// </summary>
	public virtual void HandleFunctionInput()
	{
	}
}
