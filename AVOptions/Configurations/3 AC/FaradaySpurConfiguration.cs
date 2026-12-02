using BepInEx.Configuration;
using RoR2;
using System;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace AVOptions.Configurations
{
    public class FaradaySpurConfiguration(ConfigFile configFile) : AvConfiguration(configFile, Category.AC_VFX, Effective.Immediately, "Faraday Spur Explosion", "Enables Faraday Spur's explosion.")
    {
        static Transform s_strikeTransform;
        static EffectComponent s_effectComponent;

        protected override void HandleEvent(object x, EventArgs args)
        {
            // var enabled = ((ConfigEntry<bool>)x).Value;
            //
            // s_effectComponent.enabled = enabled;
            //
            // for (var i = 0; i < s_strikeTransform.childCount; i++)
            //     s_strikeTransform.GetChild(i).gameObject.SetActive(enabled);
        }

        protected override void SetBehavior()
        {
            // var prefab = Addressables.LoadAssetAsync<GameObject>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_DLC3_Items_JumpDamageStrike.JumpDamageStrikeVFX_prefab).WaitForCompletion();
            // s_strikeTransform = prefab.transform;
            // s_effectComponent = prefab.GetComponent<EffectComponent>();
            // s_effectComponent.enabled = _configEntry.Value;
            
            IL.RoR2.Items.JumpDamageStrikeBodyBehavior.DischargeEffects += JumpDamageStrikeBodyBehaviorOnDischargeEffects;
        }
        
        void JumpDamageStrikeBodyBehaviorOnDischargeEffects(ILContext il)
        {
            var c = new ILCursor(il);
            var label = c.DefineLabel();
            
            
            
            
            if (!c.TryGotoNext(MoveType.Before, 
                    x => x.MatchLdsfld(typeof(CharacterBody.CommonAssets), nameof(CharacterBody.CommonAssets.jumpDamageStrikeLightningStrikePrefab))
                ))
            {
                _logger.LogWarning("FaradaySpurConfiguration.JumpDamageStrikeBodyBehaviorOnDischargeEffects BombardmentDroneSkill.RaysVFX TryGotoNext failed");
                return;
            }

            
            c.EmitDelegate(() => _configEntry.Value);
            c.Emit(OpCodes.Brfalse, label);
            
            
            if (!c.TryGotoNext(MoveType.After, 
                    x => x.MatchCallOrCallvirt(typeof(RoR2.EffectManager), nameof(RoR2.EffectManager.SpawnEffect))
                ))
            {
                _logger.LogWarning("FaradaySpurConfiguration.JumpDamageStrikeBodyBehaviorOnDischargeEffects SpawnEffect TryGotoNext failed");
                return;
            }

            c.MarkLabel(label);
        }
    }
    
    public class FaradaySpurSoundConfiguration(ConfigFile configFile) : AvConfiguration(configFile, Category.AC_SFX, Effective.Immediately, "Faraday Spur Charge Sound", "Enables Faraday Spur's zapping sound it makes when charged.")
    {
        static Transform s_soundEmitterTransform;

        protected override void HandleEvent(object x, EventArgs args)
        {
            var enabled = ((ConfigEntry<bool>)x).Value;
            s_soundEmitterTransform.gameObject.SetActive(enabled);
        }

        protected override void SetBehavior()
        {
            var prefab = Addressables.LoadAssetAsync<GameObject>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_DLC3_Items_JumpDamageStrike.JumpDamageStrikeLightningAura_prefab).WaitForCompletion();
            s_soundEmitterTransform = prefab.transform.GetChild(0).GetChild(2);
        }
    }
}
