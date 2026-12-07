using UnityEngine;
using UnityEngine.SceneManagement;

public class CharacterSelection : MonoBehaviour
{
    
    public static CharacterSelection Instance;

    
    public GameObject[] characterPrefabs; 
    public int selectedCharacterIndex = 0;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SelectCharacter(int index)
    {
        if (index >= 0 && index < characterPrefabs.Length)
        {
            selectedCharacterIndex = index;
            Debug.Log("Selected Character: " + characterPrefabs[selectedCharacterIndex].name);
        }
    }

    public void StartGame(string gameplaySceneName)
    {
        SceneManager.LoadScene(gameplaySceneName);
    }
}