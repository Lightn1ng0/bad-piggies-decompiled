using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AtlasMaterials : MonoBehaviour
{
	public enum MaterialType
	{
		Normal = 0,
		Dimmed = 1,
		PartRender = 2,
		PartZ = 3,
		Gray = 4,
		Shiny = 5,
		Alpha = 6
	}

	private static AtlasMaterials _instance;

	[SerializeField]
	private Texture2D emptyTexture;

	[SerializeField]
	private GameObject loadingScreen;

	[SerializeField]
	private List<Material> normalMaterials;

	[SerializeField]
	private List<Material> dimmedRenderQueueMaterials;

	[SerializeField]
	private List<Material> renderQueueMaterials;

	[SerializeField]
	private List<Material> partQueueZMaterials;

	[SerializeField]
	private List<Material> grayMaterials;

	[SerializeField]
	private List<Material> shineMaterials;

	[SerializeField]
	private List<Material> alphaMaterials;

	private Dictionary<string, Material> cachedMaterialInstances;

	private Dictionary<int, List<Material>> materialInstances;

	private Dictionary<int, string> atlasMaterialReferencePaths = new Dictionary<int, string>
	{
		{ 0, "GUISystem/RefIngameAtlas" },
		{ 1, "GUISystem/RefIngameAtlas2" },
		{ 2, "GUISystem/RefIngameAtlas3" },
		{ 3, "GUISystem/RefMenuAtlas" },
		{ 4, "GUISystem/RefMenuAtlas2" }
	};

	public static AtlasMaterials Instance
	{
		get
		{
			if (_instance == null)
			{
				GameObject gameObject = Resources.Load<GameObject>("Utility/AtlasMaterials");
				if (gameObject != null)
				{
					GameObject gameObject2 = UnityEngine.Object.Instantiate(gameObject);
					UnityEngine.Object.DontDestroyOnLoad(gameObject2);
					_instance = gameObject2.GetComponent<AtlasMaterials>();
				}
			}
			return _instance;
		}
	}

	public static bool IsInstantiated
	{
		get
		{
			return _instance != null;
		}
	}

	public List<Material> NormalMaterials
	{
		get
		{
			return normalMaterials;
		}
	}

	public List<Material> DimmedRenderQueueMaterials
	{
		get
		{
			return dimmedRenderQueueMaterials;
		}
	}

	public List<Material> RenderQueueMaterials
	{
		get
		{
			return renderQueueMaterials;
		}
	}

	public List<Material> PartQueueZMaterials
	{
		get
		{
			return partQueueZMaterials;
		}
	}

	public List<Material> GrayMaterials
	{
		get
		{
			return grayMaterials;
		}
	}

	public List<Material> ShineMaterials
	{
		get
		{
			return shineMaterials;
		}
	}

	public List<Material> AlphaMaterials
	{
		get
		{
			return alphaMaterials;
		}
	}

	public static AtlasMaterials GetPrefabReference()
	{
		GameObject gameObject = Resources.Load<GameObject>("Utility/AtlasMaterials");
		return (!(gameObject != null)) ? null : gameObject.GetComponent<AtlasMaterials>();
	}

	public Material GetMaterial(Material source, MaterialType materialType)
	{
		if (source == null)
		{
			return null;
		}
		int num = -1;
		for (int num2 = normalMaterials.Count - 1; num2 >= 0; num2--)
		{
			if (source.name.StartsWith(normalMaterials[num2].name))
			{
				num = num2;
				break;
			}
		}
		if (num < 0)
		{
			return null;
		}
		switch (materialType)
		{
		case MaterialType.Normal:
			if (num < normalMaterials.Count)
			{
				return normalMaterials[num];
			}
			break;
		case MaterialType.Dimmed:
			if (num < dimmedRenderQueueMaterials.Count)
			{
				return dimmedRenderQueueMaterials[num];
			}
			break;
		case MaterialType.PartRender:
			if (num < renderQueueMaterials.Count)
			{
				return renderQueueMaterials[num];
			}
			break;
		case MaterialType.PartZ:
			if (num < partQueueZMaterials.Count)
			{
				return partQueueZMaterials[num];
			}
			break;
		case MaterialType.Gray:
			if (num < grayMaterials.Count)
			{
				return grayMaterials[num];
			}
			break;
		case MaterialType.Shiny:
			if (num < shineMaterials.Count)
			{
				return shineMaterials[num];
			}
			break;
		case MaterialType.Alpha:
			if (num < alphaMaterials.Count)
			{
				return alphaMaterials[num];
			}
			break;
		}
		return null;
	}

	private MaterialType GetMaterialTypeFromTexture(Material source)
	{
		if (normalMaterials.Contains(source))
		{
			return MaterialType.Normal;
		}
		if (dimmedRenderQueueMaterials.Contains(source))
		{
			return MaterialType.Dimmed;
		}
		if (renderQueueMaterials.Contains(source))
		{
			return MaterialType.PartRender;
		}
		if (partQueueZMaterials.Contains(source))
		{
			return MaterialType.PartZ;
		}
		if (grayMaterials.Contains(source))
		{
			return MaterialType.Gray;
		}
		if (shineMaterials.Contains(source))
		{
			return MaterialType.Shiny;
		}
		if (alphaMaterials.Contains(source))
		{
			return MaterialType.Alpha;
		}
		return MaterialType.Normal;
	}

	public Material GetCachedMaterialInstance(Material source, MaterialType materialType)
	{
		if (source == null)
		{
			return null;
		}
		if (cachedMaterialInstances == null)
		{
			cachedMaterialInstances = new Dictionary<string, Material>();
		}
		string materialKey = GetMaterialKey(source, materialType);
		if (cachedMaterialInstances.ContainsKey(materialKey))
		{
			return cachedMaterialInstances[materialKey];
		}
		Material material = CreateNewMaterialInstance(source, materialType);
		cachedMaterialInstances.Add(materialKey, material);
		AddMaterialInstance(material);
		return material;
	}

	private string GetMaterialKey(Material source, MaterialType materialType)
	{
		string empty = string.Empty;
		if (source.name.Contains("_"))
		{
			return string.Format("{0}_{1}", source.name.Split('_')[0], materialType.ToString());
		}
		return string.Format("{0}_{1}", source.name, materialType.ToString());
	}

	public void AddMaterialInstance(Material materialInstance)
	{
		if (materialInstance == null)
		{
			return;
		}
		if (materialInstances == null)
		{
			materialInstances = new Dictionary<int, List<Material>>();
		}
		int indexForMaterial = GetIndexForMaterial(materialInstance);
		if (indexForMaterial >= 0 && indexForMaterial < atlasMaterialReferencePaths.Count)
		{
			if (materialInstances.ContainsKey(indexForMaterial))
			{
				materialInstances[indexForMaterial].Add(materialInstance);
				return;
			}
			materialInstances.Add(indexForMaterial, new List<Material>());
			materialInstances[indexForMaterial].Add(materialInstance);
		}
	}

	public void RemoveMaterialInstance(Material materialInstance)
	{
		if (!(materialInstance == null))
		{
			if (materialInstances == null)
			{
				materialInstances = new Dictionary<int, List<Material>>();
			}
			int indexForMaterial = GetIndexForMaterial(materialInstance);
			if (indexForMaterial >= 0 && indexForMaterial < atlasMaterialReferencePaths.Count && materialInstances.ContainsKey(indexForMaterial))
			{
				materialInstances[indexForMaterial].Remove(materialInstance);
			}
		}
	}

	private int GetIndexForMaterial(Material source)
	{
		if (source != null)
		{
			for (int num = normalMaterials.Count - 1; num >= 0; num--)
			{
				if (source.mainTexture.name.StartsWith(normalMaterials[num].name))
				{
					return num;
				}
			}
		}
		return -1;
	}

	private Material CreateNewMaterialInstance(Material source, MaterialType materialType)
	{
		Material material = GetMaterial(source, materialType);
		if (material == null)
		{
			return null;
		}
		return new Material(material);
	}

	private IEnumerator OnApplicationPause(bool paused)
	{
		ReleaseTextureMemory(paused);
		yield return null;
	}

	public void ReloadTextureMemory()
	{
		ReleaseTextureMemory(false);
	}

	public void ReleaseTextureMemory()
	{
		ReleaseTextureMemory(true);
	}

	private void ReleaseTextureMemory(bool release)
	{
		SetEmptyAtlases(release);
		if (loadingScreen != null && WPFMonoBehaviour.hudCamera != null)
		{
			loadingScreen.transform.position = WPFMonoBehaviour.hudCamera.transform.position + Vector3.forward;
			loadingScreen.SetActive(release);
		}
		Resources.UnloadUnusedAssets();
		GC.Collect();
	}

	private void SetEmptyAtlases(bool setEmpty)
	{
		for (int i = 0; i < atlasMaterialReferencePaths.Count; i++)
		{
			Texture mainTexture = emptyTexture;
			if (!setEmpty && atlasMaterialReferencePaths[i] != null)
			{
				Material material = Resources.Load<Material>(atlasMaterialReferencePaths[i]);
				if (material != null)
				{
					mainTexture = material.mainTexture;
				}
			}
			if (i < normalMaterials.Count)
			{
				normalMaterials[i].mainTexture = mainTexture;
			}
			if (i < dimmedRenderQueueMaterials.Count)
			{
				dimmedRenderQueueMaterials[i].mainTexture = mainTexture;
			}
			if (i < renderQueueMaterials.Count)
			{
				renderQueueMaterials[i].mainTexture = mainTexture;
			}
			if (i < partQueueZMaterials.Count)
			{
				partQueueZMaterials[i].mainTexture = mainTexture;
			}
			if (i < grayMaterials.Count)
			{
				grayMaterials[i].mainTexture = mainTexture;
			}
			if (i < shineMaterials.Count)
			{
				shineMaterials[i].mainTexture = mainTexture;
			}
			if (i < alphaMaterials.Count)
			{
				alphaMaterials[i].mainTexture = mainTexture;
			}
			if (materialInstances != null && materialInstances.ContainsKey(i) && materialInstances[i] != null)
			{
				for (int j = 0; j < materialInstances[i].Count; j++)
				{
					materialInstances[i][j].mainTexture = mainTexture;
				}
			}
		}
	}
}
