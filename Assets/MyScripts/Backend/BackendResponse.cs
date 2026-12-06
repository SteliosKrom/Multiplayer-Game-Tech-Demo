using UnityEngine;

namespace MyScripts.Backend
{
    [System.Serializable]
    public class BackendResponse
    {
        [SerializeField] private string status;
        [SerializeField] private string message;

        public string Status => status;
        public string Message =>  message;
    }
}
