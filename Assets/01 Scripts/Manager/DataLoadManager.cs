using Newtonsoft.Json;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

public class DataLoadManager : Singleton<DataLoadManager>
{
    public string SerializeToJson<T>(T data)
    {
        return JsonConvert.SerializeObject(data, Formatting.Indented);
    }

    public T DeserializeFromJson<T>(string json)
    {
        T obj = JsonConvert.DeserializeObject<T>(json);
        return obj;
    }

    public async Task<T> LoadJsonAsync<T>(string address)
    {
        var handle = Addressables.LoadAssetAsync<TextAsset>(address);
        TextAsset jsonAsset = await handle.Task;

        Debug.Log(jsonAsset.text);
        T data = DeserializeFromJson<T>(jsonAsset.text);

        Addressables.Release(handle);
        return data;
    }

    public async Task SaveJsonAsync<T>(string fileName, T data)
    {
        if (!fileName.Contains(".json"))
        {
            fileName += ".json";
        }
        string path = $"{Application.persistentDataPath}/{fileName}";

        string json = SerializeToJson<T>(data);

        using (StreamWriter sw = new StreamWriter(path, false))
        {
            await sw.WriteAsync(json);
        }

        Debug.Log($"Json 저장 완료: {path}");
    }


}
