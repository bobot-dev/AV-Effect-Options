using System;
using BepInEx.Configuration;
using BepInEx.Logging;
using RoR2;
using System.Reflection;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using MonoMod.Utils;
using UnityEngine;

namespace AVOptions.Configurations
{
    public class FrelicParticlesConfiguration(ConfigFile configFile) : AvConfiguration(configFile, Category.VFX, Effective.Immediately, "Frost Relic Particles", Description)
    {
        const string Description =
            """
            Enables the chunk and ring effects of Frost Relic.
            Does not affect the spherical area effect that indicates the item's area of effect, or the floating ice crystal that follows characters with the Frost Relic item.
            """;
        
        protected override void HandleEvent(object x, EventArgs args) { }

        protected override void SetBehavior()
        {
            IL.RoR2.IcicleAuraController.OnIcicleGained += IcicleAuraControllerOnOnIcicleGained;
            IL.RoR2.IcicleAuraController.OnIciclesActivated += IcicleAuraControllerOnIciclesActivated;
        }
        void IcicleAuraControllerOnOnIcicleGained(ILContext il)
        {
            var c = new ILCursor(il);
            var label = c.DefineLabel();
            
            if (!c.TryGotoNext(MoveType.Before, 
                    x => x.MatchLdarg(0),
                    x => x.MatchLdfld<RoR2.IcicleAuraController>(nameof(RoR2.IcicleAuraController.procParticles))
                ))
            {
                _logger.LogWarning("FrelicParticlesConfiguration.IcicleAuraControllerOnOnIcicleGained procParticles TryGotoNext failed");
                return;
            }

            c.EmitDelegate(() => _configEntry.Value);
            c.Emit(OpCodes.Brfalse, label);
            
            if (!c.TryGotoNext(MoveType.Before, x => x.MatchRet()))
            {
                _logger.LogWarning("FrelicParticlesConfiguration.IcicleAuraControllerOnOnIcicleGained ret TryGotoNext failed");
                return;
            }
            
            c.MarkLabel(label);
        }
        
        void IcicleAuraControllerOnIciclesActivated(ILContext il)
        {
            var c = new ILCursor(il);
            var label = c.DefineLabel();
            var stupidLabel = c.DefineLabel();
            
            if (!c.TryGotoNext(MoveType.Before, 
                    x => x.MatchLdloca(out _),
                    x => x.MatchLdcI4(1),
                    x => x.MatchCallOrCallvirt<ParticleSystem.MainModule>("set_loop")
                ))
            {
                _logger.LogWarning("FrelicParticlesConfiguration.IcicleAuraControllerOnIciclesActivated set_loop TryGotoNext failed");
                return;
            }

            c.Emit(OpCodes.Dup);
            c.EmitDelegate<Func<ParticleSystem, bool>>((part) => _configEntry.Value || part.name == "Area");

            c.Emit(OpCodes.Brtrue, stupidLabel);

            c.Emit(OpCodes.Pop);
            
            c.Emit(OpCodes.Br, label);
            c.MarkLabel(stupidLabel);
            
            if (!c.TryGotoNext(MoveType.After, 
                    x => x.MatchCallOrCallvirt<ParticleSystem>(nameof(ParticleSystem.Play))
                ))
            {
                _logger.LogWarning("FrelicParticlesConfiguration.IcicleAuraControllerOnIciclesActivated ParticleSystem.Play TryGotoNext failed");
                return;
            }
            
            c.MarkLabel(label);
        }
    }
    
    public class FrelicSoundConfiguration(ConfigFile configFile) : AvConfiguration(configFile, Category.SFX, Effective.Immediately, "Frost Relic Sound", "Enables the sound effects of Frost Relic's on-kill proc.")
    {
        protected override void HandleEvent(object x, EventArgs args) { }

        protected override void SetBehavior()
        {
            IL.RoR2.IcicleAuraController.OnIciclesActivated += IcicleAuraControllerOnIciclesActivated;
        }
        void IcicleAuraControllerOnIciclesActivated(ILContext il)
        {
            var c = new ILCursor(il);
            var label = c.DefineLabel();
            
            if (!c.TryGotoNext(MoveType.Before, 
                    x => x.MatchLdstr("Play_item_proc_icicle")
                ))
            {
                _logger.LogWarning("FrelicSoundConfiguration.IcicleAuraControllerOnIciclesActivated Play_item_proc_icicle TryGotoNext failed");
                return;
            }

            
            c.EmitDelegate(() => _configEntry.Value);
            c.Emit(OpCodes.Brfalse, label);
            
            if (!c.TryGotoNext(MoveType.After, 
                    x => x.MatchCallOrCallvirt(typeof(Util), nameof(Util.PlaySound)),
                    x => x.MatchPop()
                ))
            {
                _logger.LogWarning("FrelicSoundConfiguration.IcicleAuraControllerOnIciclesActivated PlaySound TryGotoNext failed");
                return;
            }
            
            c.MarkLabel(label);
        }
    }
    
    public class FrelicFOVConfiguration(ConfigFile configFile) : AvConfiguration(configFile, Category.VFX, Effective.Immediately, "Frost Relic FOV", "Enables the temporary FOV change that Frost Relic's on-kill proc gives.")
    {
        protected override void HandleEvent(object x, EventArgs args) { }

        protected override void SetBehavior()
        {
            IL.RoR2.IcicleAuraController.OnIciclesActivated += IcicleAuraControllerOnIciclesActivated;
        }
        void IcicleAuraControllerOnIciclesActivated(ILContext il)
        {
            var c = new ILCursor(il);
            ILLabel label = null;
            

            if (!c.TryGotoNext(MoveType.After, 
                    x => x.MatchCallOrCallvirt<UnityEngine.Object>("op_Implicit"),
                    x => x.MatchBrfalse(out label)
                ))
            {
                _logger.LogWarning("FrelicFOVConfiguration.IcicleAuraControllerOnIciclesActivated op_Implicit TryGotoNext failed");
                return;
            }
            
            c.EmitDelegate(() => _configEntry.Value);
            c.Emit(OpCodes.Brfalse, label);
        }
    }
}
