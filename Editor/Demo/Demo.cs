using UnityEngine;
using UnityEngine.UI;

namespace Exsom.Advertisement
{
    public class Demo : MonoBehaviour
    {
        [SerializeField] private Button _showReward;
        [SerializeField] private Button _showInterstitial;
        [SerializeField] private Button _startInterstitialTimer;
        [SerializeField] private Button _stopInterstitialTimer;
        [SerializeField] private Button _pauseInterstitialTimer;
        [SerializeField] private Button _unpauseInterstitialTimer;
        [SerializeField] private Button _showBanner;
        [SerializeField] private Button _hideBanner;

        private void Awake()
        {
            _showReward.onClick.AddListener(() =>  Advertisement.ShowReward(null));
            _showInterstitial.onClick.AddListener(() => Advertisement.ShowInterstitial(null));

            _showBanner.onClick.AddListener(() => Advertisement.ShowBanner());
            _hideBanner.onClick.AddListener(() => Advertisement.HideBanner());

            _startInterstitialTimer.onClick.AddListener(() => Advertisement.StartInterstitialTimer(20, true));
            _stopInterstitialTimer.onClick.AddListener(() => Advertisement.StopInterstitialTimer());
            _pauseInterstitialTimer.onClick.AddListener(() => Advertisement.PauseInterstitialTimer());
            _unpauseInterstitialTimer.onClick.AddListener(() => Advertisement.UnpauseInterstitialTimer());
        }
    }
}