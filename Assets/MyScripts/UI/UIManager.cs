using UnityEngine;

namespace MyScripts.UI
{
    public class UIManager : MonoBehaviour
    {
        #region MENUS
        [Header("MENUS")]
        [SerializeField] private GameObject mainMenuPanel;
        
        [SerializeField] private GameObject multiplayerAccessPanel;
        [SerializeField] private GameObject multiplayerMenuPanel;
        
        [SerializeField] private GameObject loginMenuPanel;
        [SerializeField] private GameObject registerMenuPanel;
        
        [SerializeField] private GameObject createLobbyMenuPanel;
        [SerializeField] private GameObject findLobbyMenuPanel;
        #endregion

        public void OnCreateLobbyButtonClicked()
        {
            OpenMenu(createLobbyMenuPanel);
            CloseMenu(multiplayerMenuPanel);
        }

        public void OnFindLobbyButtonClicked()
        {
            OpenMenu(findLobbyMenuPanel);
            CloseMenu(multiplayerMenuPanel);
        }

        public void OnLoginButtonClicked()
        {
            OpenMenu(loginMenuPanel);
            CloseMenu(multiplayerAccessPanel);
        }

        public void OnRegisterButtonClicked()
        {
            OpenMenu(registerMenuPanel);
            CloseMenu(multiplayerAccessPanel);
        }
        
        public void OnMultiplayerButtonClicked()
        {
            OpenMenu(multiplayerAccessPanel);
            CloseMenu(mainMenuPanel);
        }
        public void OnBackToMainMenuButtonClicked()
        {
            OpenMenu(mainMenuPanel);
            
            CloseMenu(multiplayerMenuPanel);
            CloseMenu(multiplayerAccessPanel);
        }

        public void OnBackToMultiplayerMenuButton()
        {
            OpenMenu(multiplayerMenuPanel);
            
            CloseMenu(createLobbyMenuPanel);
            CloseMenu(findLobbyMenuPanel);
        }

        public void OnBackToMultiplayerAccessPanel()
        {
            OpenMenu(multiplayerAccessPanel);
            
            CloseMenu(loginMenuPanel);
            CloseMenu(registerMenuPanel);
        }

        private void OpenMenu(GameObject menu) => menu.SetActive(true);
        private void CloseMenu(GameObject menu) => menu.SetActive(false);
    }
}
