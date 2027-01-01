using System.Xml;
using Verse;

namespace DivisionOfLabor
{
    /// <summary>Runs match only when the named setting was on at startup, so a change applies after a restart.</summary>
    public class PatchOperationSettingGated : PatchOperation
    {
        // Set by the XML loader.
#pragma warning disable CS0649
        private string? setting;
        private PatchOperation? match;
#pragma warning restore CS0649

        protected override bool ApplyWorker(XmlDocument xml)
        {
            bool enabled;
            switch (setting)
            {
                case nameof(DivisionOfLaborSettings.SplitHarvest):
                    enabled = DivisionOfLaborSettings.SplitHarvest;
                    break;
                case nameof(DivisionOfLaborSettings.SplitSurgery):
                    enabled = DivisionOfLaborSettings.SplitSurgery;
                    break;
                default:
                    Log.Error("[Division of Labor] Unknown patch setting: " + setting);
                    return false;
            }
            return !enabled || match == null || match.Apply(xml);
        }
    }
}
