// Odyssey SDK: clsBWMEditor.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Odyssey.Classes.Systems.Walkmesh;

namespace Odyssey.Classes.Systems.Editor.Walkmesh
{
    /// <summary>Provides bwm editor functionality in the Odyssey.Classes.Systems.Editor.Walkmesh namespace.</summary>
    public sealed class clsBWMEditor
    {
        /// <summary>Stores the default parent name.</summary>
        public const string DefaultParentName =
            "walk_parent";

        /// <summary>Stores the walk type count.</summary>
        public const int WalkTypeCount = 20;

        /// <summary>Stores the unknown header value count.</summary>
        public const int UnknownHeaderValueCount = 13;

        /// <summary>Stores the walk.</summary>
        private clsBWM _walk;

        /// <summary>Stores the file path.</summary>
        private string _filePath =
            String.Empty;

        /// <summary>Stores the parent name.</summary>
        private string _parentName =
            DefaultParentName;

        /// <summary>Stores the is modified.</summary>
        private bool _isModified;

        /// <summary>Stores the walk type names.</summary>
        private static readonly string[] WalkTypeNames =
        {
            "Not Defined",
            "Dirt",
            "Obscuring",
            "Grass",
            "Stone",
            "Wood",
            "Water",
            "Non-walk",
            "Transparent",
            "Carpet",
            "Metal",
            "Puddles",
            "Swamp",
            "Mud",
            "Leaves",
            "Lava",
            "BottomlessPit",
            "DeepWater",
            "Door",
            "NonWalkGrass"
        };

        #region Events

        /// <summary>Notifies subscribers about the walkmesh loaded.</summary>
        public event EventHandler WalkmeshLoaded;

        /// <summary>Notifies subscribers about the walkmesh saved.</summary>
        public event EventHandler WalkmeshSaved;

        /// <summary>Notifies subscribers about the walkmesh changed.</summary>
        public event EventHandler WalkmeshChanged;

        /// <summary>Notifies subscribers about the walkmesh cleared.</summary>
        public event EventHandler WalkmeshCleared;

        /// <summary>Notifies subscribers about the modified state changed.</summary>
        public event EventHandler ModifiedStateChanged;

        #endregion

        #region Constructors

        /// <summary>Initializes a new instance of <c>clsBWMEditor</c>.</summary>
        public clsBWMEditor()
        {
        }

        /// <summary>Initializes a new instance of <c>clsBWMEditor</c>.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        public clsBWMEditor(string filePath)
        {
            LoadBinary(filePath);
        }

        /// <summary>Initializes a new instance of <c>clsBWMEditor</c>.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <param name="isAscii">The is ascii value.</param>
        public clsBWMEditor(
            string filePath,
            bool isAscii)
        {
            if (isAscii)
            {
                LoadASCII(filePath);
            }
            else
            {
                LoadBinary(filePath);
            }
        }

        /// <summary>Initializes a new instance of <c>clsBWMEditor</c>.</summary>
        /// <param name="data">The data bytes.</param>
        public clsBWMEditor(byte[] data)
        {
            LoadBinary(
                data,
                String.Empty);
        }

        /// <summary>Initializes a new instance of <c>clsBWMEditor</c>.</summary>
        /// <param name="data">The data bytes.</param>
        /// <param name="filename">The file-system path used by this operation.</param>
        public clsBWMEditor(
            byte[] data,
            string filename)
        {
            LoadBinary(
                data,
                filename);
        }

        /// <summary>Initializes a new instance of <c>clsBWMEditor</c>.</summary>
        /// <param name="walkmesh">The walkmesh value.</param>
        public clsBWMEditor(clsBWM walkmesh)
        {
            SetWalkmesh(
                walkmesh,
                String.Empty);
        }

        /// <summary>Initializes a new instance of <c>clsBWMEditor</c>.</summary>
        /// <param name="walkmesh">The walkmesh value.</param>
        /// <param name="filename">The file-system path used by this operation.</param>
        public clsBWMEditor(
            clsBWM walkmesh,
            string filename)
        {
            SetWalkmesh(
                walkmesh,
                filename);
        }

        #endregion

        #region Properties

        /// <summary>Gets the walkmesh.</summary>
        public clsBWM Walkmesh
        {
            get { return _walk; }
        }

        /// <summary>Gets whether this object has walkmesh.</summary>
        public bool HasWalkmesh
        {
            get { return _walk != null; }
        }

        /// <summary>Gets whether this object has geometry.</summary>
        public bool HasGeometry
        {
            get
            {
                return VertexCount > 0 &&
                    FaceCount > 0;
            }
        }

        /// <summary>Gets whether the modified condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsModified
        {
            get { return _isModified; }
        }

        /// <summary>Gets the can save.</summary>
        public bool CanSave
        {
            get { return HasWalkmesh; }
        }

        /// <summary>Gets the file path.</summary>
        public string FilePath
        {
            get { return _filePath; }
        }

        /// <summary>Gets the file name.</summary>
        public string FileName
        {
            get
            {
                return String.IsNullOrEmpty(_filePath)
                    ? String.Empty
                    : Path.GetFileName(_filePath);
            }
        }

        /// <summary>Gets the file name without extension.</summary>
        public string FileNameWithoutExtension
        {
            get
            {
                return String.IsNullOrEmpty(_filePath)
                    ? String.Empty
                    : Path.GetFileNameWithoutExtension(
                        _filePath);
            }
        }

        /// <summary>Gets the file extension.</summary>
        public string FileExtension
        {
            get
            {
                return String.IsNullOrEmpty(_filePath)
                    ? String.Empty
                    : Path.GetExtension(
                        _filePath).ToLowerInvariant();
            }
        }

        /// <summary>Gets the file directory.</summary>
        public string FileDirectory
        {
            get
            {
                if (String.IsNullOrEmpty(_filePath))
                {
                    return String.Empty;
                }

                return Path.GetDirectoryName(
                    _filePath) ?? String.Empty;
            }
        }

        /// <summary>Gets whether this object has file path.</summary>
        public bool HasFilePath
        {
            get
            {
                return !String.IsNullOrEmpty(
                    _filePath);
            }
        }

        /// <summary>Gets the source file exists.</summary>
        public bool SourceFileExists
        {
            get
            {
                return HasFilePath &&
                    File.Exists(_filePath);
            }
        }

        /// <summary>Gets whether the pwk condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsPWK
        {
            get { return FileExtension == ".pwk"; }
        }

        /// <summary>Gets whether the dwk condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsDWK
        {
            get { return FileExtension == ".dwk"; }
        }

        /// <summary>Gets whether the wok condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsWOK
        {
            get { return FileExtension == ".wok"; }
        }

        /// <summary>Gets whether the known walkmesh extension condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsKnownWalkmeshExtension
        {
            get
            {
                return IsPWK ||
                    IsDWK ||
                    IsWOK;
            }
        }

        /// <summary>Gets the walkmesh type.</summary>
        public string WalkmeshType
        {
            get
            {
                if (IsPWK)
                {
                    return "Placeable Walkmesh";
                }

                if (IsDWK)
                {
                    return "Door Walkmesh";
                }

                if (IsWOK)
                {
                    return "Area Walkmesh";
                }

                return "Unknown Walkmesh";
            }
        }

        /// <summary>Gets whether this object has compatibility warning.</summary>
        public bool HasCompatibilityWarning
        {
            get { return IsDWK; }
        }

        /// <summary>Gets the compatibility warning.</summary>
        public string CompatibilityWarning
        {
            get
            {
                return IsDWK
                    ? "DWK files are not fully supported."
                    : String.Empty;
            }
        }

        /// <summary>Gets or sets the parent name.</summary>
        public string ParentName
        {
            get { return _parentName; }

            set
            {
                string normalized =
                    NormalizeParentName(value);

                if (String.Equals(
                    _parentName,
                    normalized,
                    StringComparison.Ordinal))
                {
                    return;
                }

                _parentName = normalized;

                if (HasWalkmesh)
                {
                    NotifyWalkmeshChanged();
                }
            }
        }

        /// <summary>Gets the vertex count.</summary>
        public int VertexCount
        {
            get
            {
                return _walk == null ||
                    _walk.verts == null
                        ? 0
                        : _walk.verts.Length;
            }
        }

        /// <summary>Gets the face count.</summary>
        public int FaceCount
        {
            get
            {
                return _walk == null ||
                    _walk.faces == null
                        ? 0
                        : _walk.faces.Length;
            }
        }

        /// <summary>Gets the walk material count.</summary>
        public int WalkMaterialCount
        {
            get
            {
                return _walk == null ||
                    _walk.WalkTypes == null
                        ? 0
                        : _walk.WalkTypes.Length;
            }
        }

        /// <summary>Gets the aabb node count.</summary>
        public int AABBNodeCount
        {
            get
            {
                return _walk == null ||
                    _walk.AABB_Nodes == null
                        ? 0
                        : _walk.AABB_Nodes.Length;
            }
        }

        /// <summary>Gets whether this object has aabb nodes.</summary>
        public bool HasAABBNodes
        {
            get { return AABBNodeCount > 0; }
        }

        /// <summary>Gets the unknown value count.</summary>
        public int UnknownValueCount
        {
            get
            {
                return _walk == null ||
                    _walk.unk_singles == null
                        ? 0
                        : _walk.unk_singles.Length;
            }
        }

        /// <summary>Gets whether this object has unknown header values.</summary>
        public bool HasUnknownHeaderValues
        {
            get
            {
                return UnknownValueCount >=
                    UnknownHeaderValueCount;
            }
        }

