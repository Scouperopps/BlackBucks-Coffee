using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class AchievementUI : MonoBehaviour
{
    private const string TitleChildName = "Title";
    private const string DescriptionChildName = "Description";
    private const string IconChildName = "Icon";
    private const string CheckmarkChildName = "Checkmark";
    private const float LockedAchievementAlpha = 0.4f;

    [FormerlySerializedAs("container")]
    [SerializeField] private Transform _container;
    [FormerlySerializedAs("achievementItemPrefab")]
    [SerializeField] private GameObject _achievementItemPrefab;

    private void OnEnable()
    {
        RefreshAchievementList();
    }

    public void RefreshAchievementList()
    {
        foreach (Transform child in _container)
        {
            Destroy(child.gameObject);
        }

        if (AchievementManager.Instance == null)
            return;

        foreach (AchievementData achievement in AchievementManager.Instance.Achievements)
        {
            GameObject item = Instantiate(_achievementItemPrefab, _container);
            bool isUnlocked = AchievementManager.Instance.IsAchievementUnlocked(achievement.id);

            FillAchievementItem(item, achievement, isUnlocked);
        }
    }

    private void FillAchievementItem(GameObject item, AchievementData achievement, bool isUnlocked)
    {
        TMP_Text titleText = item.transform.Find(TitleChildName)?.GetComponent<TMP_Text>();
        TMP_Text descriptionText = item.transform.Find(DescriptionChildName)?.GetComponent<TMP_Text>();
        Image iconImage = item.transform.Find(IconChildName)?.GetComponent<Image>();
        Transform checkmark = item.transform.Find(CheckmarkChildName);
        CanvasGroup canvasGroup = item.GetComponent<CanvasGroup>();

        if (titleText != null)
        {
            titleText.text = LocalizationManager.Instance.GetLocalizedText(achievement.titleKey);
        }

        if (descriptionText != null)
        {
            descriptionText.text = LocalizationManager.Instance.GetLocalizedText(achievement.descriptionKey);
        }

        if (iconImage != null && achievement.icon != null)
        {
            iconImage.sprite = achievement.icon;
        }

        if (checkmark != null)
        {
            checkmark.gameObject.SetActive(isUnlocked);
        }

        if (canvasGroup != null)
        {
            canvasGroup.alpha = isUnlocked ? 1f : LockedAchievementAlpha;
        }
    }
}
