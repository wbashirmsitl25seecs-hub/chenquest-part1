using UnityEngine;
using UnityEngine.UI;

public class TopicUnlockSystem : MonoBehaviour
{
    public Button[] topicButtons;     // 0 = Bonding, 1 = Reactions, 2 = Acids & Bases, 3 = Stoichiometry

    void Start()
    {
        LoadProgress();
    }

    void LoadProgress()
    {
        int highestUnlocked = PlayerPrefs.GetInt("UnlockedTopic", 0);

        for (int i = 0; i < topicButtons.Length; i++)
        {
            // First 3 topics follow normal unlocking
            if (i < 3)
            {
                if (i <= highestUnlocked)
                    topicButtons[i].interactable = true;   
                else
                    topicButtons[i].interactable = false;  
            }
            else
            {
                // Stoichiometry (index 3) ALWAYS locked
                topicButtons[i].interactable = false;
            }
        }
    }

    // Call this when a topic is COMPLETED successfully
    public void CompleteTopic(int topicIndex)
    {
        int highestUnlocked = PlayerPrefs.GetInt("UnlockedTopic", 0);

        // Only unlock up to topic index 2 (Acids & Bases)
        if (topicIndex >= highestUnlocked && topicIndex < 2)
        {
            PlayerPrefs.SetInt("UnlockedTopic", topicIndex + 1);
        }

        // Refresh panel
        LoadProgress();
    }
}