        /// <summary>Gets the used walk type count.</summary>
        public int UsedWalkTypeCount
        {
            get
            {
                if (!HasWalkmesh)
                {
                    return 0;
                }

                return GetWalkTypeUsage().Count;
            }
        }

        #endregion

        #region Walkmesh Loading

        /// <summary>Loads binary.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        public void LoadBinary(string filePath)
        {
            ValidateInputFile(filePath);

            string fullPath =
                Path.GetFullPath(filePath);

            clsBWM walkmesh =
                new clsBWM(fullPath);

            AssignWalkmesh(
                walkmesh,
                fullPath);
        }

        /// <summary>Loads binary.</summary>
        /// <param name="data">The data bytes.</param>
        public void LoadBinary(byte[] data)
        {
            LoadBinary(
                data,
                String.Empty);
        }

        /// <summary>Loads binary.</summary>
        /// <param name="data">The data bytes.</param>
        /// <param name="filename">The file-system path used by this operation.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: data.</exception>
        /// <exception cref="ArgumentException">An explicit check fails: The walkmesh data is empty..</exception>
        public void LoadBinary(
            byte[] data,
            string filename)
        {
            if (data == null)
            {
                throw new ArgumentNullException(
                    "data");
            }

            if (data.Length == 0)
            {
                throw new ArgumentException(
                    "The walkmesh data is empty.",
                    "data");
            }

            clsBWM walkmesh =
                new clsBWM(data);

            AssignWalkmesh(
                walkmesh,
                filename);
        }

        /// <summary>Loads ascii.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        public void LoadASCII(string filePath)
        {
            ValidateInputFile(filePath);

            string fullPath =
                Path.GetFullPath(filePath);

            clsBWM walkmesh =
                new clsBWM();

            walkmesh.ParseASCIIWalkMesh(
                fullPath);

            AssignWalkmesh(
                walkmesh,
                fullPath);
        }

        /// <summary>Sets walkmesh.</summary>
        /// <param name="walkmesh">The walkmesh value.</param>
        public void SetWalkmesh(clsBWM walkmesh)
        {
            SetWalkmesh(
                walkmesh,
                String.Empty);
        }

        /// <summary>Sets walkmesh.</summary>
        /// <param name="walkmesh">The walkmesh value.</param>
        /// <param name="filename">The file-system path used by this operation.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: walkmesh.</exception>
        public void SetWalkmesh(
            clsBWM walkmesh,
            string filename)
        {
            if (walkmesh == null)
            {
                throw new ArgumentNullException(
                    "walkmesh");
            }

            AssignWalkmesh(
                walkmesh,
                filename);
        }

        /// <summary>Performs the assign walkmesh operation.</summary>
        /// <param name="walkmesh">The walkmesh value.</param>
        /// <param name="filename">The file-system path used by this operation.</param>
        private void AssignWalkmesh(
            clsBWM walkmesh,
            string filename)
        {
            _walk = walkmesh;

            _filePath =
                filename ?? String.Empty;

            _parentName =
                DefaultParentName;

            SetModifiedState(false);

            RaiseEvent(WalkmeshLoaded);
        }

        /// <summary>Clears the current object.</summary>
        public void Clear()
        {
            _walk = null;

            _filePath = String.Empty;

            _parentName =
                DefaultParentName;

            SetModifiedState(false);

            RaiseEvent(WalkmeshCleared);
        }

        #endregion

        #region Walkmesh Saving

        /// <summary>Saves binary.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        public void SaveBinary(string filePath)
        {
            EnsureWalkmeshLoaded();

            string fullPath =
                ValidateOutputPath(filePath);

            EnsureValidGeometry();

            _walk.WriteBinary(fullPath);

            CompleteSave(fullPath);
        }

        /// <summary>Saves ascii.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        public void SaveASCII(string filePath)
        {
            SaveASCII(
                filePath,
                _parentName);
        }

        /// <summary>Saves ascii.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <param name="parentName">The parent name value.</param>
        public void SaveASCII(
            string filePath,
            string parentName)
        {
            EnsureWalkmeshLoaded();

            string fullPath =
                ValidateOutputPath(filePath);

            string normalizedParent =
                NormalizeParentName(parentName);

            EnsureValidGeometry();

            _walk.WriteASCII(
                fullPath,
                normalizedParent);

            _parentName =
                normalizedParent;

            CompleteSave(fullPath);
        }

        /// <summary>Exports binary.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        public void ExportBinary(string filePath)
        {
            EnsureWalkmeshLoaded();

            string fullPath =
                ValidateOutputPath(filePath);

            EnsureValidGeometry();

            EnsureSeparateExportPath(fullPath);

            _walk.WriteBinary(fullPath);
        }

        /// <summary>Exports ascii.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        public void ExportASCII(string filePath)
        {
            ExportASCII(
                filePath,
                _parentName);
        }

        /// <summary>Exports ascii.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <param name="parentName">The parent name value.</param>
        public void ExportASCII(
            string filePath,
            string parentName)
        {
            EnsureWalkmeshLoaded();

            string fullPath =
                ValidateOutputPath(filePath);

            EnsureValidGeometry();

            EnsureSeparateExportPath(fullPath);

            _walk.WriteASCII(
                fullPath,
                NormalizeParentName(parentName));
        }

        /// <summary>Performs the complete save operation.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        private void CompleteSave(string filePath)
        {
            _filePath = filePath;

            SetModifiedState(false);

            RaiseEvent(WalkmeshSaved);
        }

        /// <summary>Checks separate export path.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <exception cref="IOException">An explicit validation or operation check in this member fails.</exception>
        private void EnsureSeparateExportPath(
            string filePath)
        {
            if (!HasFilePath)
            {
                return;
            }

            string sourcePath =
                Path.GetFullPath(_filePath);

            if (String.Equals(
                sourcePath,
                filePath,
                StringComparison.OrdinalIgnoreCase))
            {
                throw new IOException(
                    "An export cannot overwrite the " +
                    "current source file. Use a save " +
                    "operation instead.");
            }
        }

        #endregion

        #region Walkmesh Conversion

        /// <summary>Converts binary to ascii.</summary>
        /// <param name="inputPath">The path of the input file to read.</param>
        /// <param name="outputPath">The destination file path. Check this overload&apos;s overwrite behaviour before using an existing file.</param>
        public static void ConvertBinaryToASCII(
            string inputPath,
            string outputPath)
        {
            ConvertBinaryToASCII(
                inputPath,
                outputPath,
                DefaultParentName);
        }

        /// <summary>Converts binary to ascii.</summary>
        /// <param name="inputPath">The path of the input file to read.</param>
        /// <param name="outputPath">The destination file path. Check this overload&apos;s overwrite behaviour before using an existing file.</param>
        /// <param name="parentName">The parent name value.</param>
        public static void ConvertBinaryToASCII(
            string inputPath,
            string outputPath,
            string parentName)
        {
            clsBWMEditor editor =
                new clsBWMEditor(inputPath);

            editor.ExportASCII(
                outputPath,
                parentName);
        }

        /// <summary>Converts ascii to binary.</summary>
        /// <param name="inputPath">The path of the input file to read.</param>
        /// <param name="outputPath">The destination file path. Check this overload&apos;s overwrite behaviour before using an existing file.</param>
        public static void ConvertASCIIToBinary(
            string inputPath,
            string outputPath)
        {
            clsBWMEditor editor =
                new clsBWMEditor();

            editor.LoadASCII(inputPath);

            editor.ExportBinary(outputPath);
        }

        /// <summary>Gets binary data.</summary>
        /// <returns>The value of <c>_walk.ToByteArray()</c>.</returns>
        public byte[] GetBinaryData()
        {
            EnsureWalkmeshLoaded();

            EnsureValidGeometry();

            return _walk.ToByteArray();
        }

        #endregion

        #region Vertex Management

        /// <summary>Evaluates the IsValidVertexIndex predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>index &gt;= 0 &amp;&amp; index &lt; VertexCount</c>.</returns>
        public bool IsValidVertexIndex(int index)
        {
            return index >= 0 &&
                index < VertexCount;
        }

        /// <summary>Gets vertex coordinates.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The resulting <c>float[]</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public float[] GetVertexCoordinates(int index)
        {
            ValidateVertexIndex(index);

            return new float[]
            {
                _walk.verts[index].x,
                _walk.verts[index].y,
                _walk.verts[index].z
            };
        }

        /// <summary>Gets vertex x.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>_walk.verts[index].x</c>.</returns>
        public float GetVertexX(int index)
        {
            ValidateVertexIndex(index);

            return _walk.verts[index].x;
        }

        /// <summary>Gets vertex y.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>_walk.verts[index].y</c>.</returns>
        public float GetVertexY(int index)
        {
            ValidateVertexIndex(index);

            return _walk.verts[index].y;
        }

        /// <summary>Gets vertex z.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>_walk.verts[index].z</c>.</returns>
        public float GetVertexZ(int index)
        {
            ValidateVertexIndex(index);

            return _walk.verts[index].z;
        }

        /// <summary>Gets all vertex coordinates.</summary>
        /// <returns>The value of <c>result</c>.</returns>
        public float[,] GetAllVertexCoordinates()
        {
            EnsureWalkmeshLoaded();

            float[,] result =
                new float[VertexCount, 3];

            for (int i = 0; i < VertexCount; i++)
            {
                result[i, 0] =
                    _walk.verts[i].x;

                result[i, 1] =
                    _walk.verts[i].y;

                result[i, 2] =
                    _walk.verts[i].z;
            }

            return result;
        }

