// SPDX-License-Identifier: Apache-2.0
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ARRift.UI
{
    /// <summary>
    /// Lightweight MainMenu scene navigator loading ARGame or SimulationGame scenes
    /// and toggling the Settings panel overlay.
    /// </summary>
    public sealed class MainMenuNavigator : MonoBehaviour
    {
        [SerializeField] private string arSceneName = "ARGame";
        [SerializeField] private string simulationSceneName = "SimulationGame";
        [SerializeField] private GameObject settingsPanel;

        public void OnClickEnterAR()
        {
            SceneManager.LoadScene(arSceneName);
        }

        public void OnClickEnterSimulation()
        {
            SceneManager.LoadScene(simulationSceneName);
        }

        public void OnClickToggleSettings()
        {
            if (settingsPanel != null)
            {
                settingsPanel.SetActive(!settingsPanel.activeSelf);
            }
        }
    }
}
