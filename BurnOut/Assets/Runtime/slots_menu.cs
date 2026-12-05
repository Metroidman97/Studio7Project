using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Slots_menu : MonoBehaviour
{
    private SaveDataManager saveDataManager;

    private void Awake()
    {
        if (SaveDataManager.Instance != null)
        {
            saveDataManager = SaveDataManager.Instance;
        }
    }

    public void OpenLevel(int levelId)
    {
        SceneManager.LoadScene(levelId);
    }

    public void ComeFromMenu()
    {
        saveDataManager.isFromMainMenu = true;
    }

    public void SetNewGame()
    {
        saveDataManager.newGame = true;
        saveDataManager.endlessMode = false;
        saveDataManager.nightNumber = 1;
        saveDataManager.isFromMainMenu = false;
    }

    public void SetContinueGame()
    {
        saveDataManager.newGame = false;
        saveDataManager.endlessMode = false;
    }

    public void SetEndlessMode()
    {
        saveDataManager.endlessMode = true;
        saveDataManager.newGame = false;
        saveDataManager.nightNumber = 5;
    }
}
