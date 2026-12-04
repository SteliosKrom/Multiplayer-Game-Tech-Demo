using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

namespace MyScripts
{
    public class ConnectBackend : MonoBehaviour
    {
        private const string BASE_URL =  "http://localhost:3000";
        
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        private void Start()
        {
            StartCoroutine(CheckServerConnection());
        }

        // ReSharper disable Unity.PerformanceAnalysis
        private IEnumerator CheckServerConnection()
        {
            UnityWebRequest request = UnityWebRequest.Get(BASE_URL);
            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                Debug.Log(request.downloadHandler.text);
            }
            else
            {
                Debug.Log(request.error);
            }
        }
    }
}
