using UnityEditor;
using UnityEngine;

namespace Exsom.Advertisement.Editor
{
    public class AdvertisementMenu : UnityEditor.Editor
    {
        [MenuItem("Exsom/" + nameof(Advertisement) + "/Settings", false, 0)]
        public static void OpenBuildWindow()
        {
            AdvertisementConfig config = Resources.Load(nameof(AdvertisementConfig)) as AdvertisementConfig;
            Selection.activeObject = config;
        }
    }
}