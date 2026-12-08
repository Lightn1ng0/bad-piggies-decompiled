using System;
using System.Collections;
using System.Collections.Generic;

public static class HashtableExtensions
{
	public static object[][] GetJaggedArray(this Hashtable hashtable)
	{
		object[][] array = new object[hashtable.Count][];
		int num = 0;
		foreach (object key in hashtable.Keys)
		{
			array[num] = new object[2];
			array[num][0] = key;
			array[num][1] = hashtable[key];
			num++;
		}
		return array;
	}

	public static void SetJaggedArray(this Hashtable hashtable, object[][] data)
	{
		hashtable.Clear();
		for (int i = 0; i < data.Length; i++)
		{
			if (data[i] != null && data[i].Length == 2 && data[i][0] != null && data[i][1] != null && !hashtable.ContainsKey(data[i][0]))
			{
				hashtable.Add(data[i][0], data[i][1]);
			}
		}
	}

	public static void ChangeKey(this Hashtable hashtable, object oldKey, object newKey)
	{
		if (hashtable.ContainsKey(oldKey))
		{
			object value = hashtable[oldKey];
			hashtable.Remove(oldKey);
			hashtable.Add(newKey, value);
		}
	}

	public static bool GetFreeKey(this Hashtable hashtable, Type enumType, out Enum freeKey)
	{
		string[] names = Enum.GetNames(enumType);
		freeKey = null;
		for (int i = 0; i < names.Length; i++)
		{
			bool flag = false;
			for (int j = 0; j < hashtable.Keys.Count; j++)
			{
				if (hashtable.ContainsKey(names[i]) || hashtable.ContainsKey(Enum.Parse(enumType, names[i])))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				freeKey = Enum.Parse(enumType, names[i]) as Enum;
				break;
			}
		}
		return freeKey != null;
	}

	public static void ChangeKey<TKey, TValue>(this Dictionary<TKey, TValue> dictionary, TKey oldKey, TKey newKey)
	{
		if (dictionary.ContainsKey(oldKey))
		{
			TValue value = dictionary[oldKey];
			dictionary.Remove(oldKey);
			dictionary.Add(newKey, value);
		}
	}
}
