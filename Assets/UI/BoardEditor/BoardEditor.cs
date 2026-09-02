using TFraese;
using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(PanelRenderer))]
public class BoardEditor : MonoBehaviour
{
	public PreviewMesh previewMesh;

	private PanelRenderer panelRenderer;
	private Button generateButton;
	private Button clearButton;

	private SliderInt dimensionsSlider;
	private SliderInt dimensionSliderX;
	private SliderInt dimensionSliderY;
	private SliderInt dimensionSliderZ;
	private SliderInt dimensionSliderW;
	private SliderInt dimensionSliderU;
	private SliderInt dimensionSliderV;
	private SliderInt dimensionSliderA;
	private SliderInt dimensionSliderB;
	private Slider extrusionThicknessSlider;

	int[] dimensions = new int[8];
	Vector3[] offsets = new Vector3[8]
	{
		Vector3.right * 1.0f,
		Vector3.forward * 1.0f,
		Vector3.up * 4.0f,
		Vector3.forward * 12.0f,
		Vector3.right * 12.0f,
		Vector3.up * 12.0f,
		Vector3.forward * 128.0f,
		Vector3.right * 128.0f
	};

	int dimensionCount = 2;

	// boiler plate event stuff
	private void OnEnable()
	{
		panelRenderer = GetComponent<PanelRenderer>();

		// Register for reload callback to ensure the tree and assets are fully loaded/reloaded
		panelRenderer.RegisterUIReloadCallback(OnUIReload);
	}

	// boiler plate event stuff
	private void OnDisable()
	{
		if (panelRenderer != null)
		{
			panelRenderer.UnregisterUIReloadCallback(OnUIReload);
		}
	}

	// Actual UI code
	private void OnUIReload(PanelRenderer renderer, VisualElement rootElement)
	{
		// Get the Visual Tree Asset directly from the PanelRenderer component
		VisualTreeAsset treeAsset = renderer.visualTreeAsset;

		// This is worth logging, at least for now
		if (treeAsset != null)
		{
			Debug.Log($"Loaded VisualTreeAsset: {treeAsset.name}", treeAsset);
		}
		else
		{
			Debug.LogWarning("No VisualTreeAsset assigned to the PanelRenderer.", renderer.gameObject);
		}

		// Grab all the sliders and buttons and stuff we need
		generateButton = rootElement.Q<Button>("GenerateButton");
		clearButton = rootElement.Q<Button>("ClearButton");
		dimensionsSlider = rootElement.Q<SliderInt>("DimensionsSlider");
		dimensionSliderX = rootElement.Q<SliderInt>("DimensionSliderX");
		dimensionSliderY = rootElement.Q<SliderInt>("DimensionSliderY");
		dimensionSliderZ = rootElement.Q<SliderInt>("DimensionSliderZ");
		dimensionSliderW = rootElement.Q<SliderInt>("DimensionSliderW");
		dimensionSliderU = rootElement.Q<SliderInt>("DimensionSliderU");
		dimensionSliderV = rootElement.Q<SliderInt>("DimensionSliderV");
		dimensionSliderA = rootElement.Q<SliderInt>("DimensionSliderA");
		dimensionSliderB = rootElement.Q<SliderInt>("DimensionSliderB");
		extrusionThicknessSlider = rootElement.Q<Slider>("SolidifyThicknessSlider");

		// Send update messages based on changed slider values
		if (dimensionsSlider != null)
		{
			dimensionsSlider.RegisterCallback<ChangeEvent<int>>(OnDimensionCountChanged);
			SetDimensionSize(dimensionsSlider.value);
		}
		if (dimensionSliderX != null)
		{
			dimensionSliderX.RegisterCallback<ChangeEvent<int>>(xDimChanged);
			OnDimensionChanged(0, dimensionSliderX.value);
		}
		if (dimensionSliderY != null)
		{
			dimensionSliderY.RegisterCallback<ChangeEvent<int>>(yDimChanged);
			OnDimensionChanged(1, dimensionSliderY.value);
		}
		if (dimensionSliderZ != null)
		{
			dimensionSliderZ.RegisterCallback<ChangeEvent<int>>(zDimChanged);
			OnDimensionChanged(2, dimensionSliderZ.value);
		}
		if (dimensionSliderW != null)
		{
			dimensionSliderW.RegisterCallback<ChangeEvent<int>>(wDimChanged);
			OnDimensionChanged(3, dimensionSliderW.value);
		}
		if (dimensionSliderU != null)
		{
			dimensionSliderU.RegisterCallback<ChangeEvent<int>>(uDimChanged);
			OnDimensionChanged(4, dimensionSliderU.value);
		}
		if (dimensionSliderV != null)
		{
			dimensionSliderV.RegisterCallback<ChangeEvent<int>>(vDimChanged);
			OnDimensionChanged(5, dimensionSliderV.value);
		}
		if (dimensionSliderA != null)
		{
			dimensionSliderA.RegisterCallback<ChangeEvent<int>>(aDimChanged);
			OnDimensionChanged(6, dimensionSliderA.value);
		}
		if (dimensionSliderB != null)
		{
			dimensionSliderB.RegisterCallback<ChangeEvent<int>>(bDimChanged);
			OnDimensionChanged(7, dimensionSliderB.value);
		}
		if (extrusionThicknessSlider != null)
		{
			extrusionThicknessSlider.RegisterCallback<ChangeEvent<float>>(ExtrusionThicknessChanged);
		}

		// send updates based on button clicks
		if (generateButton != null)
		{
			generateButton.clicked -= OnGenerateClicked;
			generateButton.clicked += OnGenerateClicked;
		}
		if (clearButton != null)
		{
			clearButton.clicked -= OnGenerateClicked;
			clearButton.clicked += OnGenerateClicked;
		}

	}

