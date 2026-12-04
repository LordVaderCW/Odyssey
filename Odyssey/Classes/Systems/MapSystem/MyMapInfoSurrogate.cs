using System;
using System.Globalization;
using System.Reflection;
using System.Runtime.Serialization;

namespace Odyssey.Classes.Systems.MapSystem
{
    public class MyMapInfoSurrogate :
        ISerializationSurrogate,
        ISurrogateSelector
    {
        private readonly Assembly _assemblyToMigrate;

        public MyMapInfoSurrogate(Assembly assemblyToMigrate)
        {
            if (assemblyToMigrate == null)
            {
                throw new ArgumentNullException(
                    "assemblyToMigrate");
            }

            _assemblyToMigrate = assemblyToMigrate;
        }

        public Assembly AssemblyToMigrate
        {
            get { return _assemblyToMigrate; }
        }

        public object SetObjectData(
            object obj,
            SerializationInfo info,
            StreamingContext context,
            ISurrogateSelector selector)
        {
            if (obj == null)
            {
                throw new ArgumentNullException("obj");
            }

            if (info == null)
            {
                throw new ArgumentNullException("info");
            }

            foreach (SerializationEntry entry in info)
            {
                FieldInfo field = ResolveField(
                    obj.GetType(),
                    entry.Name);

                if (field == null)
                {
                    continue;
                }

                object value = ConvertFieldValue(
                    entry.Value,
                    field.FieldType);

                field.SetValue(obj, value);
            }

            return null;
        }

        public void GetObjectData(
            object entity,
            SerializationInfo info,
            StreamingContext context)
        {
            throw new NotImplementedException(
                "This surrogate supports deserialization only.");
        }

        public ISerializationSurrogate GetSurrogate(
            Type type,
            StreamingContext context,
            out ISurrogateSelector selector)
        {
            if (type == null)
            {
                throw new ArgumentNullException("type");
            }

            if (type.Assembly == _assemblyToMigrate)
            {
                selector = this;
                return this;
            }

            selector = null;

            return null;
        }

        public ISurrogateSelector GetNextSelector()
        {
            return null;
        }

        public void ChainSelector(
            ISurrogateSelector selector)
        {
            throw new NotImplementedException(
                "ChainSelector not supported.");
        }

        private static FieldInfo ResolveField(
            Type objectType,
            string serializedName)
        {
            if (objectType == null ||
                String.IsNullOrEmpty(serializedName))
            {
                return null;
            }

            const BindingFlags flags =
                BindingFlags.Instance |
                BindingFlags.Public |
                BindingFlags.NonPublic |
                BindingFlags.DeclaredOnly;

            int separatorIndex =
                serializedName.IndexOf('+');

            if (separatorIndex >= 0)
            {
                string declaringTypeName =
                    serializedName.Substring(
                        0,
                        separatorIndex);

                string fieldName =
                    serializedName.Substring(
                        separatorIndex + 1);

                Type currentType = objectType;

                while (currentType != null)
                {
                    if (String.Equals(
                            currentType.Name,
                            declaringTypeName,
                            StringComparison.OrdinalIgnoreCase) ||
                        String.Equals(
                            currentType.FullName,
                            declaringTypeName,
                            StringComparison.OrdinalIgnoreCase))
                    {
                        return currentType.GetField(
                            fieldName,
                            flags);
                    }

                    currentType = currentType.BaseType;
                }

                return null;
            }

            Type searchType = objectType;

            while (searchType != null)
            {
                FieldInfo field = searchType.GetField(
                    serializedName,
                    flags);

                if (field != null)
                {
                    return field;
                }

                searchType = searchType.BaseType;
            }

            return null;
        }

        private static object ConvertFieldValue(
            object value,
            Type fieldType)
        {
            if (fieldType == null)
            {
                throw new ArgumentNullException("fieldType");
            }

            if (value == null)
            {
                if (fieldType.IsValueType &&
                    Nullable.GetUnderlyingType(fieldType) == null)
                {
                    return Activator.CreateInstance(fieldType);
                }

                return null;
            }

            if (fieldType.IsInstanceOfType(value))
            {
                return value;
            }

            Type targetType =
                Nullable.GetUnderlyingType(fieldType) ??
                fieldType;

            if (targetType.IsInstanceOfType(value))
            {
                return value;
            }

            if (targetType.IsEnum)
            {
                if (value is string)
                {
                    return Enum.Parse(
                        targetType,
                        (string)value,
                        true);
                }

                object numericValue = Convert.ChangeType(
                    value,
                    Enum.GetUnderlyingType(targetType),
                    CultureInfo.InvariantCulture);

                return Enum.ToObject(
                    targetType,
                    numericValue);
            }

            return Convert.ChangeType(
                value,
                targetType,
                CultureInfo.InvariantCulture);
        }
    }
}