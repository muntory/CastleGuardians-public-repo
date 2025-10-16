using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestDataManager : MonoBehaviour
{
    
    // Update is called once per frame
    async void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            List<DataTest> dataTest = await DataLoadManager.Instance.LoadJsonAsync<List<DataTest>>("testXlsx");
            if (dataTest != null)
            {
                Debug.Log($"{dataTest[0].Level} {dataTest[0].Name}");
            }

            await DataLoadManager.Instance.SaveJsonAsync<List<DataTest>>("test", dataTest);

            DataLoadManager.Instance.RegisterTable<DataTest>(dataTest);

            var data = DataLoadManager.Instance.GetData<DataTest>(123);
            if (data != null)
            {
                Debug.Log("data is alive");
                Debug.Log($"{data.ID}: {data.Name}");
            }
        }

        
    }
}
