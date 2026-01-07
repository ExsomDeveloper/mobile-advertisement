using System;
using UnityEngine;
using UnityEngine.UI;

namespace Exsom.Advertisement
{
    public class AdvertisementDebug : MonoBehaviour, IAdvertisingSource
    {
        [Header("Interstitial")]
        [SerializeField] private GameObject _interstitialPanel;
        [SerializeField] private Button _interstitialCloseButton;

        [Header("Reward")]
        [SerializeField] private GameObject _rewardPanel;
        [SerializeField] private Button _rewardCloseButton;
        [SerializeField] private Button _rewardGetRewardButton;

        private DateTime _lastClickTime;
        private int _clickCount = 0;
        private bool _testAdDisabled = false;

        public void Initialize()
        {
            _lastClickTime = DateTime.Now;
        }

        private void Update()
        {
            if (Input.GetMouseButtonDown(0))
            {
                var delta = DateTime.Now.Subtract(_lastClickTime);
                if (delta.Seconds < 1)
                    _clickCount++;
                else
                    _clickCount = 1;

                _lastClickTime = DateTime.Now;
                if (_clickCount >= 6)
                {
                    _clickCount = 0;
                    _testAdDisabled = !_testAdDisabled;
                    Debug.Log($"[{nameof(AdvertisementDebug)}] Test ad enabled: {_testAdDisabled}");
                }
            }
        }

        public void ShowInterstitial(Action<AdvertisementStatus> endCallback, string placementName = "")
        {
            if (_testAdDisabled)
            {
                endCallback?.Invoke(AdvertisementStatus.Completed);
                return;
            }

            Debug.Log($"[{nameof(AdvertisementDebug)}] Show <Interstitial> ad!");
            _interstitialPanel.gameObject.SetActive(true);

            _interstitialCloseButton.onClick.AddListener(() =>
            {
                _rewardPanel.gameObject.SetActive(false);
                SetInterstitialAdsResult(endCallback, AdvertisementStatus.Completed);
            });

            void SetInterstitialAdsResult(Action<AdvertisementStatus> endCallback, AdvertisementStatus status)
            {
                _interstitialCloseButton.onClick.RemoveAllListeners();
                _interstitialPanel.gameObject.SetActive(false);
                Debug.Log($"[{nameof(AdvertisementDebug)}] Interstitial ad - {status}!");
                endCallback?.Invoke(status);
            }
        }

        public void ShowReward(Action<AdvertisementStatus> endCallback, string placementName = "")
        {
            if (_testAdDisabled)
            {
                endCallback?.Invoke(AdvertisementStatus.Completed);
                return;
            }

            Debug.Log($"[{nameof(AdvertisementDebug)}] Show <Reward> ad!");

            _rewardPanel.gameObject.SetActive(true);
            _rewardCloseButton.onClick.AddListener(() =>
            {
                _rewardPanel.gameObject.SetActive(false);
                SetRewardAdsResultWithStatus(endCallback, AdvertisementStatus.Failed);
            });

            _rewardGetRewardButton.onClick.AddListener(() =>
            {
                _rewardPanel.gameObject.SetActive(false);
                SetRewardAdsResultWithStatus(endCallback, AdvertisementStatus.Completed);
            });

            void SetRewardAdsResultWithStatus(Action<AdvertisementStatus> endCallback, AdvertisementStatus status)
            {
                _rewardCloseButton.onClick.RemoveAllListeners();
                _rewardGetRewardButton.onClick.RemoveAllListeners();
                Debug.Log($"[{nameof(AdvertisementDebug)}] Reward ad - {status}!");
                endCallback?.Invoke(status);
            }
        }

        public void ShowBanner()
        {
            if (_testAdDisabled)
                return;

            Debug.Log($"[{nameof(AdvertisementDebug)}] Show <Banner> ad!");
        }

        public void HideBanner()
        {
            if (_testAdDisabled)
                return;

            Debug.Log($"[{nameof(AdvertisementDebug)}] Hide <Banner> ad!");
        }

        public void DestroyBanner()
        {
            if (_testAdDisabled)
                return;

            Debug.Log($"[{nameof(AdvertisementDebug)}] Destroy <Banner> ad!");
        }

        public void EnableYoungMode() 
        {
            Debug.Log($"[{nameof(AdvertisementDebug)}] Enable young mode!");
        }
        public void DisableYoungMode()
        {
            Debug.Log($"[{nameof(AdvertisementDebug)}] Disabled young mode!");
        }
    }
}
