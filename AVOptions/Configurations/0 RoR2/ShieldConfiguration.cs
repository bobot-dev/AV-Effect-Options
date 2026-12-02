using BepInEx.Configuration;
using RoR2;
using System;
using System.Linq;
using System.Reflection;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using MonoMod.Utils;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace AVOptions.Configurations
{
    public class ShieldConfiguration(ConfigFile configFile) : AvConfiguration(configFile, Category.BASE_VFX, Effective.NextActivation, "Shield Overlay", "Enables Shield overlay.")
    {
        protected override void HandleEvent(object x, EventArgs args) { }

        protected override void SetBehavior()
        {
            IL.RoR2.CharacterModel.UpdateOverlays += CharacterModelOnUpdateOverlays;
        }

        void CharacterModelOnUpdateOverlays(ILContext il)
        {
            var c = new ILCursor(il);
            if (!c.TryGotoNext(MoveType.After, x => x.MatchLdsfld<CharacterModel>(nameof(CharacterModel.voidShieldBoosterOverlay))) ||
                
                !c.TryGotoNext(MoveType.After,
                    x => x.MatchLdfld<RoR2.HealthComponent>(nameof(RoR2.HealthComponent.shield)),
                    x => x.MatchLdcR4(0),
                    x => x.MatchCgt()
                ))
            {
                Debug.LogError("ShieldConfiguration.CharacterModelOnUpdateOverlays HealthComponent.shield (1) TryGotoNext failed");
                return;
            }
            
            c.EmitDelegate<Func<bool, bool>>((state) => state && _configEntry.Value);
            
            if (!c.TryGotoNext(MoveType.After, x => x.MatchLdsfld<CharacterModel>(nameof(CharacterModel.voidShieldMaterial))) ||
                
                !c.TryGotoNext(MoveType.After,
                    x => x.MatchLdfld<RoR2.HealthComponent>(nameof(RoR2.HealthComponent.shield)),
                    x => x.MatchLdcR4(0),
                    x => x.MatchCgt()
                ))
            {
                Debug.LogError("ShieldConfiguration.CharacterModelOnUpdateOverlays HealthComponent.shield (2) TryGotoNext failed");
                return;
            }
            
            c.EmitDelegate<Func<bool, bool>>((state) => state && _configEntry.Value);
        }
    }
}
