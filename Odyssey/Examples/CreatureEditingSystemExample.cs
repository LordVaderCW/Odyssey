using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Odyssey.Classes.Systems.Editor.Creatures;

namespace Odyssey.Examples
{
    class CreatureEditingSystemExample
    {
        public void CreatureEditing()
        {
            clsUTCEditor editor = new clsUTCEditor(
    @"C:\KOTOR\Override\custom_jedi.utc",
    0);

            editor.SetCreatureName(
                "Jedi",
                "Guardian");

            editor.Tag = "CUSTOM_JEDI";
            editor.TemplateResRef = "custom_jedi";

            editor.ConfigureAbilities(
                18,
                14,
                16,
                12,
                16,
                14);

            editor.ConfigureHitPoints(
                100,
                150,
                150);

            editor.ConfigureForcePoints(
                120,
                120);

            editor.Alignment = 100;

            editor.SetSkillRank(
                CreatureSkill.Awareness,
                15);

            editor.SetSkillRank(
                CreatureSkill.TreatInjury,
                12);

            editor.PrimaryClassLevel = 20;

            editor.SetScript(
                CreatureScriptEvent.OnSpawn,
                "k_def_spawn01");

            editor.AddInventoryItem(
                "g_i_medeqpmnt01",
                5,
                true);

            editor.Plot = false;
            editor.MinimumOneHitPoint = false;
            editor.NoPermanentDeath = false;

            editor.Validate();

            editor.SaveAs(
                @"C:\KOTOR\Override\custom_jedi_v2.utc",
                true);
        }
    }
}
