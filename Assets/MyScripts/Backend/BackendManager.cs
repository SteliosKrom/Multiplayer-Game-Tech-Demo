using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

namespace MyScripts.Backend
{
    public class BackendManager : MonoBehaviour
    {
        private const string BASE_URL = "https://multiplayer-game-backend-k0ae.onrender.com";
        
        private const string REGISTER_URL_ENDPOINT = "/api/auth/register";
        private const string LOGIN_URL_ENDPOINT = "/api/auth/login";
        private const string PROFILE_URL_ENDPOINT = "/api/auth/profile";
        
        private RegisterData _registerData;
        private LoginData _loginData;
        private UserData _userData;
        
        private string _jwtToken;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        private void Start()
        {
            LoginUser("UnityRenderTest01", "TestPassword123!");
        }

        private void RegisterUser(string username, string password)
        {
            _registerData = new RegisterData(username, password);
            string json = JsonUtility.ToJson(_registerData);
            
            UnityWebRequest request = UnityWebRequest.Post(
                BASE_URL + REGISTER_URL_ENDPOINT, 
                json, 
                "application/json");
            
            StartCoroutine(SendRegisterRequest(request));
        }

        private void LoginUser(string username, string password)
        {
            _loginData = new LoginData(username, password);
            string json = JsonUtility.ToJson(_loginData);
            
            UnityWebRequest request = UnityWebRequest.Post(
                BASE_URL + LOGIN_URL_ENDPOINT, 
                json, 
                "application/json");
            
            StartCoroutine(SendLoginRequest(request));
        }

        private void GetUserProfile()
        {
            if (string.IsNullOrEmpty(_jwtToken))
                return;
            
            UnityWebRequest request = UnityWebRequest.Get(BASE_URL + PROFILE_URL_ENDPOINT);
            request.SetRequestHeader("Authorization", "Bearer " + _jwtToken);
            StartCoroutine(SendProfileRequest(request));
        }

        // ReSharper disable Unity.PerformanceAnalysis
        private IEnumerator SendRegisterRequest(UnityWebRequest request)
        {
            yield return request.SendWebRequest();

            if (request.result is UnityWebRequest.Result.Success or UnityWebRequest.Result.ProtocolError)
            {
                RegisterResponse registerResponse = JsonUtility.FromJson<RegisterResponse>(request.downloadHandler.text);

                if (registerResponse.Status == "OK")
                {
                    Debug.Log("Registered successfully: " + registerResponse.Message);
                }
                else
                {
                    Debug.Log("Failed to register: " + registerResponse.Message);                    
                }
            }
            else
            {
                Debug.Log(request.error);
            }
        }

        // ReSharper disable Unity.PerformanceAnalysis
        private IEnumerator SendLoginRequest(UnityWebRequest request)
        {
            yield return request.SendWebRequest();

            if (request.result is UnityWebRequest.Result.Success or UnityWebRequest.Result.ProtocolError)
            {
                LoginResponse loginResponse = JsonUtility.FromJson<LoginResponse>(request.downloadHandler.text);

                if (loginResponse.Status == "OK")
                {
                    Debug.Log("Successful login: " + loginResponse.Message);
                    _jwtToken = loginResponse.Token;
                    GetUserProfile();
                }
                else
                {
                    Debug.Log("Failed to login: " + loginResponse.Message);
                }
            }
            else
            {
                Debug.Log(request.error);
            }
        }

        // ReSharper disable Unity.PerformanceAnalysis
        private IEnumerator SendProfileRequest(UnityWebRequest request)
        {
            yield return request.SendWebRequest();

            if (request.result is UnityWebRequest.Result.Success or UnityWebRequest.Result.ProtocolError)
            {
                ProfileResponse profileResponse = JsonUtility.FromJson<ProfileResponse>(request.downloadHandler.text);
                
                if (profileResponse.Status == "OK")
                {
                    _userData = profileResponse.UserData;
                    Debug.Log("Authenticated user: " + _userData.Username);
                }
                else
                {
                    Debug.Log("Failed to authenticate profile: " + profileResponse.Message);
                }
            }
            else
            {
                Debug.Log(request.error);
            }
        }
    }
}