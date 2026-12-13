using System;
using JetBrains.Annotations;

namespace SBR.Menu {
    [AttributeUsage(AttributeTargets.Class)]
    [MeansImplicitUse(ImplicitUseTargetFlags.WithMembers)]
    public class SettingsSourceAttribute : Attribute { }
}