	// Wrappers for OnDimensionChanged with some hard coded values based on index
	// TODO: add some constants to make this more readable
	void xDimChanged(ChangeEvent<int> evt)
	{
		OnDimensionChanged(0, evt.newValue);
	}
	void yDimChanged(ChangeEvent<int> evt)
	{
		OnDimensionChanged(1, evt.newValue);
	}
	void zDimChanged(ChangeEvent<int> evt)
	{
		OnDimensionChanged(2, evt.newValue);
	}
	void wDimChanged(ChangeEvent<int> evt)
	{
		OnDimensionChanged(3, evt.newValue);
	}
	void uDimChanged(ChangeEvent<int> evt)
	{
		OnDimensionChanged(4, evt.newValue);
	}
	void vDimChanged(ChangeEvent<int> evt)
	{
		OnDimensionChanged(5, evt.newValue);
	}
	void aDimChanged(ChangeEvent<int> evt)
	{
		OnDimensionChanged(6, evt.newValue);
	}
	void bDimChanged(ChangeEvent<int> evt)
	{
		OnDimensionChanged(7, evt.newValue);
	}

	/// <summary>
	/// Actual function that calls the UpdatePreviewMesh() method. Called by
	/// {axis label}DimChanged wrappers to update specific dimension's
	/// bounds
	/// </summary>
	void OnDimensionChanged(int index, int value)
	{
		if (index < dimensions.Length)
		{
			dimensions[index] = value;
		}
		UpdatePreviewMesh();
	}
	/// <summary>
	/// Calls UpdatePreviewMesh(), called when the thickness slider changes
	/// </summary>
	void ExtrusionThicknessChanged(ChangeEvent<float> evt)
	{
		UpdatePreviewMesh();
	}
	/// <summary>
	/// Called when the dimension count slider changes, calls SetDimensionSize
	/// which in turn calls UpdatePreviewMesh()
	/// </summary>
	void OnDimensionCountChanged(ChangeEvent<int> evt)
	{
		SetDimensionSize(evt.newValue);
	}
	/// <summary>
	/// Update the number of dimensions the board has and the preview mesh
	/// </summary>
	void SetDimensionSize(int value)
	{
		dimensionCount = value;
		UpdatePreviewMesh();
	}

	// Not implemented yet TODO implement logic here
	private void OnGenerateClicked()
	{
		Debug.Log("Generate Button Clicked");
		GetDimensions();
	}
	private void OnClearClicked()
	{
		Debug.Log("Clear Button Clicked");
	}

	/// <summary>
	/// Returns a clone of the dimension array stored in this class
	/// </summary>
	public int[] GetDimensions()
	{
		int[] result = new int[dimensionCount];
		System.Array.Copy(dimensions, result, dimensionCount);
		return result;
	}
	/// <summary>
	/// Returns a clone of the offsets array stored in this class
	/// </summary>
	public Vector3[] GetOffsets()
	{
		Vector3[] result = new Vector3[dimensionCount];
		System.Array.Copy(offsets, result, dimensionCount);
		return result;
	}
	/// <summary>
	/// Generates the mesh according to slider parameters of the UI panel
	/// </summary>
	private void UpdatePreviewMesh()
	{
		if (previewMesh != null)
		{
			int[] dimensions = GetDimensions();
			
			previewMesh.UpdateBoard(GetDimensions(), GetOffsets(), extrusionThicknessSlider.value);
		}
	}

}