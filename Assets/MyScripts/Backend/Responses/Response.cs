using UnityEngine;

namespace MyScripts.Backend
{
    [System.Serializable]
    public class Response
    {
        [SerializeField] protected string status;
        [SerializeField] protected string message;
        
        public string Status => status;
        public string Message => message;
    }
}