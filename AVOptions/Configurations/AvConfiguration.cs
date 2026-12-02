
using BepInEx.Configuration;
using BepInEx.Logging;
using System;
using RoR2;

namespace AVOptions.Configurations
{

    static class Category
    {
        public static readonly string FLICKERING = "Flickering/Flashing".ToUpper();
        
        public static readonly string BASE_VFX = "VFX";
        public static readonly string BASE_SFX = "SFX";
        public static readonly string VOID_VFX = "SOTV VFX";
        public static readonly string VOID_SFX = "SOTV SFX";
        public static readonly string UNIT_EFFECTS = "Unit FX";
        
        public static readonly string SOTS_VFX = "SOTS VFX";
        public static readonly string SOTS_SFX = "SOTS SFX";
        
        public static readonly string AC_VFX = "AC VFX";
        public static readonly string AC_SFX = "AC SFX";
        
        public static readonly string HC_VFX = "HC VFX";
        public static readonly string HC_SFX = "HC SFX";
    }
    
    static class Effective
    {
        public static readonly string Custom = "";
        
        public static readonly string Immediately = "\n\nEffective immediately";
        public static readonly string NextActivation = "\n\nEffective upon next activation";
        public static readonly string NextStage = "\n\nEffective upon next activation";
    }

    public abstract class AvConfiguration
    { 
        protected ConfigEntry<bool> _configEntry;
        protected ManualLogSource _logger;
        
        //static readonly RiskOfOptions s_riskOfOptions = RiskOfOptions.Instance;
        string _name;

        protected AvConfiguration(ConfigFile configFile, string category, string effective, string key, string description, bool defaultSetting = true, bool needsEffectCatalog = false)
        {
            _name = $"c.t.a.c.{GetType().Name}";
            _logger = Logger.CreateLogSource(_name);
            try
            {
                description = $"{description}{effective}";
                
                
                _configEntry = configFile.Bind(category, key, defaultSetting, description);


                if (needsEffectCatalog)
                {
                    if (EffectCatalog.availability.available)
                    {
                        
                    }
                    
                    _configEntry.SettingChanged += (sender, args) =>
                    {
                        if (EffectCatalog.availability.available)
                            HandleEvent(sender, args);
                    };
                    
                    EffectCatalog.availability.CallWhenAvailable((() =>
                    {
                        SetBehavior();
                        HandleEvent(_configEntry, null);
                    }));
                }
                else
                {
                    SetBehavior();
                    HandleEvent(_configEntry, null);
                    
                    _configEntry.SettingChanged += HandleEvent;
                }
 
                AVOptions.RiskOfOptions.AddOption(_configEntry);
                
                _logger.LogDebug("Configuration completed.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex);
                throw new ConfigurationException(_name, ex);
            }
        }

        protected abstract void HandleEvent(object x, EventArgs args);

        protected abstract void SetBehavior();
    }
}
