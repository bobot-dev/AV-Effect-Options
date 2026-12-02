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
    public class MajorCatastropheConfiguration(ConfigFile configFile) : AvConfiguration(configFile, Category.HC_VFX, Effective.NextActivation, "Major Catastrophe Post Processing", "Enables Major Catastrophe post processing effects.")
    {

        protected override void HandleEvent(object x, EventArgs args) { }

        protected override void SetBehavior()
        {
            On.RoR2.HollowFogController.OnCameraPreRender += (orig, self, sceneCamera) =>
            {
                orig(self, sceneCamera);
                if (self.ppVolume.enabled && !_configEntry.Value)
                    self.ppVolume.enabled = false;
            };
        }
    }
}
