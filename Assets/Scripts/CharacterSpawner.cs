using UnityEngine;

public class CharacterSpawner : MonoBehaviour
{
    void Start()
    {
        
        if (CharacterSelection.Instance != null)
        {
            int index = CharacterSelection.Instance.selectedCharacterIndex;
            GameObject prefabToSpawn = CharacterSelection.Instance.characterPrefabs[index];
            Instantiate(prefabToSpawn, transform.position, Quaternion.identity);
        }
        else
        {
            Debug.LogWarning("No CharacterSelection instance found! Are you starting from the gameplay scene directly?");
        }
    }
}