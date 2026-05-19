using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System;


public class MenuManager : MonoBehaviour
{
    [Header("Main Menu Panels")]
    public GameObject mainMenu;
    public GameObject settingsMenu;
    public GameObject volumeSettings;
    public GameObject levelSelectPanel;

    [Header("Christmas (locked level)")]
    public Button christmasButton;
    public GameObject christmasLockIcon;
    public GameObject christmasTooltipPanel;

    [Header("Day/Night Auto-Pick")]
    public int daySceneIndex = 1;
    public int nightSceneIndex = 2;
    public int dayStartHour = 8;
    public int nightStartHour = 20;

    [Header("Menu Scene Name")]
    public string menuSceneName = "menu";

    void Start()
    {
       
        bool unlocked = SaveSystem.Data.christmasUnlocked;

        if (christmasButton != null) christmasButton.interactable = unlocked;
        if (christmasLockIcon != null) christmasLockIcon.SetActive(!unlocked);

        
        if (christmasButton != null && christmasTooltipPanel != null)
        {
            var trig = christmasButton.gameObject.GetComponent<ChristmasTooltipTrigger>();
            if (trig == null) trig = christmasButton.gameObject.AddComponent<ChristmasTooltipTrigger>();
            trig.tooltipPanel = christmasTooltipPanel;
        }
    }

    
    public void NewGame() => SceneManager.LoadScene(1);

    public void OpenSettings()
    {
        if (settingsMenu != null) settingsMenu.SetActive(true);
    }

    public void CloseSettings()
    {
        if (settingsMenu != null) settingsMenu.SetActive(false);
        if (mainMenu != null) mainMenu.SetActive(true);
    }

    public void QuitGame() => Application.Quit();

    // ============== VOLUME SETTINGS ==============
    public void OpenVolumeSettings()
    {
        if (volumeSettings != null) volumeSettings.SetActive(true);
        if (settingsMenu != null) settingsMenu.SetActive(false);
    }

    public void CloseVolumeSettings()
    {
        if (volumeSettings != null) volumeSettings.SetActive(false);
        if (settingsMenu != null) settingsMenu.SetActive(true);
    }

    
    public void OpenLevelSelect()
    {
        if (mainMenu != null) mainMenu.SetActive(false);
        if (levelSelectPanel != null) levelSelectPanel.SetActive(true);
    }

    public void CloseLevelSelect()
    {
        if (levelSelectPanel != null) levelSelectPanel.SetActive(false);
        if (mainMenu != null) mainMenu.SetActive(true);
    }

    public void LoadLevelByIndex(int buildIndex)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(buildIndex);
    }

    
    public void PlayByTime()
    {
        int hour = DateTime.Now.Hour;
        int idx = (hour >= dayStartHour && hour < nightStartHour) ? daySceneIndex : nightSceneIndex;
        Time.timeScale = 1f;
        SceneManager.LoadScene(idx);
    }

    
    public void Retry()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void GoToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(menuSceneName);
    }

    
    [ContextMenu("Reset Save Data")]
    public void ResetSaveData() => SaveSystem.ResetAll();
}


public class ChristmasTooltipTrigger : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public GameObject tooltipPanel;

    public void OnPointerEnter(PointerEventData _)
    {
        if (!SaveSystem.Data.christmasUnlocked && tooltipPanel != null)
            tooltipPanel.SetActive(true);
    }

    public void OnPointerExit(PointerEventData _)
    {
        if (tooltipPanel != null) tooltipPanel.SetActive(false);
    }
}
