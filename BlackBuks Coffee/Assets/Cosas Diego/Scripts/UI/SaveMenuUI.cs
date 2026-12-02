using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SaveMenuUI : MonoBehaviour
{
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

    private bool _areListenersRegistered;

    private void OnEnable()
    {
        RefreshSlotCards();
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

    private void UpdateCardTexts(SlotCardUI card, SaveData slotData)
    {
        if (card.slotTitleText != null)
        {
            card.slotTitleText.text = $"Slot {card.slotIndex}";
        }

        bool hasProgress = slotData != null &&
                           (slotData.highestUnlockedLevel > 1 || slotData.unlockedAchievements.Count > 0);

        if (card.progressText != null)
        {
            card.progressText.text = hasProgress
                ? $"Highest Level: {slotData.highestUnlockedLevel}"
                : "New / Empty Game";
        }

        if (card.dateText != null)
        {
            card.dateText.text = hasProgress
                ? (string.IsNullOrEmpty(slotData.lastSavedDate) ? "Saved Game" : slotData.lastSavedDate)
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
        SaveSystem.LoadSlot(slotIndex);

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
