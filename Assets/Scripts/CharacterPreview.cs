using UnityEngine;
using UnityEngine.UI; 

public class CharacterPreview : MonoBehaviour
{
    [Header("UI Reference")]
    public Image previewImageDisplay;

    [Header("Preview Art")]
    public Sprite[] characterPreviewSprites; 

    private void Start()
    {
        
        UpdatePreview();
    }

    
    public void UpdatePreview()
    {
        if (CharacterSelection.Instance != null && previewImageDisplay != null)
        {
            int currentIndex = CharacterSelection.Instance.selectedCharacterIndex;

            
            if (currentIndex >= 0 && currentIndex < characterPreviewSprites.Length)
            {
                previewImageDisplay.sprite = characterPreviewSprites[currentIndex];
            }
        }
    }
}