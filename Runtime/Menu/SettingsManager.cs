// The MIT License (MIT)
//
// Copyright (c) 2026-present Val Miller
//
// Permission is hereby granted, free of charge, to any person obtaining a copy
// of this software and associated documentation files (the "Software"), to deal
// in the Software without restriction, including without limitation the rights
// to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
// copies of the Software, and to permit persons to whom the Software is
// furnished to do so, subject to the following conditions:
//
// The above copyright notice and this permission notice shall be included in all
// copies or substantial portions of the Software.
//
// THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
// IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
// FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
// AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
// LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
// OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
// SOFTWARE.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Infohazard.Core;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace SBR.Menu {
    [AutoStaticsCleanup]
    public static partial class SettingsManager {
        private static List<ISetting> _allSettings = null;
        private static Dictionary<string, ISetting> _settingsByName = new();

        public static IEnumerable<ISetting> AllSettings {
            get {
                Initialize();
                return _settingsByName.Values;
            }
        }

        public static IEnumerable<ISetting> GetSettings(Type t) {
            Initialize();
            return _settingsByName.Values.Where(s => s.SettingType == t);
        }

        public static ISetting<T> GetSetting<T>(string key) {
            Initialize();
            return (ISetting<T>) GetSetting(key);
        }

        public static ISetting GetSetting(string key) {
            Initialize();
            return string.IsNullOrEmpty(key) ? null : _settingsByName.GetValueOrDefault(key);
        }

        private static void Initialize() {
            foreach (ISetting setting in GetAllSettings()) {
                if (!_settingsByName.TryAdd(setting.Key, setting)) continue;
                setting.Load();
            }
        }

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
