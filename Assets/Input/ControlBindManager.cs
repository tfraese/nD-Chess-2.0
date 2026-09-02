using UnityEngine;
using UnityEngine.InputSystem;

public class ControlBindManager : MonoBehaviour
{
	public static ControlBindManager instance;

	[SerializeField] private InputActionAsset inputActions;
	private const string RebindSaveKey = "PlayerCustomBindings";


	public InputActionAsset GetInputActionAsset()
	{
		return inputActions;
	}

	// Boiler plate for loading and saving input actions for the player to define
	// their own controls if need be
	private void Awake()
	{
		if (instance == null)
		{
			instance = this;
			DontDestroyOnLoad(gameObject);
			LoadRebindOverrides();
		}
		else
		{
			Destroy(gameObject);
		}
    }

	private void OnEnable()
	{
		inputActions.Enable();
	}

	private void OnDisable()
	{
		inputActions.Disable();
	}

	public void SaveRebindOverrides()
	{
		string rebindsJson = inputActions.ToJson();
		PlayerPrefs.SetString(RebindSaveKey, rebindsJson);
		PlayerPrefs.Save();
	}

	public void LoadRebindOverrides()
	{
		if (PlayerPrefs.HasKey(RebindSaveKey))
		{
			string rebindsJson = PlayerPrefs.GetString(RebindSaveKey);
			inputActions.LoadBindingOverridesFromJson(rebindsJson);
		}
	}
	public void ResetAllBindingsToDefault()
	{
		foreach (var map in inputActions.actionMaps)
		{
			map.RemoveAllBindingOverrides();
		}
		PlayerPrefs.DeleteKey(RebindSaveKey);
	}
}
