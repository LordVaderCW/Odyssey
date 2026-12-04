// Odyssey SDK: clsSSFEditor.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
using Odyssey.Classes.Systems.Dialogue;
using Odyssey.Classes.Systems.SoundSystem.SoundSets;

namespace Odyssey.Classes.Systems.Editor.Sounds
{
    /// <summary>Provides ssf editor functionality in the Odyssey.Classes.Systems.Editor.Sounds namespace.</summary>
    public sealed class clsSSFEditor
    {
        #region Constants

        /// <summary>Stores the reference count.</summary>
        public const int ReferenceCount = 40;
        /// <summary>Stores the legacy reference count.</summary>
        public const int LegacyReferenceCount = 28;
        /// <summary>Stores the empty reference.</summary>
        public const int EmptyReference = -1;

        /// <summary>Stores the kotor version.</summary>
        public const int KotorVersion = 0;
        /// <summary>Stores the kotor2 version.</summary>
        public const int Kotor2Version = 1;
        /// <summary>Stores the undefined game version.</summary>
        public const int UndefinedGameVersion = -1;

        /// <summary>Stores the resource extension.</summary>
        public const string ResourceExtension = ".ssf";

        #endregion

        #region Backing Fields

        /// <summary>Stores the ssf.</summary>
        private clsSSF _ssf;
        /// <summary>Stores the dialog tlk.</summary>
        private clsDialogTlk _dialogTlk;

        /// <summary>Stores the references.</summary>
        private int[] _references;
        /// <summary>Stores the original references.</summary>
        private int[] _originalReferences;

        /// <summary>Stores the kotor version index.</summary>
        private int _kotorVersionIndex = -1;

        /// <summary>Stores the editing file path.</summary>
        private string _editingFilePath = String.Empty;
        /// <summary>Stores the dialog tlk path.</summary>
        private string _dialogTlkPath = String.Empty;
        /// <summary>Stores the editor name.</summary>
        private string _editorName = String.Empty;

        /// <summary>Stores the is direct edit.</summary>
        private bool _isDirectEdit;

        /// <summary>Stores the dialog tlk mode.</summary>
        private SoundSetDialogTlkMode _dialogTlkMode =
            SoundSetDialogTlkMode.Ask;

        /// <summary>Stores the game directory resolver.</summary>
        private Func<int, string> _gameDirectoryResolver;

        /// <summary>Stores the dialog tlk loader.</summary>
        private Func<string, clsDialogTlk> _dialogTlkLoader;

        #endregion

        #region Events

        /// <summary>Notifies subscribers about the sound set loaded.</summary>
        public event EventHandler SoundSetLoaded;
        /// <summary>Notifies subscribers about the sound set changed.</summary>
        public event EventHandler SoundSetChanged;
        /// <summary>Notifies subscribers about the sound set saved.</summary>
        public event EventHandler SoundSetSaved;
        /// <summary>Notifies subscribers about the reference changed.</summary>
        public event EventHandler ReferenceChanged;
        /// <summary>Notifies subscribers about the dialog tlk changed.</summary>
        public event EventHandler DialogTlkChanged;
        /// <summary>Notifies subscribers about the dialog tlk mode changed.</summary>
        public event EventHandler DialogTlkModeChanged;
        /// <summary>Notifies subscribers about the changes applied.</summary>
        public event EventHandler ChangesApplied;
        /// <summary>Notifies subscribers about the changes reset.</summary>
        public event EventHandler ChangesReset;

        #endregion

        #region Constructors

        /// <summary>Initializes a new instance of <c>clsSSFEditor</c>.</summary>
        public clsSSFEditor()
            : this(new clsSSF(), -1)
        {
        }

        /// <summary>Initializes a new instance of <c>clsSSFEditor</c>.</summary>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        public clsSSFEditor(int kotorVersionIndex)
            : this(new clsSSF(kotorVersionIndex),
                   kotorVersionIndex)
        {
        }

        /// <summary>Initializes a new instance of <c>clsSSFEditor</c>.</summary>
        /// <param name="ssf">The ssf value.</param>
        public clsSSFEditor(clsSSF ssf)
            : this(ssf, -1)
        {
        }

        /// <summary>Initializes a new instance of <c>clsSSFEditor</c>.</summary>
        /// <param name="ssf">The ssf value.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        public clsSSFEditor(
            clsSSF ssf,
            int kotorVersionIndex)
        {
            ValidateGameVersion(kotorVersionIndex);

            _kotorVersionIndex = kotorVersionIndex;

            LoadSoundSet(ssf);
        }

