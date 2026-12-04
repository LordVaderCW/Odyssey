using System;
using System.IO;

namespace Odyssey.Classes.Systems.FileFormats
{
    /// <summary>
    /// Provides reading, editing and construction of
    /// UTC creature template resources.
    /// </summary>
    public class clsUTC : clsGFF
    {
        #region Constants

        public const int ResourceType = 2027;
        public const int RootFieldCount = 69;

        public const string ResourceExtension = "utc";
        public const string ResourceSignature = "UTC ";

        #endregion

        #region Constructors

        /// <summary>
        /// Creates an empty creature resource.
        /// </summary>
        public clsUTC(int KotorVerIndex)
            : base(KotorVerIndex)
        {
            KotorVersionIndex = KotorVerIndex;
        }

        /// <summary>
        /// Loads a creature resource from a file stream.
        /// </summary>
        public clsUTC(
            FileStream fs,
            int KotorVerIndex)
            : base(fs, KotorVerIndex, true)
        {
        }

        /// <summary>
        /// Loads a creature resource from binary data.
        /// </summary>
        public clsUTC(
            byte[] bytes,
            int KotorVerIndex)
            : base(bytes, KotorVerIndex, true)
        {
        }

        /// <summary>
        /// Loads a creature resource from a file.
        /// </summary>
        public clsUTC(
            string filePath,
            int KotorVerIndex)
            : base(filePath, KotorVerIndex, true)
        {
        }

        #endregion

        #region Creature Template Construction

        /// <summary>
        /// Replaces the current GFF structure with an
        /// empty creature template containing the
        /// original sixty-nine UTC root fields.
        ///
        /// Existing creature data will be discarded.
        /// </summary>
        public void CreateEmptyShell()
        {
            CreateRootStruct();

            GFF_Struct root = StructArray(0);

            root.type = -1;

            root.fields = new GFF_Field[]
            {
                // Resource identification and appearance.

                CreateField(
                    GFFField.GFF_CResRef,
                    "TemplateResRef"),

                CreateField(
                    GFFField.GFF_byte,
                    "Race"),

                CreateField(
                    GFFField.GFF_byte,
                    "SubraceIndex"),

                CreateField(
                    GFFField.GFF_CExoLocString,
                    "FirstName"),

                CreateField(
                    GFFField.GFF_CExoLocString,
                    "LastName"),

                CreateField(
                    GFFField.GFF_word,
                    "Appearance_Type"),

                CreateField(
                    GFFField.GFF_byte,
                    "Gender"),

                CreateField(
                    GFFField.GFF_int,
                    "Phenotype"),

                CreateField(
                    GFFField.GFF_word,
                    "PortraitId"),

                CreateField(
                    GFFField.GFF_CExoLocString,
                    "Description"),

                CreateField(
                    GFFField.GFF_CExoString,
                    "Tag"),

                CreateField(
                    GFFField.GFF_CResRef,
                    "Conversation"),

                // Creature configuration.

                CreateField(
                    GFFField.GFF_byte,
                    "IsPC"),

                CreateField(
                    GFFField.GFF_word,
                    "FactionID"),

                CreateField(
                    GFFField.GFF_byte,
                    "Disarmable"),

                CreateField(
                    GFFField.GFF_CExoString,
                    "Subrace"),

                CreateField(
                    GFFField.GFF_CExoString,
                    "Deity"),

                CreateField(
                    GFFField.GFF_word,
                    "SoundSetFile"),

                CreateField(
                    GFFField.GFF_byte,
                    "Plot"),

                CreateField(
                    GFFField.GFF_byte,
                    "Interruptable"),

                CreateField(
                    GFFField.GFF_byte,
                    "NoPermDeath"),

                CreateField(
                    GFFField.GFF_byte,
                    "NotReorienting"),

                CreateField(
                    GFFField.GFF_byte,
                    "BodyBag"),

                CreateField(
                    GFFField.GFF_byte,
                    "BodyVariation"),

                CreateField(
                    GFFField.GFF_byte,
                    "TextureVar"),

                CreateField(
                    GFFField.GFF_byte,
                    "Min1HP"),

                CreateField(
                    GFFField.GFF_byte,
                    "PartyInteract"),

                // Creature attributes.

                CreateField(
                    GFFField.GFF_byte,
                    "Str"),

                CreateField(
                    GFFField.GFF_byte,
                    "Dex"),

                CreateField(
                    GFFField.GFF_byte,
                    "Con"),

                CreateField(
                    GFFField.GFF_byte,
                    "Int"),

                CreateField(
                    GFFField.GFF_byte,
                    "Wis"),

                CreateField(
                    GFFField.GFF_byte,
                    "Cha"),

                // Movement and combat statistics.

                CreateField(
                    GFFField.GFF_int,
                    "WalkRate"),

                CreateField(
                    GFFField.GFF_byte,
                    "NaturalAC"),

                CreateField(
                    GFFField.GFF_short,
                    "HitPoints"),

                CreateField(
                    GFFField.GFF_short,
                    "CurrentHitPoints"),

                CreateField(
                    GFFField.GFF_short,
                    "MaxHitPoints"),

                CreateField(
                    GFFField.GFF_short,
                    "ForcePoints"),

                CreateField(
                    GFFField.GFF_short,
                    "CurrentForce"),

                // Saving throws.

                CreateField(
                    GFFField.GFF_short,
                    "refbonus"),

                CreateField(
                    GFFField.GFF_short,
                    "willbonus"),

                CreateField(
                    GFFField.GFF_short,
                    "fortbonus"),

                // Alignment and difficulty.

                CreateField(
                    GFFField.GFF_byte,
                    "GoodEvil"),

                CreateField(
                    GFFField.GFF_byte,
                    "LawfulChaotic"),

                CreateField(
                    GFFField.GFF_float,
                    "ChallengeRating"),

                CreateField(
                    GFFField.GFF_byte,
                    "PerceptionRange"),

                // Creature event scripts.

                CreateField(
                    GFFField.GFF_CResRef,
                    "ScriptHeartbeat"),

                CreateField(
                    GFFField.GFF_CResRef,
                    "ScriptOnNotice"),

                CreateField(
                    GFFField.GFF_CResRef,
                    "ScriptSpellAt"),

                CreateField(
                    GFFField.GFF_CResRef,
                    "ScriptAttacked"),

                CreateField(
                    GFFField.GFF_CResRef,
                    "ScriptDamaged"),

                CreateField(
                    GFFField.GFF_CResRef,
                    "ScriptDisturbed"),

                CreateField(
                    GFFField.GFF_CResRef,
                    "ScriptEndRound"),

                CreateField(
                    GFFField.GFF_CResRef,
                    "ScriptEndDialogu"),

                CreateField(
                    GFFField.GFF_CResRef,
                    "ScriptDialogue"),

                CreateField(
                    GFFField.GFF_CResRef,
                    "ScriptSpawn"),

                CreateField(
                    GFFField.GFF_CResRef,
                    "ScriptRested"),

                CreateField(
                    GFFField.GFF_CResRef,
                    "ScriptDeath"),

                CreateField(
                    GFFField.GFF_CResRef,
                    "ScriptUserDefine"),

                CreateField(
                    GFFField.GFF_CResRef,
                    "ScriptOnBlocked"),

                // Creature lists.

                CreateField(
                    GFFField.GFF_List,
                    "SkillList"),

                CreateField(
                    GFFField.GFF_List,
                    "FeatList"),

                CreateField(
                    GFFField.GFF_List,
                    "TemplateList"),

                CreateField(
                    GFFField.GFF_List,
                    "SpecAbilityList"),

                CreateField(
                    GFFField.GFF_List,
                    "ClassList"),

                CreateField(
                    GFFField.GFF_List,
                    "Equip_ItemList"),

                // Editor metadata.

                CreateField(
                    GFFField.GFF_byte,
                    "PaletteID"),

                CreateField(
                    GFFField.GFF_CExoString,
                    "Comment")
            };

            root.fieldCount = root.fields.Length;

            foreach (GFF_Field field in root.fields)
            {
                if (field.Type == GFFField.GFF_List)
                {
                    g_gff_ListArr.Add(
                        (GFFList)field.value);
                }
            }

        }

