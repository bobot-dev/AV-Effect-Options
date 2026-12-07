using System;
using System.Collections.Generic;
using AVOptions.Configurations;
using BepInEx.Configuration;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace AVOptions
{
    public static class PrefabConfigurer
    {
        public static void BindVfx(string assetPath, string title, string description) => BindAsset(Category.VFX, "Base/" + assetPath, title, description);
        public static void BindSfx(string assetPath, string title, string description) => BindAsset(Category.SFX, "Base/" + assetPath, title, description);
        public static void BindVoidVfx(string assetPath, string title, string description) => BindAsset(Category.SOTV_VFX, "DLC1/" + assetPath, title, description);
        public static void BindVoidSfx(string assetPath, string title, string description) => BindAsset(Category.SOTV_SFX, "DLC1/" + assetPath, title, description);
        
        public static void BindACVfx(string assetPath, string title, string description) => BindAsset(Category.AC_VFX, "DLC3/" + assetPath, title, description);
        public static void BindACSfx(string assetPath, string title, string description) => BindAsset(Category.AC_SFX, "DLC3/" + assetPath, title, description);
        
        public static void BindHCVfx(string assetPath, string title, string description) => BindAsset(Category.HC_VFX, "DLC4/" + assetPath, title, description);
        public static void BindHCSfx(string assetPath, string title, string description) => BindAsset(Category.HC_SFX, "DLC4/" + assetPath, title, description);

        
        
        
        public static void BindAsset(Category category, string assetPath, string title, string description)
        {
            try
            {
                var prefab = Addressables.LoadAssetAsync<GameObject>("RoR2/" + assetPath + ".prefab").WaitForCompletion();
                var config = AvOptions.Instance.Config.Bind(AvConfiguration.GetCategoryString(category), title, true, description);

                AvOptions.configEntries.Add(title, config);
                AvOptions.options.Add(new AvOptions.ConfigThing(title, category));
                
                prefab.AddComponent<BindVfx>().configKey = title;
            }
            catch (Exception e)
            {
                throw new ConfigurationException(assetPath, e);
            }
        }

    }
}