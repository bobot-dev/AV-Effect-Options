using BepInEx.Configuration;
using RoR2;
using System;

namespace AVOptions.Configurations
{
    public class PlasmaShrimpAudioConfiguration(ConfigFile configFile) : AvConfiguration(configFile, Category.SOTV_SFX, Effective.Immediately, "Plasma Shrimp Sounds", "Sounds like bowling!.", true, true)
    {
        static EffectDef s_effectDef;

        protected override void HandleEvent(object x, EventArgs args)
        {
            var enabled = ((ConfigEntry<bool>)x).Value;
            
            s_effectDef.spawnSoundEventName = enabled ? "Play_item_void_critGlasses" : string.Empty;
        }

        protected override void SetBehavior()
        {
            var effectIndex = EffectCatalog.FindEffectIndex("MissileVoidOrbEffect");
            s_effectDef = EffectCatalog.GetEffectDef(effectIndex);
            
            s_effectDef.spawnSoundEventName = _configEntry.Value ? "Play_item_void_critGlasses" : string.Empty;
        }
    }
    
    public class PlasmaShrimpVisualConfiguration(ConfigFile configFile) : AvConfiguration(configFile, Category.SOTV_VFX, Effective.Immediately, "Plasma Shrimp Orbs", "It's the missiles that shoot out.")
    {
        static EffectDef s_effectDef;

        protected override void HandleEvent(object x, EventArgs args) { }

        protected override void SetBehavior()
        {
            On.RoR2.Orbs.MissileVoidOrb.GetOrbEffect += (orig, self) =>
            {
                var orb = orig(self);

                return _configEntry.Value ? orb : null;
            };
        }
    }
}
