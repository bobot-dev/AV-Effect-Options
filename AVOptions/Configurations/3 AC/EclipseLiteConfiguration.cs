using BepInEx.Configuration;
using RoR2;
using System;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using UnityEngine;
using UnityEngine.AddressableAssets;
using ILCursor = MonoMod.Cil.ILCursor;

namespace AVOptions.Configurations
{
    public class EclipseLiteConfiguration(ConfigFile configFile) : AvConfiguration(configFile, Category.AC_VFX, Effective.Immediately, "Eclipse Lite", "Enables Eclipse Lite's splash effect.")
    {

        protected override void HandleEvent(object x, EventArgs args)
        {
            var enabled = ((ConfigEntry<bool>)x).Value;
        }

        protected override void SetBehavior()
        {
            IL.RoR2.CharacterBody.OnSkillCooldown += CharacterBodyOnOnSkillCooldown;
        }
        void CharacterBodyOnOnSkillCooldown(ILContext il)
        {
            var c = new ILCursor(il);
            var label = c.DefineLabel();
            
            if (!c.TryGotoNext(MoveType.Before, 
                    x => x.MatchLdsfld(typeof(RoR2.CharacterBody.CommonAssets), nameof(RoR2.CharacterBody.CommonAssets.barrierOnCooldownPrefab))
                ))
            {
                _logger.LogWarning("EclipseLiteConfiguration.CharacterBodyOnOnSkillCooldown CharacterBody.CommonAssets.barrierOnCooldownPrefab TryGotoNext failed");
                return;
            }

            
            c.EmitDelegate(() => _configEntry.Value);
            c.Emit(OpCodes.Brfalse, label);
            
            
            if (!c.TryGotoNext(MoveType.After, 
                    x => x.MatchCallOrCallvirt(typeof(RoR2.EffectManager), nameof(RoR2.EffectManager.SimpleEffect))
                ))
            {
                _logger.LogWarning("EclipseLiteConfiguration.CharacterBodyOnOnSkillCooldown SimpleEffect TryGotoNext failed");
                return;
            }

            c.MarkLabel(label);

        }
    }
}
