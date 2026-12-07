using System.Collections;
using MyScripts.Enums;
using UnityEngine;
using UnityEngine.Networking;

namespace MyScripts.Backend
{
    public class BackendManager : MonoBehaviour
    {
        private const string BASE_URL = "http://localhost:3000";
        private string _jwtToken;
        
        private RegisterData _registerData;
        private LoginData _loginData;
        
        private HttpMethod _httpMethod;
        
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        private void Start()
        {
            LoginUser("Stelios", "12345678");
        }

        private void RegisterUser(string username, string password)
        {
            _registerData = new RegisterData(username, password);
            string json = JsonUtility.ToJson(_registerData);
            Debug.Log(json);
            StartCoroutine(SendRequest("/api/auth/register", HttpMethod.Post, json));
        }

        private void LoginUser(string username, string password)
        {
            _loginData = new LoginData(username, password);
            string json = JsonUtility.ToJson(_loginData);
            Debug.Log(json);
            StartCoroutine(SendRequest("/api/auth/login", HttpMethod.Post, json));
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
            
            if (request.result == UnityWebRequest.Result.Success 
                ||  request.result == UnityWebRequest.Result.ProtocolError)
            {
                if (url == "/api/auth/register")
                {
                    BackendResponse registerResponse = JsonUtility.FromJson<BackendResponse>(request.downloadHandler.text);
                    
                    if (registerResponse.Status == "OK")
                        Debug.Log("Registered Successfully: " + registerResponse.Message);
                    else
                        Debug.Log("Registered Failed:  " + registerResponse.Message);
                    
                }
                else if (url == "/api/auth/login")
                {
                    LoginResponse loginResponse = JsonUtility.FromJson<LoginResponse>(request.downloadHandler.text);

                    if (loginResponse.Status == "OK")
                    {
                        _jwtToken = loginResponse.Token;
                        Debug.Log("Login Successful: " + loginResponse.Message);
                    }
                    else
                    {
                        Debug.Log("Login Failed: " + loginResponse.Message);
                    }
                }
            }
            else
            {
                Debug.Log(request.error);
            }
        }
    }
}
