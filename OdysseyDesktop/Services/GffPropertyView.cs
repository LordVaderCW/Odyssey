// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Odyssey.Classes.Systems.Editor.Dialogue;
using Odyssey.Classes.Systems.Editor.GFF;
using Odyssey.Classes.Systems.FileFormats;

namespace OdysseyDesktop.Services
{
    internal sealed class GffPropertySpec
    {
        internal string Name, Default;
        internal GFFField Type;
        internal GffPropertySpec(string name, GFFField type, string fallback) { Name = name; Type = type; Default = fallback; }
    }
    /// <summary>Editable property-grid adapter. Writes are routed through the host's validated SDK transaction.</summary>
    internal sealed class GffPropertyView : CustomTypeDescriptor
    {
        private readonly Func<clsGFF> model;
        private readonly int structure;
        private readonly Action<string, GFFField, string> edit;
        private readonly List<GffPropertySpec> properties;
        internal GffPropertyView(Func<clsGFF> model, int structure, IEnumerable<GffPropertySpec> properties, Action<string, GFFField, string> edit)
        { this.model = model; this.structure = structure; this.properties = properties.ToList(); this.edit = edit; }
        internal static GffPropertyView Scalars(Func<clsGFF> model, int structure, Action<string, GFFField, string> edit)
        { return new GffPropertyView(model, structure, model().GetStructureAt(structure).fields.Where(f => f.Type != GFFField.GFF_List && f.Type != GFFField.GFF_Struct && f.Type != GFFField.GFF_CExoLocString).Select(f => new GffPropertySpec(f.label, f.Type, "")), edit); }
        public override PropertyDescriptorCollection GetProperties() { return GetProperties(null); }
        public override PropertyDescriptorCollection GetProperties(Attribute[] attributes) { return new PropertyDescriptorCollection(properties.Select(p => (PropertyDescriptor)new FieldProperty(this, p)).ToArray()); }
        public override object GetPropertyOwner(PropertyDescriptor pd) { return this; }
        private sealed class FieldProperty : PropertyDescriptor
        {
            private readonly GffPropertyView owner; private readonly GffPropertySpec spec;
            internal FieldProperty(GffPropertyView owner, GffPropertySpec spec) : base(spec.Name, new Attribute[] { new CategoryAttribute(spec.Type.ToString().Replace("GFF_", "")), new DescriptionAttribute("SDK field " + spec.Name + ". Values use invariant numeric formatting. Missing optional fields are added only when edited.") }) { this.owner = owner; this.spec = spec; }
            public override Type ComponentType { get { return typeof(GffPropertyView); } }
            public override Type PropertyType { get { return typeof(string); } }
            public override bool IsReadOnly { get { return owner.edit == null; } }
            public override bool CanResetValue(object component) { return false; }
            public override void ResetValue(object component) { }
            public override bool ShouldSerializeValue(object component) { return false; }
            public override object GetValue(object component) { return DialogueGraph.Get(owner.model(), owner.structure, spec.Name, spec.Default); }
            public override void SetValue(object component, object value) { if (owner.edit != null) { owner.edit(spec.Name, spec.Type, Convert.ToString(value)); OnValueChanged(component, EventArgs.Empty); } }
        }
    }
}
