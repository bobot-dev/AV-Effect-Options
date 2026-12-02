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
    public class OpalConfiguration(ConfigFile configFile) : AvConfiguration(configFile, Category.VOID_VFX, Effective.Custom, 
        "Oddly-shaped Opal Bubble", "Enables Oddly-shaped Opal's bubble effect.\n\nEffective somewhere between immediately and in like 10 seconds")
    {
        protected override void HandleEvent(object x, EventArgs args) { }

        protected override void SetBehavior()
        {
            IL.RoR2.CharacterBody.UpdateAllTemporaryVisualEffects += CharacterBodyOnUpdateAllTemporaryVisualEffects;
        }

        void CharacterBodyOnUpdateAllTemporaryVisualEffects(ILContext il)
        {
            var c = new ILCursor(il);
  
            if (!c.TryGotoNext(MoveType.After, x => x.MatchLdsfld(typeof(CharacterBody.AssetReferences), nameof(CharacterBody.AssetReferences.outOfCombatArmorEffectPrefab))) ||
                
                !c.TryGotoNext(MoveType.After, x => 
                        x.MatchLdsfld(typeof(DLC1Content.Buffs), nameof(DLC1Content.Buffs.OutOfCombatArmorBuff)), 
                        x => x.MatchCallOrCallvirt<CharacterBody>(nameof(CharacterBody.HasBuff))
                ))
            {
                Debug.LogError("OpalConfiguration.CharacterBodyOnUpdateAllTemporaryVisualEffects HasBuff(DLC1Content.Buffs.OutOfCombatArmorBuff) TryGotoNext failed");
                return;
            }
            
            c.EmitDelegate<Func<bool, bool>>((state) => state && _configEntry.Value);
        }
    }
}
