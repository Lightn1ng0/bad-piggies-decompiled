using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Bundle : MonoBehaviour
{
	public enum BundleStatus
	{
		NotReady = 0,
		Ready = 1,
		Downloading = 2,
		DownloadFailed = 3,
		Checking = 4,
		CheckingFailed = 5,
		Loading = 6
	}

	private enum PathType
	{
		Unspecified = -1,
		WWW = 0,
		FileStream = 1,
		APK = 2
	}

	public class BundleObject
	{
		private string bundleId;

		private string bundleFileExtension;

		private string bundleLocation;

		private bool loadAtStart;
	
		private AssetBundle assetBundle;

		public string BundleFileName
		{
			get
			{
				return bundleId + "." + bundleFileExtension;
			}
		}

		public string BundleId
		{
			get
			{
				return bundleId;
			}
		}

		public string BundleFileExtension
		{
			get
			{
				return bundleFileExtension;
			}
		}

		public string BundleLocation
		{
			get
			{
				return bundleLocation;
			}
		}

		public bool LoadAtStart
		{
			get
			{
				return loadAtStart;
			}
		}

		public bool IsAssetBundleInMemory
		{
			get
			{
				return assetBundle != null;
			}
		}

		public AssetBundle LoadedAssetBundle
		{
			get
			{
				return assetBundle;
			}
		}

		public BundleObject(string newBundleId, string newBundleFileExtension, bool newLoadAtStart, string newBundleLocation = "")
		{
			bundleLocation = newBundleLocation;
			bundleId = newBundleId;
			bundleFileExtension = newBundleFileExtension;
			loadAtStart = newLoadAtStart;
		}

		public void SetBundleLocation(string newBundleLocation)
		{
			bundleLocation = newBundleLocation;
		}

		public void SetLoadedBundle(AssetBundle newAssetBundle)
		{
			assetBundle = newAssetBundle;
		}

		public void UnloadBundle(bool unloadAllObjects)
		{
			if (!(assetBundle == null))
			{
				assetBundle.Unload(unloadAllObjects);
				assetBundle = null;
			}
		}
	}

	public static Action AssetBundlesLoaded;

	public static Action AssetBundleLoadFailed;

	private static Bundle instance;

	private static Dictionary<string, BundleObject> bundleObjects;

	private bool showingErrorMsg;

	private int checkAssetBundleCount;

	public static bool checkingBundles;

	public static bool initialized;

	public static bool clearDownloadedAssetBundles;

	public List<LoadObject> assetBundles;

	public GameObject exitConfirmation;

	private GameObject errorMessageObject;

	public bool IsLoadingBundles
	{
		get
		{
			return checkingBundles;
		}
	}

	private void Awake()
	{
		if (instance == null)
		{
			instance = this;
			EventManager.Connect<LoadLevelEvent>(OnLoadLevelEvent);
			checkingBundles = true;

			OnLoginSuccess();
			DontDestroyOnLoad(gameObject);
		}
		else
		{
			Destroy(this);
		}
	}

	private void OnLoginSuccess()
	{
		if (SceneManager.GetActiveScene().name.Equals("SplashScreen"))
		{
			StartCoroutine(CheckAssetBundles());
		}
		else
		{
			StartCoroutine(DelayAssetChecking());
		}
	}

	private IEnumerator DelayAssetChecking()
	{
		while (!SceneManager.GetActiveScene().name.Equals("SplashScreen"))
		{
			yield return null;
		}
		yield return null;
		StartCoroutine(CheckAssetBundles());

	}

	private void OnDestroy()
	{
		if (this != instance)
		{
			return;
		}
		if (bundleObjects != null)
		{
			foreach (KeyValuePair<string, BundleObject> bundleObject in bundleObjects)
			{
				bundleObjects[bundleObject.Key].UnloadBundle(true);
			}
		}
		EventManager.Disconnect<LoadLevelEvent>(OnLoadLevelEvent);
		bundleObjects = null;
		initialized = false;
	}

	public static void UnloadAssetBundle(string bundleId, bool unloadAllLoadedObjects)
	{
		if (bundleObjects != null && bundleObjects.ContainsKey(bundleId) && bundleObjects[bundleId].IsAssetBundleInMemory)
		{
			bundleObjects[bundleId].UnloadBundle(unloadAllLoadedObjects);
		}
	}

	private IEnumerator CheckAssetBundles()
	{
		if (checkAssetBundleCount == 0)
		{
			bundleObjects = new Dictionary<string, BundleObject>();
		}
		initialized = false;
		checkAssetBundleCount++;
		List<string> checkForUpdate = new List<string>();
		for (int i = 0; i < assetBundles.Count; i++)
		{
			string bundleId = assetBundles[i].assetBundleId;
			BundleObject bo = null;
			bo = ((!bundleObjects.ContainsKey(bundleId)) ? new BundleObject(bundleId, "unity3d", assetBundles[i].loadAtStart, string.Empty) : bundleObjects[bundleId]);
			string downloadedPath = GameProgress.GetString(bundleId + "_path", string.Empty);
			if (!string.IsNullOrEmpty(downloadedPath) && File.Exists(downloadedPath))
			{
				checkForUpdate.Add(bo.BundleFileName);
				bo.SetBundleLocation(downloadedPath);
			}
			else
			{
				checkForUpdate.Add(bo.BundleFileName);
				GameProgress.DeleteKey(bundleId + "_path");
				string cachedHash = GameProgress.GetString(bundleId + "_cached_hash", string.Empty);
				string path;
				GetStreamingAssetsPath(bo.BundleFileName, out path, PathType.FileStream);
				if (!string.IsNullOrEmpty(cachedHash))
				{
					bo.SetBundleLocation(path);
				}
				else
				{
					using (WWW www = new WWW(path))
					{
						yield return www;
						if (string.IsNullOrEmpty(www.error))
						{
							bo.SetBundleLocation(path);
							www.assetBundle.Unload(true);
						}
					}
				}
			}
			if (!bundleObjects.ContainsKey(bundleId))
			{
				bundleObjects.Add(bundleId, bo);
			}
		}

		PostCheckAssetBundles();
		yield return null;
	}

	private void PostCheckAssetBundles()
	{
		int num3 = 0;
		int num4 = 0;
		foreach (KeyValuePair<string, BundleObject> bundleObject2 in bundleObjects)
		{
			if (bundleObject2.Value.LoadAtStart)
			{
				string bundleId = bundleObject2.Key;
				StartCoroutine(LoadAssetBundle(bundleId, delegate
				{
					BundleLoaded(bundleId);
				}));
				num4++;
			}
		}
		if (false)
		{
			StartCoroutine(ShowErrorMessage(num3 > 0));
			return;
		}
		checkingBundles = false;
		if (num4 == 0)
		{
			initialized = true;
		}
	}

	private IEnumerator LoadAssetBundle(string bundleId, Action onFinish)
	{
		if (bundleObjects == null || !bundleObjects.ContainsKey(bundleId))
		{
			yield break;
		}

		BundleObject bo = bundleObjects[bundleId];
		if (bo.IsAssetBundleInMemory)
		{
			onFinish?.Invoke();
			yield break;
		}

		string path = bo.BundleLocation;
		if (string.IsNullOrEmpty(path))
		{
			yield break;
		}

		if (path.StartsWith("file://"))
		{
			path = path.Substring("file://".Length);
		}

		AssetBundleCreateRequest request = AssetBundle.LoadFromFileAsync(path);
		yield return request;

		AssetBundle assetBundle = request.assetBundle;
		if (assetBundle == null)
		{
			UnityEngine.Debug.LogWarning("assetBundle == NULL Path: " + path);
			yield break;
		}

		assetBundle.name = bo.BundleId;
		bo.SetLoadedBundle(assetBundle);
		onFinish?.Invoke();
	}

	public static void LoadBundleAsync(string bundleId, Action onFinish = null)
	{
		if (!IsBundleLoaded(bundleId))
		{
			instance.StartCoroutine(instance.LoadAssetBundle(bundleId, onFinish));
		}
	}

	private IEnumerator ShowErrorMessage(bool isCriticalError)
	{
		if (showingErrorMsg)
		{
			yield break;
		}
		string errorPrefabName = string.Empty;
		errorPrefabName = ((!isCriticalError) ? "Prefabs/AssetLoadErrorText" : "Prefabs/AssetLoadCriticalErrorText");
		errorMessageObject = UnityEngine.Object.Instantiate(Resources.Load(errorPrefabName)) as GameObject;
		ButtonCallback bc = errorMessageObject.GetComponent<ButtonCallback>();
		if (bc != null)
		{
			if (isCriticalError)
			{
				bc.onOkCallback = TryDownloadingAssetsAgain;
			}
			else
			{
				bc.onOkCallback = OnContinueFromErrorMessage;
			}
		}
		yield return null;
		yield return null;
		showingErrorMsg = true;
	}

	private void OnContinueFromErrorMessage()
	{
		showingErrorMsg = false;
		checkingBundles = false;
		initialized = true;
	}

	private void TryDownloadingAssetsAgain()
	{
		showingErrorMsg = false;
		if (errorMessageObject != null)
		{
			UnityEngine.Object.Destroy(errorMessageObject);
		}
		StartCoroutine(CheckAssetBundles());
	}

	public static bool IsBundleLoaded(string bundleId)
	{
		return bundleObjects != null && bundleObjects.ContainsKey(bundleId) && bundleObjects[bundleId].IsAssetBundleInMemory;
	}

	public static bool HasBundle(string bundleId)
	{
		return bundleObjects != null && bundleObjects.ContainsKey(bundleId) && !string.IsNullOrEmpty(bundleObjects[bundleId].BundleLocation);
	}

	public static string GetAssetBundleID(int episodeIndex)
	{
		switch (episodeIndex)
		{
		default:
			return instance.assetBundles[0].assetBundleId;
		case 1:
			return instance.assetBundles[2].assetBundleId;
		case 2:
			return instance.assetBundles[3].assetBundleId;
		case 3:
			return instance.assetBundles[1].assetBundleId;
		case 4:
			return instance.assetBundles[4].assetBundleId;
		case 5:
			return instance.assetBundles[5].assetBundleId;
		}
	}

	public static T LoadObject<T>(string bundleId, string objectName)
	{
		if (string.IsNullOrEmpty(objectName))
		{
			return default(T);
		}
		if (string.IsNullOrEmpty(objectName))
		{
			return default(T);
		}
		if (bundleObjects == null)
		{
			return default(T);
		}
		if (!bundleObjects.ContainsKey(bundleId))
		{
			return default(T);
		}
		if (!bundleObjects[bundleId].IsAssetBundleInMemory)
		{
			return default(T);
		}
		T val;
		try
		{
			val = (T)Convert.ChangeType(bundleObjects[bundleId].LoadedAssetBundle.LoadAsset(objectName, typeof(T)), typeof(T));
		}
		catch (InvalidCastException)
		{
			val = default(T);
		}
		if (val == null)
		{
		}
		return val;
	}

	public static T LoadObject<T>(string objectName)
	{
		if (string.IsNullOrEmpty(objectName))
		{
			return default(T);
		}
		T val = default(T);
		foreach (KeyValuePair<string, BundleObject> bundleObject in bundleObjects)
		{
			val = LoadObject<T>(bundleObject.Key, objectName);
			if (!EqualityComparer<T>.Default.Equals(val, default(T)))
			{
				break;
			}
		}
		return val;
	}

	private bool GetStreamingAssetsPath(string bundleFileName, out string path, PathType pathType = PathType.WWW)
	{
		if (string.IsNullOrEmpty(bundleFileName))
		{
			path = string.Empty;
			return false;
		}
		path = Path.Combine(UnityEngine.Application.streamingAssetsPath, "AssetBundles/" + bundleFileName);
		if (pathType == PathType.WWW)
		{
			path = "file://" + path;
		}
		return true;
	}

	private void BundleLoaded(string bundleId)
	{
		int num = 0;
		int num2 = 0;
		foreach (KeyValuePair<string, BundleObject> bundleObject in bundleObjects)
		{
			if (bundleObject.Value.LoadAtStart)
			{
				num++;
			}
			if (bundleObject.Value.IsAssetBundleInMemory)
			{
				num2++;
			}
		}
		if (num == num2)
		{
			initialized = true;
			if (AssetBundlesLoaded != null)
			{
				AssetBundlesLoaded();
			}
		}
	}

	private void OnLoadLevelEvent(LoadLevelEvent data)
	{
		string levelName = data.levelName;
		bool flag = false;
		switch (levelName)
		{
		case "MainMenu":
		case "EpisodeSelection":
			flag = true;
			break;
		case "EpisodeSelectionLegacy":
			flag = true;
			break;
		}
		if (!flag)
		{
			return;
		}
		for (int i = 0; i < assetBundles.Count; i++)
		{
			if (assetBundles[i].assetBundleId.StartsWith("Episode"))
			{
				UnloadAssetBundle(assetBundles[i].assetBundleId, true);
			}
		}
	}

	private void Update()
	{
		if (showingErrorMsg && SceneManager.GetActiveScene().name.Equals("SplashScreen") && Input.GetKeyDown(KeyCode.Escape))
		{
			if (exitConfirmation == null)
			{
				exitConfirmation = UnityEngine.Object.Instantiate(Resources.Load("UI/ConfirmationPopup")) as GameObject;
			}
			if (exitConfirmation != null)
			{
				exitConfirmation.SetActive(true);
			}
		}
	}
}
