using BepInEx.Configuration;
using RoR2;
using System;
using EntityStates.Drone.DroneBombardment;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using UnityEngine;
using UnityEngine.AddressableAssets;
using ILCursor = MonoMod.Cil.ILCursor;

namespace AVOptions.Configurations
{
    public class BombardmentDroneConfiguration(ConfigFile configFile) : AvConfiguration(configFile, Category.UNIT_EFFECTS, Effective.Immediately, "Bombardment Drone Lightning", "Enables Bombardment Drone's lightning effect.")
    {
        protected override void HandleEvent(object x, EventArgs args)
        {
            var enabled = ((ConfigEntry<bool>)x).Value;
        }

        protected override void SetBehavior()
        {
            IL.EntityStates.Drone.DroneBombardment.BombardmentDroneSkill.SpawnBombardmentRays += BombardmentDroneSkillOnSpawnBombardmentRays;
        }

        void BombardmentDroneSkillOnSpawnBombardmentRays(ILContext il)
        {
            var c = new ILCursor(il);
            var rayLabel = c.DefineLabel();
            var impactLabel = c.DefineLabel();
            
            if (!c.TryGotoNext(MoveType.Before, 
                    x => x.MatchLdsfld<BombardmentDroneSkill>(nameof(BombardmentDroneSkill.RaysVFX))
                ))
            {
                _logger.LogWarning("BombardmentDroneConfiguration.BombardmentDroneSkillOnSpawnBombardmentRays BombardmentDroneSkill.RaysVFX TryGotoNext failed");
                return;
            }

            
            c.EmitDelegate(() => _configEntry.Value);
            c.Emit(OpCodes.Brfalse, rayLabel);
            
            
            if (!c.TryGotoNext(MoveType.After, 
                    x => x.MatchCallOrCallvirt(typeof(RoR2.EffectManager), nameof(RoR2.EffectManager.SimpleEffect))
                ))
            {
                _logger.LogWarning("BombardmentDroneConfiguration.BombardmentDroneSkillOnSpawnBombardmentRays SimpleEffect TryGotoNext failed");
                return;
            }

            c.MarkLabel(rayLabel);
            
            
            if (!c.TryGotoNext(MoveType.Before, 
                    x => x.MatchLdarg(0),
                    x => x.MatchLdfld<BombardmentDroneSkill>(nameof(BombardmentDroneSkill.impactEffectPrefab))
                ))
            {
                _logger.LogWarning("BombardmentDroneConfiguration.BombardmentDroneSkillOnSpawnBombardmentRays BombardmentDroneSkill.impactEffectPrefab TryGotoNext failed");
                return;
            }

            
            c.EmitDelegate(() => _configEntry.Value);
            c.Emit(OpCodes.Brfalse, impactLabel);
            
            
            if (!c.TryGotoNext(MoveType.After, 
                    x => x.MatchCallOrCallvirt(typeof(RoR2.EffectManager), nameof(RoR2.EffectManager.SpawnEffect))
                ))
            {
                _logger.LogWarning("BombardmentDroneConfiguration.BombardmentDroneSkillOnSpawnBombardmentRays SpawnEffect TryGotoNext failed");
                return;
            }

            c.MarkLabel(impactLabel);

        }
    }
}
