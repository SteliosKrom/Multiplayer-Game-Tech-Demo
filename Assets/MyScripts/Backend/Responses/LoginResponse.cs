using UnityEngine;

namespace MyScripts.Backend
{
    [System.Serializable]
    public class LoginResponse : Response
    {
        [SerializeField] private string token;
        
        public string Token => token;
    }
}
