using BepInEx.Configuration;
using RoR2;
using System;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Rendering.PostProcessing;
using DreadFogController = On.RoR2.DreadFogController;
using ILCursor = MonoMod.Cil.ILCursor;

namespace AVOptions.Configurations
{
    public class TheWakeConfiguration(ConfigFile configFile) : AvConfiguration(configFile, Category.HC_VFX, Effective.Immediately, "The Wake Post Processing", "Enables The Wake Events's post processing effects.")
    {

        protected override void HandleEvent(object x, EventArgs args)
        {
            var enabled = ((ConfigEntry<bool>)x).Value;
        }

        protected override void SetBehavior()
        {
            On.RoR2.DreadFogController.UpdatePostProcessing += DreadFogControllerOnUpdatePostProcessing;
        }
        
        
        void DreadFogControllerOnUpdatePostProcessing(DreadFogController.orig_UpdatePostProcessing orig, RoR2.DreadFogController self, bool isInDanger)
        {
            orig(self, isInDanger);
            
            if (self.safeVolume)
            {
                self.safeVolume.enabled = _configEntry.Value && self.enabled;
            }
            
            if (self.dangerVolume)
            {
                self.dangerVolume.enabled = _configEntry.Value && self.enabled;
            }
        }
    }
}
