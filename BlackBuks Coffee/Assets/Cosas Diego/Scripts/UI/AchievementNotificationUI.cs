using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AchievementNotificationUI : MonoBehaviour
{
    private const string HeaderLocalizationKey = "btn_achievements";

    [SerializeField] private CanvasGroup _canvasGroup;
    [SerializeField] private Image _iconImage;
    [SerializeField] private TMP_Text _headerText;
    [SerializeField] private TMP_Text _titleText;
    [SerializeField] private TMP_Text _descriptionText;
    [SerializeField] private float _fadeDuration = 0.3f;
    [SerializeField] private float _displayDuration = 3.5f;

    private readonly Queue<AchievementData> _notificationQueue = new Queue<AchievementData>();
    private bool _isShowingNotification;

    private void Awake()
    {
        if (_canvasGroup == null)
            return;

        _canvasGroup.alpha = 0f;
        _canvasGroup.blocksRaycasts = false;
        _canvasGroup.interactable = false;
    }

    private void Start()
    {
        if (AchievementManager.Instance != null)
        {
            AchievementManager.Instance.OnAchievementUnlocked += EnqueueNotification;
        }
    }

    private void OnDestroy()
    {
        if (AchievementManager.Instance != null)
        {
            AchievementManager.Instance.OnAchievementUnlocked -= EnqueueNotification;
        }
    }

    private void EnqueueNotification(AchievementData achievement)
    {
        _notificationQueue.Enqueue(achievement);

        if (!_isShowingNotification)
        {
            StartCoroutine(ProcessNotificationQueueRoutine());
        }
    }

    private IEnumerator ProcessNotificationQueueRoutine()
    {
        _isShowingNotification = true;

        while (_notificationQueue.Count > 0)
        {
            AchievementData achievement = _notificationQueue.Dequeue();
            ApplyAchievementContent(achievement);

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlaySoundEffect(SoundEffect.AchievementUnlocked);
            }

            yield return FadeCanvasGroupRoutine(0f, 1f);
            yield return new WaitForSecondsRealtime(_displayDuration);
            yield return FadeCanvasGroupRoutine(1f, 0f);
        }

        _isShowingNotification = false;
    }

    private void ApplyAchievementContent(AchievementData achievement)
    {
        if (_iconImage != null && achievement.icon != null)
        {
            _iconImage.sprite = achievement.icon;
        }

        if (LocalizationManager.Instance == null)
            return;

        if (_headerText != null)
        {
            _headerText.text = LocalizationManager.Instance.GetLocalizedText(HeaderLocalizationKey);
        }

        if (_titleText != null)
        {
            _titleText.text = LocalizationManager.Instance.GetLocalizedText(achievement.titleKey);
        }

        if (_descriptionText != null)
        {
            _descriptionText.text = LocalizationManager.Instance.GetLocalizedText(achievement.descriptionKey);
        }
    }

    private IEnumerator FadeCanvasGroupRoutine(float startAlpha, float endAlpha)
    {
        if (_canvasGroup == null)
            yield break;

        float elapsedSeconds = 0f;

        while (elapsedSeconds < _fadeDuration)
        {
            elapsedSeconds += Time.unscaledDeltaTime;
            _canvasGroup.alpha = Mathf.Lerp(startAlpha, endAlpha, elapsedSeconds / _fadeDuration);
            yield return null;
        }

        _canvasGroup.alpha = endAlpha;
    }
}
