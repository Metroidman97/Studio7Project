using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Slots_menu : MonoBehaviour
{
    public void OpenLevel(int levelId)
    {
        SceneManager.LoadScene(levelId);
    }
}
