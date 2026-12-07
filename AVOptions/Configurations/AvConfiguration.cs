
using BepInEx.Configuration;
using BepInEx.Logging;
using System;
using System.Collections.Generic;
using RoR2;

namespace AVOptions.Configurations
{

    public enum Category
    {
        VFX,
        SFX,
        
        SOTV_VFX,
        SOTV_SFX,
        
        SOTS_VFX,
        SOTS_SFX,
        
        AC_VFX,
        AC_SFX,
        
        HC_VFX,
        HC_SFX,
        
        UNIT_FX,
        
        FLICKERING,
    }
    
    /*static class Category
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
    }*/
    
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
        string _name;
        
        
        public string settingName;
        public Category category;

        public static string GetCategoryString(Category category)
        {
            if (category == Category.FLICKERING)
                return "FLICKERING/FLASHING";
            
            
            return category.ToString().Replace("_", " ");
        }

        public ConfigEntry<bool> ConfigEntry
        {
            get => _configEntry;
        }

        protected AvConfiguration(ConfigFile configFile, Category category, string effective, string key, string description, bool defaultSetting = true, bool needsEffectCatalog = false)
        {
            _name = $"c.t.a.c.{GetType().Name}";
            _logger = Logger.CreateLogSource(_name);
            try
            {
                this.category = category;
                settingName = key;
                
                description = $"{description}{effective}";
                
                _configEntry = configFile.Bind(GetCategoryString(category), key, defaultSetting, description);


                if (needsEffectCatalog)
                {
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
                
                AvOptions.configEntries.Add(key, _configEntry);
                
                AvOptions.options.Add(new AvOptions.ConfigThing(key, category));

                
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
    
    public class ConfigurationComp : IComparer<AvConfiguration>
    {
        public int Compare(AvConfiguration x, AvConfiguration y)
        {
            if (x != null && y != null && x.category.CompareTo(y.category) != 0 && string.Compare(x.ConfigEntry.Definition.Key, y.ConfigEntry.Definition.Key, StringComparison.Ordinal) != 0)
            {
                return x.category.CompareTo(y.category);
            }
            return 0;
            
        }
    }
}
