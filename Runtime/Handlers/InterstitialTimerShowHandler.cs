using System.Collections;
using UnityEngine;

namespace Exsom.Advertisement
{
    public class InterstitialTimerShowHandler : ITimerHandler
    {
        private readonly string _placementName;
        private bool _isCompleted;

        public InterstitialTimerShowHandler(string placementName = "")
        {
            _placementName = placementName;
        }

        public void Initialize() { }

        public IEnumerator Execute()
        {
            _isCompleted = false;

            Advertisement.ShowInterstitial(
                OnInterstitialFinished,
                _placementName
            );

            yield return new WaitUntil(() => _isCompleted);
        }

        private void OnInterstitialFinished(AdvertisementStatus status)
        {
            _isCompleted = true;
        }
    }
}