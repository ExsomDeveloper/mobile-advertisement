using System;

namespace Exsom.Advertisement
{
    public interface IAdvertisingSource
    {
        public void Initialize();
        public void ShowInterstitial(Action<AdvertisementStatus> endCallback, string placementName = "");
        public void ShowReward(Action<AdvertisementStatus> endCallback, string placementName = "");
        public void ShowBanner();
        public void HideBanner();
        public void DestroyBanner();
        public void EnableYoungMode();
        public void DisableYoungMode();
    }
}