        #endregion

        #region Field Construction

        /// <summary>
        /// Creates a GFF field with a correctly typed
        /// initial value.
        /// </summary>
        private static GFF_Field CreateField(
            GFFField fieldType,
            string fieldName)
        {
            object value;

            switch (fieldType)
            {
                case GFFField.GFF_byte:

                    value = (byte)0;
                    break;

                case GFFField.GFF_word:

                    value = (ushort)0;
                    break;

                case GFFField.GFF_short:

                    value = (short)0;
                    break;

                case GFFField.GFF_int:

                    value = 0;
                    break;

                case GFFField.GFF_float:

                    value = 0.0F;
                    break;

                case GFFField.GFF_CResRef:
                case GFFField.GFF_CExoString:

                    value = string.Empty;
                    break;

                case GFFField.GFF_CExoLocString:

                    value = new GFFExoLocString(
                        string.Empty,
                        0);

                    break;

                case GFFField.GFF_List:

                    value = new GFFList(0);
                    break;

                default:

                    throw new NotSupportedException(
                        "Unsupported UTC field type: " +
                        fieldType.ToString());
            }

            return new GFF_Field(
                fieldType,
                fieldName,
                value);
        }

        #endregion

        #region Structure Access

        /// <summary>
        /// Gets a GFF structure by its array index.
        /// </summary>
        public GFF_Struct StructArray(int index)
        {
            if (g_structArr == null)
            {
                throw new InvalidOperationException(
                    "The GFF structure array is unavailable.");
            }

            if (index < 0 ||
                index >= g_structArr.Length)
            {
                throw new ArgumentOutOfRangeException(
                    "index");
            }

            return (GFF_Struct)g_structArr.GetValue(
                index);
        }

        /// <summary>
        /// Returns a strongly typed snapshot of the
        /// GFF structure array.
        ///
        /// The individual structures remain shared
        /// with the underlying GFF resource.
        /// </summary>
        public GFF_Struct[] StructArray()
        {
            if (g_structArr == null)
            {
                return new GFF_Struct[0];
            }

            GFF_Struct[] structures =
                new GFF_Struct[g_structArr.Length];

            for (int index = 0;
                 index < structures.Length;
                 index++)
            {
                structures[index] =
                    (GFF_Struct)g_structArr.GetValue(
                        index);
            }

            return structures;
        }

        /// <summary>
        /// Gets the root creature structure.
        /// </summary>
        public new GFF_Struct RootStructure
        {
            get
            {
                return StructArray(0);
            }
        }

        /// <summary>
        /// Gets the number of allocated GFF structures.
        /// </summary>
        public new int StructureCount
        {
            get
            {
                return g_structArr == null
                    ? 0
                    : g_structArr.Length;
            }
        }

        /// <summary>
        /// Gets the number of root creature fields.
        /// </summary>
        public int RootStructureFieldCount
        {
            get
            {
                GFF_Struct root = RootStructure;

                return root.fields == null
                    ? 0
                    : root.fields.Length;
            }
        }

        #endregion
    }
}