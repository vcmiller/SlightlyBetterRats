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

namespace SBR.Menu {
    public class SettingsManager : Singleton<SettingsManager> {
        private readonly Dictionary<string, ISetting> _settingsByName = new();

        public IEnumerable<ISetting> AllSettings => _settingsByName.Values;

        public IEnumerable<ISetting> GetSettings(Type t) {
            return _settingsByName.Values.Where(s => s.SettingType == t);
        }

        public ISetting<T> GetSetting<T>(string key) {
            return (ISetting<T>) GetSetting(key);
        }

        public ISetting GetSetting(string key) {
            return string.IsNullOrEmpty(key) ? null : _settingsByName.GetValueOrDefault(key);
        }

        public override void Initialize() {
            foreach (ISetting setting in SettingUtility.GetAllSettings()) {
                if (!_settingsByName.TryAdd(setting.Key, setting)) continue;
                setting.Load();
            }
        }
    }
}
