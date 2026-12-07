using UnityEngine;

namespace MyScripts.Backend
{
    [System.Serializable]
    public class LoginResponse
    {
        [SerializeField] private string status;
        [SerializeField] private string message;
        [SerializeField] private string token;
        
        public string Status => status;
        public string Message => message;
        public string Token => token;
    }
}
