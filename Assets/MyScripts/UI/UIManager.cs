using UnityEngine;

namespace MyScripts.UI
{
    public class UIManager : MonoBehaviour
    {
        #region MENUS
        [Header("MENUS")]
        [SerializeField] private GameObject mainMenuPanel;
        [SerializeField] private GameObject multiplayerMenuPanel;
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
        
        public void OnMultiplayerButtonClicked()
        {
            OpenMenu(multiplayerMenuPanel);
            CloseMenu(mainMenuPanel);
        }
        public void OnBackToMainMenuButtonClicked()
        {
            OpenMenu(mainMenuPanel);
            CloseMenu(multiplayerMenuPanel);
        }

        public void OnBackToMultiplayerMenuButton()
        {
            OpenMenu(multiplayerMenuPanel);
            CloseMenu(createLobbyMenuPanel);
            CloseMenu(findLobbyMenuPanel);
        }

        private void OpenMenu(GameObject menu) => menu.SetActive(true);
        private void CloseMenu(GameObject menu) => menu.SetActive(false);
    }
}
