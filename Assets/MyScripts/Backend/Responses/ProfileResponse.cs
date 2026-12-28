using MyScripts.Backend.Data;
using UnityEngine;

namespace MyScripts.Backend
{
    [System.Serializable]
    public class ProfileResponse : Response
    {
        [SerializeField] private UserData user;

        public UserData UserData => user;
    }
}
