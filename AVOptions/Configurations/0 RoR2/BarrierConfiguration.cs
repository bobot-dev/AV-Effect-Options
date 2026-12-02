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
    public class BarrierConfiguration(ConfigFile configFile) : AvConfiguration(configFile, Category.BASE_VFX, Effective.Custom, 
        "Barrier Bubble", "Enables the bubble effect when you have barrier.\n\nEffective somewhere between immediately and in like 10 seconds")
    {
        protected override void HandleEvent(object x, EventArgs args) { }

        protected override void SetBehavior()
        {
            IL.RoR2.CharacterBody.UpdateAllTemporaryVisualEffects += CharacterBodyOnUpdateAllTemporaryVisualEffects;
            IL.RoR2.CharacterBody.OnSkillCooldown += CharacterBodyOnOnSkillCooldown; //why the fuck dose the overlay get triggered by this entirely separate from the normal overlay??????????
        }

        void CharacterBodyOnUpdateAllTemporaryVisualEffects(ILContext il)
        {
            var c = new ILCursor(il);
            if (!c.TryGotoNext(MoveType.After, x => x.MatchLdsfld(typeof(CharacterBody.AssetReferences), nameof(CharacterBody.AssetReferences.barrierTempEffectPrefab))) ||
                
                !c.TryGotoNext(MoveType.After,
                    x => x.MatchLdfld<RoR2.HealthComponent>(nameof(RoR2.HealthComponent.barrier)),
                    x => x.MatchLdcR4(0),
                    x => x.MatchCgt()
                ))
            {
                Debug.LogError("OpalConfiguration.CharacterBodyOnUpdateAllTemporaryVisualEffects HealthComponent.barrier TryGotoNext failed");
                return;
            }
            
            c.EmitDelegate<Func<bool, bool>>((state) => state && _configEntry.Value);
        }
        
        void CharacterBodyOnOnSkillCooldown(ILContext il)
        {
            var c = new ILCursor(il);
            if (!c.TryGotoNext(MoveType.After, x => x.MatchLdsfld(typeof(CharacterBody.AssetReferences), nameof(CharacterBody.AssetReferences.barrierTempEffectPrefab))) ||
                
                !c.TryGotoNext(MoveType.After,
                    x => x.MatchLdfld<RoR2.HealthComponent>(nameof(RoR2.HealthComponent.barrier)),
                    x => x.MatchLdcR4(0),
                    x => x.MatchCgt()
                ))
            {
                Debug.LogError("OpalConfiguration.CharacterBodyOnOnSkillCooldown HealthComponent.barrier TryGotoNext failed");
                return;
            }
            
            c.EmitDelegate<Func<bool, bool>>((state) => state && _configEntry.Value);

        }
    }
}
