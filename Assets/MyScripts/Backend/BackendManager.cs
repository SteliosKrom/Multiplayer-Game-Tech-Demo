using System.Collections;
using MyScripts.Enums;
using UnityEngine;
using UnityEngine.Networking;

namespace MyScripts.Backend
{
    public class BackendManager : MonoBehaviour
    {
        private const string BASE_URL = "http://localhost:3000";
        
        private RegisterData _registerData;
        
        private HttpMethod _httpMethod;
        
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        private void Start()
        {
            StartCoroutine(SendRequest("/api/health", HttpMethod.Get, null));
            RegisterUser("Stelios", "12345678");
        }

        private void RegisterUser(string username, string password)
        {
            _registerData = new RegisterData(username, password);
            string json = JsonUtility.ToJson(_registerData);
            Debug.Log(json);
            StartCoroutine(SendRequest("/api/auth/register", HttpMethod.Post, json));
        }
        
        // ReSharper disable Unity.PerformanceAnalysis
        private IEnumerator SendRequest(string url, HttpMethod httpMethod, string reqBody)
        {
            UnityWebRequest request = new UnityWebRequest(BASE_URL + url,  httpMethod.ToString());

            if (!string.IsNullOrEmpty(reqBody))
            {
                byte[] bytes = System.Text.Encoding.UTF8.GetBytes(reqBody);
                request.uploadHandler = new UploadHandlerRaw(bytes);
                request.SetRequestHeader("Content-Type", "application/json");
            }
            
            request.downloadHandler = new DownloadHandlerBuffer();
            yield return request.SendWebRequest();
            
            Debug.Log(request.result == UnityWebRequest.Result.Success ? 
                request.downloadHandler.text : request.responseCode);
        }
    }
}
