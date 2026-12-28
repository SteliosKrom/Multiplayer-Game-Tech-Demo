using UnityEngine;

namespace MyScripts.Backend.Data
{
    [System.Serializable]
    public class LoginData
    {
        [SerializeField] private string username;
        [SerializeField] private string password;

        public LoginData(string username, string password)
        {
            this.username = username;
            this.password = password;
        }
    }
}
