// Odyssey SDK: MyMapInfoSurrogate.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.Globalization;
using System.Reflection;
using System.Runtime.Serialization;

namespace Odyssey.Classes.Systems.MapSystem
{
    /// <summary>Provides my map info surrogate functionality in the Odyssey.Classes.Systems.MapSystem namespace.</summary>
    public class MyMapInfoSurrogate :
        ISerializationSurrogate,
        ISurrogateSelector
    {
        /// <summary>Stores the assembly to migrate.</summary>
        private readonly Assembly _assemblyToMigrate;

        /// <summary>Initializes a new instance of <c>MyMapInfoSurrogate</c>.</summary>
        /// <param name="assemblyToMigrate">The assembly to migrate value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: assemblyToMigrate.</exception>
        public MyMapInfoSurrogate(Assembly assemblyToMigrate)
        {
            if (assemblyToMigrate == null)
            {
                throw new ArgumentNullException(
                    "assemblyToMigrate");
            }

            _assemblyToMigrate = assemblyToMigrate;
        }

        /// <summary>Gets the assembly to migrate.</summary>
        public Assembly AssemblyToMigrate
        {
            get { return _assemblyToMigrate; }
        }

        /// <summary>Sets object data.</summary>
        /// <param name="obj">The obj value.</param>
        /// <param name="info">The info value.</param>
        /// <param name="context">The context value.</param>
        /// <param name="selector">The selector value.</param>
        /// <returns>The value of <c>null</c>.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: obj; info.</exception>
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

        /// <summary>Gets object data.</summary>
        /// <param name="entity">The entity value.</param>
        /// <param name="info">The info value.</param>
        /// <param name="context">The context value.</param>
        /// <exception cref="NotImplementedException">An explicit check fails: This surrogate supports deserialization only..</exception>
        public void GetObjectData(
            object entity,
            SerializationInfo info,
            StreamingContext context)
        {
            throw new NotImplementedException(
                "This surrogate supports deserialization only.");
        }

        /// <summary>Gets surrogate.</summary>
        /// <param name="type">The type value.</param>
        /// <param name="context">The context value.</param>
        /// <param name="selector">Receives selector when the operation returns; inspect the result before using this value.</param>
        /// <returns>The resulting <c>ISerializationSurrogate</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: type.</exception>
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

        /// <summary>Gets next selector.</summary>
        /// <returns>The value of <c>null</c>.</returns>
        public ISurrogateSelector GetNextSelector()
        {
            return null;
        }

        /// <summary>Performs the chain selector operation.</summary>
        /// <param name="selector">The selector value.</param>
        /// <exception cref="NotImplementedException">An explicit check fails: ChainSelector not supported..</exception>
        public void ChainSelector(
            ISurrogateSelector selector)
        {
            throw new NotImplementedException(
                "ChainSelector not supported.");
        }

        /// <summary>Resolves field.</summary>
        /// <param name="objectType">The object type value.</param>
        /// <param name="serializedName">The serialized name value.</param>
        /// <returns>The resulting <c>FieldInfo</c> value. Detailed return conditions are not yet documented for this overload.</returns>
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

        /// <summary>Converts field value.</summary>
        /// <param name="value">The value value.</param>
        /// <param name="fieldType">The field type value.</param>
        /// <returns>The resulting <c>object</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentNullException">An explicit check fails: fieldType.</exception>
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