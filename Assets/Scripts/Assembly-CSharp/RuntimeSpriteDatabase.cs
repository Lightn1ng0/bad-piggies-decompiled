using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;

public class RuntimeSpriteDatabase : Singleton<RuntimeSpriteDatabase>
{
	public const string AssetPath = "GUISystem/SpriteDatabase";

	public const string SpriteFilePath = "Resources/GUISystem/Sprites.txt";

	public const string SpriteMappingFilePath = "Resources/GUISystem/SpriteMapping.txt";

	public const string SpriteResourcePath = "GUISystem/Sprites";

	public const string SpriteMappingResourcePath = "GUISystem/SpriteMapping";

	public const string SpriteAssetPath = "Assets/Resources/GUISystem/Sprites.txt";

	public const string SpriteMappingAssetPath = "Assets/Resources/GUISystem/SpriteMapping.txt";

	private Dictionary<string, SpriteData> m_data;

	private void Awake()
	{
		UnityEngine.Object.DontDestroyOnLoad(this);
		Singleton<RuntimeSpriteDatabase>.instance = this;
	}

	public void SetData(List<SpriteData> data)
	{
		if (m_data != null)
		{
			m_data.Clear();
		}
		else
		{
			m_data = new Dictionary<string, SpriteData>();
		}
		foreach (SpriteData datum in data)
		{
			m_data[datum.id] = datum;
		}
	}

	public SpriteData Find(string id)
	{
		if (m_data == null)
		{
			Load();
		}
		SpriteData value = null;
		m_data.TryGetValue(id, out value);
		return value;
	}

	private void Load()
	{
		List<SpriteData> data = new List<SpriteData>();
		Load(data);
		m_data = new Dictionary<string, SpriteData>();
		SetData(data);
	}

	public void Load(List<SpriteData> data)
	{
		data.Clear();
		TextAsset textAsset = (TextAsset)Resources.Load("GUISystem/Sprites", typeof(TextAsset));
		using (MemoryStream stream = new MemoryStream(textAsset.bytes, false))
		{
			using (StreamReader streamReader = new StreamReader(stream, Encoding.UTF8))
			{
				string text = streamReader.ReadToEnd();
				char[] separator = new char[1] { '\n' };
				string[] array = text.Split(separator);
				string[] array2 = array;
				foreach (string text2 in array2)
				{
					char[] separator2 = new char[1] { '\t' };
					string[] array3 = text2.Split(separator2, StringSplitOptions.RemoveEmptyEntries);
					if (array3.Length == 14)
					{
						string text3 = array3[1].Substring(1, array3[1].Length - 2);
						string materialId = array3[2];
						SpriteData item = new SpriteData(array3[0], text3, materialId, null, int.Parse(array3[3]), int.Parse(array3[4]), int.Parse(array3[5]), int.Parse(array3[6]), int.Parse(array3[7]), int.Parse(array3[8]), int.Parse(array3[9]), int.Parse(array3[10]), int.Parse(array3[11]), int.Parse(array3[12]), int.Parse(array3[13]), 0, string.Empty, default(Rect));
						data.Add(item);
					}
					else if (array3.Length == 15)
					{
						string text4 = array3[1].Substring(1, array3[1].Length - 2);
						string materialId2 = array3[2];
						SpriteData item2 = new SpriteData(array3[0], text4, materialId2, null, int.Parse(array3[3]), int.Parse(array3[4]), int.Parse(array3[5]), int.Parse(array3[6]), int.Parse(array3[7]), int.Parse(array3[8]), int.Parse(array3[9]), int.Parse(array3[10]), int.Parse(array3[11]), int.Parse(array3[12]), int.Parse(array3[13]), int.Parse(array3[14]), string.Empty, default(Rect));
						data.Add(item2);
					}
				}
			}
		}
		textAsset = (TextAsset)Resources.Load("GUISystem/SpriteMapping", typeof(TextAsset));
		using (MemoryStream stream2 = new MemoryStream(textAsset.bytes, false))
		{
			using (StreamReader streamReader2 = new StreamReader(stream2, Encoding.UTF8))
			{
				string text5 = streamReader2.ReadToEnd();
				char[] separator3 = new char[1] { '\n' };
				char[] separator4 = new char[1] { '\t' };
				string[] array4 = text5.Split(separator3, StringSplitOptions.RemoveEmptyEntries);
				foreach (string text6 in array4)
				{
					string[] array5 = text6.Split(separator4, StringSplitOptions.RemoveEmptyEntries);
					if (array5.Length != 5)
					{
						continue;
					}
					string text7 = array5[0];
					float x = float.Parse(array5[1], CultureInfo.InvariantCulture);
					float y = float.Parse(array5[2], CultureInfo.InvariantCulture);
					float width = float.Parse(array5[3], CultureInfo.InvariantCulture);
					float height = float.Parse(array5[4], CultureInfo.InvariantCulture);
					Rect uv = new Rect(x, y, width, height);
					for (int k = 0; k < data.Count; k++)
					{
						if (data[k].id == text7)
						{
							data[k].uv = uv;
							break;
						}
					}
				}
			}
		}
	}
}
