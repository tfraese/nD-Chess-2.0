using TFraese;
using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(PanelRenderer))]
public class BoardEditor : MonoBehaviour
{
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

	int[] dimensions = new int[8];
	int dimensionCount = 2;

	private void OnEnable()
	{
		panelRenderer = GetComponent<PanelRenderer>();

		// Register for reload callback to ensure the tree and assets are fully loaded/reloaded
		panelRenderer.RegisterUIReloadCallback(OnUIReload);
	}

	private void OnDisable()
	{
		if (panelRenderer != null)
		{
			panelRenderer.UnregisterUIReloadCallback(OnUIReload);
		}
	}

	private void OnUIReload(PanelRenderer renderer, VisualElement rootElement)
	{
		// Get the Visual Tree Asset directly from the PanelRenderer component
		VisualTreeAsset treeAsset = renderer.visualTreeAsset;

		if (treeAsset != null)
		{
			Debug.Log($"Loaded VisualTreeAsset: {treeAsset.name}", treeAsset);
		}
		else
		{
			Debug.LogWarning("No VisualTreeAsset assigned to the PanelRenderer.", renderer.gameObject);
		}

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
	void OnDimensionChanged(int index, int value)
	{
		if (index < dimensions.Length)
		{
			dimensions[index] = value;
		}
	}
	void OnDimensionCountChanged(ChangeEvent<int> evt)
	{
		SetDimensionSize(evt.newValue);
	}
	void SetDimensionSize(int value)
	{
		dimensionCount = value;
	}

	private void OnGenerateClicked()
	{
		Debug.Log("Generate Button Clicked");
		GetDimensions();
	}
	private void OnClearClicked()
	{
		Debug.Log("Clear Button Clicked");
	}

	public int[] GetDimensions()
	{
		int[] result = new int[dimensionCount];
		System.Array.Copy(dimensions, result, dimensionCount);
		Debug.Log(Arrays.ToString(result));
		return result;
	}

}