using System;
using UnityEngine;
using UnityEngine.UI;

public class LevelSelectionUI : MonoBehaviour
{
    [Serializable]
    public struct LevelButtonData
    {
        public int levelIndex;
        public Button levelButton;
    }

    [SerializeField] private LevelButtonData[] _levelButtons;

    private void OnEnable()
    {
        RefreshLevelButtons();
    }

    private void Start()
    {
        RegisterButtonListeners();
        RefreshLevelButtons();
    }

    public void RefreshLevelButtons()
    {
        if (_levelButtons == null)
            return;

        foreach (LevelButtonData buttonData in _levelButtons)
        {
            if (buttonData.levelButton == null)
                continue;

            bool isUnlocked = LevelManager.Instance != null &&
                              LevelManager.Instance.IsLevelUnlocked(buttonData.levelIndex);

            buttonData.levelButton.interactable = isUnlocked;
        }
    }

    private void RegisterButtonListeners()
    {
        foreach (LevelButtonData buttonData in _levelButtons)
        {
            if (buttonData.levelButton == null)
                continue;

            int levelIndex = buttonData.levelIndex;

            buttonData.levelButton.onClick.RemoveAllListeners();
            buttonData.levelButton.onClick.AddListener(() => StartSelectedLevel(levelIndex));
        }
    }

    private void StartSelectedLevel(int levelIndex)
    {
        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.SelectAndStartLevel(levelIndex);
        }
    }
}