        /// <summary>Gets vertex distance.</summary>
        /// <param name="firstVertex">The first vertex value.</param>
        /// <param name="secondVertex">The second vertex value.</param>
        /// <returns>The value of <c>Math.Sqrt( x * x + y * y + z * z)</c>.</returns>
        public double GetVertexDistance(
            int firstVertex,
            int secondVertex)
        {
            ValidateVertexIndex(firstVertex);
            ValidateVertexIndex(secondVertex);

            double x =
                (double)_walk.verts[firstVertex].x -
                _walk.verts[secondVertex].x;

            double y =
                (double)_walk.verts[firstVertex].y -
                _walk.verts[secondVertex].y;

            double z =
                (double)_walk.verts[firstVertex].z -
                _walk.verts[secondVertex].z;

            return Math.Sqrt(
                x * x +
                y * y +
                z * z);
        }

        #endregion

        #region Face Management

        /// <summary>Evaluates the IsValidFaceIndex predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>index &gt;= 0 &amp;&amp; index &lt; FaceCount</c>.</returns>
        public bool IsValidFaceIndex(int index)
        {
            return index >= 0 &&
                index < FaceCount;
        }

        /// <summary>Gets face vertex indices.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The resulting <c>int[]</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public int[] GetFaceVertexIndices(int index)
        {
            ValidateFaceIndex(index);

            return new int[]
            {
                checked((int)_walk.faces[index].v1),
                checked((int)_walk.faces[index].v2),
                checked((int)_walk.faces[index].v3)
            };
        }

        /// <summary>Gets all face vertex indices.</summary>
        /// <returns>The value of <c>result</c>.</returns>
        public int[,] GetAllFaceVertexIndices()
        {
            EnsureWalkmeshLoaded();

            int[,] result =
                new int[FaceCount, 3];

            for (int i = 0; i < FaceCount; i++)
            {
                result[i, 0] =
                    checked((int)_walk.faces[i].v1);

                result[i, 1] =
                    checked((int)_walk.faces[i].v2);

                result[i, 2] =
                    checked((int)_walk.faces[i].v3);
            }

            return result;
        }

        /// <summary>Gets face vertex coordinates.</summary>
        /// <param name="faceIndex">The face index value.</param>
        /// <returns>The value of <c>result</c>.</returns>
        public float[,] GetFaceVertexCoordinates(
            int faceIndex)
        {
            int[] indices =
                GetFaceVertexIndices(faceIndex);

            float[,] result =
                new float[3, 3];

            for (int i = 0; i < 3; i++)
            {
                ValidateVertexIndex(indices[i]);

                result[i, 0] =
                    _walk.verts[indices[i]].x;

                result[i, 1] =
                    _walk.verts[indices[i]].y;

                result[i, 2] =
                    _walk.verts[indices[i]].z;
            }

            return result;
        }

        /// <summary>Gets face center.</summary>
        /// <param name="faceIndex">The face index value.</param>
        /// <returns>The resulting <c>double[]</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public double[] GetFaceCenter(int faceIndex)
        {
            float[,] vertices =
                GetFaceVertexCoordinates(faceIndex);

            return new double[]
            {
                ((double)vertices[0, 0] +
                    vertices[1, 0] +
                    vertices[2, 0]) / 3.0,

                ((double)vertices[0, 1] +
                    vertices[1, 1] +
                    vertices[2, 1]) / 3.0,

                ((double)vertices[0, 2] +
                    vertices[1, 2] +
                    vertices[2, 2]) / 3.0
            };
        }

        /// <summary>Gets face cross product.</summary>
        /// <param name="faceIndex">The face index value.</param>
        /// <returns>The resulting <c>double[]</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private double[] GetFaceCrossProduct(
            int faceIndex)
        {
            float[,] vertices =
                GetFaceVertexCoordinates(faceIndex);

            double ax =
                (double)vertices[1, 0] -
                vertices[0, 0];

            double ay =
                (double)vertices[1, 1] -
                vertices[0, 1];

            double az =
                (double)vertices[1, 2] -
                vertices[0, 2];

            double bx =
                (double)vertices[2, 0] -
                vertices[0, 0];

            double by =
                (double)vertices[2, 1] -
                vertices[0, 1];

            double bz =
                (double)vertices[2, 2] -
                vertices[0, 2];

            return new double[]
            {
                ay * bz - az * by,
                az * bx - ax * bz,
                ax * by - ay * bx
            };
        }

        /// <summary>Gets face area.</summary>
        /// <param name="faceIndex">The face index value.</param>
        /// <returns>The value of <c>length * 0.5</c>.</returns>
        public double GetFaceArea(int faceIndex)
        {
            double[] cross =
                GetFaceCrossProduct(faceIndex);

            double length = Math.Sqrt(
                cross[0] * cross[0] +
                cross[1] * cross[1] +
                cross[2] * cross[2]);

            return length * 0.5;
        }

        /// <summary>Gets face normal.</summary>
        /// <param name="faceIndex">The face index value.</param>
        /// <returns>The resulting <c>double[]</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public double[] GetFaceNormal(int faceIndex)
        {
            double[] cross =
                GetFaceCrossProduct(faceIndex);

            double length = Math.Sqrt(
                cross[0] * cross[0] +
                cross[1] * cross[1] +
                cross[2] * cross[2]);

            if (length == 0.0)
            {
                return new double[]
                {
                    0.0,
                    0.0,
                    0.0
                };
            }

            return new double[]
            {
                cross[0] / length,
                cross[1] / length,
                cross[2] / length
            };
        }

        /// <summary>Gets total surface area.</summary>
        /// <returns>The value of <c>result</c>.</returns>
        public double GetTotalSurfaceArea()
        {
            EnsureWalkmeshLoaded();

            double result = 0.0;

            for (int i = 0; i < FaceCount; i++)
            {
                result += GetFaceArea(i);
            }

            return result;
        }

        /// <summary>Evaluates the IsDegenerateFace predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="faceIndex">The face index value.</param>
        /// <returns>The value of <c>IsDegenerateFace( faceIndex, 0.00000001)</c>.</returns>
        public bool IsDegenerateFace(int faceIndex)
        {
            return IsDegenerateFace(
                faceIndex,
                0.00000001);
        }

        /// <summary>Evaluates the IsDegenerateFace predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="faceIndex">The face index value.</param>
        /// <param name="areaTolerance">The area tolerance value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: areaTolerance.</exception>
        public bool IsDegenerateFace(
            int faceIndex,
            double areaTolerance)
        {
            if (Double.IsNaN(areaTolerance) ||
                Double.IsInfinity(areaTolerance) ||
                areaTolerance < 0.0)
            {
                throw new ArgumentOutOfRangeException(
                    "areaTolerance");
            }

            int[] indices =
                GetFaceVertexIndices(faceIndex);

            if (indices[0] == indices[1] ||
                indices[0] == indices[2] ||
                indices[1] == indices[2])
            {
                return true;
            }

            return GetFaceArea(faceIndex) <=
                areaTolerance;
        }

        /// <summary>Gets degenerate faces.</summary>
        /// <returns>The value of <c>result.ToArray()</c>.</returns>
        public int[] GetDegenerateFaces()
        {
            EnsureWalkmeshLoaded();

            List<int> result =
                new List<int>();

            for (int i = 0; i < FaceCount; i++)
            {
                if (IsDegenerateFace(i))
                {
                    result.Add(i);
                }
            }

            return result.ToArray();
        }

        /// <summary>Gets faces using vertex.</summary>
        /// <param name="vertexIndex">The vertex index value.</param>
        /// <returns>The value of <c>result.ToArray()</c>.</returns>
        public int[] GetFacesUsingVertex(
            int vertexIndex)
        {
            ValidateVertexIndex(vertexIndex);

            List<int> result =
                new List<int>();

            for (int i = 0; i < FaceCount; i++)
            {
                if (_walk.faces[i].v1 == vertexIndex ||
                    _walk.faces[i].v2 == vertexIndex ||
                    _walk.faces[i].v3 == vertexIndex)
                {
                    result.Add(i);
                }
            }

            return result.ToArray();
        }

        #endregion

        #region Walk Type Definitions

        /// <summary>Evaluates the IsValidWalkType predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="walkType">The walk type value.</param>
        /// <returns>The value of <c>walkType &gt;= 0 &amp;&amp; walkType &lt; WalkTypeCount</c>.</returns>
        public static bool IsValidWalkType(int walkType)
        {
            return walkType >= 0 &&
                walkType < WalkTypeCount;
        }

        /// <summary>Performs the walk type string operation.</summary>
        /// <param name="walkType">The walk type value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static string WalkTypeString(int walkType)
        {
            if (!IsValidWalkType(walkType))
            {
                return "Unknown";
            }

            return WalkTypeNames[walkType];
        }

        /// <summary>Gets walk type name.</summary>
        /// <param name="walkType">The walk type value.</param>
        /// <returns>The value of <c>WalkTypeString(walkType)</c>.</returns>
        public static string GetWalkTypeName(int walkType)
        {
            return WalkTypeString(walkType);
        }

        /// <summary>Gets walk type names.</summary>
        /// <returns>The value of <c>(string[])WalkTypeNames.Clone()</c>.</returns>
        public static string[] GetWalkTypeNames()
        {
            return (string[])WalkTypeNames.Clone();
        }

        /// <summary>Gets walk type definitions.</summary>
        /// <returns>The value of <c>result</c>.</returns>
        public static Dictionary<int, string>
            GetWalkTypeDefinitions()
        {
            Dictionary<int, string> result =
                new Dictionary<int, string>();

            for (int i = 0; i < WalkTypeCount; i++)
            {
                result.Add(
                    i,
                    WalkTypeNames[i]);
            }

            return result;
        }

