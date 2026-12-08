using System.Collections;
using MyScripts.Enums;
using UnityEngine;
using UnityEngine.Networking;

namespace MyScripts.Backend
{
    public class BackendManager : MonoBehaviour
    {
        private const string BASE_URL = "http://localhost:3000";
        
        private const string REGISTER_URL = "/api/auth/register";
        private const string LOGIN_URL = "/api/auth/login";
        private const string PROFILE_URL = "/api/auth/profile";
        
        private string _jwtToken;

        private RegisterData _registerData;
        private LoginData _loginData;
        private UserData _userData;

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
            StartCoroutine(SendRequest(REGISTER_URL, HttpMethod.Post, json));
        }

        private void LoginUser(string username, string password)
        {
            _loginData = new LoginData(username, password);
            string json = JsonUtility.ToJson(_loginData);
            StartCoroutine(SendRequest(LOGIN_URL, HttpMethod.Post, json));
        }

        private void GetUserProfile()
        {
            if (string.IsNullOrEmpty(_jwtToken))
                return;
            
            StartCoroutine(SendRequest(PROFILE_URL, HttpMethod.Get, null));
        }

        // ReSharper disable Unity.PerformanceAnalysis
        private IEnumerator SendRequest(string url, HttpMethod httpMethod, string reqBody)
        {
            UnityWebRequest request = new UnityWebRequest(BASE_URL + url, httpMethod.ToString());

            if (!string.IsNullOrEmpty(reqBody))
            {
                byte[] bytes = System.Text.Encoding.UTF8.GetBytes(reqBody);
                request.uploadHandler = new UploadHandlerRaw(bytes);
                request.SetRequestHeader("Content-Type", "application/json");
            }

            if (url == PROFILE_URL)
            {
                request.SetRequestHeader("Authorization", "Bearer " + _jwtToken);
            }

            request.downloadHandler = new DownloadHandlerBuffer();
            yield return request.SendWebRequest();

            if (request.result is UnityWebRequest.Result.Success or UnityWebRequest.Result.ProtocolError)
            {
                GetResponse(url, request);
            }
            else
            {
                Debug.Log(request.error);
            }
        }

        private void GetResponse(string url, UnityWebRequest request)
        {
            switch (url)
            {
                case REGISTER_URL:
                {
                    Response response = JsonUtility.FromJson<RegisterResponse>(request.downloadHandler.text);
                    HandleResponse(response);
                    break;
                }
                case LOGIN_URL:
                {
                    LoginResponse response = JsonUtility.FromJson<LoginResponse>(request.downloadHandler.text);

                    if (response.Status == "OK")
                    {
                        Debug.Log("Login Successful: " + response.Message);
                        _jwtToken = response.Token;
                        GetUserProfile();
                    }
                    else
                    {
                        Debug.Log("Login Failed: " + response.Message);
                    }

                    break;
                }
                case PROFILE_URL:
                {
                    ProfileResponse response = JsonUtility.FromJson<ProfileResponse>(request.downloadHandler.text);

                    if (response.Status == "OK")
                    {
                        _userData = response.UserData;
                        Debug.Log("User Data Set: " + _userData.Username);
                        Debug.Log("Profile Successful: " + response.Message);
                    }
                    else
                    {
                        Debug.Log("Profile Failed: " + response.Message);
                    }
                    
                    break;
                }
            }
        }

        private static void HandleResponse(Response response)
        {
            if (response.Status == "OK")
                Debug.Log("Success: " + response.Message);
            else 
                Debug.Log("Failed: " + response.Message);
        }
    }
}