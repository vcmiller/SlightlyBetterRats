using System;
using System.Collections.Generic;
using System.Reflection;
using Infohazard.Core;
using Unity.Scripting.LifecycleManagement;

namespace SBR.Menu {
    [AutoStaticsCleanup]
    public static partial class SettingUtility {
        private static List<ISetting> _allSettings = null;

        public static IReadOnlyList<ISetting> GetAllSettings() {
            if (_allSettings != null) return _allSettings;

            _allSettings = new List<ISetting>();
            foreach (Type type in TypeUtility.AllTypes) {
                if (type.GetCustomAttribute<SettingsSourceAttribute>() == null) continue;

                foreach (PropertyInfo property in type.GetProperties(BindingFlags.Public | BindingFlags.Static)) {
                    if (!property.CanRead || !typeof(ISetting).IsAssignableFrom(property.PropertyType)) {
                        continue;
                    }

                    _allSettings.Add((ISetting)property.GetValue(null));
                }
            }

            return _allSettings;
        }
    }
}