        /// <summary>Attempts to get walk type id.</summary>
        /// <param name="name">The name value.</param>
        /// <param name="walkType">Receives walk type when the operation returns; inspect the result before using this value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public static bool TryGetWalkTypeID(
            string name,
            out int walkType)
        {
            walkType = -1;

            if (String.IsNullOrWhiteSpace(name))
            {
                return false;
            }

            string normalized =
                name.Trim();

            for (int i = 0; i < WalkTypeCount; i++)
            {
                if (String.Equals(
                    WalkTypeNames[i],
                    normalized,
                    StringComparison.OrdinalIgnoreCase))
                {
                    walkType = i;

                    return true;
                }
            }

            return false;
        }

        #endregion

        #region Walk Type Management

        /// <summary>Gets walk type.</summary>
        /// <param name="faceIndex">The face index value.</param>
        /// <returns>The value of <c>_walk.WalkTypes[faceIndex]</c>.</returns>
        public int GetWalkType(int faceIndex)
        {
            ValidateWalkTypeIndex(faceIndex);

            return _walk.WalkTypes[faceIndex];
        }

        /// <summary>Gets face walk type name.</summary>
        /// <param name="faceIndex">The face index value.</param>
        /// <returns>The value of <c>WalkTypeString( GetWalkType(faceIndex))</c>.</returns>
        public string GetFaceWalkTypeName(int faceIndex)
        {
            return WalkTypeString(
                GetWalkType(faceIndex));
        }

        /// <summary>Sets walk type.</summary>
        /// <param name="faceIndex">The face index value.</param>
        /// <param name="walkType">The walk type value.</param>
        public void SetWalkType(
            int faceIndex,
            int walkType)
        {
            ValidateWalkTypeIndex(faceIndex);

            ValidateWalkType(walkType);

            if (_walk.WalkTypes[faceIndex] == walkType)
            {
                return;
            }

            _walk.WalkTypes[faceIndex] =
                walkType;

            NotifyWalkmeshChanged();
        }

        /// <summary>Sets walk type.</summary>
        /// <param name="faceIndex">The face index value.</param>
        /// <param name="walkTypeName">The walk type name value.</param>
        /// <exception cref="ArgumentException">An explicit check fails: The walk type name is not recognized..</exception>
        public void SetWalkType(
            int faceIndex,
            string walkTypeName)
        {
            int walkType;

            if (!TryGetWalkTypeID(
                walkTypeName,
                out walkType))
            {
                throw new ArgumentException(
                    "The walk type name is not recognized.",
                    "walkTypeName");
            }

            SetWalkType(
                faceIndex,
                walkType);
        }

        /// <summary>Gets walk types.</summary>
        /// <returns>The resulting <c>int[]</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public int[] GetWalkTypes()
        {
            EnsureWalkmeshLoaded();

            if (_walk.WalkTypes == null)
            {
                return new int[0];
            }

            return (int[])_walk.WalkTypes.Clone();
        }

        /// <summary>Sets all walk types.</summary>
        /// <param name="walkType">The walk type value.</param>
        public void SetAllWalkTypes(int walkType)
        {
            EnsureWalkmeshLoaded();

            ValidateWalkType(walkType);

            EnsureWalkTypeTableValid();

            bool changed = false;

            for (int i = 0; i < FaceCount; i++)
            {
                if (_walk.WalkTypes[i] != walkType)
                {
                    _walk.WalkTypes[i] =
                        walkType;

                    changed = true;
                }
            }

            if (changed)
            {
                NotifyWalkmeshChanged();
            }
        }

        /// <summary>Sets walk types.</summary>
        /// <param name="walkTypes">The walk types value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: walkTypes.</exception>
        /// <exception cref="ArgumentException">An explicit check fails: walkTypes.</exception>
        public void SetWalkTypes(int[] walkTypes)
        {
            EnsureWalkmeshLoaded();

            EnsureWalkTypeTableValid();

            if (walkTypes == null)
            {
                throw new ArgumentNullException(
                    "walkTypes");
            }

            if (walkTypes.Length != FaceCount)
            {
                throw new ArgumentException(
                    "The walk type count must match " +
                    "the face count.",
                    "walkTypes");
            }

            int[] values =
                (int[])walkTypes.Clone();

            for (int i = 0; i < values.Length; i++)
            {
                ValidateWalkType(values[i]);
            }

            bool changed = false;

            for (int i = 0; i < values.Length; i++)
            {
                if (_walk.WalkTypes[i] != values[i])
                {
                    _walk.WalkTypes[i] =
                        values[i];

                    changed = true;
                }
            }

            if (changed)
            {
                NotifyWalkmeshChanged();
            }
        }

        /// <summary>Replaces walk type.</summary>
        /// <param name="originalWalkType">The original walk type value.</param>
        /// <param name="replacementWalkType">The replacement walk type value.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public int ReplaceWalkType(
            int originalWalkType,
            int replacementWalkType)
        {
            EnsureWalkmeshLoaded();

            ValidateWalkType(originalWalkType);
            ValidateWalkType(replacementWalkType);

            EnsureWalkTypeTableValid();

            if (originalWalkType == replacementWalkType)
            {
                return 0;
            }

            int replaced = 0;

            for (int i = 0; i < FaceCount; i++)
            {
                if (_walk.WalkTypes[i] ==
                    originalWalkType)
                {
                    _walk.WalkTypes[i] =
                        replacementWalkType;

                    replaced++;
                }
            }

            if (replaced > 0)
            {
                NotifyWalkmeshChanged();
            }

            return replaced;
        }

        /// <summary>Gets faces by walk type.</summary>
        /// <param name="walkType">The walk type value.</param>
        /// <returns>The value of <c>result.ToArray()</c>.</returns>
        public int[] GetFacesByWalkType(int walkType)
        {
            EnsureWalkmeshLoaded();

            EnsureWalkTypeTableValid();

            List<int> result =
                new List<int>();

            for (int i = 0; i < FaceCount; i++)
            {
                if (_walk.WalkTypes[i] == walkType)
                {
                    result.Add(i);
                }
            }

            return result.ToArray();
        }

        /// <summary>Performs the count faces by walk type operation.</summary>
        /// <param name="walkType">The walk type value.</param>
        /// <returns>The value of <c>count</c>.</returns>
        public int CountFacesByWalkType(int walkType)
        {
            EnsureWalkmeshLoaded();

            EnsureWalkTypeTableValid();

            int count = 0;

            for (int i = 0; i < FaceCount; i++)
            {
                if (_walk.WalkTypes[i] == walkType)
                {
                    count++;
                }
            }

            return count;
        }

        /// <summary>Gets walk type usage.</summary>
        /// <returns>The value of <c>result</c>.</returns>
        public Dictionary<int, int> GetWalkTypeUsage()
        {
            EnsureWalkmeshLoaded();

            EnsureWalkTypeTableValid();

            Dictionary<int, int> result =
                new Dictionary<int, int>();

            for (int i = 0; i < FaceCount; i++)
            {
                int walkType =
                    _walk.WalkTypes[i];

                int count;

                if (result.TryGetValue(
                    walkType,
                    out count))
                {
                    result[walkType] =
                        count + 1;
                }
                else
                {
                    result.Add(
                        walkType,
                        1);
                }
            }

            return result;
        }

        /// <summary>Gets walk type percentage.</summary>
        /// <param name="walkType">The walk type value.</param>
        /// <returns>The resulting <c>double</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public double GetWalkTypePercentage(int walkType)
        {
            EnsureWalkmeshLoaded();

            if (FaceCount == 0)
            {
                return 0.0;
            }

            return (double)CountFacesByWalkType(
                walkType) / FaceCount * 100.0;
        }

        /// <summary>Gets walk type surface area.</summary>
        /// <param name="walkType">The walk type value.</param>
        /// <returns>The value of <c>result</c>.</returns>
        public double GetWalkTypeSurfaceArea(int walkType)
        {
            EnsureWalkmeshLoaded();

            EnsureWalkTypeTableValid();

            double result = 0.0;

            for (int i = 0; i < FaceCount; i++)
            {
                if (_walk.WalkTypes[i] == walkType)
                {
                    result += GetFaceArea(i);
                }
            }

            return result;
        }

        #endregion

        #region Unknown Header Values

        /// <summary>Evaluates the IsValidUnknownValueIndex predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>index &gt;= 0 &amp;&amp; index &lt; UnknownValueCount</c>.</returns>
        public bool IsValidUnknownValueIndex(int index)
        {
            return index >= 0 &&
                index < UnknownValueCount;
        }

        /// <summary>Gets unknown value.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>_walk.unk_singles[index]</c>.</returns>
        public float GetUnknownValue(int index)
        {
            ValidateUnknownValueIndex(index);

            return _walk.unk_singles[index];
        }

        /// <summary>Gets unknown values.</summary>
        /// <returns>The resulting <c>float[]</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public float[] GetUnknownValues()
        {
            EnsureWalkmeshLoaded();

            if (_walk.unk_singles == null)
            {
                return new float[0];
            }

            return (float[])_walk.unk_singles.Clone();
        }

        /// <summary>Sets unknown value.</summary>
        /// <param name="index">The index value.</param>
        /// <param name="value">The value value.</param>
        public void SetUnknownValue(
            int index,
            float value)
        {
            ValidateUnknownValueIndex(index);

            ValidateFiniteValue(
                value,
                "value");

            if (_walk.unk_singles[index] == value)
            {
                return;
            }

            _walk.unk_singles[index] =
                value;

            NotifyWalkmeshChanged();
        }

        /// <summary>Sets unknown values.</summary>
        /// <param name="values">The values value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: values.</exception>
        /// <exception cref="ArgumentException">An explicit check fails: values.</exception>
        public void SetUnknownValues(float[] values)
        {
            EnsureWalkmeshLoaded();

            if (values == null)
            {
                throw new ArgumentNullException(
                    "values");
            }

            if (values.Length != UnknownValueCount)
            {
                throw new ArgumentException(
                    "The supplied value count does not " +
                    "match the walkmesh header.",
                    "values");
            }

            float[] snapshot =
                (float[])values.Clone();

            for (int i = 0; i < snapshot.Length; i++)
            {
                ValidateFiniteValue(
                    snapshot[i],
                    "values");
            }

            bool changed = false;

            for (int i = 0; i < snapshot.Length; i++)
            {
                if (_walk.unk_singles[i] != snapshot[i])
                {
                    _walk.unk_singles[i] =
                        snapshot[i];

                    changed = true;
                }
            }

            if (changed)
            {
                NotifyWalkmeshChanged();
            }
        }

        /// <summary>Gets unknown vector.</summary>
        /// <param name="groupIndex">The group index value.</param>
        /// <returns>The resulting <c>float[]</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public float[] GetUnknownVector(int groupIndex)
        {
            int startIndex =
                GetUnknownVectorStartIndex(groupIndex);

            return new float[]
            {
                GetUnknownValue(startIndex),
                GetUnknownValue(startIndex + 1),
                GetUnknownValue(startIndex + 2)
            };
        }

        /// <summary>Sets unknown vector.</summary>
        /// <param name="groupIndex">The group index value.</param>
        /// <param name="x">The x value.</param>
        /// <param name="y">The y value.</param>
        /// <param name="z">The z value.</param>
        public void SetUnknownVector(
            int groupIndex,
            float x,
            float y,
            float z)
        {
            int startIndex =
                GetUnknownVectorStartIndex(groupIndex);

            ValidateFiniteValue(x, "x");
            ValidateFiniteValue(y, "y");
            ValidateFiniteValue(z, "z");

            ValidateUnknownValueIndex(startIndex);
            ValidateUnknownValueIndex(startIndex + 1);
            ValidateUnknownValueIndex(startIndex + 2);

            if (_walk.unk_singles[startIndex] == x &&
                _walk.unk_singles[startIndex + 1] == y &&
                _walk.unk_singles[startIndex + 2] == z)
            {
                return;
            }

            _walk.unk_singles[startIndex] = x;

            _walk.unk_singles[startIndex + 1] = y;

            _walk.unk_singles[startIndex + 2] = z;

            NotifyWalkmeshChanged();
        }

        /// <summary>Gets unknown vector start index.</summary>
        /// <param name="groupIndex">The group index value.</param>
        /// <returns>The value of <c>1 + (groupIndex - 2) * 3</c>.</returns>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: groupIndex.</exception>
        private static int GetUnknownVectorStartIndex(
            int groupIndex)
        {
            if (groupIndex < 2 ||
                groupIndex > 5)
            {
                throw new ArgumentOutOfRangeException(
                    "groupIndex",
                    "Unknown vector groups range " +
                    "from 2 through 5.");
            }

            return 1 + (groupIndex - 2) * 3;
        }

        #endregion

        #region AABB Node Inspection

        /// <summary>Evaluates the IsValidAABBNodeIndex predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>index &gt;= 0 &amp;&amp; index &lt; AABBNodeCount</c>.</returns>
        public bool IsValidAABBNodeIndex(int index)
        {
            return index >= 0 &&
                index < AABBNodeCount;
        }

        /// <summary>Gets aabb node minimum.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The resulting <c>float[]</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public float[] GetAABBNodeMinimum(int index)
        {
            ValidateAABBNodeIndex(index);

            return new float[]
            {
                _walk.AABB_Nodes[index].BBox_Min.x,
                _walk.AABB_Nodes[index].BBox_Min.y,
                _walk.AABB_Nodes[index].BBox_Min.z
            };
        }

        /// <summary>Gets aabb node maximum.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The resulting <c>float[]</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public float[] GetAABBNodeMaximum(int index)
        {
            ValidateAABBNodeIndex(index);

            return new float[]
            {
                _walk.AABB_Nodes[index].BBox_Max.x,
                _walk.AABB_Nodes[index].BBox_Max.y,
                _walk.AABB_Nodes[index].BBox_Max.z
            };
        }

        /// <summary>Gets aabb node face number.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>checked((int)_walk.AABB_Nodes[index] .LeafFacePartNumber)</c>.</returns>
        public int GetAABBNodeFaceNumber(int index)
        {
            ValidateAABBNodeIndex(index);

            return checked((int)_walk.AABB_Nodes[index]
                .LeafFacePartNumber);
        }

        /// <summary>Evaluates the IsAABBLeafNode predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>GetAABBNodeFaceNumber(index) &gt;= 0</c>.</returns>
        public bool IsAABBLeafNode(int index)
        {
            return GetAABBNodeFaceNumber(index) >= 0;
        }

        /// <summary>Evaluates the IsAABBInternalNode predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>GetAABBNodeFaceNumber(index) &lt; 0</c>.</returns>
        public bool IsAABBInternalNode(int index)
        {
            return GetAABBNodeFaceNumber(index) < 0;
        }

        /// <summary>Gets aabb leaf node count.</summary>
        /// <returns>The value of <c>count</c>.</returns>
        public int GetAABBLeafNodeCount()
        {
            EnsureWalkmeshLoaded();

            int count = 0;

            for (int i = 0; i < AABBNodeCount; i++)
            {
                if (IsAABBLeafNode(i))
                {
                    count++;
                }
            }

            return count;
        }

        /// <summary>Gets aabb internal node count.</summary>
        /// <returns>The value of <c>AABBNodeCount - GetAABBLeafNodeCount()</c>.</returns>
        public int GetAABBInternalNodeCount()
        {
            EnsureWalkmeshLoaded();

            return AABBNodeCount -
                GetAABBLeafNodeCount();
        }

        /// <summary>Gets aabb node center.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The resulting <c>double[]</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public double[] GetAABBNodeCenter(int index)
        {
            float[] minimum =
                GetAABBNodeMinimum(index);

            float[] maximum =
                GetAABBNodeMaximum(index);

            return new double[]
            {
                ((double)minimum[0] + maximum[0]) / 2.0,
                ((double)minimum[1] + maximum[1]) / 2.0,
                ((double)minimum[2] + maximum[2]) / 2.0
            };
        }

        /// <summary>Gets aabb node dimensions.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The resulting <c>double[]</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public double[] GetAABBNodeDimensions(int index)
        {
            float[] minimum =
                GetAABBNodeMinimum(index);

            float[] maximum =
                GetAABBNodeMaximum(index);

            return new double[]
            {
                (double)maximum[0] - minimum[0],
                (double)maximum[1] - minimum[1],
                (double)maximum[2] - minimum[2]
            };
        }

        /// <summary>Gets aabb node volume.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>dimensions[0] * dimensions[1] * dimensions[2]</c>.</returns>
        public double GetAABBNodeVolume(int index)
        {
            double[] dimensions =
                GetAABBNodeDimensions(index);

            return dimensions[0] *
                dimensions[1] *
                dimensions[2];
        }

        /// <summary>Evaluates the IsPointWithinAABBNode predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="index">The index value.</param>
        /// <param name="x">The x value.</param>
        /// <param name="y">The y value.</param>
        /// <param name="z">The z value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool IsPointWithinAABBNode(
            int index,
            float x,
            float y,
            float z)
        {
            float[] minimum =
                GetAABBNodeMinimum(index);

            float[] maximum =
                GetAABBNodeMaximum(index);

            return x >= minimum[0] &&
                x <= maximum[0] &&
                y >= minimum[1] &&
                y <= maximum[1] &&
                z >= minimum[2] &&
                z <= maximum[2];
        }

        /// <summary>Gets aabb nodes for face.</summary>
        /// <param name="faceIndex">The face index value.</param>
        /// <returns>The value of <c>result.ToArray()</c>.</returns>
        public int[] GetAABBNodesForFace(int faceIndex)
        {
            ValidateFaceIndex(faceIndex);

            List<int> result =
                new List<int>();

            for (int i = 0; i < AABBNodeCount; i++)
            {
                if (GetAABBNodeFaceNumber(i) ==
                    faceIndex)
                {
                    result.Add(i);
                }
            }

            return result.ToArray();
        }

        #endregion

        #region Walkmesh Bounds

        /// <summary>Gets minimum bounds.</summary>
        /// <returns>The value of <c>new float[] { x, y, z }</c>.</returns>
        public float[] GetMinimumBounds()
        {
            EnsureGeometryAvailable();

            float x = _walk.verts[0].x;
            float y = _walk.verts[0].y;
            float z = _walk.verts[0].z;

            for (int i = 1; i < VertexCount; i++)
            {
                x = Math.Min(
                    x,
                    _walk.verts[i].x);

                y = Math.Min(
                    y,
                    _walk.verts[i].y);

                z = Math.Min(
                    z,
                    _walk.verts[i].z);
            }

            return new float[]
            {
                x,
                y,
                z
            };
        }

        /// <summary>Gets maximum bounds.</summary>
        /// <returns>The value of <c>new float[] { x, y, z }</c>.</returns>
        public float[] GetMaximumBounds()
        {
            EnsureGeometryAvailable();

            float x = _walk.verts[0].x;
            float y = _walk.verts[0].y;
            float z = _walk.verts[0].z;

            for (int i = 1; i < VertexCount; i++)
            {
                x = Math.Max(
                    x,
                    _walk.verts[i].x);

                y = Math.Max(
                    y,
                    _walk.verts[i].y);

                z = Math.Max(
                    z,
                    _walk.verts[i].z);
            }

            return new float[]
            {
                x,
                y,
                z
            };
        }

        /// <summary>Gets walkmesh dimensions.</summary>
        /// <returns>The resulting <c>double[]</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public double[] GetWalkmeshDimensions()
        {
            float[] minimum =
                GetMinimumBounds();

            float[] maximum =
                GetMaximumBounds();

            return new double[]
            {
                (double)maximum[0] - minimum[0],
                (double)maximum[1] - minimum[1],
                (double)maximum[2] - minimum[2]
            };
        }

        /// <summary>Gets walkmesh center.</summary>
        /// <returns>The resulting <c>double[]</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public double[] GetWalkmeshCenter()
        {
            float[] minimum =
                GetMinimumBounds();

            float[] maximum =
                GetMaximumBounds();

            return new double[]
            {
                ((double)minimum[0] + maximum[0]) / 2.0,
                ((double)minimum[1] + maximum[1]) / 2.0,
                ((double)minimum[2] + maximum[2]) / 2.0
            };
        }

        /// <summary>Gets walkmesh bounding volume.</summary>
        /// <returns>The value of <c>dimensions[0] * dimensions[1] * dimensions[2]</c>.</returns>
        public double GetWalkmeshBoundingVolume()
        {
            double[] dimensions =
                GetWalkmeshDimensions();

            return dimensions[0] *
                dimensions[1] *
                dimensions[2];
        }

        #endregion

        #region Geometry Validation

        /// <summary>Evaluates the IsGeometryValid predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <returns>The value of <c>ValidateGeometry().Length == 0</c>.</returns>
        public bool IsGeometryValid()
        {
            return ValidateGeometry().Length == 0;
        }

        /// <summary>Validates geometry.</summary>
        /// <returns>The resulting <c>string[]</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public string[] ValidateGeometry()
        {
            List<string> errors =
                new List<string>();

            if (_walk == null)
            {
                errors.Add(
                    "No walkmesh is loaded.");

                return errors.ToArray();
            }

            if (_walk.verts == null)
            {
                errors.Add(
                    "The vertex table is missing.");
            }

            if (_walk.faces == null)
            {
                errors.Add(
                    "The face table is missing.");
            }

            if (_walk.WalkTypes == null)
            {
                errors.Add(
                    "The walk type table is missing.");
            }
            else if (WalkMaterialCount != FaceCount)
            {
                errors.Add(
                    "The walk type count does not " +
                    "match the face count.");
            }

            for (int i = 0; i < VertexCount; i++)
            {
                if (!IsFinite(_walk.verts[i].x) ||
                    !IsFinite(_walk.verts[i].y) ||
                    !IsFinite(_walk.verts[i].z))
                {
                    errors.Add(
                        String.Format(
                            CultureInfo.InvariantCulture,
                            "Vertex {0} contains an " +
                            "invalid coordinate.",
                            i));
                }
            }

            for (int i = 0; i < FaceCount; i++)
            {
                long v1 = _walk.faces[i].v1;
                long v2 = _walk.faces[i].v2;
                long v3 = _walk.faces[i].v3;

                if (v1 < 0 ||
                    v1 >= VertexCount ||
                    v2 < 0 ||
                    v2 >= VertexCount ||
                    v3 < 0 ||
                    v3 >= VertexCount)
                {
                    errors.Add(
                        String.Format(
                            CultureInfo.InvariantCulture,
                            "Face {0} references an " +
                            "invalid vertex.",
                            i));
                }
            }

            for (int i = 0; i < WalkMaterialCount; i++)
            {
                if (!IsValidWalkType(
                    _walk.WalkTypes[i]))
                {
                    errors.Add(
                        String.Format(
                            CultureInfo.InvariantCulture,
                            "Face {0} contains unknown " +
                            "walk type {1}.",
                            i,
                            _walk.WalkTypes[i]));
                }
            }

            return errors.ToArray();
        }

        /// <summary>Validates aabb nodes.</summary>
        /// <returns>The value of <c>errors.ToArray()</c>.</returns>
        public string[] ValidateAABBNodes()
        {
            EnsureWalkmeshLoaded();

            List<string> errors =
                new List<string>();

            for (int i = 0; i < AABBNodeCount; i++)
            {
                float[] minimum =
                    GetAABBNodeMinimum(i);

                float[] maximum =
                    GetAABBNodeMaximum(i);

                bool invalidBounds = false;

                for (int axis = 0; axis < 3; axis++)
                {
                    if (!IsFinite(minimum[axis]) ||
                        !IsFinite(maximum[axis]) ||
                        minimum[axis] > maximum[axis])
                    {
                        invalidBounds = true;

                        break;
                    }
                }

                if (invalidBounds)
                {
                    errors.Add(
                        String.Format(
                            CultureInfo.InvariantCulture,
                            "AABB node {0} contains " +
                            "invalid bounds.",
                            i));
                }

                int faceNumber =
                    GetAABBNodeFaceNumber(i);

                if (faceNumber >= FaceCount)
                {
                    errors.Add(
                        String.Format(
                            CultureInfo.InvariantCulture,
                            "AABB node {0} references " +
                            "invalid face {1}.",
                            i,
                            faceNumber));
                }
            }

            return errors.ToArray();
        }

        /// <summary>Validates unknown header values.</summary>
        /// <returns>The value of <c>errors.ToArray()</c>.</returns>
        public string[] ValidateUnknownHeaderValues()
        {
            EnsureWalkmeshLoaded();

            List<string> errors =
                new List<string>();

            if (!HasUnknownHeaderValues)
            {
                errors.Add(
                    "The walkmesh does not contain " +
                    "the expected 13 header values.");
            }

            for (int i = 0; i < UnknownValueCount; i++)
            {
                if (!IsFinite(
                    _walk.unk_singles[i]))
                {
                    errors.Add(
                        String.Format(
                            CultureInfo.InvariantCulture,
                            "Unknown header value {0} " +
                            "is not finite.",
                            i));
                }
            }

            return errors.ToArray();
        }

        /// <summary>Validates walkmesh.</summary>
        /// <returns>The value of <c>errors.ToArray()</c>.</returns>
        public string[] ValidateWalkmesh()
        {
            List<string> errors =
                new List<string>();

            errors.AddRange(
                ValidateGeometry());

            if (HasWalkmesh)
            {
                errors.AddRange(
                    ValidateAABBNodes());

                errors.AddRange(
                    ValidateUnknownHeaderValues());
            }

            return errors.ToArray();
        }

        /// <summary>Evaluates the IsWalkmeshValid predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <returns>The value of <c>ValidateWalkmesh().Length == 0</c>.</returns>
        public bool IsWalkmeshValid()
        {
            return ValidateWalkmesh().Length == 0;
        }

        /// <summary>Checks valid geometry.</summary>
        /// <exception cref="InvalidDataException">An explicit validation or operation check in this member fails.</exception>
        private void EnsureValidGeometry()
        {
            string[] errors =
                ValidateGeometry();

            if (errors.Length > 0)
            {
                throw new InvalidDataException(
                    String.Join(
                        Environment.NewLine,
                        errors));
            }
        }

        #endregion

        #region Walkmesh Information

        /// <summary>Gets information.</summary>
        /// <returns>The value of <c>builder.ToString()</c>.</returns>
        public string GetInformation()
        {
            EnsureWalkmeshLoaded();

            StringBuilder builder =
                new StringBuilder();

            using (StringWriter writer =
                new StringWriter(
                    builder,
                    CultureInfo.InvariantCulture))
            {
                WriteInformation(writer);
            }

            return builder.ToString();
        }

        /// <summary>Writes information.</summary>
        /// <param name="writer">The writer value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: writer.</exception>
        public void WriteInformation(TextWriter writer)
        {
            EnsureWalkmeshLoaded();

            if (writer == null)
            {
                throw new ArgumentNullException(
                    "writer");
            }

            WriteVertexInformation(writer);

            writer.WriteLine();

            WriteFaceInformation(writer);

            writer.WriteLine();

            WriteWalkTypeInformation(writer);

            if (HasAABBNodes)
            {
                writer.WriteLine();

                WriteAABBInformation(writer);
            }
        }

        /// <summary>Writes vertex information.</summary>
        /// <param name="writer">The writer value.</param>
        public void WriteVertexInformation(
            TextWriter writer)
        {
            EnsureWalkmeshLoaded();

            ValidateWriter(writer);

            writer.WriteLine(
                "Verts: {0}",
                VertexCount);

            for (int i = 0; i < VertexCount; i++)
            {
                writer.WriteLine(
                    "{0,10:F4}{1,10:F4}{2,10:F4}",
                    _walk.verts[i].x,
                    _walk.verts[i].y,
                    _walk.verts[i].z);
            }
        }

        /// <summary>Writes face information.</summary>
        /// <param name="writer">The writer value.</param>
        public void WriteFaceInformation(
            TextWriter writer)
        {
            EnsureWalkmeshLoaded();

            ValidateWriter(writer);

            writer.WriteLine(
                "Faces: {0}",
                FaceCount);

            for (int i = 0; i < FaceCount; i++)
            {
                writer.WriteLine(
                    "{0,4:D}{1,4:D}{2,4:D}",
                    _walk.faces[i].v1,
                    _walk.faces[i].v2,
                    _walk.faces[i].v3);
            }
        }

        /// <summary>Writes walk type information.</summary>
        /// <param name="writer">The writer value.</param>
        public void WriteWalkTypeInformation(
            TextWriter writer)
        {
            EnsureWalkmeshLoaded();

            ValidateWriter(writer);

            writer.WriteLine(
                "Walk Types: {0}",
                WalkMaterialCount);

            for (int i = 0; i < WalkMaterialCount; i++)
            {
                int walkType =
                    _walk.WalkTypes[i];

                writer.WriteLine(
                    "{0} ({1})",
                    walkType,
                    WalkTypeString(walkType));
            }
        }

        /// <summary>Writes aabb information.</summary>
        /// <param name="writer">The writer value.</param>
        public void WriteAABBInformation(
            TextWriter writer)
        {
            EnsureWalkmeshLoaded();

            ValidateWriter(writer);

            writer.WriteLine(
                "AABB Nodes: {0}",
                AABBNodeCount);

            for (int i = 0; i < AABBNodeCount; i++)
            {
                writer.WriteLine(
                    "{0,10:F4}{1,10:F4}{2,10:F4}" +
                    "{3,10:F4}{4,10:F4}{5,10:F4}" +
                    "{6,3:D}",
                    _walk.AABB_Nodes[i].BBox_Min.x,
                    _walk.AABB_Nodes[i].BBox_Min.y,
                    _walk.AABB_Nodes[i].BBox_Min.z,
                    _walk.AABB_Nodes[i].BBox_Max.x,
                    _walk.AABB_Nodes[i].BBox_Max.y,
                    _walk.AABB_Nodes[i].BBox_Max.z,
                    _walk.AABB_Nodes[i]
                        .LeafFacePartNumber);
            }
        }

        /// <summary>Gets vertex information.</summary>
        /// <returns>The value of <c>writer.ToString()</c>.</returns>
        public string GetVertexInformation()
        {
            using (StringWriter writer =
                new StringWriter(
                    CultureInfo.InvariantCulture))
            {
                WriteVertexInformation(writer);

                return writer.ToString();
            }
        }

        /// <summary>Gets face information.</summary>
        /// <returns>The value of <c>writer.ToString()</c>.</returns>
        public string GetFaceInformation()
        {
            using (StringWriter writer =
                new StringWriter(
                    CultureInfo.InvariantCulture))
            {
                WriteFaceInformation(writer);

                return writer.ToString();
            }
        }

        /// <summary>Gets walk type information.</summary>
        /// <returns>The value of <c>writer.ToString()</c>.</returns>
        public string GetWalkTypeInformation()
        {
            using (StringWriter writer =
                new StringWriter(
                    CultureInfo.InvariantCulture))
            {
                WriteWalkTypeInformation(writer);

                return writer.ToString();
            }
        }

        /// <summary>Gets aabb information.</summary>
        /// <returns>The value of <c>writer.ToString()</c>.</returns>
        public string GetAABBInformation()
        {
            using (StringWriter writer =
                new StringWriter(
                    CultureInfo.InvariantCulture))
            {
                WriteAABBInformation(writer);

                return writer.ToString();
            }
        }

        /// <summary>Gets unknown header information.</summary>
        /// <returns>The value of <c>builder.ToString()</c>.</returns>
        public string GetUnknownHeaderInformation()
        {
            EnsureWalkmeshLoaded();

            StringBuilder builder =
                new StringBuilder();

            builder.AppendFormat(
                CultureInfo.InvariantCulture,
                "Unknown Header Values: {0}",
                UnknownValueCount);

            builder.AppendLine();

            for (int i = 0; i < UnknownValueCount; i++)
            {
                builder.AppendFormat(
                    CultureInfo.InvariantCulture,
                    "[{0:D2}] {1:R}",
                    i,
                    _walk.unk_singles[i]);

                builder.AppendLine();
            }

            return builder.ToString();
        }

        #endregion

        #region Walkmesh Statistics

        /// <summary>Gets statistics.</summary>
        /// <returns>The value of <c>builder.ToString()</c>.</returns>
        public string GetStatistics()
        {
            EnsureWalkmeshLoaded();

            StringBuilder builder =
                new StringBuilder();

            builder.AppendLine(
                "Walkmesh Statistics");

            builder.AppendLine(
                "-------------------");

            builder.AppendFormat(
                CultureInfo.InvariantCulture,
                "Vertices: {0:N0}",
                VertexCount);

            builder.AppendLine();

            builder.AppendFormat(
                CultureInfo.InvariantCulture,
                "Faces: {0:N0}",
                FaceCount);

            builder.AppendLine();

            builder.AppendFormat(
                CultureInfo.InvariantCulture,
                "Walk Materials: {0:N0}",
                WalkMaterialCount);

            builder.AppendLine();

            builder.AppendFormat(
                CultureInfo.InvariantCulture,
                "AABB Nodes: {0:N0}",
                AABBNodeCount);

            builder.AppendLine();

            builder.AppendFormat(
                CultureInfo.InvariantCulture,
                "AABB Leaf Nodes: {0:N0}",
                GetAABBLeafNodeCount());

            builder.AppendLine();

            builder.AppendFormat(
                CultureInfo.InvariantCulture,
                "AABB Internal Nodes: {0:N0}",
                GetAABBInternalNodeCount());

            builder.AppendLine();

            builder.AppendFormat(
                CultureInfo.InvariantCulture,
                "Unknown Header Values: {0:N0}",
                UnknownValueCount);

            builder.AppendLine();

            if (VertexCount > 0 &&
                IsGeometryValid())
            {
                double[] dimensions =
                    GetWalkmeshDimensions();

                builder.AppendFormat(
                    CultureInfo.InvariantCulture,
                    "Dimensions: {0:F4}, {1:F4}, {2:F4}",
                    dimensions[0],
                    dimensions[1],
                    dimensions[2]);

                builder.AppendLine();

                builder.AppendFormat(
                    CultureInfo.InvariantCulture,
                    "Surface Area: {0:F4}",
                    GetTotalSurfaceArea());

                builder.AppendLine();

                builder.AppendFormat(
                    CultureInfo.InvariantCulture,
                    "Bounding Volume: {0:F4}",
                    GetWalkmeshBoundingVolume());

                builder.AppendLine();
            }

            return builder.ToString();
        }

        /// <summary>Gets walk type statistics.</summary>
        /// <returns>The value of <c>builder.ToString()</c>.</returns>
        public string GetWalkTypeStatistics()
        {
            EnsureWalkmeshLoaded();

            Dictionary<int, int> usage =
                GetWalkTypeUsage();

            List<int> keys =
                new List<int>(usage.Keys);

            keys.Sort();

            StringBuilder builder =
                new StringBuilder();

            builder.AppendLine(
                "Walk Type Statistics");

            builder.AppendLine(
                "--------------------");

            foreach (int walkType in keys)
            {
                int count =
                    usage[walkType];

                double percentage =
                    FaceCount == 0
                        ? 0.0
                        : (double)count /
                            FaceCount * 100.0;

                builder.AppendFormat(
                    CultureInfo.InvariantCulture,
                    "{0:D2} {1,-16} {2,8:N0} " +
                    "({3:F2}%)",
                    walkType,
                    WalkTypeString(walkType),
                    count,
                    percentage);

                builder.AppendLine();
            }

            return builder.ToString();
        }

        /// <summary>Gets validation information.</summary>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public string GetValidationInformation()
        {
            string[] errors =
                ValidateWalkmesh();

            if (errors.Length == 0)
            {
                return "No validation errors detected.";
            }

            StringBuilder builder =
                new StringBuilder();

            builder.AppendFormat(
                CultureInfo.InvariantCulture,
                "Validation Errors: {0}",
                errors.Length);

            builder.AppendLine();
            builder.AppendLine();

            for (int i = 0; i < errors.Length; i++)
            {
                builder.AppendFormat(
                    CultureInfo.InvariantCulture,
                    "{0}. {1}",
                    i + 1,
                    errors[i]);

                builder.AppendLine();
            }

            return builder.ToString();
        }

        #endregion

        #region Information Export

        /// <summary>Exports information.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        public void ExportInformation(string filePath)
        {
            EnsureWalkmeshLoaded();

            string fullPath =
                ValidateOutputPath(filePath);

            EnsureSeparateExportPath(fullPath);

            using (StreamWriter writer =
                new StreamWriter(
                    fullPath,
                    false,
                    new UTF8Encoding(false)))
            {
                writer.WriteLine(
                    "Odyssey Walkmesh Information");

                writer.WriteLine(
                    "============================");

                writer.WriteLine(
                    "Source: {0}",
                    FilePath);

                writer.WriteLine(
                    "Type: {0}",
                    WalkmeshType);

                if (HasCompatibilityWarning)
                {
                    writer.WriteLine(
                        CompatibilityWarning);
                }

                writer.WriteLine();

                writer.WriteLine(
                    GetStatistics());

                writer.WriteLine(
                    GetWalkTypeStatistics());

                writer.WriteLine(
                    GetUnknownHeaderInformation());

                writer.WriteLine(
                    GetValidationInformation());

                writer.WriteLine();

                WriteInformation(writer);
            }
        }

        /// <summary>Exports statistics.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        public void ExportStatistics(string filePath)
        {
            EnsureWalkmeshLoaded();

            string fullPath =
                ValidateOutputPath(filePath);

            EnsureSeparateExportPath(fullPath);

            using (StreamWriter writer =
                new StreamWriter(
                    fullPath,
                    false,
                    new UTF8Encoding(false)))
            {
                writer.WriteLine(
                    GetStatistics());

                writer.WriteLine(
                    GetWalkTypeStatistics());
            }
        }

        /// <summary>Exports validation report.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        public void ExportValidationReport(
            string filePath)
        {
            EnsureWalkmeshLoaded();

            string fullPath =
                ValidateOutputPath(filePath);

            EnsureSeparateExportPath(fullPath);

            File.WriteAllText(
                fullPath,
                GetValidationInformation(),
                new UTF8Encoding(false));
        }

        #endregion

        #region Default File Information

        /// <summary>Gets default import location.</summary>
        /// <param name="defaultImportLocation">The default import location value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public string GetDefaultImportLocation(
            string defaultImportLocation)
        {
            if (HasFilePath)
            {
                string directory =
                    FileDirectory;

                if (!String.IsNullOrEmpty(directory))
                {
                    return directory;
                }
            }

            return defaultImportLocation ??
                String.Empty;
        }

        /// <summary>Gets default save info.</summary>
        /// <param name="defaultSaveLocation">The default save location value.</param>
        /// <param name="saveDirectory">Receives save directory when the operation returns; inspect the result before using this value.</param>
        /// <param name="saveFileName">Receives save file name when the operation returns; inspect the result before using this value.</param>
        public void GetDefaultSaveInfo(
            string defaultSaveLocation,
            out string saveDirectory,
            out string saveFileName)
        {
            if (HasFilePath)
            {
                saveDirectory =
                    FileDirectory;

                if (String.IsNullOrEmpty(
                    saveDirectory))
                {
                    saveDirectory =
                        defaultSaveLocation ??
                        String.Empty;
                }

                saveFileName =
                    FileName;
            }
            else
            {
                saveDirectory =
                    defaultSaveLocation ??
                    String.Empty;

                saveFileName =
                    "walkmesh.pwk";
            }
        }

        /// <summary>Normalizes parent name.</summary>
        /// <param name="parentName">The parent name value.</param>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: parentName.</exception>
        public static string NormalizeParentName(
            string parentName)
        {
            if (String.IsNullOrWhiteSpace(parentName))
            {
                return DefaultParentName;
            }

            string normalized =
                parentName.Trim();

            for (int i = 0; i < normalized.Length; i++)
            {
                if (Char.IsWhiteSpace(normalized[i]) ||
                    Char.IsControl(normalized[i]) ||
                    normalized[i] == '"' ||
                    normalized[i] == '#')
                {
                    throw new ArgumentException(
                        "The parent name contains an " +
                        "invalid ASCII walkmesh token.",
                        "parentName");
                }
            }

            return normalized;
        }

        #endregion

        #region Modified State Management

        /// <summary>Performs the mark modified operation.</summary>
        public void MarkModified()
        {
            EnsureWalkmeshLoaded();

            NotifyWalkmeshChanged();
        }

        /// <summary>Performs the mark unmodified operation.</summary>
        public void MarkUnmodified()
        {
            SetModifiedState(false);
        }

        /// <summary>Sets modified state.</summary>
        /// <param name="modified">The modified value.</param>
        private void SetModifiedState(bool modified)
        {
            if (_isModified == modified)
            {
                return;
            }

            _isModified = modified;

            RaiseEvent(
                ModifiedStateChanged);
        }

        /// <summary>Performs the notify walkmesh changed operation.</summary>
        private void NotifyWalkmeshChanged()
        {
            SetModifiedState(true);

            RaiseEvent(
                WalkmeshChanged);
        }

        #endregion

        #region Status Information

        /// <summary>Gets status.</summary>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public string GetStatus()
        {
            if (!HasWalkmesh)
            {
                return "No walkmesh loaded.";
            }

            return String.Format(
                CultureInfo.InvariantCulture,
                "{0} | Vertices: {1:N0} | " +
                "Faces: {2:N0} | AABB Nodes: {3:N0} | {4}",
                String.IsNullOrEmpty(FileName)
                    ? "Untitled"
                    : FileName,
                VertexCount,
                FaceCount,
                AABBNodeCount,
                IsModified
                    ? "Modified"
                    : "Unmodified");
        }

        /// <summary>Gets status.</summary>
        /// <param name="message">The message value.</param>
        /// <returns>The value of <c>status</c>.</returns>
        public string GetStatus(string message)
        {
            string status =
                GetStatus();

            if (!String.IsNullOrWhiteSpace(message))
            {
                status += " | " + message;
            }

            return status;
        }

        #endregion

        #region Validation Helpers

        /// <summary>Checks walkmesh loaded.</summary>
        /// <exception cref="InvalidOperationException">An explicit check fails: No walkmesh is loaded..</exception>
        private void EnsureWalkmeshLoaded()
        {
            if (_walk == null)
            {
                throw new InvalidOperationException(
                    "No walkmesh is loaded.");
            }
        }

        /// <summary>Checks geometry available.</summary>
        /// <exception cref="InvalidOperationException">An explicit check fails: The walkmesh contains no vertices..</exception>
        private void EnsureGeometryAvailable()
        {
            EnsureWalkmeshLoaded();

            if (VertexCount == 0)
            {
                throw new InvalidOperationException(
                    "The walkmesh contains no vertices.");
            }
        }

        /// <summary>Checks walk type table valid.</summary>
        /// <exception cref="InvalidDataException">An explicit validation or operation check in this member fails.</exception>
        private void EnsureWalkTypeTableValid()
        {
            EnsureWalkmeshLoaded();

            if (_walk.WalkTypes == null ||
                WalkMaterialCount != FaceCount)
            {
                throw new InvalidDataException(
                    "The walk type table does not " +
                    "match the face table.");
            }
        }

        /// <summary>Validates vertex index.</summary>
        /// <param name="index">The index value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: index.</exception>
        private void ValidateVertexIndex(int index)
        {
            EnsureWalkmeshLoaded();

            if (!IsValidVertexIndex(index))
            {
                throw new ArgumentOutOfRangeException(
                    "index");
            }
        }

        /// <summary>Validates face index.</summary>
        /// <param name="index">The index value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: index.</exception>
        private void ValidateFaceIndex(int index)
        {
            EnsureWalkmeshLoaded();

            if (!IsValidFaceIndex(index))
            {
                throw new ArgumentOutOfRangeException(
                    "index");
            }
        }

        /// <summary>Validates walk type index.</summary>
        /// <param name="index">The index value.</param>
        /// <exception cref="InvalidDataException">An explicit validation or operation check in this member fails.</exception>
        private void ValidateWalkTypeIndex(int index)
        {
            ValidateFaceIndex(index);

            if (index >= WalkMaterialCount)
            {
                throw new InvalidDataException(
                    "The face does not have an " +
                    "associated walk type.");
            }
        }

        /// <summary>Validates walk type.</summary>
        /// <param name="walkType">The walk type value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: walkType.</exception>
        private static void ValidateWalkType(
            int walkType)
        {
            if (!IsValidWalkType(walkType))
            {
                throw new ArgumentOutOfRangeException(
                    "walkType");
            }
        }

        /// <summary>Validates unknown value index.</summary>
        /// <param name="index">The index value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: index.</exception>
        private void ValidateUnknownValueIndex(
            int index)
        {
            EnsureWalkmeshLoaded();

            if (!IsValidUnknownValueIndex(index))
            {
                throw new ArgumentOutOfRangeException(
                    "index");
            }
        }

        /// <summary>Validates aabb node index.</summary>
        /// <param name="index">The index value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: index.</exception>
        private void ValidateAABBNodeIndex(int index)
        {
            EnsureWalkmeshLoaded();

            if (!IsValidAABBNodeIndex(index))
            {
                throw new ArgumentOutOfRangeException(
                    "index");
            }
        }

        /// <summary>Evaluates the IsFinite predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="value">The value value.</param>
        /// <returns>The value of <c>!Single.IsNaN(value) &amp;&amp; !Single.IsInfinity(value)</c>.</returns>
        private static bool IsFinite(float value)
        {
            return !Single.IsNaN(value) &&
                !Single.IsInfinity(value);
        }

        /// <summary>Validates finite value.</summary>
        /// <param name="value">The value value.</param>
        /// <param name="parameterName">The parameter name value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: The value must be finite..</exception>
        private static void ValidateFiniteValue(
            float value,
            string parameterName)
        {
            if (!IsFinite(value))
            {
                throw new ArgumentOutOfRangeException(
                    parameterName,
                    "The value must be finite.");
            }
        }

        /// <summary>Validates input file.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <exception cref="ArgumentException">An explicit check fails: A valid input path is required..</exception>
        /// <exception cref="FileNotFoundException">An explicit check fails: The walkmesh file could not be found..</exception>
        private static void ValidateInputFile(
            string filePath)
        {
            if (String.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException(
                    "A valid input path is required.",
                    "filePath");
            }

            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException(
                    "The walkmesh file could not be found.",
                    filePath);
            }
        }

        /// <summary>Validates output path.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <returns>The value of <c>fullPath</c>.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: A valid output path is required..</exception>
        /// <exception cref="DirectoryNotFoundException">An explicit validation or operation check in this member fails.</exception>
        private static string ValidateOutputPath(
            string filePath)
        {
            if (String.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException(
                    "A valid output path is required.",
                    "filePath");
            }

            string fullPath =
                Path.GetFullPath(filePath);

            string directory =
                Path.GetDirectoryName(fullPath);

            if (!Directory.Exists(directory))
            {
                throw new DirectoryNotFoundException(
                    directory);
            }

            return fullPath;
        }

        /// <summary>Validates writer.</summary>
        /// <param name="writer">The writer value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: writer.</exception>
        private static void ValidateWriter(
            TextWriter writer)
        {
            if (writer == null)
            {
                throw new ArgumentNullException(
                    "writer");
            }
        }

        #endregion

        #region Event Dispatch

        /// <summary>Performs the raise event operation.</summary>
        /// <param name="handler">The handler value.</param>
        private void RaiseEvent(EventHandler handler)
        {
            if (handler != null)
            {
                handler(
                    this,
                    EventArgs.Empty);
            }
        }

        #endregion
    }
}