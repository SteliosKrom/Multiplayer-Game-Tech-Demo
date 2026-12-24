using UnityEngine;

namespace MyScripts.Backend
{
    [System.Serializable]
    public class UserData
    {
        [SerializeField] private string id;
        [SerializeField] private string username;
        
        public string ID => id;
        public string Username => username;
    }
}