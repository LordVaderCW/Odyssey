using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace OdysseyDesktop.Services
{
    internal sealed class ReadOnlyValues : CustomTypeDescriptor
    {
        private readonly IDictionary<string,string> values;
        internal ReadOnlyValues(IDictionary<string,string> values) { this.values = values; }
        public override PropertyDescriptorCollection GetProperties() => GetProperties(null);
        public override PropertyDescriptorCollection GetProperties(Attribute[] attributes) => new PropertyDescriptorCollection(values.Keys.Select(k => (PropertyDescriptor)new Value(this,k)).ToArray());
        public override object GetPropertyOwner(PropertyDescriptor pd) => this;
        private sealed class Value : PropertyDescriptor
        {
            private readonly ReadOnlyValues owner;
            internal Value(ReadOnlyValues owner,string name) : base(name,null) { this.owner = owner; }
            public override Type ComponentType => typeof(ReadOnlyValues);
            public override Type PropertyType => typeof(string);
            public override bool IsReadOnly => true;
            public override bool CanResetValue(object component) => false;
            public override void ResetValue(object component) { }
            public override bool ShouldSerializeValue(object component) => false;
            public override object GetValue(object component) => owner.values[Name];
            public override void SetValue(object component,object value) { }
        }
    }
}
