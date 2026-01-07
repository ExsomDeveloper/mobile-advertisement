using UnityEngine;

namespace Exsom.Advertisement
{
    public class AdvertisementSourceBuilder
    {
        public IAdvertisingSource Build(AdvertisementConfig config, Transform root = null)
        {
            return Build(config.AdvertisingSourceType, root);
        }

        public IAdvertisingSource Build(AdvertisementConfig config, bool youngMode, Transform root = null)
        {
            return Build(config.AdvertisingSourceType, youngMode, root);
        }

        public IAdvertisingSource Build(AdvertisingSourceType advertisingSourceType, bool youngMode = true, Transform root = null)
        {
            if (root == null)
                root = new GameObject("AdvertisingSource").transform;

            var advertisingSource = GetAdvertisingSource(advertisingSourceType, root);

            if (youngMode)
                advertisingSource.EnableYoungMode();
            else
                advertisingSource.DisableYoungMode();

            return advertisingSource;
        }

        private IAdvertisingSource GetAdvertisingSource(AdvertisingSourceType advertisingSourceType, Transform root = null)
        {
#if UNITY_EDITOR
            return GetAdvertisementDebugClient(root);
#endif

#pragma warning disable CS0162
            return advertisingSourceType switch
            {
#if ADS_IRON_SOURCE
                AdvertisingSourceType.IronSource => root.gameObject.AddComponent<IronSourceAdapter>(),
#endif

                _ => GetAdvertisementDebugClient(root)
            };
#pragma warning restore CS0162
        }

        private AdvertisementDebug GetAdvertisementDebugClient(Transform root)
        {
            var advertisementDebugPrefab = Resources.Load(nameof(AdvertisementDebug)) as GameObject;
            if (!advertisementDebugPrefab.TryGetComponent(out AdvertisementDebug advertisementDebug))
                Debug.LogError($"{nameof(Advertisement)}: AdvertisementDebug not found!");

            return Object.Instantiate(advertisementDebug, root);
        }
    }
}