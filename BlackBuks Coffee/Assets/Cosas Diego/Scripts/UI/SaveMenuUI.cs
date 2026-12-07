using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SaveMenuUI : MonoBehaviour
{
    private const float SecondsPerMinute = 60f;
    private const float MinutesPerHour = 60f;

    [Serializable]
    public struct SlotCardUI
    {
        public int slotIndex;
        public TMP_Text slotTitleText;
        public TMP_Text progressText;
        public TMP_Text dateText;
        public Button selectButton;
        public Button deleteButton;
    }

    [SerializeField] private SlotCardUI[] _slotCards;
    [SerializeField] private bool _continueFromCheckpointOnSelect = true;

    private bool _areListenersRegistered;
    private bool _isSubscribedToLanguage;

    private void OnEnable()
    {
        SubscribeToLanguageChanges();
        RefreshSlotCards();
    }

    private void OnDisable()
    {
        if (_isSubscribedToLanguage && LocalizationManager.Instance != null)
        {
            LocalizationManager.Instance.OnLanguageChanged -= RefreshSlotCards;
        }

        _isSubscribedToLanguage = false;
    }

    public void RefreshSlotCards()
    {
        if (_slotCards == null)
            return;

        foreach (SlotCardUI card in _slotCards)
        {
            UpdateCardTexts(card, SaveSystem.PeekSlot(card.slotIndex));
        }

        RegisterCardButtonListeners();
    }

    public void OnBackButtonClicked()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.SetGameState(GameState.MainMenu);
        }
    }

    private void SubscribeToLanguageChanges()
    {
        if (_isSubscribedToLanguage || LocalizationManager.Instance == null)
            return;

        LocalizationManager.Instance.OnLanguageChanged += RefreshSlotCards;
        _isSubscribedToLanguage = true;
    }

    private string GetText(string key, string fallbackText, params object[] arguments)
    {
        if (LocalizationManager.Instance == null)
            return string.Format(fallbackText, arguments);

        return LocalizationManager.Instance.GetFormattedText(key, fallbackText, arguments);
    }

    private string FormatPlayTime(float playTimeSeconds)
    {
        int totalMinutes = Mathf.FloorToInt(playTimeSeconds / SecondsPerMinute);
        int hours = Mathf.FloorToInt(totalMinutes / MinutesPerHour);
        int minutes = totalMinutes % (int)MinutesPerHour;

        return hours > 0 ? $"{hours}h {minutes:00}m" : $"{minutes}m";
    }

    private void UpdateCardTexts(SlotCardUI card, SaveData slotData)
    {
        if (card.slotTitleText != null)
        {
            card.slotTitleText.text = GetText("txt_slot", "Slot {0}", card.slotIndex);
        }

        bool hasProgress = slotData != null && slotData.HasProgress();

        if (card.progressText != null)
        {
            card.progressText.text = hasProgress
                ? GetText("txt_highest_level", "Highest Level: {0}", slotData.highestUnlockedLevel) + "\n" +
                  GetText("txt_play_time", "Play time: {0}", FormatPlayTime(slotData.playTimeSeconds)) + "\n" +
                  GetText("txt_total_score", "Total score: {0}", Mathf.RoundToInt(slotData.totalScoreEarned))
                : GetText("txt_empty_game", "New / Empty Game");
        }

        if (card.dateText != null)
        {
            card.dateText.text = hasProgress
                ? (string.IsNullOrEmpty(slotData.lastSavedDate) ? GetText("txt_saved_game", "Saved Game") : slotData.lastSavedDate)
                : "-- / -- / ----";
        }

        if (card.deleteButton != null)
        {
            card.deleteButton.interactable = hasProgress;
        }
    }

    private void RegisterCardButtonListeners()
    {
        if (_areListenersRegistered)
            return;

        _areListenersRegistered = true;

        foreach (SlotCardUI card in _slotCards)
        {
            int slotIndex = card.slotIndex;

            if (card.selectButton != null)
            {
                card.selectButton.onClick.RemoveAllListeners();
                card.selectButton.onClick.AddListener(() => SelectSlot(slotIndex));
            }

            if (card.deleteButton != null)
            {
                card.deleteButton.onClick.RemoveAllListeners();
                card.deleteButton.onClick.AddListener(() => DeleteSlot(slotIndex));
            }
        }
    }

    private void SelectSlot(int slotIndex)
    {
        SaveSystem.SetPreferredSlot(slotIndex);
        SaveData slotData = SaveSystem.LoadSlot(slotIndex);

        bool canContinueFromCheckpoint = _continueFromCheckpointOnSelect &&
                                         slotData != null &&
                                         slotData.hasCheckpoint &&
                                         LevelManager.Instance != null;

        if (canContinueFromCheckpoint && LevelManager.Instance.TryContinueFromCheckpoint())
            return;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.OpenLevelSelection();
        }
    }

    private void DeleteSlot(int slotIndex)
    {
        SaveSystem.DeleteSlot(slotIndex);

        RefreshSlotCards();
        GameLog.Info($"[SaveMenu] Slot {slotIndex} deleted successfully.");
    }
}
