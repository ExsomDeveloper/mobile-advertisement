using System;
using UnityEngine;

namespace Exsom.Advertisement
{
    public class Advertisement : MonoBehaviour
    {
        public static bool IsInitialized { get; private set; }
        private static AdvertisementTimer _timer;
        private static IAdvertisingSource _advertisingSource;
        private static bool _advertisementDisabled = false;
        private static Advertisement _root;

        private static Action<AdvertisementStatus> _interstitialCallback;
        private static Action<AdvertisementStatus> _rewardCallback;
        private static bool _resetInterstitialTimer;
        private static AdvertisementConfig _config;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void AutoInitialize()
        {
            if (_config == null)
                _config = LoadConfig();

            if (_config.AutoInitialize)
                SetupAdvertisementSettings(_config.DefaultUserAge);
        }

        public static void Initialize(int userAge)
        {
            if (_config == null)
                _config = LoadConfig();

            SetupAdvertisementSettings(userAge);
        }

        private static void SetupAdvertisementSettings(int userAge)
        {
            if (IsInitialized) 
                return;

            CreateRootObject();
            var sourceBuilder = new AdvertisementSourceBuilder();
            bool isYoungMode = userAge <= _config.MaxChildrenAge;

            _advertisementDisabled = PlayerPrefs.HasKey(_config.AdvertisementDisabledKey);
            _advertisingSource = sourceBuilder.Build(_config, isYoungMode, _root.transform);
            _advertisingSource.Initialize();
            _timer = new AdvertisementTimer(_root);
            IsInitialized = true;
        }

        public static void StartInterstitialTimer(int seconds, bool loop, ITimerHandler timerHandler = null)
        {
            if (!EnsureInitialized())
                return;

            if (timerHandler == null)
                timerHandler = new InterstitialTimerShowHandler();

            timerHandler.Initialize();
            _timer.Start(seconds, loop, timerHandler);
        }

        private static bool EnsureInitialized()
        {
            if (IsInitialized)
                return true;

            Debug.LogError($"{nameof(Advertisement)}: Not initialized!");
            return false;
        }

        public static void DisableAdvertisement()
        {
            if (!EnsureInitialized())
                return;

            _advertisementDisabled = true;
            DestroyBanner();
            PlayerPrefs.SetInt(_config.AdvertisementDisabledKey, 1);
            PlayerPrefs.Save();
        }

        public static void PauseInterstitialTimer()
        {
            if (!EnsureInitialized())
                return;

            _timer.Pause();
        }

        public static void UnpauseInterstitialTimer() => _timer.Unpause();
        public static void ResetInterstitialTimer() => _timer.Reset();
        public static void StopInterstitialTimer() => _timer.Stop();

        public static void ShowBanner()
        {
            if (!EnsureInitialized())
                return;

            if (_advertisementDisabled)
                return;

            _advertisingSource.ShowBanner();
        }

        public static void HideBanner()
        {
            if (!EnsureInitialized())
                return;

            if (_advertisementDisabled)
                return;

            _advertisingSource.HideBanner();
        }

        public static void DestroyBanner()
        {
            if (!EnsureInitialized())
                return;

            if (_advertisementDisabled)
                return;

            _advertisingSource.DestroyBanner();
        }

        public static void ShowInterstitial(
            Action<AdvertisementStatus> endCallback, 
            string placementName = "")
        {
            if (_interstitialCallback != null)
            {
                endCallback?.Invoke(AdvertisementStatus.AlreadyShowing);
                return;
            }

            if (!EnsureInitialized())
            {
                endCallback?.Invoke(AdvertisementStatus.NotLoaded);
                return;
            }

            if (_advertisementDisabled)
            {
                endCallback?.Invoke(AdvertisementStatus.Disabled);
                return;
            }

            _interstitialCallback = endCallback;
            _advertisingSource.ShowInterstitial(OnInterstitialFinished, placementName);
        }

        // Reward ads are allowed even if advertisements are disabled
        public static void ShowReward(
            Action<AdvertisementStatus> endCallback,
            string placementName = "",
            bool resetInterstitialTimer = true)
        {
            if (_rewardCallback != null)
            {
                endCallback?.Invoke(AdvertisementStatus.AlreadyShowing);
                return;
            }

            if (!EnsureInitialized())
            {
                endCallback?.Invoke(AdvertisementStatus.NotLoaded);
                return;
            }

            _rewardCallback = endCallback;
            _resetInterstitialTimer = resetInterstitialTimer;
            _timer.Pause();
            _advertisingSource.ShowReward(OnRewardFinished, placementName);
        }

        private static void OnInterstitialFinished(AdvertisementStatus status)
        {
            if (status == AdvertisementStatus.Completed)
                _timer.Reset();
            else
                _timer.Unpause();

            try
            {
                _interstitialCallback?.Invoke(status);
            }
            catch (Exception e)
            {
                Debug.LogException(e);
            }
            finally
            {
                _interstitialCallback = null;
            }
        }

        private static void OnRewardFinished(AdvertisementStatus status)
        {
            if (_resetInterstitialTimer)
            {
                if (status == AdvertisementStatus.Completed)
                    _timer.Reset();
                else
                    _timer.Unpause();
            }
            else
            {
                _timer.Unpause();
            }

            try
            {
                _rewardCallback?.Invoke(status);
            }
            catch (Exception e)
            {
                Debug.LogException(e);
            }
            finally
            {
                _rewardCallback = null;
            }
        }

        private static AdvertisementConfig LoadConfig()
        {
            var config = Resources.Load<AdvertisementConfig>(nameof(AdvertisementConfig));
            if (config == null)
            {
                Debug.LogError($"{nameof(Advertisement)}: AdvertisementConfig not found!");
            }

            return config;
        }

        private static void CreateRootObject()
        {
            _root = new GameObject(nameof(Advertisement))
                .AddComponent<Advertisement>();

            DontDestroyOnLoad(_root);
        }

        private void OnApplicationPause(bool pause)
        {
            if (pause)
                _timer?.Pause();
            else
                _timer?.Unpause();
        }

        private void OnDestroy()
        {
            _timer?.Stop();
            _interstitialCallback = null;
            _rewardCallback = null;
        }
    }
}