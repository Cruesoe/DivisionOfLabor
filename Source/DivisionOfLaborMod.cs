using System.Reflection;
using HarmonyLib;
using UnityEngine;
using Verse;

namespace DivisionOfLabor
{
    public class DivisionOfLaborMod : Mod
    {
        public DivisionOfLaborMod(ModContentPack content) : base(content)
        {
            GetSettings<DivisionOfLaborSettings>();
            new Harmony(content.PackageId).PatchAll(Assembly.GetExecutingAssembly());
        }

        public override string SettingsCategory()
        {
            return Content.Name;
        }

        public override void DoSettingsWindowContents(Rect inRect)
        {
            DivisionOfLaborSettings.DoWindowContents(inRect);
        }
    }
}
