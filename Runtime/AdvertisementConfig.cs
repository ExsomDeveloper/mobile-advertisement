using UnityEngine;

namespace Exsom.Advertisement
{
    public enum AdvertisingSourceType
    {
        Debug,
        IronSource
    }

    [CreateAssetMenu(fileName = nameof(AdvertisementConfig), menuName = nameof(Advertisement) + "/Config")]
    public class AdvertisementConfig : ScriptableObject
    {
        public int MaxChildrenAge = 12;
        public int DefaultUserAge = 0;
        public string AdvertisementDisabledKey = "advertisement_disabled";
        public bool AutoInitialize = false;
        public bool SuccessfulRewardResetInterstitial = true;
        public AdvertisingSourceType AdvertisingSourceType = AdvertisingSourceType.Debug;

        private const string IRON_SOURCE = "ADS_IRON_SOURCE";

        public static string GetNetworkDefine(AdvertisingSourceType advertisingSourceType)
        {
            return advertisingSourceType switch
            {
                AdvertisingSourceType.IronSource => IRON_SOURCE,
                _ => string.Empty
            };
        }
    }
}