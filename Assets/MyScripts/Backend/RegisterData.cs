using MyScripts.Enums;
using UnityEngine;

namespace MyScripts.Backend
{
    [System.Serializable]
    public class RegisterData
    {
        [SerializeField] private string username;
        [SerializeField] private string password;

        public RegisterData(string username, string password)
        {
            this.username = username;
            this.password = password;
        }
    }
}
