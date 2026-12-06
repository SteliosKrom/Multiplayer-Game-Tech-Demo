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
            
            if (request.result == UnityWebRequest.Result.Success)
            {
                BackendResponse response = JsonUtility.FromJson<BackendResponse>(request.downloadHandler.text);

                if (response.Status == "OK")
                    Debug.Log("Registered Successfully: " + response.Message);
                else
                    Debug.Log("Registered Failed:  " + response.Message);
                
                switch (request.responseCode)
                {
                    case 201:
                    case 400:
                    case 409:
                    case 500:
                        Debug.Log(response.Message);
                        break;
                    default:
                        Debug.Log("Unexpected response code: " + request.responseCode);
                        break;
                }
            }
            else
            {
                Debug.Log(request.error);
            }
        }
    }
}