        /// <summary>Initializes a new instance of <c>clsSSFEditor</c>.</summary>
        /// <param name="ssf">The ssf value.</param>
        /// <param name="dialogTlk">The dialog tlk value.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        public clsSSFEditor(
            clsSSF ssf,
            clsDialogTlk dialogTlk,
            int kotorVersionIndex)
            : this(ssf, kotorVersionIndex)
        {
            AttachDialogTlk(dialogTlk);
        }

        /// <summary>Initializes a new instance of <c>clsSSFEditor</c>.</summary>
        /// <param name="stream">The stream used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        public clsSSFEditor(
            FileStream stream,
            int kotorVersionIndex)
            : this(
                new clsSSF(stream, kotorVersionIndex),
                kotorVersionIndex)
        {
        }

        /// <summary>Initializes a new instance of <c>clsSSFEditor</c>.</summary>
        /// <param name="data">The data bytes.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        public clsSSFEditor(
            byte[] data,
            int kotorVersionIndex)
            : this(
                new clsSSF(data, kotorVersionIndex),
                kotorVersionIndex)
        {
        }

        /// <summary>Initializes a new instance of <c>clsSSFEditor</c>.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        public clsSSFEditor(
            string filePath,
            int kotorVersionIndex)
            : this(
                new clsSSF(filePath, kotorVersionIndex),
                kotorVersionIndex)
        {
            SetEditingFilePath(filePath);

            _isDirectEdit = true;
        }

        /// <summary>Initializes a new instance of <c>clsSSFEditor</c>.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <param name="dialogTlk">The dialog tlk value.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        public clsSSFEditor(
            string filePath,
            clsDialogTlk dialogTlk,
            int kotorVersionIndex)
            : this(
                new clsSSF(filePath, dialogTlk),
                dialogTlk,
                kotorVersionIndex)
        {
            SetEditingFilePath(filePath);

            _isDirectEdit = true;
        }

        #endregion

        #region Resource Properties

        /// <summary>Gets the ssf.</summary>
        public clsSSF SSF
        {
            get { return _ssf; }
        }

        /// <summary>Gets whether this object has sound set.</summary>
        public bool HasSoundSet
        {
            get { return _ssf != null; }
        }

        /// <summary>Gets the count.</summary>
        public int Count
        {
            get { return ReferenceCount; }
        }

        /// <summary>Gets the assigned reference count.</summary>
        public int AssignedReferenceCount
        {
            get
            {
                int count = 0;

                foreach (int reference in _references)
                {
                    if (reference >= 0)
                    {
                        count++;
                    }
                }

                return count;
            }
        }

        /// <summary>Gets the empty reference count.</summary>
        public int EmptyReferenceCount
        {
            get
            {
                int count = 0;

                foreach (int reference in _references)
                {
                    if (reference == EmptyReference)
                    {
                        count++;
                    }
                }

                return count;
            }
        }

        /// <summary>Gets the invalid reference count.</summary>
        public int InvalidReferenceCount
        {
            get
            {
                int count = 0;

                foreach (int reference in _references)
                {
                    if (reference < EmptyReference)
                    {
                        count++;
                    }
                }

                return count;
            }
        }

        /// <summary>Gets whether the empty condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsEmpty
        {
            get
            {
                return EmptyReferenceCount ==
                    ReferenceCount;
            }
        }

        /// <summary>Gets whether this object has assigned references.</summary>
        public bool HasAssignedReferences
        {
            get { return AssignedReferenceCount > 0; }
        }

        /// <summary>Accesses the item at the supplied index.</summary>
        /// <param name="index">The index value.</param>
        public int this[int index]
        {
            get { return GetReference(index); }
            set { SetReference(index, value); }
        }

        #endregion

        #region Game Properties

        /// <summary>Gets the kotor version index.</summary>
        public int KotorVersionIndex
        {
            get { return _kotorVersionIndex; }
        }

        /// <summary>Gets whether the kotor1 condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsKotor1
        {
            get { return _kotorVersionIndex == 0; }
        }

        /// <summary>Gets whether the kotor2 condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsKotor2
        {
            get { return _kotorVersionIndex == 1; }
        }

        /// <summary>Gets whether this object has game version.</summary>
        public bool HasGameVersion
        {
            get { return IsKotor1 || IsKotor2; }
        }

        /// <summary>Gets the game name.</summary>
        public string GameName
        {
            get
            {
                if (IsKotor1)
                {
                    return "KotOR I";
                }

                if (IsKotor2)
                {
                    return "KotOR II";
                }

                return "Unspecified";
            }
        }

        #endregion

        #region Dialog TLK Properties

        /// <summary>Gets the dialog tlk.</summary>
        public clsDialogTlk DialogTlk
        {
            get { return _dialogTlk; }
        }

        /// <summary>Gets whether this object has dialog tlk.</summary>
        public bool HasDialogTlk
        {
            get { return _dialogTlk != null; }
        }

        /// <summary>Gets the dialog tlk path.</summary>
        public string DialogTlkPath
        {
            get { return _dialogTlkPath; }
        }

        /// <summary>Gets or sets the dialog tlk mode.</summary>
        public SoundSetDialogTlkMode DialogTlkMode
        {
            get { return _dialogTlkMode; }
            set
            {
                if (!Enum.IsDefined(
                    typeof(SoundSetDialogTlkMode),
                    value))
                {
                    throw new ArgumentOutOfRangeException(
                        "value");
                }

                if (_dialogTlkMode == value)
                {
                    return;
                }

                _dialogTlkMode = value;

                RaiseEvent(DialogTlkModeChanged);
            }
        }

        /// <summary>Gets whether this object has game directory resolver.</summary>
        public bool HasGameDirectoryResolver
        {
            get
            {
                return _gameDirectoryResolver != null;
            }
        }

        /// <summary>Gets whether this object has dialog tlk loader.</summary>
        public bool HasDialogTlkLoader
        {
            get { return _dialogTlkLoader != null; }
        }

        /// <summary>Gets the uses external dialog tlk.</summary>
        public bool UsesExternalDialogTlk
        {
            get
            {
                return HasDialogTlk &&
                    _dialogTlkMode ==
                    SoundSetDialogTlkMode.External;
            }
        }

        #endregion

        #region Editing Properties

        /// <summary>Gets or sets the editing file path.</summary>
        public string EditingFilePath
        {
            get { return _editingFilePath; }
            set { SetEditingFilePath(value); }
        }

        /// <summary>Gets the editing file name.</summary>
        public string EditingFileName
        {
            get
            {
                return HasEditingPath
                    ? Path.GetFileName(_editingFilePath)
                    : String.Empty;
            }
        }

        /// <summary>Gets the editing directory.</summary>
        public string EditingDirectory
        {
            get
            {
                return HasEditingPath
                    ? Path.GetDirectoryName(
                        _editingFilePath)
                    : String.Empty;
            }
        }

        /// <summary>Gets whether this object has editing path.</summary>
        public bool HasEditingPath
        {
            get
            {
                return !String.IsNullOrEmpty(
                    _editingFilePath);
            }
        }

        /// <summary>Gets the editing file exists.</summary>
        public bool EditingFileExists
        {
            get
            {
                return HasEditingPath &&
                    File.Exists(_editingFilePath);
            }
        }

        /// <summary>Gets or sets the is direct edit.</summary>
        public bool IsDirectEdit
        {
            get { return _isDirectEdit; }
            set { _isDirectEdit = value; }
        }

        /// <summary>Gets or sets the editor name.</summary>
        public string EditorName
        {
            get { return _editorName; }
            set { _editorName = value ?? String.Empty; }
        }

        /// <summary>Gets whether this object has changes.</summary>
        public bool HasChanges
        {
            get
            {
                for (int i = 0; i < ReferenceCount; i++)
                {
                    if (_references[i] !=
                        _originalReferences[i])
                    {
                        return true;
                    }
                }

                return false;
            }
        }

        /// <summary>Gets whether the dirty condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsDirty
        {
            get { return HasChanges; }
        }

        /// <summary>Gets whether the valid condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsValid
        {
            get
            {
                return GetValidationErrors().Length == 0;
            }
        }

        /// <summary>Gets the can save.</summary>
        public bool CanSave
        {
            get
            {
                return HasSoundSet &&
                    HasEditingPath &&
                    IsValid;
            }
        }

        /// <summary>Gets the can save as.</summary>
        public bool CanSaveAs
        {
            get { return HasSoundSet && IsValid; }
        }

        #endregion

        #region Event Helpers

        /// <summary>Performs the raise event operation.</summary>
        /// <param name="handler">The handler value.</param>
        private void RaiseEvent(EventHandler handler)
        {
            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }

        /// <summary>Performs the notify reference changed operation.</summary>
        private void NotifyReferenceChanged()
        {
            RaiseEvent(ReferenceChanged);
            RaiseEvent(SoundSetChanged);
        }

        #endregion

        #region Validation Helpers

        /// <summary>Validates game version.</summary>
        /// <param name="index">The index value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: index.</exception>
        private static void ValidateGameVersion(int index)
        {
            if (index < -1 || index > 1)
            {
                throw new ArgumentOutOfRangeException(
                    "index");
            }
        }

        /// <summary>Evaluates the IsValidIndex predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>index &gt;= 0 &amp;&amp; index &lt; ReferenceCount</c>.</returns>
        public static bool IsValidIndex(int index)
        {
            return index >= 0 &&
                index < ReferenceCount;
        }

        /// <summary>Evaluates the IsValidReference predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="reference">The reference value.</param>
        /// <returns>The value of <c>reference &gt;= EmptyReference</c>.</returns>
        public static bool IsValidReference(int reference)
        {
            return reference >= EmptyReference;
        }

        /// <summary>Validates index.</summary>
        /// <param name="index">The index value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: index.</exception>
        private static void ValidateIndex(int index)
        {
            if (!IsValidIndex(index))
            {
                throw new ArgumentOutOfRangeException(
                    "index");
            }
        }

        /// <summary>Validates reference.</summary>
        /// <param name="reference">The reference value.</param>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: reference.</exception>
        private static void ValidateReference(int reference)
        {
            if (!IsValidReference(reference))
            {
                throw new ArgumentOutOfRangeException(
                    "reference");
            }
        }

        #endregion

        #region Sound Set Loading

        /// <summary>Loads sound set.</summary>
        /// <param name="ssf">The ssf value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: ssf.</exception>
        public void LoadSoundSet(clsSSF ssf)
        {
            if (ssf == null)
            {
                throw new ArgumentNullException("ssf");
            }

            int[] references = new int[ReferenceCount];

            for (int i = 0; i < ReferenceCount; i++)
            {
                references[i] = ssf.GetReference(i);
            }

            _ssf = ssf;

            _references = references;

            _dialogTlk = ssf.DialogTlk;

            _dialogTlkPath = String.Empty;
            _editingFilePath = String.Empty;
            _editorName = String.Empty;

            _isDirectEdit = false;

            CaptureOriginalReferences();

            RaiseEvent(SoundSetLoaded);
            RaiseEvent(SoundSetChanged);
        }

        /// <summary>Loads sound set.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        public void LoadSoundSet(
            string filePath,
            int kotorVersionIndex)
        {
            ValidateGameVersion(kotorVersionIndex);

            string fullPath = Path.GetFullPath(filePath);

            clsSSF resource = new clsSSF(
                fullPath,
                kotorVersionIndex);

            _kotorVersionIndex = kotorVersionIndex;

            LoadSoundSet(resource);

            SetEditingFilePath(fullPath);

            _isDirectEdit = true;
        }

        /// <summary>Loads sound set.</summary>
        /// <param name="data">The data bytes.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        public void LoadSoundSet(
            byte[] data,
            int kotorVersionIndex)
        {
            ValidateGameVersion(kotorVersionIndex);

            clsSSF resource = new clsSSF(
                data,
                kotorVersionIndex);

            _kotorVersionIndex = kotorVersionIndex;

            LoadSoundSet(resource);
        }

        /// <summary>Loads sound set.</summary>
        /// <param name="stream">The stream used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: stream.</exception>
        public void LoadSoundSet(
            FileStream stream,
            int kotorVersionIndex)
        {
            if (stream == null)
            {
                throw new ArgumentNullException("stream");
            }

            ValidateGameVersion(kotorVersionIndex);

            clsSSF resource = new clsSSF(
                stream,
                kotorVersionIndex);

            _kotorVersionIndex = kotorVersionIndex;

            LoadSoundSet(resource);
        }

        /// <summary>Performs the new sound set operation.</summary>
        /// <param name="kotorVersionIndex">The kotor version index value.</param>
        public void NewSoundSet(int kotorVersionIndex)
        {
            ValidateGameVersion(kotorVersionIndex);

            clsSSF resource = new clsSSF(
                kotorVersionIndex);

            for (int i = 0; i < ReferenceCount; i++)
            {
                resource.SetReference(
                    i,
                    EmptyReference);
            }

            _kotorVersionIndex = kotorVersionIndex;

            LoadSoundSet(resource);
        }

        /// <summary>Reloads the current object.</summary>
        /// <exception cref="InvalidOperationException">An explicit check fails: No SSF file path has been assigned..</exception>
        public void Reload()
        {
            if (!HasEditingPath)
            {
                throw new InvalidOperationException(
                    "No SSF file path has been assigned.");
            }

            string filePath = _editingFilePath;

            clsDialogTlk dialogTlk = _dialogTlk;

            string dialogTlkPath = _dialogTlkPath;

            SoundSetDialogTlkMode mode = _dialogTlkMode;

            LoadSoundSet(
                filePath,
                _kotorVersionIndex);

            AttachDialogTlk(dialogTlk);

            _dialogTlkPath = dialogTlkPath;
            _dialogTlkMode = mode;
        }

        #endregion

        #region Dialog TLK Configuration

        /// <summary>Configures game directory resolver.</summary>
        /// <param name="resolver">The resolver callback.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: resolver.</exception>
        public void ConfigureGameDirectoryResolver(
            Func<int, string> resolver)
        {
            if (resolver == null)
            {
                throw new ArgumentNullException(
                    "resolver");
            }

            _gameDirectoryResolver = resolver;
        }

        /// <summary>Configures dialog tlk loader.</summary>
        /// <param name="loader">The loader callback.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: loader.</exception>
        public void ConfigureDialogTlkLoader(
            Func<string, clsDialogTlk> loader)
        {
            if (loader == null)
            {
                throw new ArgumentNullException(
                    "loader");
            }

            _dialogTlkLoader = loader;
        }

        /// <summary>Removes game directory resolver.</summary>
        public void RemoveGameDirectoryResolver()
        {
            _gameDirectoryResolver = null;
        }

        /// <summary>Removes dialog tlk loader.</summary>
        public void RemoveDialogTlkLoader()
        {
            _dialogTlkLoader = null;
        }

        /// <summary>Performs the attach dialog tlk operation.</summary>
        /// <param name="dialogTlk">The dialog tlk value.</param>
        public void AttachDialogTlk(clsDialogTlk dialogTlk)
        {
            _dialogTlk = dialogTlk;

            _dialogTlkPath = String.Empty;

            _ssf.DialogTlk = dialogTlk;

            RaiseEvent(DialogTlkChanged);
        }

        /// <summary>Performs the detach dialog tlk operation.</summary>
        public void DetachDialogTlk()
        {
            AttachDialogTlk(null);
        }

        /// <summary>Gets game dialog tlk path.</summary>
        /// <param name="gameIndex">The SDK game index: 0 for KotOR, 1 for KotOR II.</param>
        /// <returns>The value of <c>Path.Combine( directory, &quot;dialog.tlk&quot;)</c>.</returns>
        /// <exception cref="ArgumentOutOfRangeException">An explicit check fails: gameIndex.</exception>
        /// <exception cref="InvalidOperationException">An explicit check fails: No game directory resolver is configured.; The game directory is unavailable..</exception>
        public string GetGameDialogTlkPath(int gameIndex)
        {
            if (gameIndex < 0 || gameIndex > 1)
            {
                throw new ArgumentOutOfRangeException(
                    "gameIndex");
            }

            if (_gameDirectoryResolver == null)
            {
                throw new InvalidOperationException(
                    "No game directory resolver is configured.");
            }

            string directory =
                _gameDirectoryResolver(gameIndex);

            if (String.IsNullOrWhiteSpace(directory))
            {
                throw new InvalidOperationException(
                    "The game directory is unavailable.");
            }

            return Path.Combine(
                directory,
                "dialog.tlk");
        }

        /// <summary>Creates dialog tlk.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <returns>The value of <c>dialogTlk</c>.</returns>
        /// <exception cref="FileNotFoundException">An explicit check fails: The Dialog.Tlk file was not found..</exception>
        /// <exception cref="InvalidOperationException">An explicit check fails: The Dialog.Tlk loader returned null..</exception>
        private clsDialogTlk CreateDialogTlk(string filePath)
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException(
                    "The Dialog.Tlk file was not found.",
                    filePath);
            }

            clsDialogTlk dialogTlk;

            if (_dialogTlkLoader != null)
            {
                dialogTlk = _dialogTlkLoader(filePath);
            }
            else
            {
                dialogTlk = new clsDialogTlk(
                    filePath,
                    true);
            }

            if (dialogTlk == null)
            {
                throw new InvalidOperationException(
                    "The Dialog.Tlk loader returned null.");
            }

            return dialogTlk;
        }

        /// <summary>Loads dialog tlk.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <param name="gameIndex">The SDK game index: 0 for KotOR, 1 for KotOR II.</param>
        public void LoadDialogTlk(
            string filePath,
            int gameIndex)
        {
            ValidateGameVersion(gameIndex);

            string fullPath = Path.GetFullPath(filePath);

            clsDialogTlk dialogTlk =
                CreateDialogTlk(fullPath);

            _dialogTlk = dialogTlk;

            _ssf.DialogTlk = dialogTlk;

            _dialogTlkPath = fullPath;

            _kotorVersionIndex = gameIndex;

            if (gameIndex == 0)
            {
                _dialogTlkMode =
                    SoundSetDialogTlkMode.Kotor1;
            }
            else if (gameIndex == 1)
            {
                _dialogTlkMode =
                    SoundSetDialogTlkMode.Kotor2;
            }
            else
            {
                _dialogTlkMode =
                    SoundSetDialogTlkMode.External;
            }

            RaiseEvent(DialogTlkModeChanged);
            RaiseEvent(DialogTlkChanged);
        }

        /// <summary>Loads game dialog tlk.</summary>
        /// <param name="gameIndex">The SDK game index: 0 for KotOR, 1 for KotOR II.</param>
        public void LoadGameDialogTlk(int gameIndex)
        {
            LoadDialogTlk(
                GetGameDialogTlkPath(gameIndex),
                gameIndex);
        }

        /// <summary>Performs the use kotor1 dialog tlk operation.</summary>
        public void UseKotor1DialogTlk()
        {
            LoadGameDialogTlk(0);
        }

        /// <summary>Performs the use kotor2 dialog tlk operation.</summary>
        public void UseKotor2DialogTlk()
        {
            LoadGameDialogTlk(1);
        }

        /// <summary>Performs the use external dialog tlk operation.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        public void UseExternalDialogTlk(string filePath)
        {
            LoadDialogTlk(filePath, -1);
        }

        /// <summary>Performs the use ask dialog tlk operation.</summary>
        public void UseAskDialogTlk()
        {
            DialogTlkMode =
                SoundSetDialogTlkMode.Ask;
        }

        /// <summary>Loads configured dialog tlk.</summary>
        /// <exception cref="InvalidOperationException">An explicit check fails: An external TLK path is required.; The caller must select a Dialog.Tlk.; Unsupported Dialog.Tlk mode..</exception>
        public void LoadConfiguredDialogTlk()
        {
            switch (_dialogTlkMode)
            {
                case SoundSetDialogTlkMode.Kotor1:

                    UseKotor1DialogTlk();
                    break;

                case SoundSetDialogTlkMode.Kotor2:

                    UseKotor2DialogTlk();
                    break;

                case SoundSetDialogTlkMode.External:

                    if (String.IsNullOrEmpty(
                        _dialogTlkPath))
                    {
                        throw new InvalidOperationException(
                            "An external TLK path is required.");
                    }

                    UseExternalDialogTlk(_dialogTlkPath);
                    break;

                case SoundSetDialogTlkMode.Ask:

                    throw new InvalidOperationException(
                        "The caller must select a Dialog.Tlk.");

                default:

                    throw new InvalidOperationException(
                        "Unsupported Dialog.Tlk mode.");
            }
        }

        /// <summary>Gets dialog tlk information.</summary>
        /// <returns>The resulting <c>string</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public string GetDialogTlkInformation()
        {
            if (!HasDialogTlk)
            {
                return "Dialog.Tlk: Not loaded";
            }

            string path = String.IsNullOrEmpty(
                _dialogTlkPath)
                ? "Attached talk table"
                : _dialogTlkPath;

            return String.Format(
                "Dialog.Tlk: {0} ({1})",
                path,
                UsesExternalDialogTlk
                    ? "External"
                    : GameName);
        }

        #endregion

        #region Reference Management

        /// <summary>Gets reference.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>_references[index]</c>.</returns>
        public int GetReference(int index)
        {
            ValidateIndex(index);

            return _references[index];
        }

        /// <summary>Sets reference.</summary>
        /// <param name="index">The index value.</param>
        /// <param name="reference">The reference value.</param>
        public void SetReference(
            int index,
            int reference)
        {
            ValidateIndex(index);
            ValidateReference(reference);

            if (_references[index] == reference)
            {
                return;
            }

            _references[index] = reference;

            NotifyReferenceChanged();
        }

        /// <summary>Attempts to get reference.</summary>
        /// <param name="index">The index value.</param>
        /// <param name="reference">Receives reference when the operation returns; inspect the result before using this value.</param>
        /// <returns>The resulting <c>bool</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public bool TryGetReference(
            int index,
            out int reference)
        {
            if (!IsValidIndex(index))
            {
                reference = EmptyReference;

                return false;
            }

            reference = _references[index];

            return true;
        }

        /// <summary>Evaluates the HasReference predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>GetReference(index) &gt;= 0</c>.</returns>
        public bool HasReference(int index)
        {
            return GetReference(index) >= 0;
        }

        /// <summary>Clears reference.</summary>
        /// <param name="index">The index value.</param>
        public void ClearReference(int index)
        {
            SetReference(
                index,
                EmptyReference);
        }

        /// <summary>Clears references.</summary>
        public void ClearReferences()
        {
            if (IsEmpty)
            {
                return;
            }

            for (int i = 0; i < ReferenceCount; i++)
            {
                _references[i] = EmptyReference;
            }

            NotifyReferenceChanged();
        }

        /// <summary>Gets references.</summary>
        /// <returns>The value of <c>(int[])_references.Clone()</c>.</returns>
        public int[] GetReferences()
        {
            return (int[])_references.Clone();
        }

        /// <summary>Sets references.</summary>
        /// <param name="references">The references value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: references.</exception>
        /// <exception cref="ArgumentException">An explicit check fails: An SSF requires exactly 40 references..</exception>
        public void SetReferences(int[] references)
        {
            if (references == null)
            {
                throw new ArgumentNullException(
                    "references");
            }

            if (references.Length != ReferenceCount)
            {
                throw new ArgumentException(
                    "An SSF requires exactly 40 references.",
                    "references");
            }

            foreach (int reference in references)
            {
                ValidateReference(reference);
            }

            _references = (int[])references.Clone();

            NotifyReferenceChanged();
        }

        /// <summary>Copies reference.</summary>
        /// <param name="sourceIndex">The source index value.</param>
        /// <param name="destinationIndex">The destination index value.</param>
        public void CopyReference(
            int sourceIndex,
            int destinationIndex)
        {
            SetReference(
                destinationIndex,
                GetReference(sourceIndex));
        }

        /// <summary>Performs the swap references operation.</summary>
        /// <param name="firstIndex">The first index value.</param>
        /// <param name="secondIndex">The second index value.</param>
        public void SwapReferences(
            int firstIndex,
            int secondIndex)
        {
            ValidateIndex(firstIndex);
            ValidateIndex(secondIndex);

            if (firstIndex == secondIndex)
            {
                return;
            }

            int temporary = _references[firstIndex];

            _references[firstIndex] =
                _references[secondIndex];

            _references[secondIndex] = temporary;

            NotifyReferenceChanged();
        }

        /// <summary>Copies references from.</summary>
        /// <param name="editor">The editor value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: editor.</exception>
        public void CopyReferencesFrom(clsSSFEditor editor)
        {
            if (editor == null)
            {
                throw new ArgumentNullException(
                    "editor");
            }

            SetReferences(editor.GetReferences());
        }

        /// <summary>Replaces reference.</summary>
        /// <param name="originalReference">The original reference value.</param>
        /// <param name="replacementReference">The replacement reference value.</param>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public int ReplaceReference(
            int originalReference,
            int replacementReference)
        {
            ValidateReference(originalReference);
            ValidateReference(replacementReference);

            if (originalReference == replacementReference)
            {
                return 0;
            }

            int count = 0;

            for (int i = 0; i < ReferenceCount; i++)
            {
                if (_references[i] == originalReference)
                {
                    _references[i] = replacementReference;

                    count++;
                }
            }

            if (count > 0)
            {
                NotifyReferenceChanged();
            }

            return count;
        }

        /// <summary>Finds reference.</summary>
        /// <param name="reference">The reference value.</param>
        /// <returns>The value of <c>indices.ToArray()</c>.</returns>
        public int[] FindReference(int reference)
        {
            List<int> indices = new List<int>();

            for (int i = 0; i < ReferenceCount; i++)
            {
                if (_references[i] == reference)
                {
                    indices.Add(i);
                }
            }

            return indices.ToArray();
        }

        /// <summary>Gets assigned indices.</summary>
        /// <returns>The value of <c>indices.ToArray()</c>.</returns>
        public int[] GetAssignedIndices()
        {
            List<int> indices = new List<int>();

            for (int i = 0; i < ReferenceCount; i++)
            {
                if (_references[i] >= 0)
                {
                    indices.Add(i);
                }
            }

            return indices.ToArray();
        }

        /// <summary>Gets empty indices.</summary>
        /// <returns>The value of <c>FindReference(EmptyReference)</c>.</returns>
        public int[] GetEmptyIndices()
        {
            return FindReference(EmptyReference);
        }

        /// <summary>Gets unique references.</summary>
        /// <returns>The value of <c>result</c>.</returns>
        public int[] GetUniqueReferences()
        {
            SortedSet<int> references =
                new SortedSet<int>();

            foreach (int reference in _references)
            {
                if (reference >= 0)
                {
                    references.Add(reference);
                }
            }

            int[] result = new int[references.Count];

            references.CopyTo(result);

            return result;
        }

        #endregion

        #region Sound Set Entry Resolution

        /// <summary>Creates resolution resource.</summary>
        /// <returns>The value of <c>resource</c>.</returns>
        private clsSSF CreateResolutionResource()
        {
            clsSSF resource = new clsSSF(
                _kotorVersionIndex);

            resource.DialogTlk = _dialogTlk;

            for (int i = 0; i < ReferenceCount; i++)
            {
                resource.SetReference(
                    i,
                    _references[i] >= EmptyReference
                        ? _references[i]
                        : EmptyReference);
            }

            return resource;
        }

        /// <summary>Resolves entry.</summary>
        /// <param name="resource">The resource value.</param>
        /// <param name="index">The index value.</param>
        /// <returns>The resulting <c>SoundSetEntry</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private SoundSetEntry ResolveEntry(
            clsSSF resource,
            int index)
        {
            int reference = _references[index];

            string description = String.Empty;
            string soundResRef = String.Empty;

            double soundLength = 0.0;

            if (reference >= 0 && HasDialogTlk)
            {
                description =
                    resource.GetReferenceString(index);

                soundResRef =
                    resource.GetSoundResRef(index);

                soundLength = Convert.ToDouble(
                    resource.GetRefArraySoundLength(index));
            }

            return new SoundSetEntry(
                index,
                reference,
                description,
                soundResRef,
                soundLength);
        }

        /// <summary>Gets entry.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>ResolveEntry( CreateResolutionResource(), index)</c>.</returns>
        public SoundSetEntry GetEntry(int index)
        {
            ValidateIndex(index);

            return ResolveEntry(
                CreateResolutionResource(),
                index);
        }

        /// <summary>Gets entries.</summary>
        /// <returns>The value of <c>entries</c>.</returns>
        public SoundSetEntry[] GetEntries()
        {
            clsSSF resource =
                CreateResolutionResource();

            SoundSetEntry[] entries =
                new SoundSetEntry[ReferenceCount];

            for (int i = 0; i < ReferenceCount; i++)
            {
                entries[i] = ResolveEntry(
                    resource,
                    i);
            }

            return entries;
        }

        /// <summary>Gets legacy editor entries.</summary>
        /// <returns>The value of <c>entries</c>.</returns>
        public SoundSetEntry[] GetLegacyEditorEntries()
        {
            SoundSetEntry[] entries =
                new SoundSetEntry[LegacyReferenceCount];

            clsSSF resource =
                CreateResolutionResource();

            for (int i = 0; i < LegacyReferenceCount; i++)
            {
                entries[i] = ResolveEntry(
                    resource,
                    i);
            }

            return entries;
        }

        /// <summary>Gets assigned entries.</summary>
        /// <returns>The value of <c>entries.ToArray()</c>.</returns>
        public SoundSetEntry[] GetAssignedEntries()
        {
            List<SoundSetEntry> entries =
                new List<SoundSetEntry>();

            foreach (SoundSetEntry entry in GetEntries())
            {
                if (entry.IsAssigned)
                {
                    entries.Add(entry);
                }
            }

            return entries.ToArray();
        }

        /// <summary>Gets empty entries.</summary>
        /// <returns>The value of <c>entries.ToArray()</c>.</returns>
        public SoundSetEntry[] GetEmptyEntries()
        {
            List<SoundSetEntry> entries =
                new List<SoundSetEntry>();

            foreach (SoundSetEntry entry in GetEntries())
            {
                if (entry.IsEmpty)
                {
                    entries.Add(entry);
                }
            }

            return entries.ToArray();
        }

        /// <summary>Gets reference description.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>GetEntry(index).Description</c>.</returns>
        public string GetReferenceDescription(int index)
        {
            return GetEntry(index).Description;
        }

        /// <summary>Gets sound res ref.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>GetEntry(index).SoundResRef</c>.</returns>
        public string GetSoundResRef(int index)
        {
            return GetEntry(index).SoundResRef;
        }

        /// <summary>Gets sound filename.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>GetEntry(index).SoundFilename</c>.</returns>
        public string GetSoundFilename(int index)
        {
            return GetEntry(index).SoundFilename;
        }

        /// <summary>Gets sound length.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>GetEntry(index).SoundLength</c>.</returns>
        public double GetSoundLength(int index)
        {
            return GetEntry(index).SoundLength;
        }

        /// <summary>Evaluates the HasSound predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>GetEntry(index).HasSound</c>.</returns>
        public bool HasSound(int index)
        {
            return GetEntry(index).HasSound;
        }

        /// <summary>Gets sound references.</summary>
        /// <returns>The value of <c>references.ToArray()</c>.</returns>
        public string[] GetSoundReferences()
        {
            List<string> references =
                new List<string>();

            foreach (SoundSetEntry entry in GetEntries())
            {
                if (entry.HasSound)
                {
                    references.Add(entry.SoundResRef);
                }
            }

            return references.ToArray();
        }

        /// <summary>Gets unique sound references.</summary>
        /// <returns>The value of <c>result</c>.</returns>
        public string[] GetUniqueSoundReferences()
        {
            SortedSet<string> references =
                new SortedSet<string>(
                    StringComparer.OrdinalIgnoreCase);

            foreach (string reference in GetSoundReferences())
            {
                references.Add(reference);
            }

            string[] result =
                new string[references.Count];

            references.CopyTo(result);

            return result;
        }

        #endregion

        #region Entry Searching

        /// <summary>Performs the search entries operation.</summary>
        /// <param name="filter">The filter value.</param>
        /// <returns>The value of <c>results.ToArray()</c>.</returns>
        public SoundSetEntry[] SearchEntries(string filter)
        {
            filter = filter ?? String.Empty;

            List<SoundSetEntry> results =
                new List<SoundSetEntry>();

            foreach (SoundSetEntry entry in GetEntries())
            {
                if (entry.Description.IndexOf(
                    filter,
                    StringComparison.OrdinalIgnoreCase) >= 0 ||
                    entry.SoundResRef.IndexOf(
                    filter,
                    StringComparison.OrdinalIgnoreCase) >= 0 ||
                    entry.StringReference.ToString().IndexOf(
                    filter,
                    StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    results.Add(entry);
                }
            }

            return results.ToArray();
        }

        /// <summary>Finds entries by sound.</summary>
        /// <param name="soundResRef">The sound res ref value.</param>
        /// <returns>The value of <c>results.ToArray()</c>.</returns>
        public SoundSetEntry[] FindEntriesBySound(
            string soundResRef)
        {
            List<SoundSetEntry> results =
                new List<SoundSetEntry>();

            foreach (SoundSetEntry entry in GetEntries())
            {
                if (entry.HasSound &&
                    String.Equals(
                        entry.SoundResRef,
                        soundResRef,
                        StringComparison.OrdinalIgnoreCase))
                {
                    results.Add(entry);
                }
            }

            return results.ToArray();
        }

        #endregion

        #region Change Tracking

        /// <summary>Performs the capture original references operation.</summary>
        private void CaptureOriginalReferences()
        {
            _originalReferences =
                (int[])_references.Clone();
        }

        /// <summary>Gets original reference.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>_originalReferences[index]</c>.</returns>
        public int GetOriginalReference(int index)
        {
            ValidateIndex(index);

            return _originalReferences[index];
        }

        /// <summary>Gets original references.</summary>
        /// <returns>The value of <c>(int[])_originalReferences.Clone()</c>.</returns>
        public int[] GetOriginalReferences()
        {
            return (int[])_originalReferences.Clone();
        }

        /// <summary>Evaluates the IsReferenceModified predicate. Detailed predicate conditions are not yet documented.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>_references[index] != _originalReferences[index]</c>.</returns>
        public bool IsReferenceModified(int index)
        {
            ValidateIndex(index);

            return _references[index] !=
                _originalReferences[index];
        }

        /// <summary>Gets modified indices.</summary>
        /// <returns>The value of <c>indices.ToArray()</c>.</returns>
        public int[] GetModifiedIndices()
        {
            List<int> indices = new List<int>();

            for (int i = 0; i < ReferenceCount; i++)
            {
                if (IsReferenceModified(i))
                {
                    indices.Add(i);
                }
            }

            return indices.ToArray();
        }

        /// <summary>Gets the modified reference count.</summary>
        public int ModifiedReferenceCount
        {
            get { return GetModifiedIndices().Length; }
        }

        /// <summary>Resets reference.</summary>
        /// <param name="index">The index value.</param>
        public void ResetReference(int index)
        {
            ValidateIndex(index);

            if (!IsReferenceModified(index))
            {
                return;
            }

            _references[index] =
                _originalReferences[index];

            NotifyReferenceChanged();
        }

        /// <summary>Resets changes.</summary>
        public void ResetChanges()
        {
            _references =
                (int[])_originalReferences.Clone();

            RaiseEvent(ChangesReset);
            RaiseEvent(SoundSetChanged);
        }

        /// <summary>Cancels changes.</summary>
        public void CancelChanges()
        {
            ResetChanges();
        }

        #endregion

        #region Sound Set Validation

        /// <summary>Gets validation errors.</summary>
        /// <returns>The resulting <c>string[]</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public string[] GetValidationErrors()
        {
            List<string> errors = new List<string>();

            if (_ssf == null)
            {
                errors.Add("No SSF resource is loaded.");

                return errors.ToArray();
            }

            for (int i = 0; i < ReferenceCount; i++)
            {
                if (!IsValidReference(_references[i]))
                {
                    errors.Add(
                        String.Format(
                            "Slot {0} contains an invalid reference: {1}.",
                            i,
                            _references[i]));
                }
            }

            return errors.ToArray();
        }

        /// <summary>Gets validation warnings.</summary>
        /// <returns>The value of <c>warnings.ToArray()</c>.</returns>
        public string[] GetValidationWarnings()
        {
            List<string> warnings =
                new List<string>();

            if (!HasDialogTlk)
            {
                warnings.Add(
                    "No Dialog.Tlk is loaded. " +
                    "Descriptions and sounds cannot be resolved.");
            }

            if (!HasGameVersion)
            {
                warnings.Add(
                    "No specific KotOR game version is assigned.");
            }

            if (IsEmpty)
            {
                warnings.Add(
                    "All sound set references are empty.");
            }

            return warnings.ToArray();
        }

        /// <summary>Validates the current object.</summary>
        /// <exception cref="InvalidOperationException">An explicit validation or operation check in this member fails.</exception>
        public void Validate()
        {
            string[] errors = GetValidationErrors();

            if (errors.Length > 0)
            {
                throw new InvalidOperationException(
                    String.Join(
                        Environment.NewLine,
                        errors));
            }
        }

        /// <summary>Gets validation information.</summary>
        /// <returns>The value of <c>builder.ToString()</c>.</returns>
        public string GetValidationInformation()
        {
            StringBuilder builder =
                new StringBuilder();

            string[] errors = GetValidationErrors();

            string[] warnings = GetValidationWarnings();

            builder.AppendLine(
                "Errors: " + errors.Length);

            foreach (string error in errors)
            {
                builder.AppendLine(" - " + error);
            }

            builder.AppendLine(
                "Warnings: " + warnings.Length);

            foreach (string warning in warnings)
            {
                builder.AppendLine(" - " + warning);
            }

            return builder.ToString();
        }

        #endregion

        #region Resource Serialization

        /// <summary>Builds resource.</summary>
        /// <returns>The value of <c>resource</c>.</returns>
        public clsSSF BuildResource()
        {
            Validate();

            clsSSF resource = new clsSSF(
                _kotorVersionIndex);

            resource.DialogTlk = _dialogTlk;

            for (int i = 0; i < ReferenceCount; i++)
            {
                resource.SetReference(
                    i,
                    _references[i]);
            }

            return resource;
        }

        /// <summary>Applies changes.</summary>
        public void ApplyChanges()
        {
            Validate();

            for (int i = 0; i < ReferenceCount; i++)
            {
                _ssf.SetReference(
                    i,
                    _references[i]);
            }

            CaptureOriginalReferences();

            RaiseEvent(ChangesApplied);
        }

        /// <summary>Performs the to byte array operation.</summary>
        /// <returns>The value of <c>BuildResource().ToByteArray()</c>.</returns>
        public byte[] ToByteArray()
        {
            return BuildResource().ToByteArray();
        }

        /// <summary>Writes the current object.</summary>
        /// <param name="stream">The stream used for I/O. Ownership and final position are not yet documented for this overload.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: stream.</exception>
        /// <exception cref="ArgumentException">An explicit check fails: The stream is not writable..</exception>
        public void Write(Stream stream)
        {
            if (stream == null)
            {
                throw new ArgumentNullException(
                    "stream");
            }

            if (!stream.CanWrite)
            {
                throw new ArgumentException(
                    "The stream is not writable.",
                    "stream");
            }

            byte[] data = ToByteArray();

            stream.Write(data, 0, data.Length);
        }

        #endregion

        #region File Management

        /// <summary>Sets editing file path.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        public void SetEditingFilePath(string filePath)
        {
            _editingFilePath =
                String.IsNullOrWhiteSpace(filePath)
                ? String.Empty
                : Path.GetFullPath(filePath);
        }

        /// <summary>Clears editing file path.</summary>
        public void ClearEditingFilePath()
        {
            _editingFilePath = String.Empty;

            _isDirectEdit = false;
        }

        /// <summary>Sets direct edit mode.</summary>
        /// <param name="enabled">The enabled value.</param>
        /// <param name="filePath">The file-system path used by this operation.</param>
        public void SetDirectEditMode(
            bool enabled,
            string filePath)
        {
            SetEditingFilePath(filePath);

            _isDirectEdit = enabled;
        }

        /// <summary>Sets form name.</summary>
        /// <param name="name">The name value.</param>
        public void SetFormName(string name)
        {
            EditorName = name;
        }

        #endregion

        #region Saving

        /// <summary>Saves the current object.</summary>
        /// <returns>The value of <c>Save(_editingFilePath, true)</c>.</returns>
        /// <exception cref="InvalidOperationException">An explicit check fails: No SSF destination path has been assigned..</exception>
        public bool Save()
        {
            if (!HasEditingPath)
            {
                throw new InvalidOperationException(
                    "No SSF destination path has been assigned.");
            }

            return Save(_editingFilePath, true);
        }

        /// <summary>Saves the current object.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <returns>The value of <c>Save(filePath, true)</c>.</returns>
        public bool Save(string filePath)
        {
            return Save(filePath, true);
        }

        /// <summary>Saves the current object.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <param name="overwrite">Whether an existing output may be replaced.</param>
        /// <returns>The value of <c>true</c>.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: A destination path is required.; The destination must have an .ssf extension..</exception>
        /// <exception cref="DirectoryNotFoundException">An explicit validation or operation check in this member fails.</exception>
        /// <exception cref="IOException">An explicit check fails: The destination file already exists..</exception>
        public bool Save(
            string filePath,
            bool overwrite)
        {
            if (String.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException(
                    "A destination path is required.",
                    "filePath");
            }

            string fullPath = Path.GetFullPath(filePath);

            if (!String.Equals(
                Path.GetExtension(fullPath),
                ResourceExtension,
                StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException(
                    "The destination must have an .ssf extension.",
                    "filePath");
            }

            string directory =
                Path.GetDirectoryName(fullPath);

            if (!Directory.Exists(directory))
            {
                throw new DirectoryNotFoundException(
                    directory);
            }

            if (File.Exists(fullPath) && !overwrite)
            {
                throw new IOException(
                    "The destination file already exists.");
            }

            clsSSF resource = BuildResource();

            string temporaryPath = Path.Combine(
                directory,
                Guid.NewGuid().ToString("N") + ".ssf");

            try
            {
                resource.WriteFile(temporaryPath);

                if (File.Exists(fullPath))
                {
                    if (!overwrite)
                    {
                        throw new IOException(
                            "The destination file already exists.");
                    }

                    File.Replace(
                        temporaryPath,
                        fullPath,
                        null);
                }
                else
                {
                    File.Move(
                        temporaryPath,
                        fullPath);
                }
            }
            finally
            {
                if (File.Exists(temporaryPath))
                {
                    File.Delete(temporaryPath);
                }
            }

            for (int i = 0; i < ReferenceCount; i++)
            {
                _ssf.SetReference(
                    i,
                    _references[i]);
            }

            _editingFilePath = fullPath;

            _editorName = Path.GetFileName(fullPath);

            CaptureOriginalReferences();

            RaiseEvent(SoundSetSaved);

            return true;
        }

        /// <summary>Saves as.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <returns>The value of <c>Save(filePath, false)</c>.</returns>
        public bool SaveAs(string filePath)
        {
            return Save(filePath, false);
        }

        /// <summary>Saves as.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        /// <param name="overwrite">Whether an existing output may be replaced.</param>
        /// <returns>The value of <c>Save(filePath, overwrite)</c>.</returns>
        public bool SaveAs(
            string filePath,
            bool overwrite)
        {
            return Save(filePath, overwrite);
        }

        /// <summary>Saves to directory.</summary>
        /// <param name="directory">The directory value.</param>
        /// <param name="filename">The file-system path used by this operation.</param>
        /// <param name="overwrite">Whether an existing output may be replaced. The default is false.</param>
        /// <returns>The value of <c>Save( Path.Combine(directory, filename), overwrite)</c>.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: A filename is required..</exception>
        public bool SaveToDirectory(
            string directory,
            string filename,
            bool overwrite = false)
        {
            if (String.IsNullOrWhiteSpace(filename))
            {
                throw new ArgumentException(
                    "A filename is required.",
                    "filename");
            }

            filename = Path.GetFileName(filename);

            if (!filename.EndsWith(
                ResourceExtension,
                StringComparison.OrdinalIgnoreCase))
            {
                filename += ResourceExtension;
            }

            return Save(
                Path.Combine(directory, filename),
                overwrite);
        }

        #endregion

        #region Information

        /// <summary>Gets editor title.</summary>
        /// <returns>The value of <c>&quot;SSF Editor - &quot; + name + (HasChanges ? &quot; *&quot; : String.Empty)</c>.</returns>
        public string GetEditorTitle()
        {
            string name = _editorName;

            if (String.IsNullOrEmpty(name))
            {
                name = EditingFileName;
            }

            if (String.IsNullOrEmpty(name))
            {
                name = "Untitled";
            }

            return "SSF Editor - " +
                name +
                (HasChanges ? " *" : String.Empty);
        }

        /// <summary>Gets reference information.</summary>
        /// <param name="index">The index value.</param>
        /// <returns>The value of <c>GetEntry(index).ToString()</c>.</returns>
        public string GetReferenceInformation(int index)
        {
            return GetEntry(index).ToString();
        }

        /// <summary>Gets references information.</summary>
        /// <returns>The value of <c>builder.ToString()</c>.</returns>
        public string GetReferencesInformation()
        {
            StringBuilder builder =
                new StringBuilder();

            foreach (SoundSetEntry entry in GetEntries())
            {
                builder.AppendLine(entry.ToString());
            }

            return builder.ToString();
        }

        /// <summary>Gets information.</summary>
        /// <returns>The value of <c>builder.ToString()</c>.</returns>
        public string GetInformation()
        {
            StringBuilder builder =
                new StringBuilder();

            builder.AppendLine(GetEditorTitle());

            builder.AppendLine(
                "Game: " + GameName);

            builder.AppendLine(
                "Path: " + EditingFilePath);

            builder.AppendLine(
                GetDialogTlkInformation());

            builder.AppendLine(
                "Total references: " + ReferenceCount);

            builder.AppendLine(
                "Assigned references: " +
                AssignedReferenceCount);

            builder.AppendLine(
                "Empty references: " +
                EmptyReferenceCount);

            builder.AppendLine(
                "Invalid references: " +
                InvalidReferenceCount);

            builder.AppendLine(
                "Modified references: " +
                ModifiedReferenceCount);

            builder.AppendLine(
                "Has changes: " + HasChanges);

            builder.AppendLine();

            builder.Append(
                GetReferencesInformation());

            return builder.ToString();
        }

        /// <summary>Exports information.</summary>
        /// <param name="filePath">The file-system path used by this operation.</param>
        public void ExportInformation(string filePath)
        {
            File.WriteAllText(
                filePath,
                GetInformation(),
                new UTF8Encoding(false));
        }

        /// <summary>Returns the text representation of this object.</summary>
        /// <returns>The value of <c>GetInformation()</c>.</returns>
        public override string ToString()
        {
            return GetInformation();
        }

        #endregion
    }
}