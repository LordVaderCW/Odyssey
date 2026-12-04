// Odyssey SDK: ModelMetadataRegistry.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace Odyssey.Classes.Systems.MetaDataSystem
{
    /// <summary>
    /// Classifies Odyssey models using game-specific
    /// resource naming conventions.
    ///
    /// Classifications are descriptive browsing metadata,
    /// not authoritative MDL engine classifications.
    /// </summary>
    public static class ModelMetadataRegistry
    {
        #region Classification

        /// <summary>Provides classification functionality in the Odyssey.Classes.Systems.MetaDataSystem namespace.</summary>
        public sealed class Classification
        {
            /// <summary>Stores the category.</summary>
            public readonly string Category;
            /// <summary>Stores the detail.</summary>
            public readonly string Detail;
            /// <summary>Stores the evidence.</summary>
            public readonly string Evidence;

            /// <summary>Initializes a new instance of <c>Classification</c>.</summary>
            /// <param name="category">The category value.</param>
            /// <param name="detail">The detail value.</param>
            /// <param name="evidence">The evidence value.</param>
            public Classification(
                string category,
                string detail,
                string evidence)
            {
                this.Category = category;
                this.Detail = detail;
                this.Evidence = evidence;
            }

            /// <summary>Returns the text representation of this object.</summary>
            /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
            public override string ToString()
            {
                if (string.IsNullOrEmpty(this.Detail))
                {
                    return this.Category;
                }

                return this.Category + " - " + this.Detail;
            }
        }

        #endregion

        #region Classification Rule

        /// <summary>Provides rule functionality in the Odyssey.Classes.Systems.MetaDataSystem namespace.</summary>
        private sealed class Rule
        {
            /// <summary>Stores the pattern.</summary>
            public readonly Regex Pattern;
            /// <summary>Stores the value.</summary>
            public readonly Classification Value;

            /// <summary>Initializes a new instance of <c>Rule</c>.</summary>
            /// <param name="expression">The expression value.</param>
            /// <param name="category">The category value.</param>
            /// <param name="detail">The detail value.</param>
            /// <param name="evidence">The evidence value.</param>
            public Rule(
                string expression,
                string category,
                string detail,
                string evidence)
            {
                this.Pattern = new Regex(
                    expression,
                    RegexOptions.IgnoreCase |
                    RegexOptions.CultureInvariant);

                this.Value = new Classification(
                    category,
                    detail,
                    evidence);
            }
        }

        #endregion

        #region Constants

        /// <summary>Stores the maps category.</summary>
        public const string MapsCategory = "Maps";

        /// <summary>Stores the unknown category.</summary>
        public const string UnknownCategory = "Other models";

        /// <summary>Stores the k2 shared evidence.</summary>
        private const string K2SharedEvidence =
            "K2 KEY inventory; shared K1 naming convention";

        #endregion

        #region KOTOR Classification Rules

        /// <summary>Stores the rules.</summary>
        private static readonly Rule[] Rules = new Rule[]
        {
            new Rule(
                "^(gidy_intlight|gidy_sun|m14light)$",
                "Lighting rigs",
                "Scene lighting",
                "Inspected K1 MDL: dummy roots and light nodes"),

            new Rule(
                "^hcrates$",
                "Environment props",
                "Crate scenery with collision geometry",
                "Inspected K1 MDL: crate meshes, LZA crate textures and AABB"),

            new Rule(
                "^h_m_hi01$",
                "Character rigs",
                "Facial/upper-body character rig",
                "Inspected K1 MDL: Character, facial hierarchy, CSpar2 supermodel"),

            new Rule(
                "^h_m_hibody$",
                "Character rigs",
                "Body character rig",
                "Inspected K1 MDL: Character, articulated torso and limbs"),

            new Rule(
                "^load_sw$",
                "GUI",
                "Loading-screen geometry",
                "Inspected K1 MDL: load_sw textures and statusbar node"),

            new Rule(
                "^lplanet_01$",
                "Planets",
                "GUI planet display",
                "Inspected K1 MDL: Planet mesh, GUI_yavin_1, rotate/zoomin clips"),

            new Rule(
                "^lqa_(dewback|gizka|mykal)$",
                "Creatures",
                "Alternate named creature models",
                "Inspected K1 MDLs: Character classification and creature mesh hierarchies"),

            new Rule(
                "^m24_vine1$",
                "Environment props",
                "Hanging vine",
                "Inspected K1 MDL: Placeable, PLC_DnglVine textures"),

            new Rule(
                "^mqa_01a$",
                "Development scenes",
                "Mixed test scene (inferred purpose)",
                "Inspected K1 MDL: Testmaterial meshes, creature textures, emitters and references"),

            new Rule(
                "^mydoor2?$",
                "Doors",
                "Alternate named door models",
                "Inspected K1 MDLs: Door classification and door meshes"),

            new Rule(
                "^plcaa$",
                "Development scenes",
                "Ruler-textured test scene (inferred purpose)",
                "Inspected K1 MDL: Ruler01 textures, BoxSpin and AABB geometry"),

            new Rule(
                "^skyboxbase$",
                "Environment props",
                "Skybox scenery",
                "Inspected K1 MDL: Sky1-Sky4 meshes and LSL_sky textures"),

            new Rule(
                "^sol_start$",
                "Development helpers",
                "Start marker (inferred purpose)",
                "Inspected K1 MDL: simple NGon/Line geometry with Toolcolors texture"),

            new Rule(
                "^spawnpoint$",
                "Development helpers",
                "Spawn marker (inferred purpose)",
                "Inspected K1 MDL: SpawnPoint root and untextured Prism01"),

            new Rule(
                "^upgitem_light$",
                "Special VFX",
                "Item-upgrade display lighting/camera rig",
                "Inspected K1 MDL: camera hooks, light nodes and WeaponGui plane"),

            new Rule(
                "^(cgbody_light|cghead_light|cgmain_light|char3d_light|charmain_light|charrec_light|galaxy|lmg_distort)$",
                "Special VFX",
                "",
                "User register"),

            new Rule(
                "^(charviewaxis|lmi_doornotready)$|^gi_",
                "Engine interface",
                "",
                "User register"),

            new Rule(
                "^(ad_saul|darthband_h)$",
                "Special character heads",
                "",
                "User register"),

            new Rule(
                "^(crossgob|hal0[1-4]gob)$",
                "Cut content - Sleheyron",
                "User identification; provenance not independently verified",
                "User register"),

            new Rule(
                "^(computer|empty|spacesuit01|watersuit)$",
                "Miscellaneous",
                "",
                "User register"),

            new Rule(
                "^fx_carbref$",
                "Standard FX",
                "Carbonite FX",
                "User register"),

            new Rule(
                "^fxc?_droid[0-9]",
                "Standard FX",
                "Droid destruction FX",
                "User register"),

            new Rule(
                "^fx_explode_",
                "Standard FX",
                "Explosion FX",
                "User register"),

            new Rule(
                "^fx_flame",
                "Standard FX",
                "Flame FX",
                "User register"),

            new Rule(
                "^fx_|^fxc_|^fxmuzzle$",
                "Standard FX",
                "",
                "User register / K1 inventory"),

            new Rule(
                "^gui_|^(3dgui|maingui|mainmenu|mainmenu_model|gui3d_room)$",
                "GUI",
                "",
                "User register / K1 inventory"),

            new Rule(
                "^p[fm]h[abc][0-9]{2}$",
                "Player heads",
                "",
                "K1 head naming family; heads.2da references"),

            new Rule(
                "^p[fm]b",
                "Player bodies",
                "",
                "K1 body naming family; appearance.2da references"),

            new Rule(
                "^a_jedirobe_|^shirt_",
                "Clothing and robes",
                "",
                "K1 inventory"),

            new Rule(
                "^old_",
                "Elderly NPCs",
                "",
                "K1 inventory naming convention"),

            new Rule(
                "^twilek_",
                "Twi'lek NPCs",
                "",
                "K1 inventory naming convention"),

            new Rule(
                "^mg|^m[0-9]{2}mg_",
                "Minigame",
                "",
                "User register / K1 inventory"),

            new Rule(
                "^m[0-9]{2}[a-z]{2}_",
                MapsCategory,
                "Area / room models",
                "User register / K1 inventory"),

            new Rule("^c_", "Creatures", "", "User register"),
            new Rule("^comm_", "Commoners", "", "User register"),
            new Rule("^child_", "Child NPCs", "", "User register"),
            new Rule("^czerka_", "Czerka", "", "User register"),
            new Rule("^dor_", "Doors", "", "User register"),
            new Rule("^l_", "Local NPCs", "", "User register"),
            new Rule("^n_", "Global NPCs", "", "User register"),
            new Rule("^or_", "Environment props", "", "User register"),
            new Rule("^p_", "Party NPCs", "", "User register"),
            new Rule("^plc_", "Placeable items", "", "User register"),
            new Rule("^planet", "Planets", "", "User register"),
            new Rule("^s_", "Supermodels", "", "User register"),

            new Rule(
                "^stunt",
                "Stunts",
                "",
                "User register / K1 inventory"),

            new Rule("^v_", "Visuals", "", "User register"),
            new Rule("^rep_", "Republic", "", "User register"),
            new Rule("^sith_", "Sith", "", "User register"),

            new Rule(
                "^i_|^it_bag(_[0-9]+)?$",
                "Items",
                "",
                "User register / K1 inventory"),

            new Rule("^w_", "Weapons", "", "User register")
        };

        #endregion

        #region KOTOR II Classification Rules

        /// <summary>Stores the k2 rules.</summary>
        private static readonly Rule[] K2Rules = new Rule[]
        {
            new Rule(
                "^baodur_b[c-f]$",
                "Party NPCs",
                "Bao-Dur body variants",
                "Inspected K2 MDLs: character hierarchies with P_BaoDurBB supermodel"),

            new Rule(
                "^k1_pfbim$",
                "Player bodies",
                "Legacy named female body",
                "Inspected K2 MDL: character body with S_Female03 supermodel"),

            new Rule(
                "^p[fm]hh0[12]$",
                "Player heads",
                "Additional head variants",
                "Inspected K2 MDLs: head/neck meshes and character hierarchy"),

            new Rule(
                "^mainmenu0[1-6]$",
                "GUI",
                "Main-menu scenes",
                "Inspected K2 MDLs: camera hooks, InnerMenu geometry and emitters"),

            new Rule(
                "^ebon_01$",
                "GUI",
                "Ebon Hawk display",
                "Inspected K2 MDL: Gui_ebon_01, camera hook, zoomin/rotate clips"),

            new Rule(
                "^tree_base$",
                "Environment props",
                "Tree scenery",
                "Inspected K2 MDL: tree meshes with DXn_leaves and DXn_bark"),

            new Rule(
                "^(000test|999dia)$",
                "Development scenes",
                "Test scenes (inferred purpose)",
                "Inspected K2 MDLs: simple Peragus-textured geometry, walkmesh and lighting"),

            new Rule(
                "^000trl$",
                "Stunts",
                "Staged camera/effect scene (inferred purpose)",
                "Inspected K2 MDL: camera hook, mist/sand emitters and lighting"),

            new Rule(
                "^[0-9]{3}(ebo|per|har|tel|nar|dxn|ond|dan|kor|dro|nih|mal|cor)cam[0-9]*$",
                "Camera rigs",
                "Area cutscene cameras",
                "K2 inventory family; inspected 001ebocam/101percam: camera hooks and CUT clips"),

            new Rule(
                "^211tel_mg[cemt][0-9]+$",
                "Minigame",
                "Telos minigame assets",
                "K2 inventory naming family; inspected 211tel_mgc01: hitbump collision, Ready/hit clips"),

            new Rule(
                "^[0-9]{3}(ebo|per|har|tel|nar|dxn|ond|dan|kor|dro|nih|mal|cor)[a-z0-9_]*$",
                MapsCategory,
                "Area / room models",
                "K2 inventory naming family; inspected 101perab/301nara: area-textured scenery and walkmesh"),

            new Rule(
                "^(gidy_intlight|gidy_sun|m14light)$",
                "Lighting rigs",
                "Scene lighting (name-based inference in K2)",
                K2SharedEvidence),

            new Rule(
                "^hcrates$",
                "Environment props",
                "Crate scenery with collision geometry (name-based inference in K2)",
                K2SharedEvidence),

            new Rule(
                "^h_m_hi01$",
                "Character rigs",
                "Facial/upper-body character rig (name-based inference in K2)",
                K2SharedEvidence),

            new Rule(
                "^h_m_hibody$",
                "Character rigs",
                "Body character rig (name-based inference in K2)",
                K2SharedEvidence),

            new Rule(
                "^load_sw$",
                "GUI",
                "Loading-screen geometry (name-based inference in K2)",
                K2SharedEvidence),

            new Rule(
                "^lqa_(dewback|gizka|mykal)$",
                "Creatures",
                "Alternate named creature models (name-based inference in K2)",
                K2SharedEvidence),

            new Rule(
                "^mydoor2?$",
                "Doors",
                "Alternate named door models (name-based inference in K2)",
                K2SharedEvidence),

            new Rule(
                "^plcaa$",
                "Development scenes",
                "Ruler-textured test scene (name-based inference in K2)",
                K2SharedEvidence),

            new Rule(
                "^skyboxbase$",
                "Environment props",
                "Skybox scenery (name-based inference in K2)",
                K2SharedEvidence),

            new Rule(
                "^sol_start$",
                "Development helpers",
                "Start marker (name-based inference in K2)",
                K2SharedEvidence),

            new Rule(
                "^spawnpoint$",
                "Development helpers",
                "Spawn marker (name-based inference in K2)",
                K2SharedEvidence),

            new Rule(
                "^upgitem_light$",
                "Special VFX",
                "Item-upgrade display lighting/camera rig (name-based inference in K2)",
                K2SharedEvidence),

            new Rule(
                "^(cgbody_light|cghead_light|cgmain_light|char3d_light|charmain_light|charrec_light|galaxy|lmg_distort)$",
                "Special VFX",
                "",
                K2SharedEvidence),

            new Rule(
                "^(charviewaxis|lmi_doornotready)$|^gi_",
                "Engine interface",
                "",
                K2SharedEvidence),

            new Rule(
                "^(ad_saul|darthband_h)$",
                "Special character heads",
                "",
                K2SharedEvidence),

            new Rule(
                "^(crossgob|hal0[1-4]gob)$",
                "Legacy assets",
                "Shared K1 asset names; K2 usage not established",
                K2SharedEvidence),

            new Rule(
                "^(computer|empty|spacesuit01|watersuit)$",
                "Miscellaneous",
                "",
                K2SharedEvidence),

            new Rule(
                "^fx_carbref$",
                "Standard FX",
                "Carbonite FX",
                K2SharedEvidence),

            new Rule(
                "^fxc?_droid[0-9]",
                "Standard FX",
                "Droid destruction FX",
                K2SharedEvidence),

            new Rule(
                "^fx_explode_",
                "Standard FX",
                "Explosion FX",
                K2SharedEvidence),

            new Rule(
                "^fx_flame",
                "Standard FX",
                "Flame FX",
                K2SharedEvidence),

            new Rule(
                "^fx_|^fxc_|^fxmuzzle$",
                "Standard FX",
                "",
                K2SharedEvidence),

            new Rule(
                "^gui_|^(3dgui|maingui|mainmenu|mainmenu_model|gui3d_room)$",
                "GUI",
                "",
                K2SharedEvidence),

            new Rule(
                "^p[fm]h[abc][0-9]{2}$",
                "Player heads",
                "",
                K2SharedEvidence),

            new Rule("^p[fm]b", "Player bodies", "", K2SharedEvidence),

            new Rule(
                "^a_jedirobe_|^shirt_",
                "Clothing and robes",
                "",
                K2SharedEvidence),

            new Rule("^old_", "Elderly NPCs", "", K2SharedEvidence),
            new Rule("^twilek_", "Twi'lek NPCs", "", K2SharedEvidence),

            new Rule(
                "^mg|^m[0-9]{2}mg_",
                "Minigame",
                "",
                K2SharedEvidence),

            new Rule("^c_", "Creatures", "", K2SharedEvidence),
            new Rule("^comm_", "Commoners", "", K2SharedEvidence),
            new Rule("^child_", "Child NPCs", "", K2SharedEvidence),
            new Rule("^czerka_", "Czerka", "", K2SharedEvidence),
            new Rule("^dor_", "Doors", "", K2SharedEvidence),
            new Rule("^l_", "Local NPCs", "", K2SharedEvidence),
            new Rule("^n_", "Global NPCs", "", K2SharedEvidence),
            new Rule("^or_", "Environment props", "", K2SharedEvidence),
            new Rule("^p_", "Party NPCs", "", K2SharedEvidence),
            new Rule("^plc_", "Placeable items", "", K2SharedEvidence),
            new Rule("^planet", "Planets", "", K2SharedEvidence),
            new Rule("^s_", "Supermodels", "", K2SharedEvidence),
            new Rule("^stunt", "Stunts", "", K2SharedEvidence),
            new Rule("^v_", "Visuals", "", K2SharedEvidence),
            new Rule("^rep_", "Republic", "", K2SharedEvidence),
            new Rule("^sith_", "Sith", "", K2SharedEvidence),

            new Rule(
                "^i_|^it_bag(_[0-9]+)?$",
                "Items",
                "",
                K2SharedEvidence),

            new Rule("^w_", "Weapons", "", K2SharedEvidence)
        };

        #endregion

        #region Unknown Classification

        /// <summary>Stores the unknown.</summary>
        private static readonly Classification Unknown =
            new Classification(
                UnknownCategory,
                "Unclassified",
                "No matching naming rule");

        #endregion

        #region Classification Methods

        /// <summary>
        /// Classifies a model resource using the first
        /// matching rule for the specified game.
        /// </summary>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <param name="gameIndex">The SDK game index: 0 for KotOR, 1 for KotOR II.</param>
        /// <returns>The resulting <c>Classification</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static Classification Classify(
            string resRef,
            int gameIndex)
        {
            if (!MapModuleMetadata.IsValidGameIndex(gameIndex))
            {
                return Unknown;
            }

            string name =
                MapModuleMetadata.NormalizeResourceName(resRef);

            if (name.Length == 0)
            {
                return Unknown;
            }

            Rule[] rules = gameIndex == 0
                ? Rules
                : K2Rules;

            foreach (Rule rule in rules)
            {
                if (rule.Pattern.IsMatch(name))
                {
                    return rule.Value;
                }
            }

            return Unknown;
        }

        /// <summary>Attempts to classify.</summary>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <param name="gameIndex">The SDK game index: 0 for KotOR, 1 for KotOR II.</param>
        /// <param name="classification">Receives classification when the operation returns; inspect the result before using this value.</param>
        /// <returns>The value of <c>!object.ReferenceEquals( classification, Unknown)</c>.</returns>
        public static bool TryClassify(
            string resRef,
            int gameIndex,
            out Classification classification)
        {
            classification = Classify(
                resRef,
                gameIndex);

            return !object.ReferenceEquals(
                classification,
                Unknown);
        }

        /// <summary>Gets category.</summary>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <param name="gameIndex">The SDK game index: 0 for KotOR, 1 for KotOR II.</param>
        /// <returns>The value of <c>Classify( resRef, gameIndex).Category</c>.</returns>
        public static string GetCategory(
            string resRef,
            int gameIndex)
        {
            return Classify(
                resRef,
                gameIndex).Category;
        }

        /// <summary>Gets detail.</summary>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <param name="gameIndex">The SDK game index: 0 for KotOR, 1 for KotOR II.</param>
        /// <returns>The value of <c>Classify( resRef, gameIndex).Detail</c>.</returns>
        public static string GetDetail(
            string resRef,
            int gameIndex)
        {
            return Classify(
                resRef,
                gameIndex).Detail;
        }

        /// <summary>Gets evidence.</summary>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <param name="gameIndex">The SDK game index: 0 for KotOR, 1 for KotOR II.</param>
        /// <returns>The value of <c>Classify( resRef, gameIndex).Evidence</c>.</returns>
        public static string GetEvidence(
            string resRef,
            int gameIndex)
        {
            return Classify(
                resRef,
                gameIndex).Evidence;
        }

        /// <summary>Evaluates the IsClassified predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <param name="gameIndex">The SDK game index: 0 for KotOR, 1 for KotOR II.</param>
        /// <returns>The value of <c>TryClassify( resRef, gameIndex, out classification)</c>.</returns>
        public static bool IsClassified(
            string resRef,
            int gameIndex)
        {
            Classification classification;

            return TryClassify(
                resRef,
                gameIndex,
                out classification);
        }

        /// <summary>Evaluates the IsMapModel predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <param name="gameIndex">The SDK game index: 0 for KotOR, 1 for KotOR II.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static bool IsMapModel(
            string resRef,
            int gameIndex)
        {
            return string.Equals(
                GetCategory(resRef, gameIndex),
                MapsCategory,
                StringComparison.Ordinal);
        }

        /// <summary>Evaluates the IsCategory predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="resRef">The resource reference (ResRef), without a directory or file extension.</param>
        /// <param name="gameIndex">The SDK game index: 0 for KotOR, 1 for KotOR II.</param>
        /// <param name="category">The category value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static bool IsCategory(
            string resRef,
            int gameIndex,
            string category)
        {
            return string.Equals(
                GetCategory(resRef, gameIndex),
                category,
                StringComparison.OrdinalIgnoreCase);
        }

        #endregion

        #region Registry Information

        /// <summary>Gets rule count.</summary>
        /// <param name="gameIndex">The SDK game index: 0 for KotOR, 1 for KotOR II.</param>
        /// <returns>The value of <c>gameIndex == 0 ? Rules.Length : K2Rules.Length</c>.</returns>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: gameIndex.</exception>
        public static int GetRuleCount(int gameIndex)
        {
            if (!MapModuleMetadata.IsValidGameIndex(gameIndex))
            {
                throw new ArgumentOutOfRangeException("gameIndex");
            }

            return gameIndex == 0
                ? Rules.Length
                : K2Rules.Length;
        }

        /// <summary>
        /// Retrieves all available classification categories.
        /// </summary>
        /// <param name="gameIndex">The SDK game index: 0 for KotOR, 1 for KotOR II.</param>
        /// <returns>The value of <c>result</c>.</returns>
        public static string[] GetCategories(int gameIndex)
        {
            if (!MapModuleMetadata.IsValidGameIndex(gameIndex))
            {
                throw new ArgumentOutOfRangeException("gameIndex");
            }

            Rule[] rules = gameIndex == 0
                ? Rules
                : K2Rules;

            SortedSet<string> categories =
                new SortedSet<string>(
                    StringComparer.OrdinalIgnoreCase);

            foreach (Rule rule in rules)
            {
                categories.Add(rule.Value.Category);
            }

            categories.Add(UnknownCategory);

            string[] result = new string[categories.Count];

            categories.CopyTo(result);

            return result;
        }

        #endregion
    }
}