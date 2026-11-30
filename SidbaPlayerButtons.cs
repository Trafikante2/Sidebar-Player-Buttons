using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Security.Policy;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;
using static MusicBeePlugin.Plugin;

namespace MusicBeePlugin
{
    internal sealed class GradientTheaterSettings
    {
        public bool LoggingEnabled = true;
        public bool BackgroundMiddleEnabled;
        public int BackgroundMiddleArgb = Color.FromArgb(214, 214, 214).ToArgb();
        public bool ShowVolumeSlider = true;
        public int[] PlayerControlButtonSizes = Enumerable.Repeat(34, 23).ToArray();
        public int[] PlayerControlCornerPercents = { 100, 100, 100, 100, 100, 100, 100, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
        public int[] PlayerControlSquareCornerRadii = new int[23];
        public int[] PlayerControlIconPercents = Enumerable.Repeat(42, 23).ToArray();
        public int[] PlayerControlIconOffsetX = new int[23];
        public int[] PlayerControlIconOffsetY = new int[23];
        public int PlayerControlSpacing = 10;
        public int PlayerControlVolumeWidth = 140;
        public int PlayerControlsHorizontalOffset;
        public int PlayerControlsVerticalOffset;
        public int PlayerBarButtonStyle;          // 0 = flat (original), 1 = neumorphic, 2 = icons only
        public int PlayerBarNeumorphDistance = 6; // shadow distance in px
        // Retained for compatibility with existing settings files.
        public int[] PlayerControlOnColors =
        {
            Color.FromArgb(150, 186, 232).ToArgb(), Color.FromArgb(236, 152, 146).ToArgb(),
            Color.FromArgb(160, 214, 172).ToArgb(), Color.FromArgb(240, 200, 128).ToArgb(),
            Color.FromArgb(150, 186, 232).ToArgb(), Color.FromArgb(196, 170, 226).ToArgb()
        };
        public int[] PlayerControlFaceColors = new int[23];   // normal button face colour per button, 0 = automatic (default look)
        public int PlayerBarIconRoundness;        // 0 = sharp icons (original), 100 = fully rounded (Apple Music style)
        public int PlayerBarNeumorphStrength = 60; // shadow strength in %
        // Element ids: 0-10 buttons (9 = retired mini player), 11 volume, 12 rating, 13 progress bar (seek bar with times),
        // 14-23 = the ten custom buttons. Per-button arrays (size, corner, icon...) use setting index 13 + custom number.
        public int[] PlayerControlElementSpacing = Enumerable.Repeat(10, 26).Concat(Enumerable.Repeat(0, 8)).ToArray();
        public int[] PlayerControlElementOrder = Enumerable.Range(0, 34).ToArray();
        public string[] PlayerControlCustomIcons = Enumerable.Repeat(string.Empty, 24).ToArray();
        public string[] PlayerControlStateCustomIcons = new string[72];
        public bool[] PlayerControlButtonVisible =
            { true, true, true, true, true, false, false, false, false, false, false, false, false, false,
              false, false, false, false, false, false, false, false, false, false };
        public int[] PlayerControlElementSides = { 2, 2, 2, 2, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1 };
        // Custom buttons: action 0 = none, 1 = keyboard shortcut, 2 = MusicBee command
        public bool[] CustomButtonExists = new bool[10];
        public int[] CustomButtonActionTypes = new int[10];
        public string[] CustomButtonActionValues = Enumerable.Repeat(string.Empty, 10).ToArray();
        public string[] CustomButtonNames = Enumerable.Repeat(string.Empty, 10).ToArray();
        // Progress bar: track tags above the bar (one object with the bar)
        public bool ProgressBarShowTags;
        public int ProgressBarTagPreset;      // 0 = same as Track info display, 1 = Artist - Title, 2 = Title, 3 = Artist, 4 = Album, 5 = Artist - Album - Title
        public int ProgressBarTagFontSize = 12;
        public int ProgressBarTagGap = 4;
        public int ProgressBarTagColorArgb = Color.FromArgb(65, 65, 65).ToArgb();
        public int ArtworkPopupSize = 800;    // longest side of the large album art pop-up, px
        public int ArtworkPopupOffsetX;       // from the centre of the screen, px
        public int ArtworkPopupOffsetY;
        public int ArtworkPopupCorner;        // corner radius, px
        public int ArtworkPopupStyle;         // 0 = flat, 1 = neumorphic, 2 = neumorphic with inside shadow
        public int ArtworkPopupNeumorphDistance = 12;
        public int ArtworkPopupInsideWidth = 24;      // width of the inside shadow ("w/ inside" style), px
        public int ArtworkPopupInsideStrength = 70;   // darkness of the inside shadow, %
        public int ArtworkPopupBorderWidth = 10;
        public int ArtworkPopupBorderTopArgb = Color.FromArgb(255, 240, 240, 240).ToArgb();
        public int ArtworkPopupBorderBottomArgb = Color.FromArgb(255, 212, 212, 212).ToArgb();
        public bool ArtworkPopupBorderMiddleEnabled;
        public int ArtworkPopupBorderMiddleArgb = Color.FromArgb(255, 226, 226, 226).ToArgb();
        public bool ProgressBarTimesAbove;         // elapsed / total time above the bar (left and right ends) instead of beside it
        public int ProgressBarTimeGap = 4;         // space between the times and the bar, px (beside: horizontal, above: vertical)
        public int PlayIconOffsetX, PlayIconOffsetY;     // extra centring of the play icon, px
        public int PauseIconOffsetX, PauseIconOffsetY;   // extra centring of the pause icon, px
        public int[] PlayerControlElementOffsetX = new int[34];
        public int[] PlayerControlElementOffsetY = new int[34];   // per-item offsets, px
        public int ProgressBarTagOffsetY;                          // extra vertical offset of the tag text only, px
        public bool VolumeSliderNeumorphic;
        public int VolumeKnobColorArgb;           // neumorphic volume knob colour, 0 = automatic (matches the background)
        public int VolumeSliderThickness = 6;     // bar thickness, px
        public int ProgressBarTagInsetLeft;   // px taken from the left end of the tag text area
        public int ProgressBarTagInsetRight;  // px taken from the right end
        // Spaces in the player bar: element ids 24-33
        public bool[] SpacerExists = new bool[10];
        public int[] SpacerWidths = Enumerable.Repeat(20, 10).ToArray();
        public bool ShowPlaybackProgress = true;
        public int PlaybackProgressWidthPercent = 100; // legacy (replaced by ProgressBarWidth)
        public int ProgressBarWidth = 360;
        public int ProgressBarThickness = 6;
        public int ProgressBarColorArgb = Color.FromArgb(75, 75, 75).ToArgb();
        public int ProgressBarUnplayedColorArgb = Color.FromArgb(155, 155, 155).ToArgb();
        public int PlayerBarProgressSpacing = 10;
        public int PlaybackTimeFontSize = 11;
        public int ProgressTimeOffsetX;
        public bool ShowRemainingTime;
        // 0 = smooth (average loudness per slice, the original look), 1 = peaks (loudest sample per slice)
        public int BackgroundTopArgb = Color.FromArgb(224, 224, 224).ToArgb();
        public int BackgroundBottomArgb = Color.FromArgb(204, 204, 204).ToArgb();
        public int TrackInfoTag = (int)Plugin.MetaDataType.TrackTitle;
        public string TrackInfoTags = string.Empty;
        public int SettingsWindowX = int.MinValue;
        public int SettingsWindowY = int.MinValue;
        public int SettingsWindowWidth;
        public int SettingsWindowHeight;

        public GradientTheaterSettings Copy()
        {
            GradientTheaterSettings copy = (GradientTheaterSettings)MemberwiseClone();
            copy.PlayerControlButtonSizes = (int[])PlayerControlButtonSizes.Clone();
            copy.PlayerControlCornerPercents = (int[])PlayerControlCornerPercents.Clone();
            copy.PlayerControlSquareCornerRadii = (int[])PlayerControlSquareCornerRadii.Clone();
            copy.PlayerControlIconPercents = (int[])PlayerControlIconPercents.Clone();
            copy.PlayerControlIconOffsetX = (int[])PlayerControlIconOffsetX.Clone();
            copy.PlayerControlIconOffsetY = (int[])PlayerControlIconOffsetY.Clone();
            copy.PlayerControlOnColors = (int[])PlayerControlOnColors.Clone();
            copy.PlayerControlFaceColors = (int[])PlayerControlFaceColors.Clone();
            copy.PlayerControlButtonVisible = (bool[])PlayerControlButtonVisible.Clone();
            copy.PlayerControlElementSides = (int[])PlayerControlElementSides.Clone();
            copy.PlayerControlElementSpacing = (int[])PlayerControlElementSpacing.Clone();
            copy.PlayerControlElementOrder = (int[])PlayerControlElementOrder.Clone();
            copy.PlayerControlCustomIcons = (string[])PlayerControlCustomIcons.Clone();
            copy.PlayerControlStateCustomIcons = (string[])PlayerControlStateCustomIcons.Clone();
            copy.CustomButtonExists = (bool[])CustomButtonExists.Clone();
            copy.CustomButtonActionTypes = (int[])CustomButtonActionTypes.Clone();
            copy.CustomButtonActionValues = (string[])CustomButtonActionValues.Clone();
            copy.CustomButtonNames = (string[])CustomButtonNames.Clone();
            copy.SpacerExists = (bool[])SpacerExists.Clone();
            copy.PlayerControlElementOffsetY = (int[])PlayerControlElementOffsetY.Clone();
            copy.PlayerControlElementOffsetX = (int[])PlayerControlElementOffsetX.Clone();
            copy.SpacerWidths = (int[])SpacerWidths.Clone();
            return copy;
        }
    }

    /// <summary>
    /// Writes plugin log messages to SidbaPlayerButtons\Logs\SidbaPlayerButtons.log.
    /// </summary>
    internal static class PluginLog
    {
        private const long MaximumLogBytes = 1024 * 1024;
        private static readonly object Sync = new object();
        private static string _logPath;
        public static volatile bool Enabled = true;

        public static void Initialise(string logDirectory)
        {
            if (string.IsNullOrWhiteSpace(logDirectory))
                throw new ArgumentException("A plugin log directory is required.", "logDirectory");

            try
            {
                Directory.CreateDirectory(logDirectory);
                lock (Sync)
                {
                    _logPath = Path.Combine(logDirectory, "SidbaPlayerButtons.log");
                    foreach (string legacyPath in new[]
                    {
                        Path.Combine(logDirectory, "GradientTheater.log"),
                        Path.Combine(logDirectory, "GradientTheater.old.log"),
                        Path.Combine(logDirectory, "SidbaPlayerButtons.old.log"),
                        Path.Combine(logDirectory, "GradientTheatreMode", "Logs", "GradientTheater.log"),
                        Path.Combine(logDirectory, "GradientTheatreMode", "Logs", "GradientTheater.old.log")
                    })
                    {
                        try { ImportLegacyLog(legacyPath); }
                        catch (Exception ex) { System.Diagnostics.Debug.WriteLine("Could not import legacy plugin log: " + ex); }
                    }
                }
            }
            catch (Exception ex)
            {
                lock (Sync) _logPath = null;
                System.Diagnostics.Debug.WriteLine("Could not initialize the Gradient Theater plugin log: " + ex);
            }
        }

        private static void ImportLegacyLog(string path)
        {
            if (string.Equals(path, _logPath, StringComparison.OrdinalIgnoreCase) || !File.Exists(path))
                return;

            string content = File.ReadAllText(path);
            if (content.Length > 0)
            {
                File.AppendAllText(_logPath, Environment.NewLine + "--- Imported legacy log: " +
                    Path.GetFileName(path) + " ---" + Environment.NewLine + content);
            }
            File.Delete(path);
        }

        public static string LogPath
        {
            get { lock (Sync) return _logPath; }
        }

        public static void Delete()
        {
            lock (Sync)
            {
                if (string.IsNullOrWhiteSpace(_logPath))
                    throw new InvalidOperationException("The plugin log has not been initialized.");

                if (File.Exists(_logPath))
                    File.Delete(_logPath);
                string directory = Path.GetDirectoryName(_logPath);
                foreach (string oldLog in new[]
                {
                    Path.Combine(directory, "SidbaPlayerButtons.old.log"),
                    Path.Combine(directory, "GradientTheater.log"),
                    Path.Combine(directory, "GradientTheater.old.log"),
                    Path.Combine(directory, "GradientTheatreMode", "Logs", "GradientTheater.log"),
                    Path.Combine(directory, "GradientTheatreMode", "Logs", "GradientTheater.old.log")
                })
                {
                    if (File.Exists(oldLog))
                        File.Delete(oldLog);
                }
            }
        }

        public static void Message(string message)
        {
            Write(message);
        }

        public static void Error(string operation, Exception ex)
        {
            Write(operation + ": " + ex.GetType().Name + ": " + ex.Message +
                (ex.StackTrace != null ? Environment.NewLine + "    " +
                    ex.StackTrace.Replace(Environment.NewLine, Environment.NewLine + "    ") : string.Empty));
        }

        private static void Write(string text)
        {
            if (!Enabled)
                return;
            try
            {
                lock (Sync)
                {
                    if (_logPath != null)
                    {
                        FileInfo info = new FileInfo(_logPath);
                        if (info.Exists && info.Length > MaximumLogBytes)
                        {
                            string archive = Path.Combine(info.DirectoryName, "SidbaPlayerButtons.old.log");
                            if (File.Exists(archive))
                                File.Delete(archive);
                            File.Move(_logPath, archive);
                        }
                        File.AppendAllText(_logPath, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff",
                            CultureInfo.InvariantCulture) + " [T" + Thread.CurrentThread.ManagedThreadId +
                            "] " + text + Environment.NewLine);
                        return;
                    }
                }
                System.Diagnostics.Debug.WriteLine("SidbaPlayerButtons " + text);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Could not write the Gradient Theater plugin log: " + ex);
            }
        }
    }

    public partial class Plugin
    {
        private static readonly int[] PlayerControlSettingIndices =
            { 0, 2, 3, 5, 6, 7, 8, 9, 10, 11, 12, -1, -1, -1, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22 };
        private static readonly string[] PlayerControlNames =
        {
            "Previous track", "Play / pause", "Stop", "Next track", "Mute",
            "", "", "", "", "", "", "Volume", "", "Progress bar",
            "Custom button 1", "Custom button 2", "Custom button 3", "Custom button 4", "Custom button 5",
            "Custom button 6", "Custom button 7", "Custom button 8", "Custom button 9", "Custom button 10"
        };
        private static readonly string[] PlayerLayoutElementNames =
        {
            "Previous", "Play / pause", "Stop", "Next", "Mute", "", "", "", "", "", "", "Volume", "",
            "Progress bar",
            "Custom 1", "Custom 2", "Custom 3", "Custom 4", "Custom 5",
            "Custom 6", "Custom 7", "Custom 8", "Custom 9", "Custom 10"
        };

        private static bool IsCustomButtonElement(int element)
        {
            return element >= 14 && element < 24;
        }

        /// <summary>Elements still available in the player-bar layout editor.</summary>
        private static bool IsEditorElement(int element)
        {
            return (element >= 0 && element <= 4) || element == 11 ||
                IsCustomButtonElement(element) || IsSpacerElement(element);
        }

        private static bool IsSpacerElement(int element)
        {
            return element >= 24 && element < 34;
        }

        private string LayoutElementLabel(int element)
        {
            if (IsSpacerElement(element))
                return "Space " + _settings.SpacerWidths[element - 24].ToString(CultureInfo.InvariantCulture) + " px";
            if (IsCustomButtonElement(element))
            {
                string name = _settings.CustomButtonNames[element - 14];
                return string.IsNullOrWhiteSpace(name) ? PlayerLayoutElementNames[element] : name.Trim();
            }
            return PlayerLayoutElementNames[element];
        }

        // ---- custom button actions ----
        [DllImport("user32.dll")]
        private static extern void keybd_event(byte virtualKey, byte scanCode, uint flags, UIntPtr extraInfo);

        private static string[] _musicBeeCommandNames;
        private static Type _musicBeeCommandType;

        private static Delegate GetMusicBeeCommandDelegate()
        {
            object api = _fieldNameApi;
            if (api == null)
                return null;
            FieldInfo field = api.GetType().GetField("MB_InvokeCommand");
            return field != null ? field.GetValue(api) as Delegate : null;
        }

        /// <summary>The MusicBee commands the API exposes (read from the API at runtime). Empty when unavailable.</summary>
        internal static string[] GetMusicBeeCommandNames()
        {
            if (_musicBeeCommandNames != null)
                return _musicBeeCommandNames;
            string[] names = new string[0];
            try
            {
                Delegate command = GetMusicBeeCommandDelegate();
                if (command != null)
                {
                    MethodInfo invoke = command.GetType().GetMethod("Invoke");
                    ParameterInfo[] parameters = invoke != null ? invoke.GetParameters() : new ParameterInfo[0];
                    if (parameters.Length > 0 && parameters[0].ParameterType.IsEnum)
                    {
                        _musicBeeCommandType = parameters[0].ParameterType;
                        names = Enum.GetNames(_musicBeeCommandType);
                        Array.Sort(names, StringComparer.OrdinalIgnoreCase);
                    }
                }
                else
                    PluginLog.Message("MusicBee API has no MB_InvokeCommand; custom buttons can only send keyboard shortcuts");
            }
            catch (Exception ex)
            {
                PluginLog.Error("read MusicBee command list", ex);
            }
            _musicBeeCommandNames = names;
            return names;
        }

        internal static bool InvokeMusicBeeCommand(string name)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(name))
                    return false;
                GetMusicBeeCommandNames();
                Delegate command = GetMusicBeeCommandDelegate();
                if (command == null || _musicBeeCommandType == null)
                    return false;
                object value = Enum.Parse(_musicBeeCommandType, name.Trim(), true);
                object result = command.DynamicInvoke(value, null);
                return !(result is bool) || (bool)result;
            }
            catch (Exception ex)
            {
                PluginLog.Error("run MusicBee command " + name, ex);
                return false;
            }
        }

        private static string CleanMenuText(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;
            return text.Replace("&&", "\u0001").Replace("&", string.Empty).Replace("\u0001", "&").Trim();
        }

        private static void AddMenuItems(ToolStripItem item, string prefix, HashSet<ToolStripItem> seen,
            HashSet<string> paths, List<KeyValuePair<string, ToolStripItem>> result)
        {
            if (item == null || result.Count > 4000 || !seen.Add(item) || item is ToolStripSeparator)
                return;
            string text = CleanMenuText(item.Text);
            string path = prefix.Length == 0 ? text : (text.Length == 0 ? prefix : prefix + ": " + text);
            ToolStripDropDownItem dropDown = item as ToolStripDropDownItem;
            if (dropDown != null && dropDown.DropDownItems.Count > 0)
            {
                foreach (ToolStripItem child in dropDown.DropDownItems.Cast<ToolStripItem>().ToList())
                    AddMenuItems(child, path, seen, paths, result);
            }
            else if (text.Length > 0 && prefix.Length > 0 && paths.Add(path))
                result.Add(new KeyValuePair<string, ToolStripItem>(path, item));
        }

        private static void CollectToolStrips(Control parent, List<ToolStrip> strips)
        {
            foreach (Control child in parent.Controls.Cast<Control>().ToList())
            {
                ToolStrip strip = child as ToolStrip;
                if (strip != null)
                    strips.Add(strip);
                CollectToolStrips(child, strips);
            }
        }

        /// <summary>Every command of MusicBee's own menus ("Edit: Configure MusicBee Preferences"...) and where to click it.</summary>
        private static List<KeyValuePair<string, ToolStripItem>> ScanMenuItems()
        {
            List<KeyValuePair<string, ToolStripItem>> result = new List<KeyValuePair<string, ToolStripItem>>();
            HashSet<ToolStripItem> seen = new HashSet<ToolStripItem>();
            HashSet<string> paths = new HashSet<string>();
            List<Form> forms = Application.OpenForms.Cast<Form>().ToList();
            try
            {
                // MusicBee's main window, from the API's MB_GetWindowHandle
                FieldInfo handleField = _fieldNameApi != null ? _fieldNameApi.GetType().GetField("MB_GetWindowHandle") : null;
                Delegate handleLookup = handleField != null ? handleField.GetValue(_fieldNameApi) as Delegate : null;
                if (handleLookup != null)
                {
                    object handle = handleLookup.DynamicInvoke();
                    Form main = handle is IntPtr ? Control.FromHandle((IntPtr)handle) as Form : null;
                    if (main == null && handle is IntPtr)
                    {
                        Control root = Control.FromHandle((IntPtr)handle);
                        main = root != null ? root.FindForm() : null;
                    }
                    if (main != null && !forms.Contains(main))
                        forms.Insert(0, main);
                }
            }
            catch (Exception ex)
            {
                PluginLog.Error("find MusicBee main window", ex);
            }
            foreach (Form form in forms)
            {
                if (form.IsDisposed)
                    continue;
                List<ToolStrip> strips = new List<ToolStrip>();
                CollectToolStrips(form, strips);
                List<ToolStripItem> looseItems = new List<ToolStripItem>();
                for (Type type = form.GetType(); type != null && type != typeof(Form); type = type.BaseType)
                    foreach (FieldInfo field in type.GetFields(BindingFlags.Instance | BindingFlags.Public |
                        BindingFlags.NonPublic | BindingFlags.DeclaredOnly))
                    {
                        object value;
                        try { value = field.GetValue(form); }
                        catch { continue; }
                        ToolStrip strip = value as ToolStrip;
                        if (strip != null && !strips.Contains(strip))
                            strips.Add(strip);
                        ToolStripItem item = value as ToolStripItem;
                        if (item != null)
                            looseItems.Add(item);
                    }
                foreach (ToolStrip strip in strips)
                    foreach (ToolStripItem item in strip.Items.Cast<ToolStripItem>().ToList())
                        AddMenuItems(item, string.Empty, seen, paths, result);
                foreach (ToolStripItem item in looseItems)
                    AddMenuItems(item, string.Empty, seen, paths, result);
            }
            return result;
        }

        private static bool _actionScanLogged;

        /// <summary>The entries of the custom button command list: API commands first, then MusicBee's menu commands.</summary>
        internal static List<string> GetMusicBeeActionEntries()
        {
            List<string> entries = new List<string>();
            string[] apiNames = new string[0]; // the API's Command enum only has NavigateTo and BanPicture: not listed
            int menuCount = 0;
            List<string> topLevel = new List<string>();
            try
            {
                foreach (KeyValuePair<string, ToolStripItem> pair in ScanMenuItems())
                {
                    entries.Add("[Menu] " + pair.Key);
                    menuCount++;
                    int colon = pair.Key.IndexOf(':');
                    string top = colon > 0 ? pair.Key.Substring(0, colon) : pair.Key;
                    if (!topLevel.Contains(top))
                        topLevel.Add(top);
                }
            }
            catch (Exception ex)
            {
                PluginLog.Error("scan MusicBee menus", ex);
            }
            if (!_actionScanLogged)
            {
                _actionScanLogged = true;
                PluginLog.Message("custom button commands found in MusicBee's menus: " +
                    menuCount.ToString(CultureInfo.InvariantCulture) + "; top-level menus: " + string.Join(", ", topLevel.ToArray()));
            }
            return entries;
        }

        /// <summary>Runs an entry of the command list: an API command or a click on a MusicBee menu item.</summary>
        internal static bool RunMusicBeeAction(string value)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(value))
                    return false;
                if (value.StartsWith("[Menu] ", StringComparison.Ordinal))
                {
                    string path = value.Substring(7);
                    foreach (KeyValuePair<string, ToolStripItem> pair in ScanMenuItems())
                        if (string.Equals(pair.Key, path, StringComparison.Ordinal))
                        {
                            pair.Value.PerformClick();
                            return true;
                        }
                    return false;
                }
                return InvokeMusicBeeCommand(value.StartsWith("[API] ", StringComparison.Ordinal)
                    ? value.Substring(6) : value);
            }
            catch (Exception ex)
            {
                PluginLog.Error("run MusicBee action " + value, ex);
                return false;
            }
        }

        private static bool TryParseShortcutKey(string token, out byte key)
        {
            key = 0;
            string t = token.Trim();
            if (t.Length == 0)
                return false;
            if (t.Length == 1 && char.IsLetterOrDigit(t[0]))
            {
                key = (byte)char.ToUpperInvariant(t[0]);
                return true;
            }
            switch (t.ToLowerInvariant())
            {
                case "enter": t = "Return"; break;
                case "esc": t = "Escape"; break;
                case "pageup": case "pgup": t = "Prior"; break;
                case "pagedown": case "pgdn": t = "Next"; break;
                case "backspace": t = "Back"; break;
                case "del": t = "Delete"; break;
                case "ins": t = "Insert"; break;
                case "plus": t = "Oemplus"; break;
                case "minus": t = "OemMinus"; break;
            }
            Keys parsed;
            if (!Enum.TryParse(t, true, out parsed) || (int)parsed <= 0 || (int)parsed > 255)
                return false;
            key = (byte)(int)parsed;
            return true;
        }

        /// <summary>Text for a key combination, e.g. Ctrl+Alt+M, as typed into the shortcut box.</summary>
        internal static string FormatShortcut(Keys keyData)
        {
            Keys key = keyData & Keys.KeyCode;
            if (key == Keys.ControlKey || key == Keys.ShiftKey || key == Keys.Menu || key == Keys.None ||
                key == Keys.LWin || key == Keys.RWin)
                return null;
            List<string> parts = new List<string>();
            if ((keyData & Keys.Control) == Keys.Control) parts.Add("Ctrl");
            if ((keyData & Keys.Alt) == Keys.Alt) parts.Add("Alt");
            if ((keyData & Keys.Shift) == Keys.Shift) parts.Add("Shift");
            string name;
            if (key >= Keys.D0 && key <= Keys.D9) name = ((int)key - (int)Keys.D0).ToString(CultureInfo.InvariantCulture);
            else if (key == Keys.Next) name = "PageDown";
            else if (key == Keys.Prior) name = "PageUp";
            else if (key == Keys.Return) name = "Enter";
            else if (key == Keys.Escape) name = "Esc";
            else if (key == Keys.Back) name = "Backspace";
            else name = key.ToString();
            parts.Add(name);
            return string.Join("+", parts);
        }

        /// <summary>Sends a key combination such as "Ctrl+Alt+M" to the active window (MusicBee or a global hotkey).</summary>
        internal static bool SendKeyboardShortcut(string text)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(text))
                    return false;
                List<byte> modifiers = new List<byte>();
                byte key = 0;
                foreach (string token in text.Split('+'))
                {
                    string t = token.Trim().ToLowerInvariant();
                    if (t == "ctrl" || t == "control") modifiers.Add(0x11);
                    else if (t == "alt") modifiers.Add(0x12);
                    else if (t == "shift") modifiers.Add(0x10);
                    else if (t == "win" || t == "windows" || t == "meta") modifiers.Add(0x5B);
                    else if (!TryParseShortcutKey(token, out key))
                        return false;
                }
                if (key == 0)
                    return false;
                const uint KeyUp = 0x0002;
                const uint Extended = 0x0001;
                bool extended = key == 0x25 || key == 0x26 || key == 0x27 || key == 0x28 ||
                    key == 0x21 || key == 0x22 || key == 0x23 || key == 0x24 || key == 0x2D || key == 0x2E;
                foreach (byte modifier in modifiers)
                    keybd_event(modifier, 0, 0, UIntPtr.Zero);
                keybd_event(key, 0, extended ? Extended : 0, UIntPtr.Zero);
                keybd_event(key, 0, (extended ? Extended : 0) | KeyUp, UIntPtr.Zero);
                for (int i = modifiers.Count - 1; i >= 0; i--)
                    keybd_event(modifiers[i], 0, KeyUp, UIntPtr.Zero);
                return true;
            }
            catch (Exception ex)
            {
                PluginLog.Error("send keyboard shortcut " + text, ex);
                return false;
            }
        }
        private MusicBeeApiInterface _api;
        private readonly Dictionary<Control, GradientTheaterPanel> _panels =
            new Dictionary<Control, GradientTheaterPanel>();
        private readonly GradientTheaterSettings _settings = new GradientTheaterSettings();
        private readonly System.Windows.Forms.Timer _audioTimer = new System.Windows.Forms.Timer { Interval = 250 };
        private string _settingsFilePath;
        private string _settingsDirectory;
        private static object _fieldNameApi;

        public PluginInfo Initialise(IntPtr apiInterfacePtr)
        {
            _api = new MusicBeeApiInterface();
            _api.Initialise(apiInterfacePtr);
            _fieldNameApi = _api;
            LoadSettings();
            PluginLog.Initialise(Path.Combine(_settingsDirectory, "Logs"));
            PluginLog.Message("plugin started; log file: " + PluginLog.LogPath);
            if (!string.IsNullOrWhiteSpace(_settingsFilePath) && !File.Exists(_settingsFilePath))
                SaveSettings();
            _audioTimer.Tick += HandleAudioTimerTick;

            return new PluginInfo
            {
                PluginInfoVersion = PluginInfoVersion,
                Type = PluginType.PanelView,
                Name = "SidbaPlayerButtons",
                Description = "SidbaPlayerButtons playback controls.",
                Author = "SidbaPlayerButtons",
                TargetApplication = string.Empty,
                VersionMajor = 1,
                VersionMinor = 0,
                Revision = 0,
                MinInterfaceVersion = MinInterfaceVersion,
                MinApiRevision = MinApiRevision,
                ReceiveNotifications = ReceiveNotificationFlags.PlayerEvents,
                ConfigurationPanelHeight = 0
            };
        }

        public void Close(PluginCloseReason reason)
        {
            _audioTimer.Stop();
            _audioTimer.Tick -= HandleAudioTimerTick;
            _audioTimer.Dispose();
            foreach (KeyValuePair<Control, GradientTheaterPanel> item in _panels)
            {
                item.Key.Disposed -= HandleHostDisposed;
                item.Key.VisibleChanged -= HandleHostVisibilityChanged;
                item.Key.SizeChanged -= HandleHostLayoutChanged;
                item.Value.Dispose();
            }
            _panels.Clear();
        }

        public int OnDockablePanelCreated(Control hostPanel)
        {
            if (hostPanel == null || hostPanel.IsDisposed) return 0;
            if (hostPanel.InvokeRequired)
            {
                hostPanel.Invoke((MethodInvoker)(() => AddTheaterPanel(hostPanel)));
                return 0;
            }
            AddTheaterPanel(hostPanel);
            return 0;
        }

        private void AddTheaterPanel(Control hostPanel)
        {
            if (hostPanel.IsDisposed || _panels.ContainsKey(hostPanel))
                return;

            GradientTheaterPanel panel = new GradientTheaterPanel(_api)
            {
                Dock = DockStyle.Fill,
                Margin = Padding.Empty,
                AutoSize = false,
            };
            panel.SettingsRequested = () => ShowSettings(hostPanel);
            panel.TimeDisplayModeChanged = remaining =>
            {
                _settings.ShowRemainingTime = remaining;
                if (!SaveSettings())
                    MessageBox.Show(hostPanel, "The time display preference could not be saved.",
                        "Save settings", MessageBoxButtons.OK, MessageBoxIcon.Error);
                foreach (GradientTheaterPanel openPanel in _panels.Values)
                    if (!openPanel.IsDisposed)
                        openPanel.ApplySettings(_settings);
            };
            _panels.Add(hostPanel, panel);
            hostPanel.Controls.Add(panel);
            panel.SetSettings(_settings);
            panel.RefreshVolume();
            hostPanel.BackColor = Color.FromArgb(204, 204, 204);
            hostPanel.Disposed += HandleHostDisposed;
            hostPanel.VisibleChanged += HandleHostVisibilityChanged;
            hostPanel.SizeChanged += HandleHostLayoutChanged;
            panel.RefreshTrack(true);
            UpdatePanelVisibility(hostPanel, panel);
            UpdateAudioTimer();
        }

        private void HandleHostDisposed(object sender, EventArgs e)
        {
            Control host = sender as Control;
            if (host == null || !_panels.TryGetValue(host, out GradientTheaterPanel panel))
                return;

            host.Disposed -= HandleHostDisposed;
            host.VisibleChanged -= HandleHostVisibilityChanged;
            host.SizeChanged -= HandleHostLayoutChanged;
            _panels.Remove(host);
            panel.Dispose();
            UpdateAudioTimer();
        }

        private void HandleHostVisibilityChanged(object sender, EventArgs e)
        {
            UpdateAudioTimer();
        }

        private void HandleHostLayoutChanged(object sender, EventArgs e)
        {
            Control host = sender as Control;
            if (host != null && _panels.TryGetValue(host, out GradientTheaterPanel panel))
                UpdatePanelVisibility(host, panel);
        }

        private void UpdatePanelVisibility(Control host, GradientTheaterPanel panel)
        {
            if (host.IsDisposed || panel.IsDisposed)
                return;

            panel.Visible = host.Visible && host.ClientSize.Width > 0 && host.ClientSize.Height > 0;
            if (panel.Visible)
                panel.Invalidate();
            UpdateAudioTimer();
        }

        private void UpdateAudioTimer()
        {
            bool hasVisiblePanel = false;
            foreach (GradientTheaterPanel panel in _panels.Values)
            {
                if (!panel.IsDisposed && panel.Visible)
                {
                    hasVisiblePanel = true;
                    break;
                }
            }

            bool panelVisible = hasVisiblePanel;
            if (panelVisible)
                _audioTimer.Start();
            else
                _audioTimer.Stop();
        }

        private bool IsPlayerPlaying()
        {
            try
            {
                return _api.Player_GetPlayState != null &&
                    _api.Player_GetPlayState() == PlayState.Playing;
            }
            catch (Exception ex)
            {
                TracePluginError("read playback state", ex);
                return false;
            }
        }

        private void HandleAudioTimerTick(object sender, EventArgs e)
        {
            // No full repaint here: each panel only invalidates the few pixels that moved (time labels, progress bar).
            if (!IsPlayerPlaying())
                return;
            foreach (GradientTheaterPanel panel in _panels.Values)
                if (!panel.IsDisposed && panel.Visible)
                    panel.UpdateProgress();
        }

        private void TracePluginError(string operation, Exception ex)
        {
            PluginLog.Error(operation, ex);
        }

        private void TracePluginMessage(string message)
        {
            PluginLog.Message(message);
        }

        public void ReceiveNotification(string sourceFileUrl, NotificationType type)
        {
            if (type == NotificationType.TrackChanged || type == NotificationType.PlayStateChanged ||
                type == NotificationType.NowPlayingArtworkReady)
            {
                bool refreshArtwork = type == NotificationType.TrackChanged ||
                    type == NotificationType.NowPlayingArtworkReady;
                foreach (GradientTheaterPanel panel in new List<GradientTheaterPanel>(_panels.Values))
                    if (!panel.IsDisposed)
                        panel.RefreshTrack(refreshArtwork);
            }
            if (type == NotificationType.VolumeLevelChanged || type == NotificationType.VolumeMuteChanged)
            {
                foreach (GradientTheaterPanel panel in _panels.Values)
                    if (!panel.IsDisposed)
                        panel.RefreshVolume();
            }
            if (type == NotificationType.PlayStateChanged || type == NotificationType.TrackChanged)
                UpdateAudioTimer();
        }

        private void ShowSettings(Control owner)
        {
            Form form = new Form
            {
                Text = "Gradient Theater settings",
                FormBorderStyle = FormBorderStyle.Sizable,
                StartPosition = FormStartPosition.CenterParent,
                ClientSize = new Size(
                    _settings.SettingsWindowWidth > 0 ? _settings.SettingsWindowWidth : 920,
                    _settings.SettingsWindowHeight > 0 ? _settings.SettingsWindowHeight : 700),
                MinimumSize = new Size(700, 500),
                BackColor = Color.FromArgb(244, 244, 247),
                Font = new Font("Segoe UI", 10f),
                MinimizeBox = false,
                MaximizeBox = true,
                ShowInTaskbar = false
            };
            if (_settings.SettingsWindowX != int.MinValue && _settings.SettingsWindowY != int.MinValue)
            {
                Rectangle workingArea = Screen.FromControl(owner).WorkingArea;
                Rectangle bounds = new Rectangle(_settings.SettingsWindowX, _settings.SettingsWindowY,
                    Math.Max(form.MinimumSize.Width, _settings.SettingsWindowWidth),
                    Math.Max(form.MinimumSize.Height, _settings.SettingsWindowHeight));
                bounds.Width = Math.Min(bounds.Width, workingArea.Width);
                bounds.Height = Math.Min(bounds.Height, workingArea.Height);
                bounds.X = Math.Max(workingArea.Left, Math.Min(bounds.X, workingArea.Right - bounds.Width));
                bounds.Y = Math.Max(workingArea.Top, Math.Min(bounds.Y, workingArea.Bottom - bounds.Height));
                form.StartPosition = FormStartPosition.Manual;
                form.Bounds = bounds;
            }
            bool reopenSettingsAfterLoad = false;
            using (form)
            using (TabControl tabs = new TabControl { Dock = DockStyle.Fill, Padding = new Point(14, 6) })
            using (Panel footer = new Panel { Dock = DockStyle.Bottom, Height = 62, BackColor = Color.White })
            {
                form.FormClosing += delegate
                {
                    Rectangle bounds = form.WindowState == FormWindowState.Normal
                        ? form.Bounds : form.RestoreBounds;
                    _settings.SettingsWindowX = bounds.X;
                    _settings.SettingsWindowY = bounds.Y;
                    _settings.SettingsWindowWidth = bounds.Width;
                    _settings.SettingsWindowHeight = bounds.Height;
                    SaveSettings();
                };
                Panel playerPage = CreateSettingsPage(tabs, "Player controls", true);
                FlowLayoutPanel[] playerColumns = (FlowLayoutPanel[])playerPage.Tag;
                FlowLayoutPanel playerCards = playerColumns[0];
                FlowLayoutPanel playerRight = playerColumns[1];

                Panel playerControlSpacing = CreateSlider(_settings.PlayerControlSpacing, 0, 80, "px", 1);
                Panel playerBarProgressSpacing = CreateSlider(_settings.PlayerBarProgressSpacing, 0, 100, "px", 1);
                Panel playerControlsOffsetX = CreateSlider(_settings.PlayerControlsHorizontalOffset, -600, 600, "px", 5);
                Panel playerControlsOffsetY = CreateSlider(_settings.PlayerControlsVerticalOffset, -150, 150, "px", 2);
                ComboBox playerButtonStyle = new ComboBox
                {
                    DropDownStyle = ComboBoxStyle.DropDownList,
                    Width = 220,
                    Items = { "Flat (standard)", "Neumorphic (soft shadows)", "Icons only (no button)" },
                    SelectedIndex = Math.Max(0, Math.Min(2, _settings.PlayerBarButtonStyle))
                };
                Panel neumorphDistance = CreateSlider(_settings.PlayerBarNeumorphDistance, 2, 20, "px", 1);
                Panel iconRoundness = CreateSlider(_settings.PlayerBarIconRoundness, 0, 100, "%", 5);
                Panel neumorphStrength = CreateSlider(_settings.PlayerBarNeumorphStrength, 10, 100, "%", 5);
                FlowLayoutPanel playerLayoutEditor = CreatePlayerLayoutEditor();
                Button deletePluginLog = new Button { Text = "Delete plugin log", Width = 125, Height = 30 };
                deletePluginLog.Click += delegate
                {
                    if (MessageBox.Show("Delete the Gradient Theater plugin log and its rotated archive?",
                        "Delete plugin log", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                        return;
                    try
                    {
                        PluginLog.Delete();
                        deletePluginLog.Text = "Plugin log deleted";
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Could not delete the plugin log:\n" + ex.Message,
                            "Delete plugin log", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                };
                CheckBox loggingEnabled = CreateSettingCheckBox("Enable plugin log", _settings.LoggingEnabled);
                FlowLayoutPanel logRow = new FlowLayoutPanel { AutoSize = true, WrapContents = false, Margin = Padding.Empty };
                logRow.Controls.Add(loggingEnabled);
                logRow.Controls.Add(deletePluginLog);
                MetadataTagOption[] trackInfoTags = CreateTrackInfoTagOptions();
                Action trackInfoTagsChanged = delegate { };
                FlowLayoutPanel trackInfoTagRows = CreateTrackInfoTagCard(
                    playerRight, "Progress bar track info tags", trackInfoTags, _settings.TrackInfoTags, _settings.TrackInfoTag,
                    () => trackInfoTagsChanged());
                Button backgroundTop = CreateColorButton(Color.FromArgb(_settings.BackgroundTopArgb));
                Button backgroundBottom = CreateColorButton(Color.FromArgb(_settings.BackgroundBottomArgb));
                CheckBox backgroundMiddleOn = CreateSettingCheckBox("Use", _settings.BackgroundMiddleEnabled);
                Button backgroundMiddle = CreateColorButton(Color.FromArgb(_settings.BackgroundMiddleArgb));
                AddSettingsCard(playerRight, "Background", new[] {
                    new KeyValuePair<string, Control>(null, CreateSettingsGroup("Background gradient", new[] {
                        new KeyValuePair<string, Control>("Top color", backgroundTop),
                        new KeyValuePair<string, Control>("Middle color", CreateMiddleRow(backgroundMiddleOn, backgroundMiddle)),
                        new KeyValuePair<string, Control>("Bottom color", backgroundBottom)
                    }, 34, 46f))
                });
                AddSettingsCard(playerCards, "Player controls", new[] {
                    new KeyValuePair<string, Control>("Button style (all buttons)", playerButtonStyle),
                    new KeyValuePair<string, Control>("Shadow distance", neumorphDistance),
                    new KeyValuePair<string, Control>("Icon roundness (0 = sharp, 100 = soft)", iconRoundness),
                    new KeyValuePair<string, Control>("Shadow strength", neumorphStrength),
                    new KeyValuePair<string, Control>("Spacing between buttons", playerControlSpacing),
                    new KeyValuePair<string, Control>("Spacing between buttons and progress bar", playerBarProgressSpacing),
                    new KeyValuePair<string, Control>("Horizontal offset", playerControlsOffsetX),
                    new KeyValuePair<string, Control>("Vertical offset", playerControlsOffsetY)
                });
                AddSettingsCard(playerCards, "Buttons (click to configure; drag to reorder)",
                    new[] { new KeyValuePair<string, Control>(null, playerLayoutEditor) });
                Button progressSettings = new Button
                {
                    Text = "Configure progress bar...",
                    AutoSize = true,
                    MinimumSize = new Size(190, 34),
                    Margin = new Padding(0, 4, 0, 4)
                };
                progressSettings.Click += delegate { ShowProgressBarSettings(); };
                AddSettingsCard(playerCards, "Progress bar", new[] {
                    new KeyValuePair<string, Control>(null, progressSettings)
                });
                AddSettingsCard(playerRight, "Plugin log", new[] {
                    new KeyValuePair<string, Control>("Log file", logRow)
                });

                Button load = new Button { Text = "Load settings...", Width = 118, Height = 32, Anchor = AnchorStyles.Left | AnchorStyles.Top };
                Button cancel = new Button { Text = "Close", DialogResult = DialogResult.Cancel, Width = 92, Height = 32, Anchor = AnchorStyles.Right | AnchorStyles.Top };
                Button save = new Button { Text = "Save settings", Width = 120, Height = 32, Anchor = AnchorStyles.Right | AnchorStyles.Top, BackColor = Color.FromArgb(45, 93, 160), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
                Label saveStatus = new Label
                {
                    AutoSize = false,
                    AutoEllipsis = true,
                    ForeColor = Color.FromArgb(70, 120, 80),
                    Location = new Point(144, 15),
                    Size = new Size(520, 32),
                    TextAlign = ContentAlignment.MiddleLeft
                };
                ToolTip settingsLocationTip = new ToolTip();
                form.Disposed += delegate { settingsLocationTip.Dispose(); };
                load.Location = new Point(14, 15);
                cancel.Location = new Point(footer.ClientSize.Width - 230, 15);
                save.Location = new Point(footer.ClientSize.Width - 128, 15);
                footer.Controls.Add(load);
                footer.Controls.Add(saveStatus);
                footer.Controls.Add(cancel);
                footer.Controls.Add(save);
                footer.Resize += delegate
                {
                    cancel.Location = new Point(footer.ClientSize.Width - 230, 15);
                    save.Location = new Point(footer.ClientSize.Width - 128, 15);
                };

                form.Controls.Add(tabs);
                form.Controls.Add(footer);
                form.CancelButton = cancel;
                Action<bool> updateSaveStatus = delegate(bool saved)
                {
                    if (saved)
                    {
                        saveStatus.ForeColor = Color.FromArgb(70, 120, 80);
                        saveStatus.Text = "Saved: " + _settingsFilePath;
                        settingsLocationTip.SetToolTip(saveStatus, _settingsFilePath);
                    }
                    else
                    {
                        saveStatus.ForeColor = Color.FromArgb(180, 55, 55);
                        saveStatus.Text = "Could not save settings; check the MusicBee log";
                    }
                };

                Action applyControls = delegate
                {
                    _settings.LoggingEnabled = loggingEnabled.Checked;
                    PluginLog.Enabled = _settings.LoggingEnabled;
                    _settings.PlayerControlSpacing = SliderValue(playerControlSpacing);
                    _settings.PlayerBarProgressSpacing = SliderValue(playerBarProgressSpacing);
                    _settings.PlayerControlsHorizontalOffset = SliderValue(playerControlsOffsetX);
                    _settings.PlayerControlsVerticalOffset = SliderValue(playerControlsOffsetY);
                    _settings.PlayerBarButtonStyle = Math.Max(0, playerButtonStyle.SelectedIndex);
                    _settings.PlayerBarNeumorphDistance = SliderValue(neumorphDistance);
                    _settings.PlayerBarIconRoundness = SliderValue(iconRoundness);
                    _settings.PlayerBarNeumorphStrength = SliderValue(neumorphStrength);
                    _settings.BackgroundTopArgb = ((Color)backgroundTop.Tag).ToArgb();
                    _settings.BackgroundBottomArgb = ((Color)backgroundBottom.Tag).ToArgb();
                    _settings.BackgroundMiddleEnabled = backgroundMiddleOn.Checked;
                    _settings.BackgroundMiddleArgb = ((Color)backgroundMiddle.Tag).ToArgb();
                    int[] selectedTrackInfoTags = ReadTrackInfoTags(trackInfoTagRows);
                    _settings.TrackInfoTags = string.Join(",", selectedTrackInfoTags);
                    if (selectedTrackInfoTags.Length > 0)
                        _settings.TrackInfoTag = selectedTrackInfoTags[0];
                    foreach (KeyValuePair<Control, GradientTheaterPanel> item in _panels)
                        item.Value.ApplySettings(_settings);
                    UpdatePlayerLayoutEditor(playerLayoutEditor);
                    updateSaveStatus(SaveSettings());
                };
                trackInfoTagsChanged = applyControls;
                save.Click += delegate
                {
                    applyControls();
                    SaveSettingsAs(form);
                };
                load.Click += delegate
                {
                    using (OpenFileDialog dialog = new OpenFileDialog
                    {
                        Title = "Load Gradient Theater settings",
                        Filter = "Settings profiles (*.profile)|*.profile|Settings files (*.settings;*.txt)|*.settings;*.txt|All files (*.*)|*.*",
                        CheckFileExists = true,
                        Multiselect = false,
                        InitialDirectory = Path.Combine(_settingsDirectory, "Profiles")
                    })
                    {
                        if (dialog.ShowDialog(form) != DialogResult.OK)
                            return;

                        GradientTheaterSettings beforeLoad = _settings.Copy();
                        CopySettings(new GradientTheaterSettings(), _settings);
                        if (!LoadSettings(dialog.FileName))
                        {
                            CopySettings(beforeLoad, _settings);
                            MessageBox.Show(form, "Could not load the selected settings file.",
                                "Load settings", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                        foreach (KeyValuePair<Control, GradientTheaterPanel> item in _panels)
                            if (!item.Value.IsDisposed)
                                item.Value.ApplySettings(_settings);
                        if (!SaveSettings())
                            MessageBox.Show(form, "The selected settings were loaded, but could not be saved to the active settings location.",
                                "Save settings", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        reopenSettingsAfterLoad = true;
                        form.DialogResult = DialogResult.Abort;
                    }
                };
                Panel[] settingsSliders = new[] { playerBarProgressSpacing, playerControlsOffsetX, playerControlsOffsetY, neumorphDistance,
                    iconRoundness, neumorphStrength };
                foreach (Panel slider in settingsSliders)
                    ((TrackBar)slider.Tag).ValueChanged += delegate { applyControls(); };
                ((TrackBar)playerControlSpacing.Tag).ValueChanged += delegate
                {
                    int spacing = SliderValue(playerControlSpacing);
                    for (int i = 0; i < _settings.PlayerControlElementSpacing.Length; i++)
                        _settings.PlayerControlElementSpacing[i] = spacing;
                    applyControls();
                };
                backgroundTop.Click += delegate
                {
                    ChooseColor(backgroundTop);
                    applyControls();
                };
                backgroundBottom.Click += delegate
                {
                    ChooseColor(backgroundBottom);
                    applyControls();
                };
                backgroundMiddleOn.CheckedChanged += delegate { applyControls(); };
                backgroundMiddle.Click += delegate
                {
                    ChooseColor(backgroundMiddle);
                    applyControls();
                };
                loggingEnabled.CheckedChanged += delegate { applyControls(); };
                playerButtonStyle.SelectedIndexChanged += delegate { applyControls(); };

                form.ShowDialog(owner);
            }
            if (reopenSettingsAfterLoad && !owner.IsDisposed && owner.IsHandleCreated)
                owner.BeginInvoke(new Action(() => ShowSettings(owner)));
        }

        private void ShowPlayerButtonSettings(int action)
        {
            // live preview: changes are applied while the dialog is open; Cancel restores this snapshot
            GradientTheaterSettings snapshot = _settings.Copy();
            int settingIndex = PlayerControlSettingIndices[action];
            string[] stateNames = GetPlayerControlStateNames(action);
            // 9 rows of 46 px (spacing row 52) + padding + footer, plus the state-icon list when there is one.
            bool isCustom = IsCustomButtonElement(action);
            int customIndex = action - 14;
            int dialogHeight = 590 + (stateNames.Length > 0 ? Math.Max(42, stateNames.Length * 36) : 0) +
                (isCustom ? 3 * 46 + 20 : 0) + (action == 10 ? 12 * 46 : 0) + (action == 1 ? 4 * 46 : 0) + OnColorSlots(action).Length * 46 + 46;
            using (Form dialog = new Form
            {
                AutoScaleDimensions = new SizeF(96f, 96f),
                AutoScaleMode = AutoScaleMode.Dpi,
                Text = (isCustom ? LayoutElementLabel(action) : PlayerControlNames[action]) + " settings",
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                ClientSize = new Size(620, dialogHeight),
                MinimumSize = new Size(620, dialogHeight),
                MaximizeBox = false,
                MinimizeBox = false,
                ShowInTaskbar = false,
                BackColor = Color.FromArgb(244, 244, 247),
                Font = new Font("Segoe UI", 10f)
            })
            using (TableLayoutPanel layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(16),
                AutoScroll = true,
                ColumnCount = 2,
                RowCount = 8
            })
            using (Panel footer = new Panel { Dock = DockStyle.Bottom, Height = 64, BackColor = Color.White })
            {
                layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180));
                layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
                for (int i = 0; i < 7; i++)
                    layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));
                layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

                CheckBox visible = CreateSettingCheckBox("Visible", _settings.PlayerControlButtonVisible[action]);
                Panel size = CreateSlider(_settings.PlayerControlButtonSizes[settingIndex], 20, 100, "px", 2);
                Panel shape = CreateSlider(_settings.PlayerControlCornerPercents[settingIndex], 0, 100, "% round", 5);
                Panel squareCornerRadius = CreateSlider(
                    _settings.PlayerControlSquareCornerRadii[settingIndex], 0, 50, "px", 1);
                Panel icon = CreateSlider(_settings.PlayerControlIconPercents[settingIndex], 20, 80, "% size", 5);
                Panel iconX = CreateSlider(_settings.PlayerControlIconOffsetX[settingIndex], -50, 50, "px", 2);
                Panel iconY = CreateSlider(_settings.PlayerControlIconOffsetY[settingIndex], -50, 50, "px", 2);
                Panel spacing = CreateSpacingSelector(_settings.PlayerControlElementSpacing[action]);
                TextBox[] stateIconPaths = new TextBox[stateNames.Length];
                FlowLayoutPanel stateIconEditors = new FlowLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    FlowDirection = FlowDirection.TopDown,
                    WrapContents = false,
                    AutoScroll = true,
                    Height = stateNames.Length * 36
                };
                for (int state = 0; state < stateNames.Length; state++)
                {
                    int selectedState = state;
                    int iconIndex = action * 3 + state;
                    Panel iconRow = new Panel { Width = 340, Height = 32, Margin = new Padding(0, 0, 0, 3) };
                    TextBox iconPath = new TextBox
                    {
                        Text = _settings.PlayerControlStateCustomIcons[iconIndex],
                        Location = new Point(0, 3),
                        Width = 230,
                        ReadOnly = true,
                        Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right
                    };
                    Button chooseStateIcon = new Button
                    {
                        Text = stateNames[state] + "...",
                        Location = new Point(235, 1),
                        Width = 95,
                        Height = 28,
                        Anchor = AnchorStyles.Top | AnchorStyles.Right
                    };
                    chooseStateIcon.Click += delegate
                    {
                        using (OpenFileDialog iconDialog = new OpenFileDialog
                        {
                            Title = "Choose icon for " + stateNames[selectedState],
                            Filter = "Image files (*.png;*.jpg;*.jpeg;*.bmp;*.gif)|*.png;*.jpg;*.jpeg;*.bmp;*.gif|All files (*.*)|*.*",
                            CheckFileExists = true,
                            Multiselect = false
                        })
                            if (iconDialog.ShowDialog(dialog) == DialogResult.OK)
                                iconPath.Text = iconDialog.FileName;
                    };
                    iconRow.Resize += delegate
                    {
                        iconPath.Width = Math.Max(100, iconRow.ClientSize.Width - chooseStateIcon.Width - 8);
                        chooseStateIcon.Location = new Point(iconRow.ClientSize.Width - chooseStateIcon.Width, 1);
                    };
                    iconRow.Controls.Add(iconPath);
                    iconRow.Controls.Add(chooseStateIcon);
                    stateIconEditors.Controls.Add(iconRow);
                    stateIconPaths[state] = iconPath;
                }
                TextBox customIconPath = new TextBox
                {
                    Text = _settings.PlayerControlCustomIcons[action],
                    Dock = DockStyle.Fill,
                    ReadOnly = true
                };
                Button chooseIcon = new Button { Text = "Choose...", Width = 90, Dock = DockStyle.Right };
                chooseIcon.Click += delegate
                {
                    using (OpenFileDialog iconDialog = new OpenFileDialog
                    {
                        Title = "Choose a button icon",
                        Filter = "Image files (*.png;*.jpg;*.jpeg;*.bmp;*.gif)|*.png;*.jpg;*.jpeg;*.bmp;*.gif|All files (*.*)|*.*",
                        CheckFileExists = true,
                        Multiselect = false
                    })
                        if (iconDialog.ShowDialog(dialog) == DialogResult.OK)
                            customIconPath.Text = iconDialog.FileName;
                };
                Panel customIconRow = new Panel { Dock = DockStyle.Fill };
                Button clearIcon = new Button { Text = "Clear", Width = 70, Dock = DockStyle.Right };
                clearIcon.Click += delegate { customIconPath.Clear(); };
                customIconRow.Controls.Add(customIconPath);
                customIconRow.Controls.Add(chooseIcon);
                customIconRow.Controls.Add(clearIcon);
                List<Control> editorList = new List<Control>();
                List<string> labelList = new List<string>();
                TextBox customName = null;
                ComboBox actionType = null;
                TextBox shortcutBox = null;
                bool removeRequested = false;
                if (isCustom)
                {
                    customName = new TextBox
                    {
                        Text = _settings.CustomButtonNames[customIndex],
                        Dock = DockStyle.Fill,
                        MaxLength = 40
                    };
                    actionType = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill };
                    actionType.Items.AddRange(new object[] { "Nothing", "Keyboard shortcut" });
                    actionType.SelectedIndex = _settings.CustomButtonActionTypes[customIndex] == 1 ? 1 : 0;
                    shortcutBox = new TextBox
                    {
                        Dock = DockStyle.Fill,
                        ReadOnly = true,
                        BackColor = Color.White,
                        Text = _settings.CustomButtonActionTypes[customIndex] == 1
                            ? _settings.CustomButtonActionValues[customIndex] : string.Empty
                    };
                    shortcutBox.KeyDown += delegate(object sender, KeyEventArgs e)
                    {
                        string text = Plugin.FormatShortcut(e.KeyData);
                        e.Handled = true;
                        e.SuppressKeyPress = true;
                        if (text != null)
                            shortcutBox.Text = text;
                    };
                    Button clearShortcut = new Button { Text = "Clear", Width = 70, Dock = DockStyle.Right };
                    clearShortcut.Click += delegate { shortcutBox.Clear(); };
                    Panel shortcutRow = new Panel { Dock = DockStyle.Fill };
                    shortcutRow.Controls.Add(shortcutBox);
                    shortcutRow.Controls.Add(clearShortcut);
                    ComboBox typeBox = actionType;
                    Action updateActionRows = delegate
                    {
                        shortcutRow.Enabled = typeBox.SelectedIndex == 1;
                    };
                    actionType.SelectedIndexChanged += delegate { updateActionRows(); };
                    updateActionRows();
                    editorList.Add(customName);
                    labelList.Add("Button name (hover text)");
                    editorList.Add(actionType);
                    labelList.Add("When clicked");
                    editorList.Add(shortcutRow);
                    labelList.Add("Keyboard shortcut (click, then press keys)");
                }
                editorList.AddRange(new Control[] { visible, size, shape, squareCornerRadius, icon, iconX, iconY, spacing, customIconRow });
                labelList.AddRange(new[] { "Show this button", "Button size", "Button roundness",
                    "Square corner radius", "Icon size", "Icon horizontal offset", "Icon vertical offset",
                    "Spacing after this item (px)", "Custom icon file" });
                // toggle buttons: the face colour while the button is on
                int[] onColorSlots = OnColorSlots(action);
                string[] onColorLabels = action == 7 ? new[] { "Button colour: shuffle on", "Button colour: Auto-DJ" }
                    : action == 8 ? new[] { "Button colour: repeat all", "Button colour: repeat one" }
                    : new[] { "Button colour when on" };
                Button[] onColorButtons = new Button[onColorSlots.Length];
                for (int slot = 0; slot < onColorSlots.Length; slot++)
                {
                    onColorButtons[slot] = CreateColorButton(Color.FromArgb(255,
                        Color.FromArgb(_settings.PlayerControlOnColors[onColorSlots[slot]])));
                    editorList.Add(onColorButtons[slot]);
                    labelList.Add(onColorLabels[Math.Min(slot, onColorLabels.Length - 1)]);
                }
                // normal face colour of this button (Default = the automatic look of the button style)
                bool faceCustom = _settings.PlayerControlFaceColors[settingIndex] != 0;
                Button faceColorButton = CreateColorButton(faceCustom
                    ? Color.FromArgb(255, Color.FromArgb(_settings.PlayerControlFaceColors[settingIndex]))
                    : Color.FromArgb(224, 224, 224));
                Button faceColorDefault = new Button { Text = "Default", Width = 80, Height = 30 };
                Action updateFaceColorText = delegate
                {
                    faceColorButton.Text = faceCustom ? "Choose color" : "Default colour";
                    faceColorDefault.Enabled = faceCustom;
                };
                updateFaceColorText();
                FlowLayoutPanel faceColorRow = new FlowLayoutPanel
                {
                    AutoSize = true,
                    WrapContents = false,
                    FlowDirection = FlowDirection.LeftToRight,
                    Anchor = AnchorStyles.Right
                };
                faceColorRow.Controls.Add(faceColorButton);
                faceColorRow.Controls.Add(faceColorDefault);
                editorList.Add(faceColorRow);
                labelList.Add("Button colour");
                if (stateNames.Length > 0)
                {
                    editorList.Add(stateIconEditors);
                    labelList.Add("State-specific icons");
                }
                Panel artworkSize = null;
                Panel artworkOffsetX = null;
                Panel artworkOffsetY = null;
                Panel artworkCorner = null;
                ComboBox artworkStyle = null;
                Panel artworkDistance = null;
                Panel artworkBorderWidth = null;
                Panel artworkInsideWidth = null;
                Panel artworkInsideStrength = null;
                Button artworkBorderTop = null;
                Button artworkBorderBottom = null;
                Button artworkBorderMiddle = null;
                CheckBox artworkBorderMiddleOn = null;
                Panel playOffsetX = null;
                Panel playOffsetY = null;
                Panel pauseOffsetX = null;
                Panel pauseOffsetY = null;
                if (action == 1)
                {
                    playOffsetX = CreateSlider(_settings.PlayIconOffsetX, -30, 30, "px", 1);
                    playOffsetY = CreateSlider(_settings.PlayIconOffsetY, -30, 30, "px", 1);
                    pauseOffsetX = CreateSlider(_settings.PauseIconOffsetX, -30, 30, "px", 1);
                    pauseOffsetY = CreateSlider(_settings.PauseIconOffsetY, -30, 30, "px", 1);
                    editorList.AddRange(new Control[] { playOffsetX, playOffsetY, pauseOffsetX, pauseOffsetY });
                    labelList.AddRange(new[] { "Play icon horizontal centring", "Play icon vertical centring",
                        "Pause icon horizontal centring", "Pause icon vertical centring" });
                }
                if (action == 10)
                {
                    artworkSize = CreateSlider(_settings.ArtworkPopupSize, 200, 3000, "px", 50);
                    artworkOffsetX = CreateSlider(_settings.ArtworkPopupOffsetX, -1500, 1500, "px", 10);
                    artworkOffsetY = CreateSlider(_settings.ArtworkPopupOffsetY, -1000, 1000, "px", 10);
                    artworkCorner = CreateSlider(_settings.ArtworkPopupCorner, 0, 300, "px", 2);
                    artworkStyle = new ComboBox
                    {
                        DropDownStyle = ComboBoxStyle.DropDownList,
                        Width = 220,
                        Items = { "Flat (standard)", "Neumorphic", "Neumorphic w/ inside" },
                        SelectedIndex = Math.Max(0, Math.Min(2, _settings.ArtworkPopupStyle))
                    };
                    artworkDistance = CreateSlider(_settings.ArtworkPopupNeumorphDistance, 2, 30, "px", 1);
                    artworkBorderWidth = CreateSlider(_settings.ArtworkPopupBorderWidth, 0, 80, "px", 1);
                    artworkInsideWidth = CreateSlider(_settings.ArtworkPopupInsideWidth, 2, 150, "px", 2);
                    artworkInsideStrength = CreateSlider(_settings.ArtworkPopupInsideStrength, 10, 100, "%", 5);
                    artworkBorderTop = CreateColorButton(Color.FromArgb(_settings.ArtworkPopupBorderTopArgb));
                    artworkBorderBottom = CreateColorButton(Color.FromArgb(_settings.ArtworkPopupBorderBottomArgb));
                    artworkBorderMiddleOn = CreateSettingCheckBox("Use", _settings.ArtworkPopupBorderMiddleEnabled);
                    artworkBorderMiddle = CreateColorButton(Color.FromArgb(_settings.ArtworkPopupBorderMiddleArgb));
                    editorList.AddRange(new Control[] { artworkSize, artworkOffsetX, artworkOffsetY, artworkCorner,
                        artworkStyle, artworkDistance, artworkInsideWidth, artworkInsideStrength, artworkBorderWidth,
                        artworkBorderTop, CreateMiddleRow(artworkBorderMiddleOn, artworkBorderMiddle), artworkBorderBottom });
                    labelList.AddRange(new[] { "Pop-up size (longest side)", "Pop-up horizontal offset",
                        "Pop-up vertical offset", "Pop-up corner radius", "Pop-up style", "Shadow distance",
                        "Inside shadow width", "Inside shadow strength", "Border width", "Border top color", "Border middle color", "Border bottom color" });
                }
                Control[] editors = editorList.ToArray();
                string[] labels = labelList.ToArray();
                layout.RowCount = editors.Length;
                layout.RowStyles.Clear();
                for (int i = 0; i < editors.Length; i++)
                {
                    int rowHeight = editors[i] == stateIconEditors ? Math.Max(42, stateNames.Length * 36) :
                        editors[i] == spacing ? 52 : 46;
                    layout.RowStyles.Add(new RowStyle(SizeType.Absolute, rowHeight));
                    layout.Controls.Add(new Label
                    {
                        Text = labels[i],
                        Dock = DockStyle.Fill,
                        TextAlign = ContentAlignment.MiddleLeft
                    }, 0, i);
                    layout.Controls.Add(editors[i], 1, i);
                }
                squareCornerRadius.Enabled = SliderValue(shape) == 0;
                ((TrackBar)shape.Tag).ValueChanged += delegate
                {
                    squareCornerRadius.Enabled = SliderValue(shape) == 0;
                };

                Button save = new Button { Text = "Save", DialogResult = DialogResult.OK, Width = 90 };
                Button cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, Width = 90 };
                LayoutDialogFooter(footer, save, cancel);
                if (isCustom)
                {
                    Button remove = new Button { Text = "Remove this button", Width = 150, Dock = DockStyle.Left };
                    remove.Click += delegate
                    {
                        if (MessageBox.Show(dialog, "Remove this custom button?", "Custom button",
                            MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                            return;
                        removeRequested = true;
                        dialog.DialogResult = DialogResult.OK;
                    };
                    footer.Controls.Add(remove);
                }
                dialog.Controls.Add(layout);
                dialog.Controls.Add(footer);
                dialog.AcceptButton = save;
                dialog.CancelButton = cancel;
                FitDialogToScreen(dialog);

                // ---- live preview: write the controls into the settings and repaint on every change
                Action previewApply = null;
                previewApply = delegate
                {
                    if (isCustom)
                    {
                        _settings.CustomButtonNames[customIndex] = customName.Text.Trim();
                        _settings.CustomButtonActionTypes[customIndex] = actionType.SelectedIndex;
                        _settings.CustomButtonActionValues[customIndex] = actionType.SelectedIndex == 1
                            ? shortcutBox.Text : string.Empty;
                    }
                    if (artworkSize != null)
                    {
                        _settings.ArtworkPopupSize = SliderValue(artworkSize);
                        _settings.ArtworkPopupOffsetX = SliderValue(artworkOffsetX);
                        _settings.ArtworkPopupOffsetY = SliderValue(artworkOffsetY);
                        _settings.ArtworkPopupCorner = SliderValue(artworkCorner);
                        _settings.ArtworkPopupStyle = Math.Max(0, artworkStyle.SelectedIndex);
                        _settings.ArtworkPopupNeumorphDistance = SliderValue(artworkDistance);
                        _settings.ArtworkPopupBorderWidth = SliderValue(artworkBorderWidth);
                        _settings.ArtworkPopupInsideWidth = SliderValue(artworkInsideWidth);
                        _settings.ArtworkPopupInsideStrength = SliderValue(artworkInsideStrength);
                        _settings.ArtworkPopupBorderTopArgb = ((Color)artworkBorderTop.Tag).ToArgb();
                        _settings.ArtworkPopupBorderBottomArgb = ((Color)artworkBorderBottom.Tag).ToArgb();
                        _settings.ArtworkPopupBorderMiddleEnabled = artworkBorderMiddleOn.Checked;
                        _settings.ArtworkPopupBorderMiddleArgb = ((Color)artworkBorderMiddle.Tag).ToArgb();
                    }
                    _settings.PlayerControlButtonVisible[action] = visible.Checked;
                    _settings.PlayerControlButtonSizes[settingIndex] = SliderValue(size);
                    _settings.PlayerControlCornerPercents[settingIndex] = SliderValue(shape);
                    _settings.PlayerControlSquareCornerRadii[settingIndex] = SliderValue(squareCornerRadius);
                    _settings.PlayerControlIconPercents[settingIndex] = SliderValue(icon);
                    _settings.PlayerControlIconOffsetX[settingIndex] = SliderValue(iconX);
                    _settings.PlayerControlIconOffsetY[settingIndex] = SliderValue(iconY);
                    _settings.PlayerControlElementSpacing[action] = SliderValue(spacing);
                    for (int slot = 0; slot < onColorSlots.Length; slot++)
                        _settings.PlayerControlOnColors[onColorSlots[slot]] = ((Color)onColorButtons[slot].Tag).ToArgb();
                    _settings.PlayerControlFaceColors[settingIndex] = faceCustom ? ((Color)faceColorButton.Tag).ToArgb() : 0;
                    if (playOffsetX != null)
                    {
                        _settings.PlayIconOffsetX = SliderValue(playOffsetX);
                        _settings.PlayIconOffsetY = SliderValue(playOffsetY);
                        _settings.PauseIconOffsetX = SliderValue(pauseOffsetX);
                        _settings.PauseIconOffsetY = SliderValue(pauseOffsetY);
                    }
                    foreach (GradientTheaterPanel panel in _panels.Values)
                        if (!panel.IsDisposed)
                            panel.ApplySettings(_settings);
                };
                foreach (Panel slider in new[] { size, shape, squareCornerRadius, icon, iconX, iconY, spacing,
                    artworkSize, artworkOffsetX, artworkOffsetY, artworkCorner, artworkDistance,
                    artworkInsideWidth, artworkInsideStrength, artworkBorderWidth,
                    playOffsetX, playOffsetY, pauseOffsetX, pauseOffsetY })
                    if (slider != null)
                        ((TrackBar)slider.Tag).ValueChanged += delegate { previewApply(); };
                visible.CheckedChanged += delegate { previewApply(); };
                faceColorButton.Click += delegate
                {
                    ChooseColor(faceColorButton);
                    faceCustom = true;
                    updateFaceColorText();
                    previewApply();
                };
                faceColorDefault.Click += delegate
                {
                    faceCustom = false;
                    updateFaceColorText();
                    previewApply();
                };
                foreach (Button onColorButton in onColorButtons)
                {
                    Button pickedOn = onColorButton;
                    pickedOn.Click += delegate
                    {
                        ChooseColor(pickedOn);
                        previewApply();
                    };
                }
                if (artworkStyle != null)
                {
                    artworkStyle.SelectedIndexChanged += delegate { previewApply(); };
                    artworkBorderMiddleOn.CheckedChanged += delegate { previewApply(); };
                    foreach (Button colorButton in new[] { artworkBorderTop, artworkBorderMiddle, artworkBorderBottom })
                    {
                        Button picked = colorButton;
                        picked.Click += delegate
                        {
                            ChooseColor(picked);
                            previewApply();
                        };
                    }
                }
                if (isCustom)
                {
                    customName.TextChanged += delegate { previewApply(); };
                    actionType.SelectedIndexChanged += delegate { previewApply(); };
                    shortcutBox.TextChanged += delegate { previewApply(); };
                }

                Control owner = _panels.Keys.FirstOrDefault();
                if (dialog.ShowDialog(owner) != DialogResult.OK)
                {
                    // cancelled: put everything back the way it was when the dialog opened
                    CopySettings(snapshot, _settings);
                    foreach (GradientTheaterPanel panel in _panels.Values)
                        if (!panel.IsDisposed)
                            panel.ApplySettings(_settings);
                    return;
                }

                if (isCustom && removeRequested)
                {
                    _settings.CustomButtonExists[customIndex] = false;
                    _settings.PlayerControlButtonVisible[action] = false;
                    _settings.CustomButtonActionTypes[customIndex] = 0;
                    _settings.CustomButtonActionValues[customIndex] = string.Empty;
                    _settings.CustomButtonNames[customIndex] = string.Empty;
                    _settings.PlayerControlCustomIcons[action] = string.Empty;
                    ApplyItemSettings("custom button");
                    foreach (GradientTheaterPanel panel in _panels.Values)
                        if (!panel.IsDisposed)
                            panel.ReloadCustomButtonIcons();
                    return;
                }

                string customIcon = customIconPath.Text;
                customIcon = SaveCustomPlayerIcon(customIcon, action, -1, dialog);
                if (customIcon == null)
                    return;
                if (isCustom)
                {
                    _settings.CustomButtonNames[customIndex] = customName.Text.Trim();
                    _settings.CustomButtonActionTypes[customIndex] = actionType.SelectedIndex;
                    _settings.CustomButtonActionValues[customIndex] = actionType.SelectedIndex == 1
                        ? shortcutBox.Text
                        : string.Empty;
                }
                if (artworkSize != null)
                {
                    _settings.ArtworkPopupSize = SliderValue(artworkSize);
                    _settings.ArtworkPopupOffsetX = SliderValue(artworkOffsetX);
                    _settings.ArtworkPopupOffsetY = SliderValue(artworkOffsetY);
                    _settings.ArtworkPopupCorner = SliderValue(artworkCorner);
                    _settings.ArtworkPopupStyle = Math.Max(0, artworkStyle.SelectedIndex);
                    _settings.ArtworkPopupNeumorphDistance = SliderValue(artworkDistance);
                    _settings.ArtworkPopupBorderWidth = SliderValue(artworkBorderWidth);
                    _settings.ArtworkPopupInsideWidth = SliderValue(artworkInsideWidth);
                    _settings.ArtworkPopupInsideStrength = SliderValue(artworkInsideStrength);
                    _settings.ArtworkPopupBorderTopArgb = ((Color)artworkBorderTop.Tag).ToArgb();
                    _settings.ArtworkPopupBorderBottomArgb = ((Color)artworkBorderBottom.Tag).ToArgb();
                    _settings.ArtworkPopupBorderMiddleEnabled = artworkBorderMiddleOn.Checked;
                    _settings.ArtworkPopupBorderMiddleArgb = ((Color)artworkBorderMiddle.Tag).ToArgb();
                }
                _settings.PlayerControlButtonVisible[action] = visible.Checked;
                _settings.PlayerControlButtonSizes[settingIndex] = SliderValue(size);
                _settings.PlayerControlCornerPercents[settingIndex] = SliderValue(shape);
                _settings.PlayerControlSquareCornerRadii[settingIndex] = SliderValue(squareCornerRadius);
                _settings.PlayerControlIconPercents[settingIndex] = SliderValue(icon);
                _settings.PlayerControlIconOffsetX[settingIndex] = SliderValue(iconX);
                _settings.PlayerControlIconOffsetY[settingIndex] = SliderValue(iconY);
                _settings.PlayerControlElementSpacing[action] =
                    SliderValue(spacing);
                _settings.PlayerControlCustomIcons[action] = customIcon;
                for (int slot = 0; slot < onColorSlots.Length; slot++)
                    _settings.PlayerControlOnColors[onColorSlots[slot]] = ((Color)onColorButtons[slot].Tag).ToArgb();
                _settings.PlayerControlFaceColors[settingIndex] = faceCustom ? ((Color)faceColorButton.Tag).ToArgb() : 0;
                for (int state = 0; state < stateIconPaths.Length; state++)
                {
                    string stateIcon = SaveCustomPlayerIcon(stateIconPaths[state].Text,
                        action, state + 1, dialog);
                    if (stateIcon == null)
                        return;
                    _settings.PlayerControlStateCustomIcons[action * 3 + state] = stateIcon;
                }
                foreach (GradientTheaterPanel panel in _panels.Values)
                    if (!panel.IsDisposed)
                    {
                        panel.ReloadCustomButtonIcons();
                        panel.ApplySettings(_settings);
                    }
                if (!SaveSettings())
                    MessageBox.Show(dialog, "The button settings could not be saved.",
                        "Save settings", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>Keeps a tall dialog inside the screen: it shrinks to the work area and its rows scroll.</summary>
        /// <summary>Puts Save and Cancel at the right edge of the footer, vertically centred, at a fixed readable size.</summary>
        private static void LayoutDialogFooter(Panel footer, Button save, Button cancel)
        {
            save.Size = new Size(96, 34);
            cancel.Size = new Size(96, 34);
            footer.Controls.Add(save);
            footer.Controls.Add(cancel);
            Action place = delegate
            {
                int top = Math.Max(0, (footer.ClientSize.Height - save.Height) / 2);
                save.Location = new Point(Math.Max(0, footer.ClientSize.Width - save.Width - 16), top);
                cancel.Location = new Point(Math.Max(0, save.Left - cancel.Width - 8), top);
            };
            footer.Resize += delegate { place(); };
            place();
        }

        private static void FitDialogToScreen(Form dialog)
        {
            dialog.MinimumSize = Size.Empty;
            dialog.Load += delegate
            {
                Rectangle area = Screen.FromControl(dialog).WorkingArea;
                int maxHeight = (int)(area.Height * 0.92);
                if (dialog.Height > maxHeight)
                    dialog.Height = maxHeight;
                dialog.Top = area.Top + Math.Max(0, (area.Height - dialog.Height) / 2);
            };
            dialog.Shown += delegate
            {
                Rectangle area = Screen.FromControl(dialog).WorkingArea;
                int maxHeight = (int)(area.Height * 0.92);
                if (dialog.Height > maxHeight)
                    dialog.Height = maxHeight;
                if (dialog.Bottom > area.Bottom || dialog.Top < area.Top)
                    dialog.Top = area.Top + Math.Max(0, (area.Height - dialog.Height) / 2);
            };
        }

        /// <summary>Calls <paramref name="preview"/> whenever any value control inside <paramref name="root"/> changes.</summary>
        private static void HookLivePreview(Control root, Action preview)
        {
            TrackBar bar = root as TrackBar;
            if (bar != null)
                bar.ValueChanged += delegate { preview(); };
            CheckBox check = root as CheckBox;
            if (check != null)
                check.CheckedChanged += delegate { preview(); };
            ComboBox combo = root as ComboBox;
            if (combo != null)
                combo.SelectedIndexChanged += delegate { preview(); };
            TextBox text = root as TextBox;
            if (text != null)
                text.TextChanged += delegate { preview(); };
            Button button = root as Button;
            if (button != null && button.Tag is Color)
                button.Click += delegate { preview(); };   // added after the colour picker's own handler
            foreach (Control child in root.Controls)
                HookLivePreview(child, preview);
        }

        /// <summary>Repaints every panel with the current settings (no saving) - used by the live previews.</summary>
        private void ApplySettingsToPanels()
        {
            foreach (GradientTheaterPanel panel in _panels.Values)
                if (!panel.IsDisposed)
                    panel.ApplySettings(_settings);
        }

        /// <summary>Puts the settings back to a snapshot taken before a live-preview dialog opened.</summary>
        private void RestoreSettingsSnapshot(GradientTheaterSettings snapshot)
        {
            CopySettings(snapshot, _settings);
            ApplySettingsToPanels();
        }

        /// <summary>Small dialog with label / editor rows. Returns true when the user pressed Save.</summary>
        private bool ShowItemSettingsDialog(string title, KeyValuePair<string, Control>[] rows, Action preview = null)
        {
            int height = 110 + rows.Length * 46;
            using (Form dialog = new Form
            {
                AutoScaleDimensions = new SizeF(96f, 96f),
                AutoScaleMode = AutoScaleMode.Dpi,
                Text = title,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                ClientSize = new Size(560, height),
                MaximizeBox = false,
                MinimizeBox = false,
                ShowInTaskbar = false,
                BackColor = Color.FromArgb(244, 244, 247),
                Font = new Font("Segoe UI", 10f)
            })
            using (TableLayoutPanel layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(16),
                AutoScroll = true,
                ColumnCount = 2,
                RowCount = rows.Length
            })
            using (Panel footer = new Panel { Dock = DockStyle.Bottom, Height = 64, BackColor = Color.White })
            {
                layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 200));
                layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
                for (int i = 0; i < rows.Length; i++)
                {
                    layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));
                    layout.Controls.Add(new Label
                    {
                        Text = rows[i].Key,
                        Dock = DockStyle.Fill,
                        TextAlign = ContentAlignment.MiddleLeft
                    }, 0, i);
                    Control editor = rows[i].Value;
                    if (editor is Panel && editor.Tag is TrackBar)
                        editor.Dock = DockStyle.Fill;
                    layout.Controls.Add(editor, 1, i);
                }
                Button save = new Button { Text = "Save", DialogResult = DialogResult.OK, Width = 90 };
                Button cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, Width = 90 };
                LayoutDialogFooter(footer, save, cancel);
                dialog.Controls.Add(layout);
                dialog.Controls.Add(footer);
                dialog.AcceptButton = save;
                dialog.CancelButton = cancel;
                FitDialogToScreen(dialog);
                if (preview != null)
                    foreach (KeyValuePair<string, Control> row in rows)
                        HookLivePreview(row.Value, preview);
                Control owner = _panels.Keys.FirstOrDefault();
                return dialog.ShowDialog(owner) == DialogResult.OK;
            }
        }

        private void ApplyItemSettings(string what)
        {
            foreach (GradientTheaterPanel panel in _panels.Values)
                if (!panel.IsDisposed)
                    panel.ApplySettings(_settings);
            if (!SaveSettings())
                MessageBox.Show("The " + what + " settings could not be saved.",
                    "Save settings", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void ShowVolumeSettings()
        {
            CheckBox show = CreateSettingCheckBox("Show volume slider", _settings.ShowVolumeSlider);
            Panel width = CreateSlider(_settings.PlayerControlVolumeWidth, 60, 400, "px", 5);
            Panel thickness = CreateSlider(_settings.VolumeSliderThickness, 2, 24, "px", 1);
            Panel spacing = CreateSlider(_settings.PlayerControlElementSpacing[11], 0, 80, "px", 2);
            CheckBox neumorphic = CreateSettingCheckBox("Neumorphic (soft 3D groove and knob)", _settings.VolumeSliderNeumorphic);
            // neumorphic knob colour (Default = the automatic colour that matches the background)
            bool knobCustom = _settings.VolumeKnobColorArgb != 0;
            Button knobColor = CreateColorButton(knobCustom
                ? Color.FromArgb(255, Color.FromArgb(_settings.VolumeKnobColorArgb)) : Color.FromArgb(224, 224, 224));
            Button knobDefault = new Button { Text = "Default", Width = 80, Height = 30 };
            Action updateKnobText = delegate
            {
                knobColor.Text = knobCustom ? "Choose color" : "Default colour";
                knobDefault.Enabled = knobCustom;
            };
            updateKnobText();
            FlowLayoutPanel knobRow = new FlowLayoutPanel
            {
                AutoSize = true,
                WrapContents = false,
                FlowDirection = FlowDirection.LeftToRight,
                Anchor = AnchorStyles.Right
            };
            knobRow.Controls.Add(knobColor);
            knobRow.Controls.Add(knobDefault);
            GradientTheaterSettings snapshot = _settings.Copy();
            Action preview = delegate
            {
                _settings.VolumeKnobColorArgb = knobCustom ? ((Color)knobColor.Tag).ToArgb() : 0;
                _settings.ShowVolumeSlider = show.Checked;
                _settings.VolumeSliderNeumorphic = neumorphic.Checked;
                _settings.PlayerControlVolumeWidth = SliderValue(width);
                _settings.VolumeSliderThickness = SliderValue(thickness);
                _settings.PlayerControlElementSpacing[11] = SliderValue(spacing);
                ApplySettingsToPanels();
            };
            knobColor.Click += delegate
            {
                ChooseColor(knobColor);
                knobCustom = true;
                updateKnobText();
                preview();
            };
            knobDefault.Click += delegate
            {
                knobCustom = false;
                updateKnobText();
                preview();
            };
            if (!ShowItemSettingsDialog("Volume settings", new[] {
                new KeyValuePair<string, Control>("Show volume slider", show),
                new KeyValuePair<string, Control>("Slider style", neumorphic),
                new KeyValuePair<string, Control>("Knob colour (neumorphic)", knobRow),
                new KeyValuePair<string, Control>("Volume slider width", width),
                new KeyValuePair<string, Control>("Volume bar thickness", thickness),
                new KeyValuePair<string, Control>("Volume spacing (px)", spacing) }, preview))
            {
                RestoreSettingsSnapshot(snapshot);
                return;
            }
            _settings.ShowVolumeSlider = show.Checked;
            _settings.VolumeSliderNeumorphic = neumorphic.Checked;
            _settings.VolumeKnobColorArgb = knobCustom ? ((Color)knobColor.Tag).ToArgb() : 0;
            _settings.PlayerControlVolumeWidth = SliderValue(width);
            _settings.VolumeSliderThickness = SliderValue(thickness);
            _settings.PlayerControlElementSpacing[11] = SliderValue(spacing);
            ApplyItemSettings("volume");
        }

        private void ShowProgressBarSettings()
        {
            using (Form dialog = new Form
            {
                AutoScaleDimensions = new SizeF(96f, 96f),
                AutoScaleMode = AutoScaleMode.Dpi,
                Text = "Progress bar settings",
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                ClientSize = new Size(620, 1064),
                MinimumSize = new Size(620, 1064),
                MaximizeBox = false,
                MinimizeBox = false,
                ShowInTaskbar = false,
                BackColor = Color.FromArgb(244, 244, 247),
                Font = new Font("Segoe UI", 10f)
            })
            using (TableLayoutPanel layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(16),
                AutoScroll = true,
                ColumnCount = 2
            })
            using (Panel footer = new Panel { Dock = DockStyle.Bottom, Height = 64, BackColor = Color.White })
            {
                layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180));
                layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

                CheckBox visible = CreateSettingCheckBox("Visible", _settings.ShowPlaybackProgress);
                Panel length = CreateSlider(_settings.ProgressBarWidth, 60, 1200, "px", 10);
                Panel thickness = CreateSlider(_settings.ProgressBarThickness, 2, 24, "px", 1);
                Button progressColor = CreateColorButton(Color.FromArgb(_settings.ProgressBarColorArgb));
                progressColor.Click += delegate { ChooseColor(progressColor); };
                Button unplayedColor = CreateColorButton(Color.FromArgb(_settings.ProgressBarUnplayedColorArgb));
                unplayedColor.Click += delegate { ChooseColor(unplayedColor); };
                Panel timeSize = CreateSlider(_settings.PlaybackTimeFontSize, 8, 32, "px", 1);
                Panel timeOffsetX = CreateSlider(_settings.ProgressTimeOffsetX, -300, 300, "px", 5);
                ComboBox timePosition = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill };
                timePosition.Items.AddRange(new object[] { "Left and right of the bar", "Above the bar (at its ends)" });
                timePosition.SelectedIndex = _settings.ProgressBarTimesAbove ? 1 : 0;
                Panel timeGap = CreateSlider(_settings.ProgressBarTimeGap, -20, 80, "px", 1);
                CheckBox showTags = CreateSettingCheckBox(
                    "Show track tags above the bar", _settings.ProgressBarShowTags);
                ComboBox tagPreset = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill };
                tagPreset.Items.AddRange(new object[] { "Same as Track info display", "Artist - Title", "Title",
                    "Artist", "Album", "Artist - Album - Title" });
                tagPreset.SelectedIndex = Math.Max(0, Math.Min(5, _settings.ProgressBarTagPreset));
                Panel tagSize = CreateSlider(_settings.ProgressBarTagFontSize, 8, 48, "px", 1);
                Panel tagGap = CreateSlider(_settings.ProgressBarTagGap, -40, 40, "px", 1);
                Button tagColor = CreateColorButton(Color.FromArgb(_settings.ProgressBarTagColorArgb));
                tagColor.Click += delegate { ChooseColor(tagColor); };
                Panel tagInsetLeft = CreateSlider(_settings.ProgressBarTagInsetLeft, 0, 600, "px", 10);
                Panel tagInsetRight = CreateSlider(_settings.ProgressBarTagInsetRight, 0, 600, "px", 10);
                Panel progressOffsetY = CreateSlider(_settings.PlayerControlElementOffsetY[13], -150, 150, "px", 5);
                Panel tagOffsetY = CreateSlider(_settings.ProgressBarTagOffsetY, -150, 150, "px", 1);
                Control[] editors = { visible, length, thickness, progressColor, unplayedColor, timeSize, timeOffsetX, timePosition, timeGap,
                    showTags, tagPreset, tagSize, tagGap, tagColor, tagInsetLeft, tagInsetRight,
                    progressOffsetY, tagOffsetY };
                string[] labels = { "Show the progress bar", "Bar length", "Bar thickness",
                    "Played section color", "Unplayed section color", "Time display size", "Time offset from bar ends", "Time position", "Gap between time and bar",
                    "Tags above the bar", "Tags shown", "Tag text size", "Gap between tags and bar", "Tag text color",
                    "Tag text: space from the left end", "Tag text: space from the right end",
                    "Vertical offset (bar, times and tags)", "Tag text vertical offset" };
                layout.RowCount = editors.Length;
                for (int i = 0; i < editors.Length; i++)
                {
                    layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));
                    layout.Controls.Add(new Label
                    {
                        Text = labels[i],
                        Dock = DockStyle.Fill,
                        TextAlign = ContentAlignment.MiddleLeft
                    }, 0, i);
                    layout.Controls.Add(editors[i], 1, i);
                }

                Button save = new Button { Text = "Save", DialogResult = DialogResult.OK, Width = 90 };
                Button cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, Width = 90 };
                LayoutDialogFooter(footer, save, cancel);
                dialog.Controls.Add(layout);
                dialog.Controls.Add(footer);
                dialog.AcceptButton = save;
                dialog.CancelButton = cancel;
                FitDialogToScreen(dialog);

                // live preview: apply every change right away; Cancel restores the snapshot
                GradientTheaterSettings snapshot = _settings.Copy();
                Action preview = delegate
                {
                    _settings.ShowPlaybackProgress = visible.Checked;
                    _settings.ProgressBarWidth = SliderValue(length);
                    _settings.ProgressBarThickness = SliderValue(thickness);
                    _settings.ProgressBarColorArgb = ((Color)progressColor.Tag).ToArgb();
                    _settings.ProgressBarUnplayedColorArgb = ((Color)unplayedColor.Tag).ToArgb();
                    _settings.PlaybackTimeFontSize = SliderValue(timeSize);
                    _settings.ProgressTimeOffsetX = SliderValue(timeOffsetX);
                    _settings.ProgressBarTimesAbove = timePosition.SelectedIndex == 1;
                    _settings.ProgressBarTimeGap = SliderValue(timeGap);
                    _settings.ProgressBarShowTags = showTags.Checked;
                    _settings.ProgressBarTagPreset = tagPreset.SelectedIndex;
                    _settings.ProgressBarTagFontSize = SliderValue(tagSize);
                    _settings.ProgressBarTagGap = SliderValue(tagGap);
                    _settings.ProgressBarTagColorArgb = ((Color)tagColor.Tag).ToArgb();
                    _settings.ProgressBarTagInsetLeft = SliderValue(tagInsetLeft);
                    _settings.ProgressBarTagInsetRight = SliderValue(tagInsetRight);
                    _settings.PlayerControlElementOffsetY[13] = SliderValue(progressOffsetY);
                    _settings.ProgressBarTagOffsetY = SliderValue(tagOffsetY);
                    ApplySettingsToPanels();
                };
                foreach (Control editor in editors)
                    HookLivePreview(editor, preview);

                Control owner = _panels.Keys.FirstOrDefault();
                if (dialog.ShowDialog(owner) != DialogResult.OK)
                {
                    RestoreSettingsSnapshot(snapshot);
                    return;
                }

                _settings.ShowPlaybackProgress = visible.Checked;
                _settings.ProgressBarWidth = SliderValue(length);
                _settings.ProgressBarThickness = SliderValue(thickness);
                _settings.ProgressBarColorArgb = ((Color)progressColor.Tag).ToArgb();
                _settings.ProgressBarUnplayedColorArgb = ((Color)unplayedColor.Tag).ToArgb();
                _settings.PlaybackTimeFontSize = SliderValue(timeSize);
                _settings.ProgressTimeOffsetX = SliderValue(timeOffsetX);
                _settings.ProgressBarTimesAbove = timePosition.SelectedIndex == 1;
                _settings.ProgressBarTimeGap = SliderValue(timeGap);
                _settings.ProgressBarShowTags = showTags.Checked;
                _settings.ProgressBarTagPreset = tagPreset.SelectedIndex;
                _settings.ProgressBarTagFontSize = SliderValue(tagSize);
                _settings.ProgressBarTagGap = SliderValue(tagGap);
                _settings.ProgressBarTagColorArgb = ((Color)tagColor.Tag).ToArgb();
                _settings.ProgressBarTagInsetLeft = SliderValue(tagInsetLeft);
                _settings.ProgressBarTagInsetRight = SliderValue(tagInsetRight);
                _settings.PlayerControlElementOffsetY[13] = SliderValue(progressOffsetY);
                _settings.ProgressBarTagOffsetY = SliderValue(tagOffsetY);
                foreach (GradientTheaterPanel panel in _panels.Values)
                    if (!panel.IsDisposed)
                        panel.ApplySettings(_settings);
                if (!SaveSettings())
                    MessageBox.Show(dialog, "The progress bar settings could not be saved.",
                        "Save settings", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private FlowLayoutPanel CreatePlayerLayoutEditor()
        {
            FlowLayoutPanel layout = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                AutoScroll = false,
                Height = 230,
                Padding = new Padding(2),
                Margin = Padding.Empty
            };
            PopulatePlayerLayoutEditor(layout);
            layout.SizeChanged += delegate { FitLayoutEditorHeight(layout); };
            layout.ParentChanged += delegate { FitLayoutEditorHeight(layout); };
            return layout;
        }

        /// <summary>Sizes the layout editor card to its wrapped buttons, so no empty space is left below them.</summary>
        private static void FitLayoutEditorHeight(FlowLayoutPanel layout)
        {
            if (layout == null || layout.IsDisposed || layout.Width < 100)
                return;
            TableLayoutPanel table = layout.Parent as TableLayoutPanel;
            Panel card = table != null ? table.Parent as Panel : null;
            if (table == null || card == null)
                return;
            int needed = Math.Max(60, layout.GetPreferredSize(new Size(layout.Width, 0)).Height + 8);
            int row = table.GetRow(layout);
            if (row < 0 || row >= table.RowStyles.Count || Math.Abs(table.RowStyles[row].Height - needed) < 2f)
                return;
            table.RowStyles[row].Height = needed;
            card.Height = 62 + needed;
            FlowLayoutPanel column = card.Parent as FlowLayoutPanel;
            if (column != null)
                ResizeSettingsColumn(column);
        }

        /// <summary>(Re)builds the draggable item buttons of the player bar layout editor.</summary>
        private void PopulatePlayerLayoutEditor(FlowLayoutPanel layout)
        {
            foreach (Control old in layout.Controls.Cast<Control>().ToList())
            {
                layout.Controls.Remove(old);
                old.Dispose();
            }
            Button dragged = null;
            Point dragStart = Point.Empty;
            foreach (int element in _settings.PlayerControlElementOrder)
            {
                if (!IsEditorElement(element) ||
                    (IsCustomButtonElement(element) && !_settings.CustomButtonExists[element - 14]) ||
                    (IsSpacerElement(element) && !_settings.SpacerExists[element - 24]))
                    continue;
                Button item = new Button
                {
                    Text = LayoutElementLabel(element) + "...",
                    Tag = element,
                    Width = Math.Max(96, Math.Min(142, TextRenderer.MeasureText(
                        LayoutElementLabel(element) + "...", SystemFonts.DefaultFont).Width + 24)),
                    Height = 34,
                    Margin = new Padding(2, 2, 6, 2),
                    FlatStyle = FlatStyle.Flat,
                    UseVisualStyleBackColor = false,
                    AllowDrop = true,
                    Cursor = Cursors.Hand
                };
                UpdatePlayerLayoutItem(item);
                item.Click += delegate
                {
                    if (IsSpacerElement((int)item.Tag))
                    {
                        ShowSpacerSettings((int)item.Tag - 24);
                        PopulatePlayerLayoutEditor(layout);
                    }
                    else if (IsCustomButtonElement((int)item.Tag))
                    {
                        ShowPlayerButtonSettings((int)item.Tag);
                        PopulatePlayerLayoutEditor(layout);
                    }
                    else if ((int)item.Tag < 5)
                    {
                        ShowPlayerButtonSettings((int)item.Tag);
                        UpdatePlayerLayoutItem(item);
                    }
                    else if ((int)item.Tag == 11)
                    {
                        ShowVolumeSettings();
                        UpdatePlayerLayoutItem(item);
                    }
                };
                item.MouseDown += delegate(object sender, MouseEventArgs e)
                {
                    if (e.Button != MouseButtons.Left)
                        return;
                    dragged = (Button)sender;
                    dragStart = e.Location;
                };
                item.MouseMove += delegate(object sender, MouseEventArgs e)
                {
                    if (dragged != item || e.Button != MouseButtons.Left)
                        return;
                    Size dragSize = SystemInformation.DragSize;
                    Rectangle dragBounds = new Rectangle(
                        dragStart.X - dragSize.Width / 2,
                        dragStart.Y - dragSize.Height / 2,
                        dragSize.Width,
                        dragSize.Height);
                    if (dragBounds.Contains(e.Location))
                        return;
                    item.DoDragDrop(item, DragDropEffects.Move);
                    dragged = null;
                };
                item.MouseUp += delegate
                {
                    if (dragged == item)
                        dragged = null;
                };
                item.DragOver += delegate(object sender, DragEventArgs e)
                {
                    if (dragged != null && dragged != sender)
                        e.Effect = DragDropEffects.Move;
                };
                item.DragDrop += delegate(object sender, DragEventArgs e)
                {
                    Button target = (Button)sender;
                    if (dragged == null || dragged == target)
                        return;
                    layout.Controls.SetChildIndex(dragged, layout.Controls.GetChildIndex(target));
                    // shown items in their new order, then the items that are not shown (retired / not added yet)
                    int[] shown = layout.Controls.Cast<Button>().Where(button => (int)button.Tag >= 0)
                        .Select(button => (int)button.Tag).ToArray();
                    _settings.PlayerControlElementOrder = shown
                        .Concat(_settings.PlayerControlElementOrder.Where(id => !shown.Contains(id))).ToArray();
                    foreach (GradientTheaterPanel panel in _panels.Values)
                        if (!panel.IsDisposed)
                            panel.ApplySettings(_settings);
                    if (!SaveSettings())
                        MessageBox.Show(layout.FindForm(), "The player bar order could not be saved.",
                            "Save settings", MessageBoxButtons.OK, MessageBoxIcon.Error);
                };
                layout.Controls.Add(item);
            }
            Button addCustom = new Button
            {
                Text = "+ Add custom button",
                Tag = -1,
                Width = 150,
                Height = 34,
                Margin = new Padding(2, 2, 6, 2),
                FlatStyle = FlatStyle.Flat,
                UseVisualStyleBackColor = false,
                BackColor = Color.White,
                Cursor = Cursors.Hand,
                Enabled = _settings.CustomButtonExists.Any(exists => !exists)
            };
            addCustom.Click += delegate
            {
                int free = Array.IndexOf(_settings.CustomButtonExists, false);
                if (free < 0)
                    return;
                _settings.CustomButtonExists[free] = true;
                _settings.PlayerControlButtonVisible[14 + free] = true;
                ShowPlayerButtonSettings(14 + free);
                PopulatePlayerLayoutEditor(layout);
            };
            layout.Controls.Add(addCustom);
            Button addSpace = new Button
            {
                Text = "+ Add space",
                Tag = -1,
                Width = 120,
                Height = 34,
                Margin = new Padding(2, 2, 6, 2),
                FlatStyle = FlatStyle.Flat,
                UseVisualStyleBackColor = false,
                BackColor = Color.FromArgb(255, 224, 150),
                Cursor = Cursors.Hand,
                Enabled = _settings.SpacerExists.Any(exists => !exists)
            };
            addSpace.Click += delegate
            {
                int free = Array.IndexOf(_settings.SpacerExists, false);
                if (free < 0)
                    return;
                _settings.SpacerExists[free] = true;
                _settings.SpacerWidths[free] = 20;
                ShowSpacerSettings(free);
                PopulatePlayerLayoutEditor(layout);
            };
            layout.Controls.Add(addSpace);
            FitLayoutEditorHeight(layout);
        }

        private void ShowSpacerSettings(int spacer)
        {
            Panel width = CreateSlider(_settings.SpacerWidths[spacer], 0, 300, "px", 5);
            Panel after = CreateSlider(_settings.PlayerControlElementSpacing[24 + spacer], 0, 80, "px", 2);
            CheckBox remove = CreateSettingCheckBox("Remove this space", false);
            GradientTheaterSettings snapshot = _settings.Copy();
            Action preview = delegate
            {
                _settings.SpacerWidths[spacer] = SliderValue(width);
                _settings.PlayerControlElementSpacing[24 + spacer] = SliderValue(after);
                ApplySettingsToPanels();
            };
            if (!ShowItemSettingsDialog("Space settings", new[] {
                new KeyValuePair<string, Control>("Space width", width),
                new KeyValuePair<string, Control>("Spacing after this item (px)", after),
                new KeyValuePair<string, Control>("Remove", remove) }, preview))
            {
                // cancelled: undo the preview; a space that was just added keeps its default width
                RestoreSettingsSnapshot(snapshot);
                ApplyItemSettings("space");
                return;
            }
            if (remove.Checked)
                _settings.SpacerExists[spacer] = false;
            else
            {
                _settings.SpacerWidths[spacer] = SliderValue(width);
                _settings.PlayerControlElementSpacing[24 + spacer] = SliderValue(after);
            }
            ApplyItemSettings("space");
        }

        private void UpdatePlayerLayoutEditor(FlowLayoutPanel layout)
        {
            if (layout == null || layout.IsDisposed)
                return;
            foreach (Button item in layout.Controls.OfType<Button>())
                if ((int)item.Tag >= 0)
                    UpdatePlayerLayoutItem(item);
        }

        private void UpdatePlayerLayoutItem(Button item)
        {
            int element = (int)item.Tag;
            if (IsSpacerElement(element))
            {
                item.BackColor = Color.FromArgb(255, 224, 150);
                item.ForeColor = Color.FromArgb(70, 50, 0);
                return;
            }
            bool visible = element < 5 || IsCustomButtonElement(element)
                ? _settings.PlayerControlButtonVisible[element]
                : element == 11 ? _settings.ShowVolumeSlider :
                element == 13 && _settings.ShowPlaybackProgress;
            item.BackColor = visible ? Color.FromArgb(45, 93, 160) : Color.FromArgb(236, 238, 242);
            item.ForeColor = visible ? Color.White : Color.FromArgb(50, 55, 65);
        }

        internal sealed class MetadataTagOption
        {
            public readonly string Name;
            public readonly int Value;

            public MetadataTagOption(string name, Plugin.MetaDataType value)
            {
                Name = name;
                Value = (int)value;
            }

            public override string ToString()
            {
                return Name;
            }
        }

        /// <summary>
        /// A + or - button: neutral grey rounded square whose symbol is drawn (anti-aliased, centred and crisp at any
        /// display scaling). Hover darkens it a little; a disabled one is dimmed.
        /// </summary>
        private static void StyleGlyphButton(Button button, bool plus)
        {
            button.Text = string.Empty;
            button.UseVisualStyleBackColor = false;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = button.BackColor;
            button.FlatAppearance.MouseDownBackColor = button.BackColor;
            button.Cursor = Cursors.Hand;
            bool hover = false;
            button.MouseEnter += delegate { hover = true; button.Invalidate(); };
            button.MouseLeave += delegate { hover = false; button.Invalidate(); };
            button.EnabledChanged += delegate { button.Invalidate(); };
            button.Paint += delegate(object sender, PaintEventArgs e)
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                bool enabled = button.Enabled;
                bool pressed = enabled && hover && (Control.MouseButtons & MouseButtons.Left) != 0;
                Color fill = !enabled ? Color.FromArgb(246, 246, 248)
                    : pressed ? Color.FromArgb(214, 216, 222)
                    : hover ? Color.FromArgb(230, 232, 237) : Color.FromArgb(243, 244, 247);
                Color border = enabled ? Color.FromArgb(176, 180, 190) : Color.FromArgb(218, 220, 226);
                Color glyph = enabled ? Color.FromArgb(70, 75, 88) : Color.FromArgb(185, 188, 196);
                RectangleF r = new RectangleF(0.5f, 0.5f, button.ClientSize.Width - 1f, button.ClientSize.Height - 1f);
                using (GraphicsPath path = GlyphButtonShape(r, 7f))
                using (SolidBrush fillBrush = new SolidBrush(fill))
                using (Pen borderPen = new Pen(border, 1f))
                {
                    g.FillPath(fillBrush, path);
                    g.DrawPath(borderPen, path);
                }
                float arm = Math.Max(5f, Math.Min(r.Width, r.Height) * 0.26f);
                float cx = r.Left + r.Width / 2f;
                float cy = r.Top + r.Height / 2f;
                using (Pen glyphPen = new Pen(glyph, Math.Max(2f, Math.Min(r.Width, r.Height) / 13f)))
                {
                    glyphPen.StartCap = LineCap.Round;
                    glyphPen.EndCap = LineCap.Round;
                    g.DrawLine(glyphPen, cx - arm, cy, cx + arm, cy);
                    if (plus)
                        g.DrawLine(glyphPen, cx, cy - arm, cx, cy + arm);
                }
            };
        }

        private static GraphicsPath GlyphButtonShape(RectangleF bounds, float radius)
        {
            float d = Math.Max(1f, Math.Min(radius * 2f, Math.Min(bounds.Width, bounds.Height)));
            GraphicsPath path = new GraphicsPath();
            path.AddArc(bounds.Left, bounds.Top, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Top, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.Left, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        /// <summary>The last remaining tag row cannot be removed, so its - button is dimmed.</summary>
        private static void UpdateTagRemoveButtons(FlowLayoutPanel rows)
        {
            bool canRemove = rows.Controls.Count > 1;
            foreach (Control row in rows.Controls)
                foreach (Button button in row.Controls.OfType<Button>())
                    button.Enabled = canRemove;
        }

        private static FlowLayoutPanel CreateTrackInfoTagCard(FlowLayoutPanel parent, string headingText,
            MetadataTagOption[] options, string savedTags, int legacyTag, Action changed)
        {
            FlowLayoutPanel rows = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = false,
                Location = new Point(18, 48),
                Margin = Padding.Empty,
                Padding = Padding.Empty
            };
            Panel card = new Panel
            {
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Width = Math.Max(0, parent.ClientSize.Width),
                Margin = new Padding(0, 0, 0, 14)
            };
            Label heading = new Label
            {
                Text = headingText,
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                ForeColor = Color.FromArgb(40, 45, 55),
                Location = new Point(18, 12),
                Height = 32,
                Width = Math.Max(120, card.ClientSize.Width - 90),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                TextAlign = ContentAlignment.MiddleLeft
            };
            Button add = new Button
            {
                Size = new Size(32, 32),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White
            };
            StyleGlyphButton(add, true);
            add.Location = new Point(Math.Max(0, card.Width - 18 - 32 - 2), 12);
            card.Resize += delegate
            {
                add.Location = new Point(Math.Max(0, card.ClientSize.Width - 18 - 32), 12);
                heading.Width = Math.Max(120, card.ClientSize.Width - 90);
                rows.Width = Math.Max(0, card.ClientSize.Width - 36);
                foreach (Control row in rows.Controls)
                    row.Width = rows.ClientSize.Width;
            };
            card.Controls.Add(heading);
            card.Controls.Add(add);
            card.Controls.Add(rows);

            List<int> values = new List<int>();
            if (!string.IsNullOrWhiteSpace(savedTags))
            {
                foreach (string value in savedTags.Split(','))
                {
                    if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int tag) &&
                        Array.Exists(options, option => option.Value == tag))
                        values.Add(tag);
                }
            }
            if (values.Count == 0)
                values.Add(Array.Exists(options, option => option.Value == legacyTag)
                    ? legacyTag : options[0].Value);
            foreach (int value in values)
                AddTrackInfoTagRow(rows, options, value, changed);
            UpdateTagRemoveButtons(rows);

            add.Click += delegate
            {
                int nextValue = options.FirstOrDefault(option =>
                    !ReadTrackInfoTags(rows).Contains(option.Value))?.Value ?? options[0].Value;
                AddTrackInfoTagRow(rows, options, nextValue, changed);
                UpdateTagRemoveButtons(rows);
                ResizeTrackInfoTagCard(card, rows);
                changed?.Invoke();
            };
            parent.Controls.Add(card);
            ResizeTrackInfoTagCard(card, rows);
            return rows;
        }

        private static void AddTrackInfoTagRow(FlowLayoutPanel rows, MetadataTagOption[] options,
            int selectedValue, Action changed)
        {
            // Margin: the flow layout would otherwise add 3 px above and below, and the last row got cropped.
            Panel row = new Panel
            {
                Height = 36,
                Width = Math.Max(0, rows.ClientSize.Width),
                Margin = new Padding(0, 0, 0, 2)
            };
            ComboBox tag = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(0, 3),
                Width = Math.Max(180, row.Width - 38),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            foreach (MetadataTagOption option in options)
                tag.Items.Add(option);
            int index = Array.FindIndex(options, option => option.Value == selectedValue);
            tag.SelectedIndex = index >= 0 ? index : 0;
            tag.SelectedIndexChanged += delegate { changed?.Invoke(); };
            Button remove = new Button
            {
                Location = new Point(Math.Max(0, row.Width - 32), 2),
                Size = new Size(32, 32),
                Anchor = AnchorStyles.Top | AnchorStyles.Left,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White
            };
            StyleGlyphButton(remove, false);
            remove.Click += delegate
            {
                if (rows.Controls.Count <= 1)
                    return;
                rows.Controls.Remove(row);
                row.Dispose();
                UpdateTagRemoveButtons(rows);
                ResizeTrackInfoTagCard(rows.Parent as Panel, rows);
                changed?.Invoke();
            };
            row.Resize += delegate
            {
                tag.Width = Math.Max(120, row.ClientSize.Width - 38);
                remove.Location = new Point(Math.Max(0, row.ClientSize.Width - 32), 2);
            };
            row.Controls.Add(tag);
            row.Controls.Add(remove);
            rows.Controls.Add(row);
        }

        private static int[] ReadTrackInfoTags(FlowLayoutPanel rows)
        {
            return rows.Controls.Cast<Panel>()
                .Select(row => row.Controls.OfType<ComboBox>().FirstOrDefault())
                .Where(combo => combo != null && combo.SelectedItem is MetadataTagOption)
                .Select(combo => ((MetadataTagOption)combo.SelectedItem).Value)
                .ToArray();
        }

        private static void ResizeTrackInfoTagCard(Panel card, FlowLayoutPanel rows)
        {
            if (card == null || rows == null)
                return;
            rows.Width = Math.Max(0, card.ClientSize.Width - 36);
            rows.Height = rows.Controls.Count * 38;
            foreach (Control row in rows.Controls)
                row.Width = rows.ClientSize.Width;
            card.Height = 48 + rows.Height + 14;
            FlowLayoutPanel cards = card.Parent as FlowLayoutPanel;
            if (cards != null)
                ResizeSettingsColumn(cards);
        }

        internal static MetadataTagOption[] CreateTrackInfoTagOptions()
        {
            List<MetadataTagOption> options = new List<MetadataTagOption>
            {
                new MetadataTagOption("Track title", Plugin.MetaDataType.TrackTitle),
                new MetadataTagOption("Artist", Plugin.MetaDataType.Artist),
                new MetadataTagOption("Album", Plugin.MetaDataType.Album),
                new MetadataTagOption("Album artist", Plugin.MetaDataType.AlbumArtist),
                new MetadataTagOption("Genre", Plugin.MetaDataType.Genre),
                new MetadataTagOption("Composer", Plugin.MetaDataType.Composer),
                new MetadataTagOption("Track number", Plugin.MetaDataType.TrackNo),
                new MetadataTagOption("Disc number", Plugin.MetaDataType.DiscNo),
                new MetadataTagOption("BPM", Plugin.MetaDataType.BeatsPerMin),
                new MetadataTagOption("Tempo", Plugin.MetaDataType.Tempo),
                new MetadataTagOption("Publisher", Plugin.MetaDataType.Publisher),
                new MetadataTagOption("Grouping", Plugin.MetaDataType.Grouping),
                new MetadataTagOption("Comment", Plugin.MetaDataType.Comment)
            };
            Plugin.MetaDataType[] customTags =
            {
                Plugin.MetaDataType.Custom1, Plugin.MetaDataType.Custom2, Plugin.MetaDataType.Custom3,
                Plugin.MetaDataType.Custom4, Plugin.MetaDataType.Custom5, Plugin.MetaDataType.Custom6,
                Plugin.MetaDataType.Custom7, Plugin.MetaDataType.Custom8, Plugin.MetaDataType.Custom9,
                Plugin.MetaDataType.Custom10, Plugin.MetaDataType.Custom11, Plugin.MetaDataType.Custom12,
                Plugin.MetaDataType.Custom13, Plugin.MetaDataType.Custom14, Plugin.MetaDataType.Custom15,
                Plugin.MetaDataType.Custom16, Plugin.MetaDataType.Custom17, Plugin.MetaDataType.Custom18,
                Plugin.MetaDataType.Custom19, Plugin.MetaDataType.Custom20
            };
            for (int i = 0; i < customTags.Length; i++)
                options.Add(new MetadataTagOption("Custom " + (i + 1), customTags[i]));
            return options.ToArray();
        }


        private static Panel CreateSettingsPage(TabControl tabs, string name, bool twoColumns = false)
        {
            TabPage page = new TabPage(name) { BackColor = Color.FromArgb(244, 244, 247), Padding = new Padding(14) };
            Panel scroll = new Panel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = page.BackColor };
            FlowLayoutPanel[] columns;
            if (twoColumns)
            {
                Panel columnHost = new Panel
                {
                    Location = Point.Empty,
                    Margin = Padding.Empty,
                    Tag = scroll
                };
                columns = new[]
                {
                    CreateSettingsColumn(columnHost),
                    CreateSettingsColumn(columnHost)
                };
                columnHost.Controls.AddRange(columns);
                scroll.Controls.Add(columnHost);
                scroll.Resize += delegate
                {
                    columnHost.Location = Point.Empty;
                    columnHost.Width = scroll.ClientSize.Width;
                    int columnWidth = Math.Max(0, (columnHost.ClientSize.Width - 12) / 2);
                    for (int i = 0; i < columns.Length; i++)
                    {
                        columns[i].Location = new Point(i * (columnWidth + 12), 0);
                        columns[i].Width = columnWidth;
                        ResizeSettingsColumn(columns[i]);
                    }
                    columnHost.Height = columns.Max(column => column.Height);
                    scroll.AutoScrollMinSize = new Size(0, columnHost.Height);
                };
            }
            else
            {
                columns = new[] { CreateSettingsColumn(scroll) };
                scroll.Controls.Add(columns[0]);
                scroll.Resize += delegate
                {
                    columns[0].Location = Point.Empty;
                    columns[0].Width = scroll.ClientSize.Width;
                    ResizeSettingsColumn(columns[0]);
                    scroll.AutoScrollMinSize = new Size(0, columns[0].Height);
                };
            }
            page.Controls.Add(scroll);
            tabs.TabPages.Add(page);
            page.Tag = twoColumns ? (object)columns : columns[0];
            return page;
        }

        private static FlowLayoutPanel CreateSettingsColumn(Control parent)
        {
            return new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Location = Point.Empty,
                Height = 0,
                Margin = Padding.Empty,
                Padding = Padding.Empty,
                Tag = parent
            };
        }

        private static void ResizeSettingsColumn(FlowLayoutPanel column)
        {
            foreach (Control card in column.Controls)
                card.Width = column.ClientSize.Width;
            column.Height = column.Controls.Cast<Control>()
                .Sum(card => card.Height + card.Margin.Vertical);
            Panel host = column.Parent as Panel;
            Panel scroll = host != null && host.Tag is Panel
                ? (Panel)host.Tag : host;
            if (host != null && host.Controls.Count > 1)
                host.Height = host.Controls.Cast<Control>().Max(child => child.Height);
            if (scroll != null && !scroll.IsDisposed)
                scroll.AutoScrollMinSize = new Size(0, host == null ? column.Height : host.Height);
        }

        private static Panel CreateSlider(int value, int minimum, int maximum, string unit, int tickFrequency)
        {
            return CreateSlider(value, minimum, maximum, unit, tickFrequency,
                current => current + " " + unit);
        }

        private static Panel CreateSlider(int value, int minimum, int maximum, string unit, int tickFrequency,
            Func<int, string> formatValue)
        {
            Panel container = new Panel { Height = 40, Width = 300, Margin = Padding.Empty };
            NumericUpDown manualValue = new NumericUpDown
            {
                Minimum = minimum,
                Maximum = maximum,
                Value = Math.Max(minimum, Math.Min(maximum, value)),
                DecimalPlaces = 0,
                ThousandsSeparator = false,
                TextAlign = HorizontalAlignment.Center,
                Location = new Point(0, 7),
                Size = new Size(62, 24),
                Anchor = AnchorStyles.Left | AnchorStyles.Top,
                AccessibleName = "Exact slider value"
            };
            TrackBar slider = new TrackBar
            {
                Minimum = minimum,
                Maximum = maximum,
                Value = Math.Max(minimum, Math.Min(maximum, value)),
                TickFrequency = Math.Max(1, tickFrequency * 5),
                TickStyle = TickStyle.None,
                SmallChange = Math.Max(1, tickFrequency),
                LargeChange = Math.Max(1, tickFrequency * 5),
                Height = 34,
                Location = new Point(66, 2),
                Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right,
                Width = 154
            };
            Label currentValue = new Label
            {
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleRight,
                ForeColor = Color.FromArgb(95, 98, 107),
                Location = new Point(226, 5),
                Size = new Size(74, 26),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Text = formatValue(value)
            };
            slider.ValueChanged += delegate
            {
                if (manualValue.Value != slider.Value)
                    manualValue.Value = slider.Value;
                currentValue.Text = formatValue(slider.Value);
            };
            manualValue.ValueChanged += delegate
            {
                int selectedValue = Decimal.ToInt32(manualValue.Value);
                if (slider.Value != selectedValue)
                    slider.Value = selectedValue;
            };
            container.Resize += delegate
            {
                slider.Width = Math.Max(0, container.ClientSize.Width -
                    manualValue.Width - currentValue.Width - 16);
                slider.Location = new Point(manualValue.Right + 4, 2);
                currentValue.Location = new Point(container.ClientSize.Width - currentValue.Width, 5);
            };
            container.Controls.Add(manualValue);
            container.Controls.Add(slider);
            container.Controls.Add(currentValue);
            container.Tag = slider;
            return container;
        }

        private static FlowLayoutPanel CreateMiddleRow(CheckBox enabled, Button color)
        {
            color.Text = "Middle";
            color.Width = 96;
            color.Height = 30;
            color.Margin = new Padding(3, 1, 3, 1);
            FlowLayoutPanel row = new FlowLayoutPanel { AutoSize = true, WrapContents = false, Margin = Padding.Empty };
            row.Controls.Add(enabled);
            row.Controls.Add(color);
            return row;
        }

        private static CheckBox CreateSettingCheckBox(string text, bool isChecked)
        {
            return new CheckBox
            {
                Text = text,
                Checked = isChecked,
                AutoSize = true,
                ForeColor = Color.FromArgb(65, 69, 78),
                Margin = new Padding(3, 5, 3, 2)
            };
        }

        private static ComboBox CreateSideCombo(int side)
        {
            ComboBox combo = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Width = 120,
                Margin = new Padding(3, 5, 3, 2)
            };
            combo.Items.AddRange(new object[] { "Left", "Right" });
            combo.SelectedIndex = side == 1 ? 1 : 0;
            return combo;
        }

        private static Panel CreateSpacingSelector(int value)
        {
            return CreateSlider(value, 0, 80, "px", 1);
        }

        private static int[] OnColorSlots(int action)
        {
            return new int[0];
        }

        private static string[] GetPlayerControlStateNames(int action)
        {
            switch (action)
            {
                case 1: return new[] { "Paused / play", "Playing / pause" };
                case 4: return new[] { "Unmuted", "Muted" };
                default: return new string[0];
            }
        }

        private string SaveCustomPlayerIcon(string sourcePath, int action, int state, IWin32Window owner)
        {
            if (string.IsNullOrWhiteSpace(sourcePath))
                return string.Empty;
            try
            {
                if (string.IsNullOrWhiteSpace(_settingsDirectory))
                    throw new InvalidOperationException("The plugin settings directory is unavailable.");
                string iconDirectory = Path.Combine(_settingsDirectory, "Icons");
                Directory.CreateDirectory(iconDirectory);
                string extension = Path.GetExtension(sourcePath);
                string name = state < 0
                    ? "PlayerButton" + action.ToString(CultureInfo.InvariantCulture)
                    : "PlayerButton" + action.ToString(CultureInfo.InvariantCulture) + "_State" +
                        state.ToString(CultureInfo.InvariantCulture);
                string destination = Path.Combine(iconDirectory, name + extension);
                if (!string.Equals(Path.GetFullPath(sourcePath), Path.GetFullPath(destination),
                    StringComparison.OrdinalIgnoreCase))
                    File.Copy(sourcePath, destination, true);
                return destination;
            }
            catch (Exception ex)
            {
                TracePluginError("copy custom player icon into plugin data folder", ex);
                MessageBox.Show(owner,
                    "The custom icon could not be copied into the plugin's SidbaPlayerButtons folder.",
                    "Save button icon", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        private static int SliderValue(Panel sliderPanel)
        {
            return ((TrackBar)sliderPanel.Tag).Value;
        }

        private static Button CreateColorButton(Color color)
        {
            return new Button
            {
                Text = "Choose color",
                Width = 150,
                Height = 30,
                BackColor = color,
                ForeColor = color.GetBrightness() < 0.5f ? Color.White : Color.Black,
                FlatStyle = FlatStyle.Flat,
                Tag = color,
                Anchor = AnchorStyles.Right
            };
        }

        private static void ChooseColor(Button button)
        {
            using (ColorDialog dialog = new ColorDialog { Color = (Color)button.Tag, FullOpen = true })
            {
                if (dialog.ShowDialog(button.FindForm()) != DialogResult.OK)
                    return;
                button.Tag = dialog.Color;
                button.BackColor = dialog.Color;
                button.ForeColor = dialog.Color.GetBrightness() < 0.5f ? Color.White : Color.Black;
            }
        }

        /// <summary>Caption sized from its own text, so it is never clipped at any display scaling.</summary>
        private static Label CreateColorCaption(string text, Padding margin)
        {
            Label caption = new Label
            {
                Text = text,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                Height = 30,
                Margin = margin
            };
            caption.Width = TextRenderer.MeasureText(text, caption.Font).Width + 16;
            caption.FontChanged += delegate
            {
                caption.Width = TextRenderer.MeasureText(text, caption.Font).Width + 16;
            };
            return caption;
        }

        /// <summary>
        /// Height a settings row really needs. A never-shown AutoSize FlowLayoutPanel (the "Use" + "Middle" pair)
        /// still reports the 100 px default height, which made that row three times too tall.
        /// </summary>
        private static int RowControlHeight(Control control)
        {
            FlowLayoutPanel flow = control as FlowLayoutPanel;
            if (flow != null && flow.AutoSize)
                return flow.GetPreferredSize(Size.Empty).Height;
            return control.Height;
        }

        /// <summary>A square-framed group of rows (one gradient set) to place inside a card with a null row key.</summary>
        private static GroupBox CreateSettingsGroup(string title, KeyValuePair<string, Control>[] rows,
            int minRowHeight = 42, float labelPercent = 40f)
        {
            int rowsHeight = rows.Sum(row => Math.Max(minRowHeight, RowControlHeight(row.Value)));
            GroupBox group = new GroupBox
            {
                Text = title,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = Color.FromArgb(40, 45, 55),
                BackColor = Color.White,
                Height = 34 + rowsHeight,
                Margin = new Padding(0, 0, 0, 8)
            };
            TableLayoutPanel table = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = rows.Length,
                BackColor = Color.White,
                Font = new Font("Segoe UI", 9f),
                ForeColor = Color.FromArgb(80, 85, 95),
                Padding = new Padding(8, 0, 8, 0)
            };
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, labelPercent));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f - labelPercent));
            for (int i = 0; i < rows.Length; i++)
            {
                Label label = new Label
                {
                    Text = rows[i].Key,
                    Font = new Font("Segoe UI", 10f),
                    ForeColor = Color.FromArgb(80, 85, 95),
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleLeft,
                    AutoEllipsis = true
                };
                Control input = rows[i].Value;
                if (input is Panel && input.Tag is TrackBar)
                    input.Dock = DockStyle.Fill;
                else if (input.Dock != DockStyle.Fill)
                    input.Anchor = AnchorStyles.Right;
                table.RowStyles.Add(new RowStyle(SizeType.Absolute, Math.Max(minRowHeight, RowControlHeight(input))));
                table.Controls.Add(label, 0, i);
                table.Controls.Add(input, 1, i);
            }
            group.Controls.Add(table);
            return group;
        }

        private static void AddSettingsCard(FlowLayoutPanel parent, string title, KeyValuePair<string, Control>[] rows)
        {
            int rowsHeight = rows.Sum(row => Math.Max(42, row.Value.Height));
            Panel card = new Panel
            {
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Width = Math.Max(0, parent.ClientSize.Width),
                Height = 62 + rowsHeight,
                Margin = new Padding(0, 0, 0, 10),
            };
            Label heading = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                ForeColor = Color.FromArgb(40, 45, 55),
                Location = new Point(18, 12),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                AutoSize = false,
                AutoEllipsis = true,
                Height = 32,
                Width = Math.Max(120, card.Width - 36),
                TextAlign = ContentAlignment.MiddleLeft
            };
            TableLayoutPanel table = new TableLayoutPanel
            {
                Location = new Point(18, 46),
                Size = new Size(Math.Max(0, card.Width - 36), rowsHeight),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                ColumnCount = 2,
                RowCount = rows.Length,
                BackColor = Color.White,
                Padding = Padding.Empty,
                Margin = Padding.Empty
            };
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32f));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 68f));
            for (int i = 0; i < rows.Length; i++)
            {
                if (rows[i].Key == null)
                {
                    // Framed group: spans both columns.
                    Control group = rows[i].Value;
                    group.Dock = DockStyle.Fill;
                    table.RowStyles.Add(new RowStyle(SizeType.Absolute, group.Height));
                    table.Controls.Add(group, 0, i);
                    table.SetColumnSpan(group, 2);
                    continue;
                }
                Label label = new Label
                {
                    Text = rows[i].Key,
                    Font = new Font("Segoe UI", 10f),
                    ForeColor = Color.FromArgb(80, 85, 95),
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleLeft,
                    AutoEllipsis = true
                };
                Control input = rows[i].Value;
                if (input is Panel && input.Tag is TrackBar)
                    input.Dock = DockStyle.Fill;
                else if (input.Dock != DockStyle.Fill)
                    input.Anchor = AnchorStyles.Right;
                table.RowStyles.Add(new RowStyle(SizeType.Absolute, Math.Max(42, input.Height)));
                table.Controls.Add(label, 0, i);
                table.Controls.Add(input, 1, i);
            }
            card.Controls.Add(heading);
            card.Controls.Add(table);
            card.Resize += delegate
            {
                heading.Width = Math.Max(120, card.ClientSize.Width - 36);
                table.Size = new Size(Math.Max(0, card.ClientSize.Width - 36), Math.Max(0, card.ClientSize.Height - 56));
            };
            parent.Controls.Add(card);
            ResizeSettingsColumn(parent);
        }

        private static void CopySettings(GradientTheaterSettings source, GradientTheaterSettings destination)
        {
            destination.LoggingEnabled = source.LoggingEnabled;
            destination.BackgroundMiddleEnabled = source.BackgroundMiddleEnabled;
            destination.BackgroundMiddleArgb = source.BackgroundMiddleArgb;
            destination.ShowVolumeSlider = source.ShowVolumeSlider;
            destination.PlayerControlButtonSizes = (int[])source.PlayerControlButtonSizes.Clone();
            destination.PlayerControlCornerPercents = (int[])source.PlayerControlCornerPercents.Clone();
            destination.PlayerControlSquareCornerRadii = (int[])source.PlayerControlSquareCornerRadii.Clone();
            destination.PlayerControlIconPercents = (int[])source.PlayerControlIconPercents.Clone();
            destination.PlayerControlIconOffsetX = (int[])source.PlayerControlIconOffsetX.Clone();
            destination.PlayerControlIconOffsetY = (int[])source.PlayerControlIconOffsetY.Clone();
            destination.PlayerControlOnColors = (int[])source.PlayerControlOnColors.Clone();
            destination.PlayerControlFaceColors = (int[])source.PlayerControlFaceColors.Clone();
            destination.PlayerControlSpacing = source.PlayerControlSpacing;
            destination.PlayerControlVolumeWidth = source.PlayerControlVolumeWidth;
            destination.PlayerControlsHorizontalOffset = source.PlayerControlsHorizontalOffset;
            destination.PlayerControlsVerticalOffset = source.PlayerControlsVerticalOffset;
            destination.PlayerBarButtonStyle = source.PlayerBarButtonStyle;
            destination.PlayerBarNeumorphDistance = source.PlayerBarNeumorphDistance;
            destination.PlayerBarIconRoundness = source.PlayerBarIconRoundness;
            destination.PlayerBarNeumorphStrength = source.PlayerBarNeumorphStrength;
            destination.PlayerControlButtonVisible = (bool[])source.PlayerControlButtonVisible.Clone();
            destination.PlayerControlElementSides = (int[])source.PlayerControlElementSides.Clone();
            destination.PlayerControlElementSpacing = (int[])source.PlayerControlElementSpacing.Clone();
            destination.PlayerControlElementOrder = (int[])source.PlayerControlElementOrder.Clone();
            destination.PlayerControlCustomIcons = (string[])source.PlayerControlCustomIcons.Clone();
            destination.PlayerControlStateCustomIcons = (string[])source.PlayerControlStateCustomIcons.Clone();
            destination.CustomButtonExists = (bool[])source.CustomButtonExists.Clone();
            destination.CustomButtonActionTypes = (int[])source.CustomButtonActionTypes.Clone();
            destination.CustomButtonActionValues = (string[])source.CustomButtonActionValues.Clone();
            destination.CustomButtonNames = (string[])source.CustomButtonNames.Clone();
            destination.ProgressBarShowTags = source.ProgressBarShowTags;
            destination.ProgressBarTagPreset = source.ProgressBarTagPreset;
            destination.ProgressBarTagFontSize = source.ProgressBarTagFontSize;
            destination.ProgressBarTagGap = source.ProgressBarTagGap;
            destination.ProgressBarTagColorArgb = source.ProgressBarTagColorArgb;
            destination.ArtworkPopupSize = source.ArtworkPopupSize;
            destination.ArtworkPopupOffsetX = source.ArtworkPopupOffsetX;
            destination.ArtworkPopupOffsetY = source.ArtworkPopupOffsetY;
            destination.ArtworkPopupCorner = source.ArtworkPopupCorner;
            destination.ArtworkPopupStyle = source.ArtworkPopupStyle;
            destination.ArtworkPopupNeumorphDistance = source.ArtworkPopupNeumorphDistance;
            destination.ArtworkPopupInsideWidth = source.ArtworkPopupInsideWidth;
            destination.ArtworkPopupInsideStrength = source.ArtworkPopupInsideStrength;
            destination.ArtworkPopupBorderWidth = source.ArtworkPopupBorderWidth;
            destination.ArtworkPopupBorderTopArgb = source.ArtworkPopupBorderTopArgb;
            destination.ArtworkPopupBorderBottomArgb = source.ArtworkPopupBorderBottomArgb;
            destination.ArtworkPopupBorderMiddleEnabled = source.ArtworkPopupBorderMiddleEnabled;
            destination.ArtworkPopupBorderMiddleArgb = source.ArtworkPopupBorderMiddleArgb;
            destination.ProgressBarTimesAbove = source.ProgressBarTimesAbove;
            destination.ProgressBarTimeGap = source.ProgressBarTimeGap;
            destination.PlayIconOffsetX = source.PlayIconOffsetX;
            destination.PlayIconOffsetY = source.PlayIconOffsetY;
            destination.PauseIconOffsetX = source.PauseIconOffsetX;
            destination.PauseIconOffsetY = source.PauseIconOffsetY;
            destination.PlayerControlElementOffsetY = (int[])source.PlayerControlElementOffsetY.Clone();
            destination.PlayerControlElementOffsetX = (int[])source.PlayerControlElementOffsetX.Clone();
            destination.ProgressBarTagOffsetY = source.ProgressBarTagOffsetY;
            destination.VolumeSliderNeumorphic = source.VolumeSliderNeumorphic;
            destination.VolumeKnobColorArgb = source.VolumeKnobColorArgb;
            destination.VolumeSliderThickness = source.VolumeSliderThickness;
            destination.ProgressBarTagInsetLeft = source.ProgressBarTagInsetLeft;
            destination.ProgressBarTagInsetRight = source.ProgressBarTagInsetRight;
            destination.SpacerExists = (bool[])source.SpacerExists.Clone();
            destination.SpacerWidths = (int[])source.SpacerWidths.Clone();
            destination.ShowPlaybackProgress = source.ShowPlaybackProgress;
            destination.PlaybackProgressWidthPercent = source.PlaybackProgressWidthPercent;
            destination.PlayerBarProgressSpacing = source.PlayerBarProgressSpacing;
            destination.ProgressBarWidth = source.ProgressBarWidth;
            destination.ProgressBarThickness = source.ProgressBarThickness;
            destination.ProgressBarColorArgb = source.ProgressBarColorArgb;
            destination.ProgressBarUnplayedColorArgb = source.ProgressBarUnplayedColorArgb;
            destination.PlaybackTimeFontSize = source.PlaybackTimeFontSize;
            destination.ProgressTimeOffsetX = source.ProgressTimeOffsetX;
            destination.ShowRemainingTime = source.ShowRemainingTime;
            destination.BackgroundTopArgb = source.BackgroundTopArgb;
            destination.BackgroundBottomArgb = source.BackgroundBottomArgb;
            destination.TrackInfoTag = source.TrackInfoTag;
            destination.TrackInfoTags = source.TrackInfoTags;
        }

        private static void MigrateLegacyPluginDataDirectory(string pluginDirectory, string destinationDirectory)
        {
            string legacyDirectory = Path.Combine(pluginDirectory, "GradientTheatreMode");
            if (!Directory.Exists(legacyDirectory))
                return;

            if (!Directory.Exists(destinationDirectory))
            {
                try
                {
                    Directory.Move(legacyDirectory, destinationDirectory);
                    return;
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("Could not move legacy plugin data directory: " + ex);
                }
            }

            try { Directory.CreateDirectory(destinationDirectory); }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Could not create SidbaPlayerButtons data directory: " + ex);
                return;
            }

            string[] legacyFiles;
            try { legacyFiles = Directory.GetFiles(legacyDirectory, "*", SearchOption.AllDirectories); }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Could not enumerate legacy plugin data: " + ex);
                return;
            }

            string legacyRoot = Path.GetFullPath(legacyDirectory).TrimEnd(Path.DirectorySeparatorChar) +
                Path.DirectorySeparatorChar;
            foreach (string source in legacyFiles)
            {
                string relativePath = source.Substring(legacyRoot.Length);
                string destination = Path.Combine(destinationDirectory, relativePath);
                try
                {
                    if (File.Exists(destination))
                        continue;
                    string destinationFolder = Path.GetDirectoryName(destination);
                    if (!string.IsNullOrEmpty(destinationFolder))
                        Directory.CreateDirectory(destinationFolder);
                    File.Move(source, destination);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("Could not migrate legacy plugin data file " +
                        relativePath + ": " + ex);
                }
            }
        }

        private bool LoadSettings(string settingsFileOverride = null)
        {
            try
            {
                List<string> settingsPaths = new List<string>();
                if (!string.IsNullOrWhiteSpace(settingsFileOverride))
                {
                    string overrideDirectory = Directory.Exists(settingsFileOverride)
                        ? settingsFileOverride
                        : Path.GetDirectoryName(settingsFileOverride);
                    if (Directory.Exists(settingsFileOverride) ||
                        string.Equals(Path.GetExtension(settingsFileOverride), ".profile",
                            StringComparison.OrdinalIgnoreCase))
                    {
                        if (!Directory.Exists(settingsFileOverride))
                        {
                            string profileName = Path.GetFileNameWithoutExtension(settingsFileOverride);
                            overrideDirectory = Path.Combine(overrideDirectory, profileName);
                        }
                        foreach (string fileName in new[]
                        {
                            "Display.settings", "Player.settings", "Text.settings", "Window.settings"
                        })
                        {
                            string path = Path.Combine(overrideDirectory, fileName);
                            if (File.Exists(path))
                                settingsPaths.Add(path);
                        }
                    }
                    else if (Directory.Exists(overrideDirectory) &&
                        new[] { "Display.settings", "Player.settings", "Text.settings", "Window.settings" }
                            .Contains(Path.GetFileName(settingsFileOverride), StringComparer.OrdinalIgnoreCase))
                    {
                        settingsPaths.AddRange(new[] { "Display.settings", "Player.settings", "Text.settings", "Window.settings" }
                            .Select(fileName => Path.Combine(overrideDirectory, fileName))
                            .Where(File.Exists));
                    }
                    else
                        settingsPaths.Add(settingsFileOverride);
                }
                else
                {
                    string pluginDirectory = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
                    if (string.IsNullOrWhiteSpace(pluginDirectory))
                        throw new InvalidOperationException("Could not determine the plugin installation directory.");
                    string legacyPluginDataDirectory = Path.Combine(pluginDirectory, "GradientTheatreMode");
                    _settingsDirectory = Path.Combine(pluginDirectory, "SidbaPlayerButtons");
                    _settingsFilePath = _settingsDirectory;
                    MigrateLegacyPluginDataDirectory(pluginDirectory, _settingsDirectory);
                    Directory.CreateDirectory(_settingsDirectory);
                    foreach (string fileName in new[]
                    {
                        "Display.settings", "Player.settings", "Text.settings", "Window.settings"
                    })
                    {
                        string path = Path.Combine(_settingsDirectory, fileName);
                        if (!File.Exists(path))
                            path = Path.Combine(legacyPluginDataDirectory, fileName);
                        if (File.Exists(path))
                            settingsPaths.Add(path);
                    }

                    if (settingsPaths.Count == 0)
                    {
                        string legacyDirectory = _api.Setting_GetPersistentStoragePath != null
                            ? _api.Setting_GetPersistentStoragePath()
                            : null;
                        if (string.IsNullOrWhiteSpace(legacyDirectory))
                            legacyDirectory = Path.Combine(
                                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "MusicBee");
                        string[] legacyPaths =
                        {
                            Path.Combine(pluginDirectory, "GradientTheaterMode.settings"),
                            Path.Combine(_settingsDirectory, "GradientTheaterMode.settings"),
                            Path.Combine(legacyPluginDataDirectory, "GradientTheaterMode.settings"),
                            Path.Combine(legacyDirectory, "GradientTheaterMode.settings"),
                            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                                "MusicBee", "GradientTheatreMode", "GradientTheaterMode.settings")
                        };
                        string legacyPath = legacyPaths.FirstOrDefault(File.Exists);
                        if (legacyPath != null)
                            settingsPaths.Add(legacyPath);
                    }
                }

                if (settingsPaths.Count == 0)
                    return false;

                foreach (string settingsPath in settingsPaths)
                foreach (string line in File.ReadAllLines(settingsPath))
                {
                    string[] parts = line.Split(new[] { '=' }, 2);
                    if (parts.Length != 2)
                        continue;
                    int number;
                    int controlIndex;
                    if (TryParseIndexedSetting(parts[0], "PlayerControlSize", out controlIndex) &&
                        int.TryParse(parts[1], out number))
                    {
                        _settings.PlayerControlButtonSizes[controlIndex] = Math.Max(20, Math.Min(100, number));
                        continue;
                    }
                    if (TryParseIndexedSetting(parts[0], "PlayerControlCorner", out controlIndex) &&
                        int.TryParse(parts[1], out number))
                    {
                        _settings.PlayerControlCornerPercents[controlIndex] = Math.Max(0, Math.Min(100, number));
                        continue;
                    }
                    if (TryParseIndexedSetting(parts[0], "PlayerControlSquareCornerRadius", out controlIndex) &&
                        int.TryParse(parts[1], out number))
                    {
                        _settings.PlayerControlSquareCornerRadii[controlIndex] = Math.Max(0, Math.Min(50, number));
                        continue;
                    }
                    if (TryParseIndexedSetting(parts[0], "PlayerControlIcon", out controlIndex) &&
                        int.TryParse(parts[1], out number))
                    {
                        _settings.PlayerControlIconPercents[controlIndex] = Math.Max(20, Math.Min(80, number));
                        continue;
                    }
                    if (TryParseIndexedSetting(parts[0], "PlayerControlIconOffsetX", out controlIndex) &&
                        int.TryParse(parts[1], out number))
                    {
                        _settings.PlayerControlIconOffsetX[controlIndex] = Math.Max(-50, Math.Min(50, number));
                        continue;
                    }
                    if (TryParseIndexedSetting(parts[0], "PlayerControlIconOffsetY", out controlIndex) &&
                        int.TryParse(parts[1], out number))
                    {
                        _settings.PlayerControlIconOffsetY[controlIndex] = Math.Max(-50, Math.Min(50, number));
                        continue;
                    }
                    if (TryParseIndexedSetting(parts[0], "PlayerControlFaceColor", out controlIndex) &&
                        int.TryParse(parts[1], out number))
                    {
                        _settings.PlayerControlFaceColors[controlIndex] = number;
                        continue;
                    }
                    if (TryParseIndexedSetting(parts[0], "PlayerControlOnColor", out controlIndex, 6) &&
                        int.TryParse(parts[1], out number))
                    {
                        _settings.PlayerControlOnColors[controlIndex] = number;
                        continue;
                    }
                    if (TryParseIndexedSetting(parts[0], "PlayerControlSide", out controlIndex) &&
                        int.TryParse(parts[1], out number))
                    {
                        if (controlIndex < _settings.PlayerControlElementSides.Length)
                            _settings.PlayerControlElementSides[controlIndex] = Math.Max(0, Math.Min(2, number));
                        continue;
                    }
                    if (TryParseIndexedSetting(parts[0], "PlayerControlVisible", out controlIndex, 24))
                    {
                        bool visible;
                        if (controlIndex < _settings.PlayerControlButtonVisible.Length &&
                            bool.TryParse(parts[1], out visible))
                            _settings.PlayerControlButtonVisible[controlIndex] = visible;
                        continue;
                    }
                    if (TryParseIndexedSetting(parts[0], "PlayerControlCustomExists", out controlIndex, 10))
                    {
                        bool customExists;
                        if (bool.TryParse(parts[1], out customExists))
                            _settings.CustomButtonExists[controlIndex] = customExists;
                        continue;
                    }
                    if (TryParseIndexedSetting(parts[0], "PlayerControlCustomType", out controlIndex, 10))
                    {
                        if (int.TryParse(parts[1], out number))
                            _settings.CustomButtonActionTypes[controlIndex] = Math.Max(0, Math.Min(2, number));
                        continue;
                    }
                    if (TryParseIndexedSetting(parts[0], "PlayerControlCustomValue", out controlIndex, 10))
                    {
                        _settings.CustomButtonActionValues[controlIndex] = parts[1];
                        continue;
                    }
                    if (TryParseIndexedSetting(parts[0], "PlayerControlCustomName", out controlIndex, 10))
                    {
                        _settings.CustomButtonNames[controlIndex] = parts[1];
                        continue;
                    }
                    if (TryParseIndexedSetting(parts[0], "PlayerControlElementOffsetX", out controlIndex, 35))
                    {
                        if (int.TryParse(parts[1], out number))
                            _settings.PlayerControlElementOffsetX[controlIndex] = Math.Max(-300, Math.Min(300, number));
                        continue;
                    }
                    if (TryParseIndexedSetting(parts[0], "PlayerControlElementOffsetY", out controlIndex, 35))
                    {
                        if (int.TryParse(parts[1], out number))
                            _settings.PlayerControlElementOffsetY[controlIndex] = Math.Max(-300, Math.Min(300, number));
                        continue;
                    }
                    if (TryParseIndexedSetting(parts[0], "PlayerControlSpacerExists", out controlIndex, 10))
                    {
                        bool spacerExists;
                        if (bool.TryParse(parts[1], out spacerExists))
                            _settings.SpacerExists[controlIndex] = spacerExists;
                        continue;
                    }
                    if (TryParseIndexedSetting(parts[0], "PlayerControlSpacerWidth", out controlIndex, 10))
                    {
                        if (int.TryParse(parts[1], out number))
                            _settings.SpacerWidths[controlIndex] = Math.Max(0, Math.Min(300, number));
                        continue;
                    }
                    if (TryParseIndexedSetting(parts[0], "PlayerControlGap", out controlIndex, 35) &&
                        int.TryParse(parts[1], out number))
                    {
                        _settings.PlayerControlElementSpacing[controlIndex] = Math.Max(0, Math.Min(80, number));
                        continue;
                    }
                    if (TryParseIndexedSetting(parts[0], "PlayerControlOrder", out controlIndex, 35) &&
                        int.TryParse(parts[1], out number))
                    {
                        if (controlIndex < _settings.PlayerControlElementOrder.Length &&
                            number >= 0 && number < _settings.PlayerControlElementOrder.Length)
                            _settings.PlayerControlElementOrder[controlIndex] = number;
                        continue;
                    }
                    if (TryParseIndexedSetting(parts[0], "PlayerControlCustomIcon", out controlIndex, 24) &&
                        controlIndex < _settings.PlayerControlCustomIcons.Length)
                    {
                        _settings.PlayerControlCustomIcons[controlIndex] = parts[1];
                        continue;
                    }
                    if (TryParseIndexedSetting(parts[0], "PlayerControlStateIcon", out controlIndex, 72))
                    {
                        _settings.PlayerControlStateCustomIcons[controlIndex] = parts[1];
                        continue;
                    }
                    switch (parts[0])
                    {
                        case "LoggingEnabled": if (bool.TryParse(parts[1], out bool loggingOn)) { _settings.LoggingEnabled = loggingOn; PluginLog.Enabled = loggingOn; } break;
                        case "BackgroundMiddleEnabled": if (bool.TryParse(parts[1], out bool backgroundMiddleOnLoaded)) _settings.BackgroundMiddleEnabled = backgroundMiddleOnLoaded; break;
                        case "BackgroundMiddleArgb": if (int.TryParse(parts[1], out number)) _settings.BackgroundMiddleArgb = number; break;
                        case "ShowVolumeSlider": if (bool.TryParse(parts[1], out bool showVolumeSlider)) _settings.ShowVolumeSlider = showVolumeSlider; break;
                        case "ShowPlaybackProgress": if (bool.TryParse(parts[1], out bool showPlaybackProgress)) _settings.ShowPlaybackProgress = showPlaybackProgress; break;
                        case "PlaybackProgressWidthPercent": if (int.TryParse(parts[1], out number)) _settings.PlaybackProgressWidthPercent = Math.Max(20, Math.Min(100, number)); break;
                        case "PlayerBarProgressSpacing": if (int.TryParse(parts[1], out number)) _settings.PlayerBarProgressSpacing = Math.Max(0, Math.Min(100, number)); break;
                        case "ProgressBarWidth": if (int.TryParse(parts[1], out number)) _settings.ProgressBarWidth = Math.Max(60, Math.Min(1200, number)); break;
                        case "PlayerControlArtworkPopupStyle": if (int.TryParse(parts[1], out number)) _settings.ArtworkPopupStyle = Math.Max(0, Math.Min(2, number)); break;
                        case "PlayerControlArtworkPopupNeumorphDistance": if (int.TryParse(parts[1], out number)) _settings.ArtworkPopupNeumorphDistance = Math.Max(2, Math.Min(30, number)); break;
                        case "PlayerControlArtworkPopupBorderWidth": if (int.TryParse(parts[1], out number)) _settings.ArtworkPopupBorderWidth = Math.Max(0, Math.Min(80, number)); break;
                        case "PlayerControlArtworkPopupInsideWidth": if (int.TryParse(parts[1], out number)) _settings.ArtworkPopupInsideWidth = Math.Max(2, Math.Min(150, number)); break;
                        case "PlayerControlArtworkPopupInsideStrength": if (int.TryParse(parts[1], out number)) _settings.ArtworkPopupInsideStrength = Math.Max(10, Math.Min(100, number)); break;
                        case "PlayerControlArtworkPopupBorderTopArgb": if (int.TryParse(parts[1], out number)) _settings.ArtworkPopupBorderTopArgb = number; break;
                        case "PlayerControlArtworkPopupBorderBottomArgb": if (int.TryParse(parts[1], out number)) _settings.ArtworkPopupBorderBottomArgb = number; break;
                        case "PlayerControlArtworkPopupBorderMiddleEnabled": if (bool.TryParse(parts[1], out bool popupMiddleOnLoaded)) _settings.ArtworkPopupBorderMiddleEnabled = popupMiddleOnLoaded; break;
                        case "PlayerControlArtworkPopupBorderMiddleArgb": if (int.TryParse(parts[1], out number)) _settings.ArtworkPopupBorderMiddleArgb = number; break;
                        case "PlayerControlArtworkPopupOffsetX": if (int.TryParse(parts[1], out number)) _settings.ArtworkPopupOffsetX = Math.Max(-4000, Math.Min(4000, number)); break;
                        case "PlayerControlArtworkPopupOffsetY": if (int.TryParse(parts[1], out number)) _settings.ArtworkPopupOffsetY = Math.Max(-4000, Math.Min(4000, number)); break;
                        case "PlayerControlArtworkPopupCorner": if (int.TryParse(parts[1], out number)) _settings.ArtworkPopupCorner = Math.Max(0, Math.Min(600, number)); break;
                        case "ProgressBarTagOffsetY": if (int.TryParse(parts[1], out number)) _settings.ProgressBarTagOffsetY = Math.Max(-300, Math.Min(300, number)); break;
                        case "ProgressBarTimesAbove": if (bool.TryParse(parts[1], out bool progressTimesAboveLoaded)) _settings.ProgressBarTimesAbove = progressTimesAboveLoaded; break;
                        case "ProgressBarTimeGap": if (int.TryParse(parts[1], out number)) _settings.ProgressBarTimeGap = Math.Max(-20, Math.Min(80, number)); break;
                        case "PlayerControlPlayIconOffsetX": if (int.TryParse(parts[1], out number)) _settings.PlayIconOffsetX = Math.Max(-60, Math.Min(60, number)); break;
                        case "PlayerControlPlayIconOffsetY": if (int.TryParse(parts[1], out number)) _settings.PlayIconOffsetY = Math.Max(-60, Math.Min(60, number)); break;
                        case "PlayerControlPauseIconOffsetX": if (int.TryParse(parts[1], out number)) _settings.PauseIconOffsetX = Math.Max(-60, Math.Min(60, number)); break;
                        case "PlayerControlPauseIconOffsetY": if (int.TryParse(parts[1], out number)) _settings.PauseIconOffsetY = Math.Max(-60, Math.Min(60, number)); break;
                        case "PlayerControlVolumeThickness": if (int.TryParse(parts[1], out number)) _settings.VolumeSliderThickness = Math.Max(2, Math.Min(24, number)); break;
                        case "PlayerControlVolumeKnobColor": if (int.TryParse(parts[1], out number)) _settings.VolumeKnobColorArgb = number; break;
                        case "PlayerControlVolumeNeumorphic": if (bool.TryParse(parts[1], out bool volumeNeumorphic)) _settings.VolumeSliderNeumorphic = volumeNeumorphic; break;
                        case "PlayerControlArtworkPopupSize": if (int.TryParse(parts[1], out number)) _settings.ArtworkPopupSize = Math.Max(200, Math.Min(3000, number)); break;
                        case "ProgressBarTagInsetLeft": if (int.TryParse(parts[1], out number)) _settings.ProgressBarTagInsetLeft = Math.Max(0, Math.Min(600, number)); break;
                        case "ProgressBarTagInsetRight": if (int.TryParse(parts[1], out number)) _settings.ProgressBarTagInsetRight = Math.Max(0, Math.Min(600, number)); break;
                        case "ProgressBarShowTags": if (bool.TryParse(parts[1], out bool progressShowTags)) _settings.ProgressBarShowTags = progressShowTags; break;
                        case "ProgressBarTagPreset": if (int.TryParse(parts[1], out number)) _settings.ProgressBarTagPreset = Math.Max(0, Math.Min(5, number)); break;
                        case "ProgressBarTagFontSize": if (int.TryParse(parts[1], out number)) _settings.ProgressBarTagFontSize = Math.Max(8, Math.Min(48, number)); break;
                        case "ProgressBarTagGap": if (int.TryParse(parts[1], out number)) _settings.ProgressBarTagGap = Math.Max(-40, Math.Min(40, number)); break;
                        case "ProgressBarTagColorArgb": if (int.TryParse(parts[1], out number)) _settings.ProgressBarTagColorArgb = number; break;
                        case "ProgressBarThickness": if (int.TryParse(parts[1], out number)) _settings.ProgressBarThickness = Math.Max(2, Math.Min(24, number)); break;
                        case "ProgressBarColorArgb": if (int.TryParse(parts[1], out number)) _settings.ProgressBarColorArgb = number; break;
                        case "ProgressBarUnplayedColorArgb": if (int.TryParse(parts[1], out number)) _settings.ProgressBarUnplayedColorArgb = number; break;
                        case "PlaybackTimeFontSize": if (int.TryParse(parts[1], out number)) _settings.PlaybackTimeFontSize = Math.Max(8, Math.Min(32, number)); break;
                        case "ProgressTimeOffsetX": if (int.TryParse(parts[1], out number)) _settings.ProgressTimeOffsetX = Math.Max(-600, Math.Min(600, number)); break;
                        case "ShowRemainingTime": if (bool.TryParse(parts[1], out bool showRemainingTime)) _settings.ShowRemainingTime = showRemainingTime; break;
                        case "PlayerControlButtonSize":
                            if (int.TryParse(parts[1], out number))
                                for (int i = 0; i < _settings.PlayerControlButtonSizes.Length; i++)
                                    _settings.PlayerControlButtonSizes[i] = Math.Max(20, Math.Min(100, number));
                            break;
                        case "PlayerControlSpacing":
                            if (int.TryParse(parts[1], out number))
                            {
                                _settings.PlayerControlSpacing = Math.Max(0, Math.Min(60, number));
                                for (int i = 0; i < _settings.PlayerControlElementSpacing.Length; i++)
                                    _settings.PlayerControlElementSpacing[i] = _settings.PlayerControlSpacing;
                            }
                            break;
                        case "PlayerControlVolumeWidth": if (int.TryParse(parts[1], out number)) _settings.PlayerControlVolumeWidth = Math.Max(60, Math.Min(400, number)); break;
                        case "PlayerControlsHorizontalOffset": if (int.TryParse(parts[1], out number)) _settings.PlayerControlsHorizontalOffset = Math.Max(-600, Math.Min(600, number)); break;
                        case "PlayerControlsVerticalOffset": if (int.TryParse(parts[1], out number)) _settings.PlayerControlsVerticalOffset = Math.Max(-150, Math.Min(150, number)); break;
                        case "PlayerBarButtonStyle": if (int.TryParse(parts[1], out number)) _settings.PlayerBarButtonStyle = Math.Max(0, Math.Min(2, number)); break;
                        case "PlayerBarIconRoundness": if (int.TryParse(parts[1], out number)) _settings.PlayerBarIconRoundness = Math.Max(0, Math.Min(100, number)); break;
                        case "PlayerBarNeumorphDistance": if (int.TryParse(parts[1], out number)) _settings.PlayerBarNeumorphDistance = Math.Max(2, Math.Min(20, number)); break;
                        case "PlayerBarNeumorphStrength": if (int.TryParse(parts[1], out number)) _settings.PlayerBarNeumorphStrength = Math.Max(10, Math.Min(100, number)); break;
                        case "BackgroundTopArgb": if (int.TryParse(parts[1], out number)) _settings.BackgroundTopArgb = number; break;
                        case "BackgroundBottomArgb": if (int.TryParse(parts[1], out number)) _settings.BackgroundBottomArgb = number; break;
                        case "TrackInfoTag":
                            if (int.TryParse(parts[1], out number) &&
                                Array.Exists(CreateTrackInfoTagOptions(), option => option.Value == number))
                                _settings.TrackInfoTag = number;
                            break;
                        case "TrackInfoTags": _settings.TrackInfoTags = parts[1]; break;
                        case "SettingsWindowX": if (int.TryParse(parts[1], out number)) _settings.SettingsWindowX = number; break;
                        case "SettingsWindowY": if (int.TryParse(parts[1], out number)) _settings.SettingsWindowY = number; break;
                        case "SettingsWindowWidth": if (int.TryParse(parts[1], out number)) _settings.SettingsWindowWidth = Math.Max(700, Math.Min(3000, number)); break;
                        case "SettingsWindowHeight": if (int.TryParse(parts[1], out number)) _settings.SettingsWindowHeight = Math.Max(500, Math.Min(2000, number)); break;
                    }
                }
                int[] order = _settings.PlayerControlElementOrder;
                if (order.Length != 34 || order.Distinct().Count() != 34 ||
                    order.Any(item => item < 0 || item >= 34))
                    _settings.PlayerControlElementOrder = Enumerable.Range(0, 34).ToArray();
                return true;
            }
            catch (Exception ex)
            {
                TracePluginError("load settings", ex);
                return false;
            }
        }

        private static bool TryParseIndexedSetting(string setting, string prefix, out int index,
            int itemCount = 23)
        {
            index = -1;
            if (!setting.StartsWith(prefix, StringComparison.Ordinal) ||
                !int.TryParse(setting.Substring(prefix.Length), NumberStyles.None,
                    CultureInfo.InvariantCulture, out index))
                return false;
            return index >= 0 && index < itemCount;
        }

        private bool SaveSettings()
        {
            if (string.IsNullOrWhiteSpace(_settingsFilePath))
            {
                TracePluginMessage("settings could not be saved because the settings file path is unavailable");
                return false;
            }
            string[] lines = new[] {
                "LoggingEnabled=" + _settings.LoggingEnabled.ToString(CultureInfo.InvariantCulture),
                "BackgroundMiddleEnabled=" + _settings.BackgroundMiddleEnabled.ToString(CultureInfo.InvariantCulture),
                "BackgroundMiddleArgb=" + _settings.BackgroundMiddleArgb.ToString(CultureInfo.InvariantCulture),
                "ShowVolumeSlider=" + _settings.ShowVolumeSlider.ToString(CultureInfo.InvariantCulture),
                "ShowPlaybackProgress=" + _settings.ShowPlaybackProgress.ToString(CultureInfo.InvariantCulture),
                "PlaybackProgressWidthPercent=" + _settings.PlaybackProgressWidthPercent.ToString(CultureInfo.InvariantCulture),
                "PlayerBarProgressSpacing=" + _settings.PlayerBarProgressSpacing.ToString(CultureInfo.InvariantCulture),
                "ProgressBarWidth=" + _settings.ProgressBarWidth.ToString(CultureInfo.InvariantCulture),
                "ProgressBarThickness=" + _settings.ProgressBarThickness.ToString(CultureInfo.InvariantCulture),
                "ProgressBarColorArgb=" + _settings.ProgressBarColorArgb.ToString(CultureInfo.InvariantCulture),
                "ProgressBarUnplayedColorArgb=" + _settings.ProgressBarUnplayedColorArgb.ToString(CultureInfo.InvariantCulture),
                "PlaybackTimeFontSize=" + _settings.PlaybackTimeFontSize.ToString(CultureInfo.InvariantCulture),
                "ProgressTimeOffsetX=" + _settings.ProgressTimeOffsetX.ToString(CultureInfo.InvariantCulture),
                "ShowRemainingTime=" + _settings.ShowRemainingTime.ToString(CultureInfo.InvariantCulture),
                "PlayerControlSpacing=" + _settings.PlayerControlSpacing.ToString(CultureInfo.InvariantCulture),
                "PlayerControlVolumeWidth=" + _settings.PlayerControlVolumeWidth.ToString(CultureInfo.InvariantCulture),
                "PlayerControlsHorizontalOffset=" + _settings.PlayerControlsHorizontalOffset.ToString(CultureInfo.InvariantCulture),
                "PlayerControlsVerticalOffset=" + _settings.PlayerControlsVerticalOffset.ToString(CultureInfo.InvariantCulture),
                "PlayerBarButtonStyle=" + _settings.PlayerBarButtonStyle.ToString(CultureInfo.InvariantCulture),
                "PlayerBarNeumorphDistance=" + _settings.PlayerBarNeumorphDistance.ToString(CultureInfo.InvariantCulture),
                "PlayerBarIconRoundness=" + _settings.PlayerBarIconRoundness.ToString(CultureInfo.InvariantCulture),
                "PlayerControlOnColor0=" + _settings.PlayerControlOnColors[0].ToString(CultureInfo.InvariantCulture),
                "PlayerControlOnColor1=" + _settings.PlayerControlOnColors[1].ToString(CultureInfo.InvariantCulture),
                "PlayerControlOnColor2=" + _settings.PlayerControlOnColors[2].ToString(CultureInfo.InvariantCulture),
                "PlayerControlOnColor3=" + _settings.PlayerControlOnColors[3].ToString(CultureInfo.InvariantCulture),
                "PlayerControlOnColor4=" + _settings.PlayerControlOnColors[4].ToString(CultureInfo.InvariantCulture),
                "PlayerControlOnColor5=" + _settings.PlayerControlOnColors[5].ToString(CultureInfo.InvariantCulture),
                "PlayerBarNeumorphStrength=" + _settings.PlayerBarNeumorphStrength.ToString(CultureInfo.InvariantCulture),
                "BackgroundTopArgb=" + _settings.BackgroundTopArgb.ToString(CultureInfo.InvariantCulture),
                "BackgroundBottomArgb=" + _settings.BackgroundBottomArgb.ToString(CultureInfo.InvariantCulture),
                "TrackInfoTag=" + _settings.TrackInfoTag.ToString(CultureInfo.InvariantCulture),
                "TrackInfoTags=" + _settings.TrackInfoTags,
                "SettingsWindowX=" + _settings.SettingsWindowX.ToString(CultureInfo.InvariantCulture),
                "SettingsWindowY=" + _settings.SettingsWindowY.ToString(CultureInfo.InvariantCulture),
                "SettingsWindowWidth=" + _settings.SettingsWindowWidth.ToString(CultureInfo.InvariantCulture),
                "SettingsWindowHeight=" + _settings.SettingsWindowHeight.ToString(CultureInfo.InvariantCulture)
            };
            for (int i = 0; i < _settings.PlayerControlButtonSizes.Length; i++)
            {
                string[] indexedLines = {
                    "PlayerControlSize" + i.ToString(CultureInfo.InvariantCulture) + "=" +
                        _settings.PlayerControlButtonSizes[i].ToString(CultureInfo.InvariantCulture),
                    "PlayerControlFaceColor" + i.ToString(CultureInfo.InvariantCulture) + "=" +
                        _settings.PlayerControlFaceColors[i].ToString(CultureInfo.InvariantCulture),
                    "PlayerControlCorner" + i.ToString(CultureInfo.InvariantCulture) + "=" +
                        _settings.PlayerControlCornerPercents[i].ToString(CultureInfo.InvariantCulture),
                    "PlayerControlSquareCornerRadius" + i.ToString(CultureInfo.InvariantCulture) + "=" +
                        _settings.PlayerControlSquareCornerRadii[i].ToString(CultureInfo.InvariantCulture),
                    "PlayerControlIcon" + i.ToString(CultureInfo.InvariantCulture) + "=" +
                        _settings.PlayerControlIconPercents[i].ToString(CultureInfo.InvariantCulture),
                    "PlayerControlIconOffsetX" + i.ToString(CultureInfo.InvariantCulture) + "=" +
                        _settings.PlayerControlIconOffsetX[i].ToString(CultureInfo.InvariantCulture),
                    "PlayerControlIconOffsetY" + i.ToString(CultureInfo.InvariantCulture) + "=" +
                        _settings.PlayerControlIconOffsetY[i].ToString(CultureInfo.InvariantCulture),
                    "PlayerControlSide" + i.ToString(CultureInfo.InvariantCulture) + "=" +
                        _settings.PlayerControlElementSides[i].ToString(CultureInfo.InvariantCulture),
                    "PlayerControlGap" + i.ToString(CultureInfo.InvariantCulture) + "=" +
                        _settings.PlayerControlElementSpacing[i].ToString(CultureInfo.InvariantCulture),
                    "PlayerControlOrder" + i.ToString(CultureInfo.InvariantCulture) + "=" +
                        _settings.PlayerControlElementOrder[i].ToString(CultureInfo.InvariantCulture)
                };
                if (i < _settings.PlayerControlButtonVisible.Length)
                    indexedLines = indexedLines.Concat(new[] {
                        "PlayerControlVisible" + i.ToString(CultureInfo.InvariantCulture) + "=" +
                            _settings.PlayerControlButtonVisible[i].ToString(CultureInfo.InvariantCulture)
                    }).ToArray();
                if (i < _settings.PlayerControlCustomIcons.Length)
                    indexedLines = indexedLines.Concat(new[] {
                        "PlayerControlCustomIcon" + i.ToString(CultureInfo.InvariantCulture) + "=" +
                            _settings.PlayerControlCustomIcons[i]
                    }).ToArray();
                lines = lines.Concat(indexedLines).ToArray();
            }
            // The loop above covers 0..22. Element 23 (last custom button) only has these slots:
            lines = lines.Concat(new[]
            {
                "PlayerControlGap23=" + _settings.PlayerControlElementSpacing[23].ToString(CultureInfo.InvariantCulture),
                "PlayerControlOrder23=" + _settings.PlayerControlElementOrder[23].ToString(CultureInfo.InvariantCulture),
                "PlayerControlVisible23=" + _settings.PlayerControlButtonVisible[23].ToString(CultureInfo.InvariantCulture),
                "PlayerControlCustomIcon23=" + _settings.PlayerControlCustomIcons[23],
                "ProgressBarShowTags=" + _settings.ProgressBarShowTags.ToString(CultureInfo.InvariantCulture),
                "ProgressBarTagPreset=" + _settings.ProgressBarTagPreset.ToString(CultureInfo.InvariantCulture),
                "ProgressBarTagFontSize=" + _settings.ProgressBarTagFontSize.ToString(CultureInfo.InvariantCulture),
                "ProgressBarTagGap=" + _settings.ProgressBarTagGap.ToString(CultureInfo.InvariantCulture),
                "ProgressBarTagColorArgb=" + _settings.ProgressBarTagColorArgb.ToString(CultureInfo.InvariantCulture),
                "PlayerControlArtworkPopupSize=" + _settings.ArtworkPopupSize.ToString(CultureInfo.InvariantCulture),
                "PlayerControlArtworkPopupOffsetX=" + _settings.ArtworkPopupOffsetX.ToString(CultureInfo.InvariantCulture),
                "PlayerControlArtworkPopupOffsetY=" + _settings.ArtworkPopupOffsetY.ToString(CultureInfo.InvariantCulture),
                "PlayerControlArtworkPopupCorner=" + _settings.ArtworkPopupCorner.ToString(CultureInfo.InvariantCulture),
                "PlayerControlArtworkPopupStyle=" + _settings.ArtworkPopupStyle.ToString(CultureInfo.InvariantCulture),
                "PlayerControlArtworkPopupNeumorphDistance=" + _settings.ArtworkPopupNeumorphDistance.ToString(CultureInfo.InvariantCulture),
                "PlayerControlArtworkPopupInsideWidth=" + _settings.ArtworkPopupInsideWidth.ToString(CultureInfo.InvariantCulture),
                "PlayerControlArtworkPopupInsideStrength=" + _settings.ArtworkPopupInsideStrength.ToString(CultureInfo.InvariantCulture),
                "PlayerControlArtworkPopupBorderWidth=" + _settings.ArtworkPopupBorderWidth.ToString(CultureInfo.InvariantCulture),
                "PlayerControlArtworkPopupBorderTopArgb=" + _settings.ArtworkPopupBorderTopArgb.ToString(CultureInfo.InvariantCulture),
                "PlayerControlArtworkPopupBorderBottomArgb=" + _settings.ArtworkPopupBorderBottomArgb.ToString(CultureInfo.InvariantCulture),
                "PlayerControlArtworkPopupBorderMiddleEnabled=" + _settings.ArtworkPopupBorderMiddleEnabled.ToString(CultureInfo.InvariantCulture),
                "PlayerControlArtworkPopupBorderMiddleArgb=" + _settings.ArtworkPopupBorderMiddleArgb.ToString(CultureInfo.InvariantCulture),
                "ProgressBarTimesAbove=" + _settings.ProgressBarTimesAbove.ToString(CultureInfo.InvariantCulture),
                "ProgressBarTimeGap=" + _settings.ProgressBarTimeGap.ToString(CultureInfo.InvariantCulture),
                "PlayerControlPlayIconOffsetX=" + _settings.PlayIconOffsetX.ToString(CultureInfo.InvariantCulture),
                "PlayerControlPlayIconOffsetY=" + _settings.PlayIconOffsetY.ToString(CultureInfo.InvariantCulture),
                "PlayerControlPauseIconOffsetX=" + _settings.PauseIconOffsetX.ToString(CultureInfo.InvariantCulture),
                "PlayerControlPauseIconOffsetY=" + _settings.PauseIconOffsetY.ToString(CultureInfo.InvariantCulture),
                "ProgressBarTagOffsetY=" + _settings.ProgressBarTagOffsetY.ToString(CultureInfo.InvariantCulture),
                "PlayerControlVolumeThickness=" + _settings.VolumeSliderThickness.ToString(CultureInfo.InvariantCulture),
                "PlayerControlVolumeNeumorphic=" + _settings.VolumeSliderNeumorphic.ToString(CultureInfo.InvariantCulture),
                "PlayerControlVolumeKnobColor=" + _settings.VolumeKnobColorArgb.ToString(CultureInfo.InvariantCulture),
                "ProgressBarTagInsetLeft=" + _settings.ProgressBarTagInsetLeft.ToString(CultureInfo.InvariantCulture),
                "ProgressBarTagInsetRight=" + _settings.ProgressBarTagInsetRight.ToString(CultureInfo.InvariantCulture)
            }).ToArray();
            for (int oi = 0; oi < _settings.PlayerControlElementOffsetY.Length; oi++)
                lines = lines.Concat(new[]
                {
                    "PlayerControlElementOffsetY" + oi.ToString(CultureInfo.InvariantCulture) + "=" +
                        _settings.PlayerControlElementOffsetY[oi].ToString(CultureInfo.InvariantCulture),
                    "PlayerControlElementOffsetX" + oi.ToString(CultureInfo.InvariantCulture) + "=" +
                        _settings.PlayerControlElementOffsetX[oi].ToString(CultureInfo.InvariantCulture)
                }).ToArray();
            for (int sp = 0; sp < 10; sp++)
                lines = lines.Concat(new[]
                {
                    "PlayerControlSpacerExists" + sp.ToString(CultureInfo.InvariantCulture) + "=" +
                        _settings.SpacerExists[sp].ToString(CultureInfo.InvariantCulture),
                    "PlayerControlSpacerWidth" + sp.ToString(CultureInfo.InvariantCulture) + "=" +
                        _settings.SpacerWidths[sp].ToString(CultureInfo.InvariantCulture),
                    "PlayerControlGap" + (24 + sp).ToString(CultureInfo.InvariantCulture) + "=" +
                        _settings.PlayerControlElementSpacing[24 + sp].ToString(CultureInfo.InvariantCulture),
                    "PlayerControlOrder" + (24 + sp).ToString(CultureInfo.InvariantCulture) + "=" +
                        _settings.PlayerControlElementOrder[24 + sp].ToString(CultureInfo.InvariantCulture)
                }).ToArray();
            for (int c = 0; c < 10; c++)
                lines = lines.Concat(new[]
                {
                    "PlayerControlCustomExists" + c.ToString(CultureInfo.InvariantCulture) + "=" +
                        _settings.CustomButtonExists[c].ToString(CultureInfo.InvariantCulture),
                    "PlayerControlCustomType" + c.ToString(CultureInfo.InvariantCulture) + "=" +
                        _settings.CustomButtonActionTypes[c].ToString(CultureInfo.InvariantCulture),
                    "PlayerControlCustomValue" + c.ToString(CultureInfo.InvariantCulture) + "=" +
                        (_settings.CustomButtonActionValues[c] ?? string.Empty).Replace("\r", " ").Replace("\n", " "),
                    "PlayerControlCustomName" + c.ToString(CultureInfo.InvariantCulture) + "=" +
                        (_settings.CustomButtonNames[c] ?? string.Empty).Replace("\r", " ").Replace("\n", " ")
                }).ToArray();
            for (int i = 0; i < _settings.PlayerControlStateCustomIcons.Length; i++)
                lines = lines.Concat(new[]
                {
                    "PlayerControlStateIcon" + i.ToString(CultureInfo.InvariantCulture) + "=" +
                        _settings.PlayerControlStateCustomIcons[i]
                }).ToArray();
            List<KeyValuePair<string, string>> pendingFiles = new List<KeyValuePair<string, string>>();
            try
            {
                if (string.IsNullOrWhiteSpace(_settingsDirectory))
                    throw new InvalidOperationException("The plugin settings directory is unavailable.");
                Directory.CreateDirectory(_settingsDirectory);
                foreach (string category in new[] { "Display", "Player", "Text", "Window" })
                {
                    string[] categoryLines = lines.Where(line =>
                    {
                        int separator = line.IndexOf('=');
                        return separator > 0 && GetSettingsCategory(line.Substring(0, separator)) == category;
                    }).ToArray();
                    string path = Path.Combine(_settingsDirectory, category + ".settings");
                    string temporaryPath = path + ".tmp";
                    pendingFiles.Add(new KeyValuePair<string, string>(temporaryPath, path));
                    File.WriteAllLines(temporaryPath, categoryLines);
                }
                foreach (KeyValuePair<string, string> file in pendingFiles)
                {
                    if (File.Exists(file.Value))
                        File.Replace(file.Key, file.Value, null);
                    else
                        File.Move(file.Key, file.Value);
                }
                _settingsFilePath = _settingsDirectory;
                return true;
            }
            catch (Exception ex)
            {
                TracePluginError("save settings", ex);
                return false;
            }
            finally
            {
                foreach (KeyValuePair<string, string> file in pendingFiles)
                    if (File.Exists(file.Key))
                    {
                        try { File.Delete(file.Key); }
                        catch (Exception ex) { TracePluginError("clean temporary settings file", ex); }
                    }
            }
        }

        private static string GetSettingsCategory(string key)
        {
            if (key.StartsWith("PlayerControl", StringComparison.Ordinal) ||
                key.StartsWith("PlayerBar", StringComparison.Ordinal) ||
                key.StartsWith("Playback", StringComparison.Ordinal) ||
                key.StartsWith("ProgressBar", StringComparison.Ordinal) ||
                key == "ShowPlaybackProgress" || key == "ShowRemainingTime" ||
                key == "PlayerControlsHorizontalOffset" || key == "PlayerControlsVerticalOffset")
                return "Player";
            if (key.StartsWith("TrackInfo", StringComparison.Ordinal))
                return "Text";
            if (key.StartsWith("SettingsWindow", StringComparison.Ordinal))
                return "Window";
            return "Display";
        }

        private void SaveSettingsAs(IWin32Window owner)
        {
            if (!SaveSettings())
            {
                MessageBox.Show(owner, "The current settings could not be saved.",
                    "Save settings", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string profilesDirectory = Path.Combine(_settingsDirectory, "Profiles");
            Directory.CreateDirectory(profilesDirectory);
            using (SaveFileDialog dialog = new SaveFileDialog
            {
                Title = "Save settings profile",
                Filter = "Gradient Theater profile (*.profile)|*.profile",
                DefaultExt = "profile",
                AddExtension = true,
                OverwritePrompt = true,
                InitialDirectory = profilesDirectory,
                FileName = "My settings.profile"
            })
            {
                if (dialog.ShowDialog(owner) != DialogResult.OK)
                    return;
                string profileName = Path.GetFileNameWithoutExtension(dialog.FileName);
                if (string.IsNullOrWhiteSpace(profileName) ||
                    profileName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
                {
                    MessageBox.Show(owner, "Enter a valid settings profile name.",
                        "Save settings", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string profileDirectory = Path.Combine(profilesDirectory, profileName);
                try
                {
                    Directory.CreateDirectory(profileDirectory);
                    foreach (string fileName in new[]
                    {
                        "Display.settings", "Player.settings", "Text.settings", "Window.settings"
                    })
                    {
                        string source = Path.Combine(_settingsDirectory, fileName);
                        if (!File.Exists(source))
                            throw new FileNotFoundException("The active settings file is missing.", source);
                        string destination = Path.Combine(profileDirectory, fileName);
                        string temporary = destination + ".tmp";
                        File.Copy(source, temporary, true);
                        if (File.Exists(destination))
                            File.Replace(temporary, destination, null);
                        else
                            File.Move(temporary, destination);
                    }
                    string markerPath = Path.Combine(profilesDirectory, profileName + ".profile");
                    File.WriteAllText(markerPath, "Gradient Theater settings profile");
                    MessageBox.Show(owner, "Settings profile saved as \"" + profileName + "\".",
                        "Save settings", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    TracePluginError("save named settings profile", ex);
                    MessageBox.Show(owner, "The settings profile could not be saved. Check the MusicBee log.",
                        "Save settings", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

    }

    internal sealed class GradientTheaterPanel : Panel
    {
        private static readonly Color DefaultBackground = Color.FromArgb(204, 204, 204);
        private static readonly int[] PlayerControlSettingIndices =
            { 0, 2, 3, 5, 6, 7, 8, 9, 10, 11, 12, -1, -1, -1, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22 };
        private static readonly string[] PlayerControlNames =
        {
            "Previous track", "Play / pause", "Stop", "Next track", "Mute",
            "", "", "", "", "", ""
        };

        /// <summary>Buttons retained by this plugin: transport, mute, and custom buttons.</summary>
        private static bool IsPlayerButtonElement(int element)
        {
            return (element >= 0 && element <= 4) || (element >= 14 && element < 24);
        }

        private static bool IsSpacerElement(int element)
        {
            return element >= 24 && element < 34;
        }

        private bool IsPlayerButtonShown(int element)
        {
            return IsPlayerButtonElement(element) && _settings.PlayerControlButtonVisible[element] &&
                (element < 14 || _settings.CustomButtonExists[element - 14]);
        }
        private readonly Plugin.MusicBeeApiInterface _api;
        // Last progress values that were actually painted (used for tiny partial repaints).
        private int _lastProgressSecond = -1;

        private readonly Dictionary<string, Image> _imageCache = new Dictionary<string, Image>(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, Image> _customButtonIconCache =
            new Dictionary<string, Image>(StringComparer.OrdinalIgnoreCase);
        private readonly HashSet<string> _customButtonIconFailures =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        private string _artworkPath;
        private Image _embeddedArtwork;
        private string _trackUrl;
        private bool _artworkResolved;
        private GradientTheaterSettings _settings = new GradientTheaterSettings();
        private float _scale = 1f;
        private readonly RectangleF[] _playerControlBounds = new RectangleF[35];
        private string _progressTagText = string.Empty;
        private Color _neumorphFaceColor = Color.Empty;   // raised face tint (toggle buttons that are on), Empty = none
        private bool _neumorphShadowsOnly;   // raised: draw only the outer shadows, not the face
        private readonly System.Windows.Forms.Timer _tagMarqueeTimer =
            new System.Windows.Forms.Timer { Interval = 33 };
        private RectangleF _tagMarqueeBounds;
        private string _tagMarqueeKey;
        private DateTime _tagMarqueeStartedAt;
        private bool _tagMarqueeSeen;
        private string _tagWidthKey;
        private float _tagWidthCached;
        private RectangleF _volumeSliderBounds;
        private RectangleF _progressBarBounds;
        private RectangleF _elapsedTimeBounds;
        private RectangleF _durationTimeBounds;
        private int _pressedPlayerControl = -1;
        private int _hoveredPlayerControl = -1;
        private readonly ToolTip _buttonToolTip = new ToolTip
        {
            InitialDelay = 1000,
            ReshowDelay = 400,
            AutoPopDelay = 6000,
            ShowAlways = true
        };

        private string PlayerButtonToolTipText(int action)
        {
            if (action >= 14 && action < 24)
            {
                int c = action - 14;
                string name = _settings.CustomButtonNames[c];
                if (!string.IsNullOrWhiteSpace(name))
                    return name.Trim();
                string value = _settings.CustomButtonActionValues[c];
                return string.IsNullOrWhiteSpace(value) || _settings.CustomButtonActionTypes[c] != 1
                    ? "Custom button (not set up yet)" : value;
            }
            return null;
        }

        /// <summary>Info text for the buttons whose purpose is not obvious. Play, skip, stop and mute have none.</summary>
        private bool _draggingVolume;
        private bool _volumeApiUnavailableLogged;
        private bool _muteApiUnavailableLogged;
        private bool _muted;
        private bool _volumeApiUsesUnitRange;
        private bool _volumeApiRangeKnown;
        private bool _showRemainingTime;
        private float _volumeLevel = 50f;
        // mute: the knob slides to 0 when muted and back to the real volume when unmuted
        private bool _volumeSlideActive;
        private float _volumeSlideFrom;
        private DateTime _volumeSlideStart;
        private readonly System.Windows.Forms.Timer _volumeSlideTimer =
            new System.Windows.Forms.Timer { Interval = 16 };
        private DateTime _volumeSetUntil = DateTime.MinValue;
        private string _trackInfo = string.Empty;
        public Action SettingsRequested { get; set; }
        public Action<bool> TimeDisplayModeChanged { get; set; }
        /// <summary>Called when the pop-up was resized with the mouse wheel or moved by dragging: size, offset X, offset Y.</summary>

        public GradientTheaterPanel(Plugin.MusicBeeApiInterface api)
        {
            _api = api;
            BackColor = DefaultBackground;
            DoubleBuffered = true;
            Padding = Padding.Empty;
            BorderStyle = BorderStyle.None;
            ContextMenuStrip = null;
            SetStyle(ControlStyles.Selectable, true);
            TabStop = true;
            MouseClick += HandleMouseClick;
            MouseMove += HandleMouseMove;
            MouseDown += HandleMouseDown;
            MouseUp += HandleMouseUp;
            MouseEnter += delegate { Focus(); };
            MouseLeave += delegate
            {
                if (_hoveredPlayerControl >= 0)
                {
                    _hoveredPlayerControl = -1;
                    _buttonToolTip.SetToolTip(this, string.Empty);
                    Invalidate();
                }
                Cursor = Cursors.Default;
            };
            _tagMarqueeTimer.Tick += delegate { InvalidateTagMarquee(); };
            _volumeSlideTimer.Tick += delegate
            {
                if (!_volumeSlideActive)
                {
                    _volumeSlideTimer.Stop();
                    return;
                }
                if (_volumeSliderBounds.Width > 0f)
                    Invalidate(Rectangle.Ceiling(new RectangleF(_volumeSliderBounds.X * _scale - 4f,
                        _volumeSliderBounds.Y * _scale - 4f, _volumeSliderBounds.Width * _scale + 8f,
                        _volumeSliderBounds.Height * _scale + 8f)));
                else
                    Invalidate();
            };
            RefreshVolume();
        }

        /// <summary>
        /// Called by the plugin's timer. Does NOT repaint the panel: it only invalidates the few pixels
        /// that actually changed (the playhead strip, the time labels / progress bar, the lyric line).
        /// </summary>
        public void UpdateProgress()
        {
            if (IsDisposed || !IsHandleCreated || !Visible || _scale <= 0f)
                return;

            int duration = 0, position = 0;
            try
            {
                if (_api.NowPlaying_GetDuration != null) duration = _api.NowPlaying_GetDuration();
                if (_api.Player_GetPosition != null) position = _api.Player_GetPosition();
            }
            catch { return; }
            duration = Math.Max(0, duration);
            position = Math.Max(0, Math.Min(duration, position));

            // Time labels + progress bar: only when the displayed second changes.
            int second = position / 1000;
            if (second != _lastProgressSecond)
            {
                _lastProgressSecond = second;
                if (!_progressBarBounds.IsEmpty)
                {
                    RectangleF union = RectangleF.Union(RectangleF.Union(_elapsedTimeBounds, _durationTimeBounds),
                        _progressBarBounds);
                    Rectangle area = Rectangle.Ceiling(new RectangleF(union.X * _scale, union.Y * _scale,
                        union.Width * _scale, union.Height * _scale));
                    area.Inflate(2, 2);
                    Invalidate(area);
                }
            }

        }

        public void RefreshTrack(bool refreshArtwork = false)
        {
            if (IsHandleCreated && InvokeRequired)
            {
                try { BeginInvoke(new Action(() => RefreshTrack(refreshArtwork))); } catch (InvalidOperationException) { }
                return;
            }

            string url = null;
            try { url = _api.NowPlaying_GetFileUrl(); } catch { }
            bool newTrack = url != _trackUrl;
            _trackUrl = url;

            if (newTrack)
            {
                _artworkPath = null;
                _artworkResolved = false;
                ClearArtworkCache();
                if (_embeddedArtwork != null)
                {
                    _embeddedArtwork.Dispose();
                    _embeddedArtwork = null;
                }
            }
            if (newTrack || refreshArtwork || !_artworkResolved)
            {
                _artworkPath = GetArtworkPath();
                if (refreshArtwork)
                {
                    ClearArtworkCache();
                }
                if (_embeddedArtwork != null)
                {
                    _embeddedArtwork.Dispose();
                    _embeddedArtwork = null;
                }
                if (LoadArtwork() == null)
                    _embeddedArtwork = GetEmbeddedArtwork();
                _artworkResolved = true;
            }
            RefreshTrackInfo();
            Invalidate();
        }

        public void SetSettings(GradientTheaterSettings settings)
        {
            _settings = settings;
            _showRemainingTime = settings.ShowRemainingTime;
            RefreshTrackInfo();
            Invalidate();
        }

        public void ApplySettings(GradientTheaterSettings settings)
        {
            _settings = settings;
            _showRemainingTime = settings.ShowRemainingTime;
            RefreshTrackInfo();
            Invalidate();
        }

        public void ReloadCustomButtonIcons()
        {
            foreach (Image image in _customButtonIconCache.Values)
                image.Dispose();
            _customButtonIconCache.Clear();
            _customButtonIconFailures.Clear();
            Invalidate();
        }

        public void RefreshVolume()
        {
            if (DateTime.UtcNow < _volumeSetUntil)
                return;
            try
            {
                bool changed = false;
                if (_api.Player_GetVolume != null)
                {
                    float volume = _api.Player_GetVolume();
                    _volumeApiUsesUnitRange = volume >= 0f && volume <= 1f;
                    _volumeApiRangeKnown = true;
                    SetVolumeDisplayLevel(_volumeApiUsesUnitRange ? volume * 100f : volume);
                    changed = true;
                }
                if (_api.Player_GetMute != null)
                {
                    _muted = _api.Player_GetMute();
                    changed = true;
                }
                if (changed)
                    Invalidate();
            }
            catch (Exception ex)
            {
                TraceArtworkError("read volume", ex);
            }
        }

        private void RefreshTrackInfo()
        {
            _trackInfo = ReadMetadataTags(_settings.TrackInfoTags, _settings.TrackInfoTag,
                Plugin.CreateTrackInfoTagOptions(), "track info");
            RefreshProgressTagText();
        }

        private string ReadMetadataTags(string savedTags, int legacyTag,
            Plugin.MetadataTagOption[] availableTags, string description)
        {
            try
            {
                if (_api.NowPlaying_GetFileTag == null)
                    return string.Empty;

                List<int> tags = new List<int>();
                if (!string.IsNullOrWhiteSpace(savedTags))
                {
                    foreach (string value in savedTags.Split(','))
                    {
                        if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int tag) &&
                            Array.Exists(availableTags, option => option.Value == tag))
                            tags.Add(tag);
                    }
                }
                if (tags.Count == 0 && Array.Exists(availableTags, option => option.Value == legacyTag))
                    tags.Add(legacyTag);

                List<string> values = new List<string>();
                foreach (int tag in tags)
                {
                    string value = _api.NowPlaying_GetFileTag((Plugin.MetaDataType)tag);
                    if (!string.IsNullOrWhiteSpace(value))
                        values.Add(value.Trim());
                }
                return string.Join(" - ", values);
            }
            catch (Exception ex)
            {
                TraceArtworkError(description, ex);
                return string.Empty;
            }
        }

        private string GetArtworkPath()
        {
            string path = TryGetArtworkPath(_api.NowPlaying_GetArtwork, "current artwork");
            if (path != null)
                return path;

            path = TryGetArtworkPath(_api.NowPlaying_GetDownloadedArtwork, "downloaded artwork");
            if (path != null)
                return path;

            path = TryGetArtworkPath(_api.NowPlaying_GetArtworkUrl, "artwork URL");
            if (path != null)
                return path;

            return TryGetArtworkPath(_api.NowPlaying_GetDownloadedArtworkUrl, "downloaded artwork URL");
        }

        private string TryGetArtworkPath(Plugin.NowPlaying_GetArtworkDelegate getter, string source)
        {
            if (getter == null)
                return null;

            try
            {
                string path = getter();
                if (string.IsNullOrWhiteSpace(path))
                    return null;

                Uri uri;
                if (Uri.TryCreate(path, UriKind.Absolute, out uri))
                {
                    if (!uri.IsFile)
                        return null;
                    path = uri.LocalPath;
                }
                return File.Exists(path) ? path : null;
            }
            catch (Exception ex)
            {
                TraceArtworkError(source, ex);
                return null;
            }
        }

        private Image GetEmbeddedArtwork()
        {
            if (string.IsNullOrEmpty(_trackUrl) || _api.Library_GetArtworkEx == null)
                return null;

            try
            {
                Plugin.PictureLocations locations;
                string artworkUrl;
                byte[] imageData;
                if (!_api.Library_GetArtworkEx(_trackUrl, 0, true, out locations, out artworkUrl, out imageData) ||
                    imageData == null || imageData.Length == 0)
                    return null;

                using (MemoryStream stream = new MemoryStream(imageData))
                using (Image image = Image.FromStream(stream))
                    return new Bitmap(image);
            }
            catch (Exception ex)
            {
                TraceArtworkError("embedded artwork", ex);
                return null;
            }
        }

        private void TraceArtworkError(string operation, Exception ex)
        {
            PluginLog.Error(operation, ex);
        }

        private void ClearArtworkCache()
        {
            foreach (Image image in _imageCache.Values)
                image.Dispose();
            _imageCache.Clear();
            foreach (Image image in _customButtonIconCache.Values)
                image.Dispose();
            _customButtonIconCache.Clear();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            int width = ClientSize.Width;
            int height = ClientSize.Height;
            if (width <= 0 || height <= 0)
                return;

            Graphics graphics = e.Graphics;
            graphics.Clear(DefaultBackground);
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
            // Grayscale anti-aliasing without grid-fitting: smooth, even letter edges on the scaled surface.
            graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
            // Keep the invalid-rectangle clip so partial repaints stay cheap.
            graphics.IntersectClip(ClientRectangle);
            DrawBackground(graphics, width, height);
            _scale = Math.Min(width / 1920f, height / 1080f);
            if (_scale <= 0f)
                return;

            GraphicsState state = graphics.Save();
            graphics.ScaleTransform(_scale, _scale);
            float panelWidth = width / _scale;
            float panelHeight = height / _scale;

            DrawPlayerControls(graphics, new RectangleF(0f, 0f, panelWidth, panelHeight));
            graphics.Restore(state);
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            Invalidate();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                MouseClick -= HandleMouseClick;
                MouseMove -= HandleMouseMove;
                MouseDown -= HandleMouseDown;
                MouseUp -= HandleMouseUp;
                _buttonToolTip.Dispose();
                _tagMarqueeTimer.Stop();
                _tagMarqueeTimer.Dispose();
                _volumeSlideTimer.Stop();
                _volumeSlideTimer.Dispose();
                foreach (Image image in _imageCache.Values)
                    image.Dispose();
                _imageCache.Clear();
                if (_embeddedArtwork != null)
                {
                    _embeddedArtwork.Dispose();
                    _embeddedArtwork = null;
                }
            }
            base.Dispose(disposing);
        }

        /// <summary>Makes a vertical gradient run top - middle - bottom (middle at the halfway point).</summary>
        internal static void ApplyMiddleColor(LinearGradientBrush brush, Color top, Color middle, Color bottom)
        {
            brush.InterpolationColors = new ColorBlend(3)
            {
                Colors = new[] { top, middle, bottom },
                Positions = new[] { 0f, 0.5f, 1f }
            };
        }

        private void DrawBackground(Graphics graphics, float width, float height)
        {
            using (LinearGradientBrush brush = new LinearGradientBrush(
                new RectangleF(0, 0, width, height),
                Color.FromArgb(_settings.BackgroundTopArgb),
                Color.FromArgb(_settings.BackgroundBottomArgb),
                LinearGradientMode.Vertical))
            {
                if (_settings.BackgroundMiddleEnabled)
                    ApplyMiddleColor(brush, Color.FromArgb(_settings.BackgroundTopArgb),
                        Color.FromArgb(_settings.BackgroundMiddleArgb), Color.FromArgb(_settings.BackgroundBottomArgb));
                graphics.FillRectangle(brush, 0, 0, width, height);
            }
        }

        /// <summary>
        /// Soft dark shading along the inside of a rounded shape (all four sides the same, fading inwards):
        /// no light highlight and no offset copies, so there are no stripes in the corners or along one side.
        /// </summary>
        private void DrawInnerShadow(Graphics graphics, RectangleF bounds, float radius, int distancePx,
            int strengthPercent = -1)
        {
            if (bounds.Width <= 0f || bounds.Height <= 0f)
                return;
            float distance = Math.Max(2, distancePx) / _scale;
            int layers = Math.Max(3, Math.Min(strengthPercent >= 0 ? 24 : 12, distancePx));
            float step = distance / layers;
            float strength = Math.Max(0.1f, Math.Min(1f,
                (strengthPercent >= 0 ? strengthPercent : _settings.PlayerBarNeumorphStrength) / 100f));
            Color dark = MixColors(BackgroundColorAt(bounds.Top + bounds.Height / 2f), Color.Black, 0.55f);
            int alpha = (int)Math.Max(1f, Math.Min(255f, 255f * strength * 0.8f / layers));
            SmoothingMode smoothing = graphics.SmoothingMode;
            GraphicsState state = graphics.Save();
            try
            {
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                float reach = 1.5f / _scale;
                // Same light direction as the raised border (light from the top-left): the inside is shaded
                // only along the top and left edges. Each layer is the area between the shape and a copy of it
                // shifted down-right, so the bottom and right edges get no shadow.
                RectangleF outer = RectangleF.Inflate(bounds, distance * 2f + 4f, distance * 2f + 4f);
                using (GraphicsPath clipPath = RoundedRectangle(RectangleF.Inflate(bounds, reach, reach), radius + reach))
                using (SolidBrush shadow = new SolidBrush(Color.FromArgb(alpha, dark)))
                {
                    graphics.SetClip(clipPath, CombineMode.Intersect);
                    for (int i = 1; i <= layers; i++)
                    {
                        float offset = step * i;
                        using (GraphicsPath shade = new GraphicsPath(FillMode.Alternate))
                        {
                            shade.AddRectangle(outer);
                            using (GraphicsPath shifted = RoundedRectangle(new RectangleF(
                                bounds.X + offset, bounds.Y + offset, bounds.Width, bounds.Height), radius))
                                shade.AddPath(shifted, false);
                            graphics.FillPath(shadow, shade);
                        }
                    }
                }
            }
            finally
            {
                graphics.Restore(state);
                graphics.SmoothingMode = smoothing;
            }
        }

        /// <summary>Raised gradient border (with soft shadows outside it) around any rounded shape; widths in px.</summary>
        private void DrawRaisedGradientBorder(Graphics graphics, RectangleF bounds, float radius, int borderWidthPx,
            int distancePx, int topArgb, int bottomArgb, bool middleEnabled, int middleArgb)
        {
            float borderWidth = borderWidthPx / _scale;
            RectangleF outer = RectangleF.Inflate(bounds, borderWidth, borderWidth);
            float outerRadius = radius + borderWidth;
            _neumorphShadowsOnly = true;
            try
            {
                DrawNeumorphicFace(graphics, outer, outerRadius, false, false, distancePx);
            }
            finally { _neumorphShadowsOnly = false; }
            if (borderWidth <= 0f)
                return;
            SmoothingMode smoothing = graphics.SmoothingMode;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            try
            {
                using (GraphicsPath outerPath = RoundedRectangle(outer, outerRadius))
                using (LinearGradientBrush band = new LinearGradientBrush(outer,
                    Color.FromArgb(topArgb), Color.FromArgb(bottomArgb),
                    LinearGradientMode.Vertical))
                {
                    if (middleEnabled)
                        ApplyMiddleColor(band, Color.FromArgb(topArgb),
                            Color.FromArgb(middleArgb), Color.FromArgb(bottomArgb));
                    band.WrapMode = WrapMode.TileFlipXY;
                    graphics.FillPath(band, outerPath);
                }
            }
            finally { graphics.SmoothingMode = smoothing; }
        }

        private Color BackgroundColorAt(float y)
        {
            float height = Math.Max(1f, ClientSize.Height / _scale);
            float position = Math.Max(0f, Math.Min(1f, y / height));
            Color top = Color.FromArgb(_settings.BackgroundTopArgb);
            Color bottom = Color.FromArgb(_settings.BackgroundBottomArgb);
            if (!_settings.BackgroundMiddleEnabled)
                return MixColors(top, bottom, position);
            Color middle = Color.FromArgb(_settings.BackgroundMiddleArgb);
            return position <= 0.5f
                ? MixColors(top, middle, position * 2f)
                : MixColors(middle, bottom, (position - 0.5f) * 2f);
        }

        private static Color MixColors(Color first, Color second, float amount)
        {
            amount = Math.Max(0f, Math.Min(1f, amount));
            return Color.FromArgb(
                (int)(first.A + (second.A - first.A) * amount),
                (int)(first.R + (second.R - first.R) * amount),
                (int)(first.G + (second.G - first.G) * amount),
                (int)(first.B + (second.B - first.B) * amount));
        }

        private void DrawNeumorphicFace(Graphics graphics, RectangleF bounds, float radius, bool inset,
            bool hovered, int distancePx = -1)
        {
            if (bounds.Width <= 0f || bounds.Height <= 0f)
                return;
            int distance = distancePx > 0 ? distancePx : _settings.PlayerBarNeumorphDistance;
            int strength = _settings.PlayerBarNeumorphStrength;
            Color face = _neumorphFaceColor.IsEmpty
                ? BackgroundColorAt(bounds.Top + bounds.Height / 2f) : _neumorphFaceColor;
            if (hovered)
                face = MixColors(face, Color.White, 0.08f);

            using (GraphicsPath path = RoundedRectangle(bounds, radius))
            {
                if (inset)
                {
                    if (!_neumorphShadowsOnly)
                    {
                        using (SolidBrush brush = new SolidBrush(face))
                            graphics.FillPath(brush, path);
                    }
                    DrawInnerShadow(graphics, bounds, radius, distance, strength);
                    return;
                }

                GraphicsState state = graphics.Save();
                SmoothingMode smoothing = graphics.SmoothingMode;
                try
                {
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    graphics.SetClip(path, CombineMode.Exclude);

                    float spread = Math.Max(1f / _scale, distance / _scale);
                    int maxAlpha = Math.Max(8, Math.Min(90, strength));
                    const int layers = 10;
                    for (int layer = layers; layer >= 1; layer--)
                    {
                        float amount = layer / (float)layers;
                        float offset = spread * 0.45f * amount;
                        float penWidth = Math.Max(1f / _scale, spread * 0.7f * amount);
                        int alpha = Math.Max(1, (int)(maxAlpha * (1f - amount * 0.72f) / layers));
                        using (Pen light = new Pen(Color.FromArgb(alpha, Color.White), penWidth))
                        using (Pen dark = new Pen(Color.FromArgb(alpha, Color.Black), penWidth))
                        {
                            GraphicsState shadowState = graphics.Save();
                            try
                            {
                                graphics.TranslateTransform(-offset, -offset);
                                graphics.DrawPath(light, path);
                            }
                            finally { graphics.Restore(shadowState); }

                            shadowState = graphics.Save();
                            try
                            {
                                graphics.TranslateTransform(offset, offset);
                                graphics.DrawPath(dark, path);
                            }
                            finally { graphics.Restore(shadowState); }
                        }
                    }
                }
                finally
                {
                    graphics.Restore(state);
                    graphics.SmoothingMode = smoothing;
                }

                if (!_neumorphShadowsOnly)
                {
                    using (SolidBrush brush = new SolidBrush(face))
                        graphics.FillPath(brush, path);
                }
            }
        }

        private void DrawNeumorphicSlider(Graphics graphics, RectangleF bounds, float value,
            int thicknessPx, float knobSize, Color knobColor)
        {
            float centerY = bounds.Top + bounds.Height / 2f;
            float knob = knobSize / _scale;
            float inset = knob / 2f;
            float left = bounds.Left + inset;
            float right = Math.Max(left, bounds.Right - inset);
            float width = right - left;
            float thickness = Math.Max(2, thicknessPx) / _scale;
            float knobX = left + width * Math.Max(0f, Math.Min(1f, value));
            RectangleF track = new RectangleF(left, centerY - thickness / 2f, width, thickness);
            float radius = thickness / 2f;
            using (GraphicsPath path = RoundedRectangle(track, radius))
            using (SolidBrush groove = new SolidBrush(MixColors(BackgroundColorAt(centerY), Color.Black, 0.12f)))
            using (Pen edge = new Pen(Color.FromArgb(80, 80, 80, 80), 1f / _scale))
            {
                graphics.FillPath(groove, path);
                graphics.DrawPath(edge, path);
            }
            RectangleF thumb = new RectangleF(knobX - knob / 2f, centerY - knob / 2f, knob, knob);
            Color previousFace = _neumorphFaceColor;
            _neumorphFaceColor = knobColor.IsEmpty ? BackgroundColorAt(centerY) : knobColor;
            try { DrawNeumorphicFace(graphics, thumb, knob / 2f, false, false); }
            finally { _neumorphFaceColor = previousFace; }
        }

        private void ReadPlayerControlStates()
        {
            if (_api.Player_GetMute == null)
                return;
            try
            {
                _muted = _api.Player_GetMute();
                _muteApiUnavailableLogged = false;
            }
            catch (Exception ex)
            {
                if (!_muteApiUnavailableLogged)
                {
                    _muteApiUnavailableLogged = true;
                    TraceArtworkError("read mute state", ex);
                }
            }
        }

        private float ProgressTimeLabelWidth()
        {
            return Math.Max(30f, _settings.PlaybackTimeFontSize * 4.5f);
        }

        private void DrawProgressElement(Graphics graphics, RectangleF area, RectangleF timesArea)
        {
            int duration = 0;
            int position = 0;
            try
            {
                if (_api.NowPlaying_GetDuration != null)
                    duration = Math.Max(0, _api.NowPlaying_GetDuration());
                if (_api.Player_GetPosition != null)
                    position = Math.Max(0, _api.Player_GetPosition());
            }
            catch (Exception ex)
            {
                TraceArtworkError("read playback position", ex);
            }
            if (duration > 0)
                position = Math.Min(duration, position);
            float fraction = duration > 0 ? (float)position / duration : 0f;
            RectangleF barArea = area;
            RectangleF elapsedArea = RectangleF.Empty;
            RectangleF durationArea = RectangleF.Empty;
            if (timesArea.Width > 0f)
            {
                elapsedArea = new RectangleF(timesArea.Left, timesArea.Top,
                    ProgressTimeLabelWidth() / _scale, timesArea.Height);
                durationArea = new RectangleF(timesArea.Right - ProgressTimeLabelWidth() / _scale, timesArea.Top,
                    ProgressTimeLabelWidth() / _scale, timesArea.Height);
            }
            else
            {
                float labelWidth = ProgressTimeLabelWidth() / _scale;
                float gap = Math.Max(0, _settings.ProgressBarTimeGap) / _scale;
                elapsedArea = new RectangleF(area.Left, area.Top, labelWidth, area.Height);
                barArea = new RectangleF(area.Left + labelWidth + gap, area.Top,
                    Math.Max(1f / _scale, area.Width - 2f * (labelWidth + gap)), area.Height);
                durationArea = new RectangleF(barArea.Right + gap, area.Top, labelWidth, area.Height);
            }
            float timeOffsetX = _settings.ProgressTimeOffsetX / _scale;
            elapsedArea.Offset(-timeOffsetX, 0f);
            durationArea.Offset(timeOffsetX, 0f);

            float thickness = Math.Max(2, _settings.ProgressBarThickness) / _scale;
            float centerY = barArea.Top + barArea.Height / 2f;
            RectangleF barBounds = new RectangleF(barArea.Left, centerY - thickness / 2f,
                Math.Max(1f / _scale, barArea.Width), thickness);
            _progressBarBounds = barBounds;
            Color progressColor = Color.FromArgb(_settings.ProgressBarColorArgb);
            float radius = thickness / 2f;
            using (GraphicsPath trackPath = RoundedRectangle(barBounds, radius))
            using (SolidBrush track = new SolidBrush(Color.FromArgb(_settings.ProgressBarUnplayedColorArgb)))
            using (GraphicsPath fillPath = RoundedRectangle(new RectangleF(barBounds.Left, barBounds.Top,
                Math.Max(thickness, barBounds.Width * fraction), barBounds.Height), radius))
            using (SolidBrush fill = new SolidBrush(progressColor))
            {
                graphics.FillPath(track, trackPath);
                if (fraction > 0f)
                    graphics.FillPath(fill, fillPath);
            }

            string elapsed = FormatPlaybackTime(position);
            string remaining = FormatPlaybackTime(_showRemainingTime ? duration - position : duration);
            if (_showRemainingTime)
                remaining = "-" + remaining;
            using (Font font = new Font("Segoe UI", _settings.PlaybackTimeFontSize / _scale,
                FontStyle.Regular, GraphicsUnit.Pixel))
            using (SolidBrush brush = new SolidBrush(Color.FromArgb(65, 65, 65)))
            using (StringFormat format = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center,
                FormatFlags = StringFormatFlags.NoWrap
            })
            {
                if (!elapsedArea.IsEmpty)
                    graphics.DrawString(elapsed, font, brush, elapsedArea, format);
                if (!durationArea.IsEmpty)
                    graphics.DrawString(remaining, font, brush, durationArea, format);
            }
            _elapsedTimeBounds = elapsedArea;
            _durationTimeBounds = durationArea;
        }

        private static string FormatPlaybackTime(int milliseconds)
        {
            int seconds = Math.Max(0, milliseconds) / 1000;
            return (seconds / 60).ToString(CultureInfo.InvariantCulture) + ":" +
                (seconds % 60).ToString("00", CultureInfo.InvariantCulture);
        }

        private void DrawPlayerControls(Graphics graphics, RectangleF displayBounds)
        {
            Array.Clear(_playerControlBounds, 0, _playerControlBounds.Length);
            _volumeSliderBounds = RectangleF.Empty;
            _progressBarBounds = RectangleF.Empty;
            _elapsedTimeBounds = RectangleF.Empty;
            _durationTimeBounds = RectangleF.Empty;
            _tagMarqueeSeen = false;
            if (displayBounds.Width <= 0f)
            {
                StopTagMarquee();
                return;
            }

            List<int> elements = _settings.PlayerControlElementOrder
                .Where(IsPlayerElementVisible).ToList();
            float rowHeight = 24f / _scale;
            for (int action = 0; action < _playerControlBounds.Length; action++)
                if (IsPlayerButtonShown(action))
                    rowHeight = Math.Max(rowHeight,
                        _settings.PlayerControlButtonSizes[PlayerControlSettingIndices[action]] / _scale);
            if (_settings.ShowVolumeSlider)
                rowHeight = Math.Max(rowHeight,
                    _settings.PlayerControlButtonSizes[PlayerControlSettingIndices[4]] / _scale * 1.4f);

            float progressHeight = _settings.ShowPlaybackProgress ? ProgressBlockHeight() : 0f;
            float progressGap = progressHeight > 0f ? _settings.PlayerBarProgressSpacing / _scale : 0f;
            float totalHeight = rowHeight + progressHeight + progressGap;
            float y = displayBounds.Top + (displayBounds.Height - totalHeight) / 2f +
                _settings.PlayerControlsVerticalOffset / _scale;
            Plugin.PlayState state = Plugin.PlayState.Stopped;
            if (_api.Player_GetPlayState != null)
            {
                try { state = _api.Player_GetPlayState(); }
                catch (Exception ex) { TraceArtworkError("read player state", ex); }
            }

            ReadPlayerControlStates();
            DrawPlayerElementGroup(graphics, elements, displayBounds, y, rowHeight, state);
            if (_settings.ShowPlaybackProgress)
                DrawProgressBar(graphics, displayBounds, y + rowHeight + progressGap);
            if (!_tagMarqueeSeen)
                StopTagMarquee();
        }

        private bool IsPlayerElementVisible(int element)
        {
            return IsPlayerButtonElement(element) ? IsPlayerButtonShown(element)
                : IsSpacerElement(element) ? _settings.SpacerExists[element - 24]
                : element == 11 && _settings.ShowVolumeSlider;
        }

        private bool TimesAboveBar()
        {
            return _settings.ProgressBarTimesAbove;
        }

        private float ProgressTimesRowPx()
        {
            return _settings.PlaybackTimeFontSize * 1.45f;
        }

        private float ProgressBlockHeight()
        {
            float height = 24f / _scale;
            if (_settings.ProgressBarShowTags)
                height += Math.Max(0f, _settings.ProgressBarTagFontSize * 1.45f + _settings.ProgressBarTagGap) / _scale;
            if (TimesAboveBar())
                height += Math.Max(0f, ProgressTimesRowPx() + _settings.ProgressBarTimeGap) / _scale;
            return height;
        }

        private void DrawProgressTags(Graphics graphics, RectangleF area)
        {
            if (string.IsNullOrEmpty(_progressTagText))
                return;
            using (SolidBrush brush = new SolidBrush(Color.FromArgb(_settings.ProgressBarTagColorArgb)))
            using (Font font = new Font("Segoe UI", _settings.ProgressBarTagFontSize / _scale,
                FontStyle.Regular, GraphicsUnit.Pixel))
            using (StringFormat format = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center,
                Trimming = StringTrimming.None,
                FormatFlags = StringFormatFlags.NoWrap
            })
            {
                string widthKey = _progressTagText + "\n" + _settings.ProgressBarTagFontSize.ToString(CultureInfo.InvariantCulture) +
                    "\n" + _scale.ToString(CultureInfo.InvariantCulture);
                if (!string.Equals(widthKey, _tagWidthKey, StringComparison.Ordinal))
                {
                    _tagWidthKey = widthKey;
                    _tagWidthCached = graphics.MeasureString(_progressTagText, font, PointF.Empty, format).Width;
                }
                float textWidth = _tagWidthCached;
                if (textWidth <= area.Width)
                {
                    StopTagMarquee();
                    graphics.DrawString(_progressTagText, font, brush, area, format);
                    return;
                }

                // too long: scroll it through the area (same behaviour as the display text)
                _tagMarqueeSeen = true;
                string key = _progressTagText + "\n" + _settings.ProgressBarTagFontSize.ToString(CultureInfo.InvariantCulture);
                if (!string.Equals(_tagMarqueeKey, key, StringComparison.Ordinal) || _tagMarqueeBounds != area)
                {
                    _tagMarqueeKey = key;
                    _tagMarqueeBounds = area;
                    _tagMarqueeStartedAt = DateTime.UtcNow;
                }
                if (!_tagMarqueeTimer.Enabled)
                    _tagMarqueeTimer.Start();
                format.Alignment = StringAlignment.Near;
                float gap = Math.Max(40f / _scale, font.Size * 1.5f);
                double elapsedSeconds = Math.Max(0d, (DateTime.UtcNow - _tagMarqueeStartedAt).TotalSeconds - 0.8d);
                float cycleWidth = textWidth + gap;
                float offset = (float)(elapsedSeconds * 38f / _scale % cycleWidth);
                GraphicsState saved = graphics.Save();
                try
                {
                    graphics.SetClip(area, CombineMode.Intersect);
                    graphics.DrawString(_progressTagText, font, brush,
                        new RectangleF(area.Left - offset, area.Top, textWidth + 8f / _scale, area.Height), format);
                    graphics.DrawString(_progressTagText, font, brush,
                        new RectangleF(area.Left - offset + cycleWidth, area.Top, textWidth + 8f / _scale, area.Height), format);
                }
                finally
                {
                    graphics.Restore(saved);
                }
            }
        }

        private void StopTagMarquee()
        {
            if (_tagMarqueeTimer.Enabled)
                _tagMarqueeTimer.Stop();
            _tagMarqueeKey = null;
        }

        private void InvalidateTagMarquee()
        {
            if (!Visible || IsDisposed || _scale <= 0f || _tagMarqueeBounds.IsEmpty)
            {
                StopTagMarquee();
                return;
            }
            if ((DateTime.UtcNow - _tagMarqueeStartedAt).TotalSeconds < 0.8d)
                return;
            Rectangle area = Rectangle.Ceiling(new RectangleF(
                _tagMarqueeBounds.X * _scale, _tagMarqueeBounds.Y * _scale,
                _tagMarqueeBounds.Width * _scale, _tagMarqueeBounds.Height * _scale));
            area.Inflate(2, 2);
            Invalidate(area);
        }

        private void RefreshProgressTagText()
        {
            string text = string.Empty;
            try
            {
                if (_settings.ProgressBarShowTags)
                {
                    int preset = _settings.ProgressBarTagPreset;
                    if (preset == 0)
                        text = _trackInfo ?? string.Empty;
                    else if (_api.NowPlaying_GetFileTag != null)
                    {
                        Plugin.MetaDataType[] tags;
                        switch (preset)
                        {
                            case 1: tags = new[] { Plugin.MetaDataType.Artist, Plugin.MetaDataType.TrackTitle }; break;
                            case 2: tags = new[] { Plugin.MetaDataType.TrackTitle }; break;
                            case 3: tags = new[] { Plugin.MetaDataType.Artist }; break;
                            case 4: tags = new[] { Plugin.MetaDataType.Album }; break;
                            default: tags = new[] { Plugin.MetaDataType.Artist, Plugin.MetaDataType.Album,
                                Plugin.MetaDataType.TrackTitle }; break;
                        }
                        List<string> values = new List<string>();
                        foreach (Plugin.MetaDataType tag in tags)
                        {
                            string value = _api.NowPlaying_GetFileTag(tag);
                            if (!string.IsNullOrWhiteSpace(value))
                                values.Add(value.Trim());
                        }
                        text = string.Join(" - ", values);
                    }
                }
            }
            catch (Exception ex)
            {
                TraceArtworkError("read progress bar tags", ex);
            }
            _progressTagText = text.Replace("\r", " ").Replace("\n", " ");
        }

        private float PlayerElementWidth(int element)
        {
            if (IsPlayerButtonElement(element))
                return _settings.PlayerControlButtonSizes[PlayerControlSettingIndices[element]] / _scale;
            if (IsSpacerElement(element))
                return _settings.SpacerWidths[element - 24] / _scale;
            if (element == 11)
                return _settings.PlayerControlVolumeWidth / _scale;
            return 0f;
        }

        private void DrawProgressBar(Graphics graphics, RectangleF displayBounds, float top)
        {
            float totalWidth = (_settings.ProgressBarWidth +
                (TimesAboveBar() ? 0f
                    : 2f * (ProgressTimeLabelWidth() + Math.Max(0, _settings.ProgressBarTimeGap)))) / _scale;
            float x = displayBounds.Left + (displayBounds.Width - totalWidth) / 2f +
                (_settings.PlayerControlsHorizontalOffset + _settings.PlayerControlElementOffsetX[13]) / _scale;
            float y = top + _settings.PlayerControlElementOffsetY[13] / _scale;
            float tagHeight = _settings.ProgressBarShowTags
                ? _settings.ProgressBarTagFontSize * 1.45f / _scale : 0f;
            float tagGap = _settings.ProgressBarShowTags ? _settings.ProgressBarTagGap / _scale : 0f;
            float barBlock = 24f / _scale;
            bool timesAbove = TimesAboveBar();
            float timesRow = timesAbove ? ProgressTimesRowPx() / _scale : 0f;
            float timesBlock = timesAbove
                ? Math.Max(0f, timesRow + _settings.ProgressBarTimeGap / _scale) : 0f;
            float blockTop = y;
            RectangleF progressArea = new RectangleF(x, blockTop + tagHeight + tagGap + timesBlock,
                totalWidth, barBlock);
            RectangleF timesArea = RectangleF.Empty;
            if (timesAbove)
                timesArea = new RectangleF(x, blockTop + tagHeight + tagGap, totalWidth, timesRow);

            if (_settings.ProgressBarShowTags)
            {
                float sideInset = timesAbove ? 0f
                    : ProgressTimeLabelWidth() / _scale +
                        Math.Max(0, _settings.ProgressBarTimeGap) / _scale;
                float insetLeft = _settings.ProgressBarTagInsetLeft / _scale;
                float insetRight = _settings.ProgressBarTagInsetRight / _scale;
                DrawProgressTags(graphics, new RectangleF(x + sideInset + insetLeft,
                    blockTop + _settings.ProgressBarTagOffsetY / _scale,
                    Math.Max(20f / _scale, totalWidth - 2f * sideInset - insetLeft - insetRight),
                    tagHeight));
            }
            DrawProgressElement(graphics, progressArea, timesArea);
        }

        private void DrawPlayerElementGroup(Graphics graphics, List<int> elements,
            RectangleF displayBounds, float rowY, float rowHeight, Plugin.PlayState state)
        {
            if (elements.Count == 0)
                return;
            float width = 0f;
            for (int i = 0; i < elements.Count; i++)
                width += PlayerElementWidth(elements[i]) +
                    (i + 1 < elements.Count ? _settings.PlayerControlElementSpacing[elements[i]] / _scale : 0f);
            float x = displayBounds.Left + (displayBounds.Width - width) / 2f +
                _settings.PlayerControlsHorizontalOffset / _scale;
            for (int i = 0; i < elements.Count; i++)
            {
                int element = elements[i];
                float elementWidth = PlayerElementWidth(element);
                float y = rowY + _settings.PlayerControlElementOffsetY[element] / _scale;
                if (IsPlayerButtonElement(element))
                {
                    int settingIndex = PlayerControlSettingIndices[element];
                    RectangleF bounds = new RectangleF(x, y + (rowHeight - elementWidth) / 2f,
                        elementWidth, elementWidth);
                    _playerControlBounds[element] = bounds;
                    DrawPlayerControlButton(graphics, bounds, element, settingIndex, state,
                        _settings.PlayerControlCornerPercents[settingIndex],
                        _settings.PlayerControlSquareCornerRadii[settingIndex],
                        _settings.PlayerControlIconPercents[settingIndex],
                        _settings.PlayerControlIconOffsetX[settingIndex],
                        _settings.PlayerControlIconOffsetY[settingIndex],
                        _hoveredPlayerControl == element);
                }
                else if (element == 11)
                {
                    float height = rowHeight * 1.4f;
                    _volumeSliderBounds = new RectangleF(x, y + (rowHeight - height) / 2f,
                        elementWidth, height);
                    DrawVolumeSlider(graphics, _volumeSliderBounds);
                }
                x += elementWidth + (i + 1 < elements.Count
                    ? _settings.PlayerControlElementSpacing[element] / _scale : 0f);
            }
        }

        private void DrawPlayerControlButton(Graphics graphics, RectangleF bounds, int action, int settingIndex,
            Plugin.PlayState state, int cornerPercent, int squareCornerRadius, int iconPercent,
            int iconOffsetX, int iconOffsetY, bool hovered)
        {
            // play/pause is not an on/off button: it stays raised and only its icon changes
            bool active = action == 4 && _muted;
            float cornerRadius = cornerPercent == 0
                ? Math.Min(Math.Min(bounds.Width, bounds.Height) / 2f, squareCornerRadius / _scale)
                : Math.Min(bounds.Width, bounds.Height) * cornerPercent / 200f;
            bool pressed = _pressedPlayerControl == action;
            RectangleF faceBounds = pressed ? ScaleRectangle(bounds, 0.98f) : bounds;
            float faceRadius = Math.Max(0f, cornerRadius - (bounds.Width - faceBounds.Width) / 2f);
            bool sunken = pressed || active;
            // own face colour chosen for this button (normal state); an "on" toggle button uses its on colour instead
            Color customFace = Color.Empty;
            if (settingIndex >= 0 && settingIndex < _settings.PlayerControlFaceColors.Length &&
                _settings.PlayerControlFaceColors[settingIndex] != 0)
                customFace = Color.FromArgb(255, Color.FromArgb(_settings.PlayerControlFaceColors[settingIndex]));
            Color tint = customFace;
            Color faceColor = !tint.IsEmpty
                ? (sunken ? MixColors(tint, Color.Black, 0.12f) : (hovered ? MixColors(tint, Color.White, 0.2f) : tint))
                : (sunken
                    ? Color.FromArgb(196, 196, 196)
                    : (hovered ? Color.FromArgb(242, 242, 242) : Color.FromArgb(224, 224, 224)));
            int buttonStyle = _settings.PlayerBarButtonStyle;
            Color iconColor = Color.FromArgb(70, 70, 70);
            if (buttonStyle == 2)
                iconColor = pressed ? Color.FromArgb(120, 120, 120)
                    : (active ? Color.FromArgb(45, 93, 160)
                    : (hovered ? Color.FromArgb(25, 25, 25) : Color.FromArgb(70, 70, 70)));
            if (buttonStyle == 1)
            {
                _neumorphFaceColor = tint;
                try { DrawNeumorphicFace(graphics, faceBounds, faceRadius, sunken, hovered); }
                finally { _neumorphFaceColor = Color.Empty; }
            }
            else if (buttonStyle == 0)
            {
                using (GraphicsPath facePath = RoundedRectangle(faceBounds, faceRadius))
                using (SolidBrush face = new SolidBrush(faceColor))
                using (Pen outline = new Pen(Color.FromArgb(180, 180, 180), 1f / _scale))
                {
                    graphics.FillPath(face, facePath);
                    graphics.DrawPath(outline, facePath);
                }
            }
            else if (!tint.IsEmpty)
            {
                // icon-only style has no face of its own: a button with a chosen colour (or an "on" toggle) gets a plain coloured face
                using (GraphicsPath facePath = RoundedRectangle(faceBounds, faceRadius))
                using (SolidBrush face = new SolidBrush(faceColor))
                    graphics.FillPath(face, facePath);
            }

            if (action == 1)
            {
                // the play and the pause icon each have their own centring on top of the shared icon offset
                bool pauseShown = state == Plugin.PlayState.Playing;
                iconOffsetX += pauseShown ? _settings.PauseIconOffsetX : _settings.PlayIconOffsetX;
                iconOffsetY += pauseShown ? _settings.PauseIconOffsetY : _settings.PlayIconOffsetY;
            }
            float iconSize = faceBounds.Width * iconPercent / 100f;
            RectangleF iconBounds = new RectangleF(
                faceBounds.X + (faceBounds.Width - iconSize) / 2f + iconOffsetX / _scale,
                faceBounds.Y + (faceBounds.Height - iconSize) / 2f + iconOffsetY / _scale,
                iconSize, iconSize);
            float iconRound = Math.Max(0, Math.Min(100, _settings.PlayerBarIconRoundness)) / 100f;
            using (SolidBrush icon = new SolidBrush(iconColor))
            using (Pen iconPen = new Pen(iconColor, Math.Max(1.5f / _scale, iconSize * 0.12f))
            {
                StartCap = iconRound > 0f ? LineCap.Round : LineCap.Square,
                EndCap = iconRound > 0f ? LineCap.Round : LineCap.Square,
                LineJoin = iconRound > 0f ? LineJoin.Round : LineJoin.Miter
            })
            {
                int visualState = GetPlayerControlVisualState(action, state);
                Image customIcon = LoadCustomButtonIcon(action, visualState);
                if (customIcon != null)
                {
                    graphics.DrawImage(customIcon, iconBounds);
                }
                else
                {
                    if (settingIndex >= 13)
                        DrawCustomButtonGlyph(graphics, icon, iconPen, iconBounds, action);
                    else
                    switch (settingIndex)
                    {
                    case 0:
                        RectangleF previousTriangle = new RectangleF(
                            iconBounds.X + iconBounds.Width * 0.2f, iconBounds.Y,
                            iconBounds.Width * 0.8f, iconBounds.Height);
                        DrawTransportTriangle(graphics, icon, previousTriangle, false, iconRound);
                        break;
                    case 2:
                        if (state == Plugin.PlayState.Playing)
                        {
                            FillRoundedBar(graphics, icon, new RectangleF(iconBounds.X + iconBounds.Width * 0.14f,
                                iconBounds.Y, iconBounds.Width * 0.24f, iconBounds.Height), iconRound);
                            FillRoundedBar(graphics, icon, new RectangleF(iconBounds.X + iconBounds.Width * 0.62f,
                                iconBounds.Y, iconBounds.Width * 0.24f, iconBounds.Height), iconRound);
                        }
                        else
                            DrawTransportTriangle(graphics, icon, iconBounds, true, iconRound);
                        break;
                    case 3:
                        float stopSize = iconSize * 0.68f;
                        FillRoundedBar(graphics, icon, new RectangleF(
                            iconBounds.X + (iconBounds.Width - stopSize) / 2f,
                            iconBounds.Y + (iconBounds.Height - stopSize) / 2f,
                            stopSize, stopSize), iconRound * 0.5f);
                        break;
                    case 5:
                        RectangleF nextTriangle = new RectangleF(iconBounds.X, iconBounds.Y,
                            iconBounds.Width * 0.8f, iconBounds.Height);
                        DrawTransportTriangle(graphics, icon, nextTriangle, true, iconRound);
                        break;
                    case 6:
                        // speaker with three sound waves (Apple Music style); muted: the speaker with an X beside it.
                        // Corners and line ends follow the icon roundness setting.
                        FillRoundedPolygon(graphics, icon, new[]
                        {
                            new PointF(iconBounds.Left + iconBounds.Width * 0.04f, iconBounds.Top + iconBounds.Height * 0.36f),
                            new PointF(iconBounds.Left + iconBounds.Width * 0.22f, iconBounds.Top + iconBounds.Height * 0.36f),
                            new PointF(iconBounds.Left + iconBounds.Width * 0.46f, iconBounds.Top + iconBounds.Height * 0.14f),
                            new PointF(iconBounds.Left + iconBounds.Width * 0.46f, iconBounds.Top + iconBounds.Height * 0.86f),
                            new PointF(iconBounds.Left + iconBounds.Width * 0.22f, iconBounds.Top + iconBounds.Height * 0.64f),
                            new PointF(iconBounds.Left + iconBounds.Width * 0.04f, iconBounds.Top + iconBounds.Height * 0.64f)
                        }, Math.Min(2.2f, iconRound * 2f));
                        if (_muted)
                        {
                            float crossX = iconBounds.Left + iconBounds.Width * 0.76f;
                            float crossY = iconBounds.Top + iconBounds.Height * 0.5f;
                            float crossHalf = iconBounds.Width * 0.14f;
                            graphics.DrawLine(iconPen, crossX - crossHalf, crossY - crossHalf, crossX + crossHalf, crossY + crossHalf);
                            graphics.DrawLine(iconPen, crossX - crossHalf, crossY + crossHalf, crossX + crossHalf, crossY - crossHalf);
                        }
                        else
                        {
                            using (Pen wavePen = new Pen(iconColor, Math.Max(1.4f / _scale, iconSize * 0.085f))
                            {
                                StartCap = iconRound > 0f ? LineCap.Round : LineCap.Flat,
                                EndCap = iconRound > 0f ? LineCap.Round : LineCap.Flat
                            })
                            {
                                float waveCenterX = iconBounds.Left + iconBounds.Width * 0.44f;
                                float waveCenterY = iconBounds.Top + iconBounds.Height * 0.5f;
                                foreach (float waveRadius in new[] { 0.16f, 0.29f, 0.42f })
                                {
                                    float radius = iconBounds.Width * waveRadius;
                                    graphics.DrawArc(wavePen, waveCenterX - radius, waveCenterY - radius,
                                        radius * 2f, radius * 2f, -42f, 84f);
                                }
                            }
                        }
                        break;
                }

                    if (settingIndex == 0 || settingIndex == 5)
                    {
                        // the bar is shorter and thicker than the triangle's height
                        float lineX = settingIndex == 0
                            ? iconBounds.X + iconBounds.Width * 0.1f
                            : iconBounds.Right - iconBounds.Width * 0.1f;
                        float lineHeight = iconBounds.Height * 0.7f;
                        float lineTop = iconBounds.Y + (iconBounds.Height - lineHeight) / 2f;
                        using (Pen barPen = new Pen(iconColor, iconPen.Width * 1.6f)
                        {
                            StartCap = iconPen.StartCap,
                            EndCap = iconPen.EndCap
                        })
                            graphics.DrawLine(barPen, lineX, lineTop, lineX, lineTop + lineHeight);
                    }
                }
            }
        }

        private int GetPlayerControlVisualState(int action, Plugin.PlayState playState)
        {
            switch (action)
            {
                case 1: return playState == Plugin.PlayState.Playing ? 1 : 0;
                case 4: return _muted ? 1 : 0;
                default: return 0;
            }
        }

        private Image LoadCustomButtonIcon(int action, int state)
        {
            if (action < 0 || action >= _settings.PlayerControlCustomIcons.Length)
                return null;
            string path = state >= 0 && state < 3
                ? _settings.PlayerControlStateCustomIcons[action * 3 + state]
                : null;
            if (string.IsNullOrWhiteSpace(path))
                path = _settings.PlayerControlCustomIcons[action];
            if (string.IsNullOrWhiteSpace(path))
                return null;
            Image image;
            if (_customButtonIconCache.TryGetValue(path, out image))
                return image;
            try
            {
                if (!File.Exists(path))
                    throw new FileNotFoundException("The selected icon file no longer exists.", path);
                using (MemoryStream stream = new MemoryStream(File.ReadAllBytes(path)))
                using (Image source = Image.FromStream(stream))
                    image = new Bitmap(source);
                _customButtonIconCache.Add(path, image);
                return image;
            }
            catch (Exception ex)
            {
                if (_customButtonIconFailures.Add(path))
                    TraceArtworkError("load custom player icon", ex);
                return null;
            }
        }

        private static void DrawTransportTriangle(Graphics graphics, Brush brush, RectangleF bounds, bool pointsRight,
            float roundness = 0f)
        {
            PointF[] triangle = pointsRight
                ? new[] { new PointF(bounds.Left, bounds.Top), new PointF(bounds.Right, bounds.Top + bounds.Height / 2f), new PointF(bounds.Left, bounds.Bottom) }
                : new[] { new PointF(bounds.Right, bounds.Top), new PointF(bounds.Left, bounds.Top + bounds.Height / 2f), new PointF(bounds.Right, bounds.Bottom) };
            FillRoundedPolygon(graphics, brush, triangle, roundness);
        }

        /// <summary>Filled bar or square; roundness 0 = square corners, 1 = fully rounded ends.</summary>
        private static void FillRoundedBar(Graphics graphics, Brush brush, RectangleF bounds, float roundness)
        {
            if (roundness <= 0f)
            {
                graphics.FillRectangle(brush, bounds);
                return;
            }
            using (GraphicsPath path = RoundedRectangle(bounds, Math.Min(bounds.Width, bounds.Height) / 2f * roundness))
                graphics.FillPath(brush, path);
        }

        /// <summary>
        /// Filled polygon whose corners are rounded: each corner is cut back along both of its edges and joined with
        /// a smooth curve. Roundness 0 draws the plain polygon (the original sharp look).
        /// </summary>
        private static void FillRoundedPolygon(Graphics graphics, Brush brush, PointF[] points, float roundness)
        {
            if (roundness <= 0f || points.Length < 3)
            {
                graphics.FillPolygon(brush, points);
                return;
            }
            int count = points.Length;
            PointF[] start = new PointF[count];
            PointF[] end = new PointF[count];
            for (int i = 0; i < count; i++)
            {
                PointF corner = points[i];
                PointF previous = points[(i + count - 1) % count];
                PointF next = points[(i + 1) % count];
                float toPrevious = (float)Math.Sqrt((previous.X - corner.X) * (previous.X - corner.X) +
                    (previous.Y - corner.Y) * (previous.Y - corner.Y));
                float toNext = (float)Math.Sqrt((next.X - corner.X) * (next.X - corner.X) +
                    (next.Y - corner.Y) * (next.Y - corner.Y));
                float shortest = Math.Max(0.0001f, Math.Min(toPrevious, toNext));
                float cut = roundness * 0.34f * shortest;
                cut = Math.Min(cut, 0.45f * Math.Min(toPrevious, toNext));
                start[i] = new PointF(corner.X + (previous.X - corner.X) * cut / Math.Max(0.0001f, toPrevious),
                    corner.Y + (previous.Y - corner.Y) * cut / Math.Max(0.0001f, toPrevious));
                end[i] = new PointF(corner.X + (next.X - corner.X) * cut / Math.Max(0.0001f, toNext),
                    corner.Y + (next.Y - corner.Y) * cut / Math.Max(0.0001f, toNext));
            }
            using (GraphicsPath path = new GraphicsPath())
            {
                for (int i = 0; i < count; i++)
                {
                    PointF corner = points[i];
                    PointF control1 = new PointF(start[i].X + (corner.X - start[i].X) * 0.66f,
                        start[i].Y + (corner.Y - start[i].Y) * 0.66f);
                    PointF control2 = new PointF(end[i].X + (corner.X - end[i].X) * 0.66f,
                        end[i].Y + (corner.Y - end[i].Y) * 0.66f);
                    if (i > 0)
                        path.AddLine(end[i - 1], start[i]);
                    path.AddBezier(start[i], control1, control2, end[i]);
                }
                path.CloseFigure();
                graphics.FillPath(brush, path);
            }
        }

        private void DrawCustomButtonGlyph(Graphics graphics, Brush brush, Pen pen, RectangleF bounds, int action)
        {
            int index = action - 14;
            string name = index >= 0 && index < _settings.CustomButtonNames.Length
                ? _settings.CustomButtonNames[index] : string.Empty;
            string label = string.IsNullOrWhiteSpace(name)
                ? (index + 1).ToString(CultureInfo.InvariantCulture)
                : name.Trim().Substring(0, Math.Min(2, name.Trim().Length)).ToUpperInvariant();
            using (Font font = new Font("Segoe UI", Math.Max(8f, bounds.Height * 0.48f),
                FontStyle.Bold, GraphicsUnit.Pixel))
            using (StringFormat format = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center,
                FormatFlags = StringFormatFlags.NoWrap,
                Trimming = StringTrimming.EllipsisCharacter
            })
                graphics.DrawString(label, font, brush, bounds, format);
        }

        private static RectangleF ScaleRectangle(RectangleF bounds, float scale)
        {
            float width = bounds.Width * scale;
            float height = bounds.Height * scale;
            return new RectangleF(bounds.X + (bounds.Width - width) / 2f,
                bounds.Y + (bounds.Height - height) / 2f, width, height);
        }

        private void DrawVolumeSlider(Graphics graphics, RectangleF bounds)
        {
            RectangleF trackBounds = GetVolumeTrackBounds(bounds);
            float sliderLeft = trackBounds.Left;
            float sliderRight = trackBounds.Right;
            float trackY = bounds.Top + bounds.Height / 2f;
            float trackWidth = Math.Max(1f / _scale, sliderRight - sliderLeft);
            float shownLevel = GetVolumeShownLevel();
            float filledWidth = trackWidth * shownLevel / 100f;
            int thicknessPx = Math.Max(2, _settings.VolumeSliderThickness);
            float trackThickness = thicknessPx / _scale;
            if (_settings.VolumeSliderNeumorphic)
            {
                DrawNeumorphicSlider(graphics, new RectangleF(sliderLeft, bounds.Top, trackWidth, bounds.Height),
                    shownLevel / 100f, thicknessPx, Math.Max(16f, thicknessPx * 2.7f),
                    _settings.VolumeKnobColorArgb != 0
                        ? Color.FromArgb(255, Color.FromArgb(_settings.VolumeKnobColorArgb)) : Color.Empty);
                return;
            }
            using (Pen track = new Pen(Color.FromArgb(165, 165, 165), trackThickness))
            using (Pen filled = new Pen(Color.FromArgb(85, 85, 85), trackThickness))
            using (SolidBrush thumb = new SolidBrush(Color.FromArgb(70, 70, 70)))
            {
                track.StartCap = LineCap.Round;
                track.EndCap = LineCap.Round;
                filled.StartCap = LineCap.Round;
                filled.EndCap = LineCap.Round;
                graphics.DrawLine(track, sliderLeft, trackY, sliderRight, trackY);
                graphics.DrawLine(filled, sliderLeft, trackY, sliderLeft + filledWidth, trackY);
                float thumbSize = Math.Max(12f, thicknessPx * 2f) / _scale;
                graphics.FillEllipse(thumb, sliderLeft + filledWidth - thumbSize / 2f,
                    trackY - thumbSize / 2f, thumbSize, thumbSize);
            }
        }

        private RectangleF GetVolumeTrackBounds(RectangleF bounds)
        {
            float inset = 10f / _scale;
            return new RectangleF(bounds.Left + inset, bounds.Top,
                Math.Max(1f / _scale, bounds.Width - inset * 2f), bounds.Height);
        }

        /// <summary>The volume the slider shows right now: 0 while muted, with a short slide when mute changes.</summary>
        private float GetVolumeShownLevel()
        {
            float target = _muted ? 0f : _volumeLevel;
            if (!_volumeSlideActive)
                return target;
            double progress = (DateTime.UtcNow - _volumeSlideStart).TotalMilliseconds / 320.0;
            if (progress >= 1.0)
            {
                _volumeSlideActive = false;
                return target;
            }
            double eased = 1.0 - Math.Pow(1.0 - Math.Max(0.0, progress), 3.0);
            return _volumeSlideFrom + (target - _volumeSlideFrom) * (float)eased;
        }

        /// <summary>Starts the knob slide from wherever it is now (call right after the mute state changed).</summary>
        private void StartVolumeSlide(bool wasMuted)
        {
            _volumeSlideFrom = wasMuted ? 0f : _volumeLevel;
            _volumeSlideStart = DateTime.UtcNow;
            _volumeSlideActive = true;
            if (!_volumeSlideTimer.Enabled)
                _volumeSlideTimer.Start();
        }

        private void SetVolumeDisplayLevel(float volume)
        {
            _volumeLevel = ClampVolume(volume);
        }

        private static float ClampVolume(float volume)
        {
            if (float.IsNaN(volume) || float.IsInfinity(volume))
                return 0f;
            return Math.Max(0f, Math.Min(100f, volume));
        }

        private Image LoadArtwork()
        {
            string path = _artworkPath;
            if (string.IsNullOrWhiteSpace(path))
                return null;

            Uri uri;
            if (Uri.TryCreate(path, UriKind.Absolute, out uri) && uri.IsFile)
                path = uri.LocalPath;
            if (!File.Exists(path))
                return null;

            Image image;
            if (_imageCache.TryGetValue(path, out image))
                return image;
            try
            {
                using (Image source = Image.FromFile(path))
                    image = new Bitmap(source);
                _imageCache[path] = image;
                return image;
            }
            catch (Exception ex)
            {
                TraceArtworkError("artwork image", ex);
                return null;
            }
        }

        private void HandleMouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left || _scale <= 0f)
                return;

            PointF point = new PointF(e.X / _scale, e.Y / _scale);
            for (int i = 0; i < _playerControlBounds.Length; i++)
            {
                if (!_playerControlBounds[i].Contains(point))
                    continue;
                _pressedPlayerControl = i;
                Capture = true;
                Invalidate();
                return;
            }

            if (_settings.ShowVolumeSlider && _volumeSliderBounds.Contains(point))
            {
                _draggingVolume = true;
                Capture = true;
                SetVolumeFromPoint(point);
                return;
            }
        }

        private void HandleMouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
                return;

            bool hadPressedButton = _pressedPlayerControl >= 0;
            bool wasDraggingVolume = _draggingVolume;
            _pressedPlayerControl = -1;
            _draggingVolume = false;
            if (hadPressedButton || wasDraggingVolume)
            {
                Capture = false;
                Invalidate();
            }
        }

        private void SetVolumeFromPoint(PointF point)
        {
            if (_volumeSliderBounds.Width <= 0f)
                return;
            RectangleF trackBounds = GetVolumeTrackBounds(_volumeSliderBounds);
            float progress = Math.Max(0f, Math.Min(1f, (point.X - trackBounds.Left) /
                Math.Max(1f / _scale, trackBounds.Width)));
            SetVolumeValue(progress * 100f);
        }

        private void SetVolumeValue(float volume)
        {
            if (_api.Player_SetVolume == null)
            {
                if (!_volumeApiUnavailableLogged)
                {
                    _volumeApiUnavailableLogged = true;
                    TraceArtworkError("set volume",
                        new InvalidOperationException("MusicBee's volume control API is unavailable."));
                }
                return;
            }

            volume = ClampVolume(volume);
            try
            {
                float apiVolume = _volumeApiRangeKnown && _volumeApiUsesUnitRange
                    ? volume / 100f : volume;
                if (!_api.Player_SetVolume(apiVolume))
                    TraceArtworkError("set volume", new InvalidOperationException("MusicBee rejected the requested volume."));
                else
                {
                    _volumeApiUnavailableLogged = false;
                    if (_muted && _api.Player_SetMute != null)
                    {
                        // moving the slider while muted unmutes; the knob follows the pointer at once
                        try
                        {
                            if (_api.Player_SetMute(false))
                            {
                                _muted = false;
                            }
                        }
                        catch (Exception muteEx) { TraceArtworkError("unmute from volume slider", muteEx); }
                    }
                    _volumeSlideActive = false;
                    SetVolumeDisplayLevel(volume);
                    _volumeSetUntil = DateTime.UtcNow.AddMilliseconds(600);
                    Invalidate();
                }
            }
            catch (Exception ex)
            {
                TraceArtworkError("set volume", ex);
            }
        }

        private void InvokePlayerControl(int index)
        {
            try
            {
                bool succeeded;
                switch (index)
                {
                    case 0:
                        succeeded = _api.Player_PlayPreviousTrack != null && _api.Player_PlayPreviousTrack();
                        break;
                    case 1:
                        succeeded = _api.Player_PlayPause != null && _api.Player_PlayPause();
                        break;
                    case 2:
                        succeeded = _api.Player_Stop != null && _api.Player_Stop();
                        break;
                    case 3:
                        succeeded = _api.Player_PlayNextTrack != null && _api.Player_PlayNextTrack();
                        break;
                    case 4:
                        ToggleMute();
                        return;
                    default:
                        if (index >= 14 && index < 24)
                            InvokeCustomButton(index - 14);
                        return;
                }

                if (!succeeded)
                    TraceArtworkError("player control", new InvalidOperationException("MusicBee rejected the transport command."));
                Invalidate();
            }
            catch (Exception ex)
            {
                TraceArtworkError("player control", ex);
            }
        }

        private void InvokeCustomButton(int c)
        {
            int type = _settings.CustomButtonActionTypes[c];
            string value = _settings.CustomButtonActionValues[c];
            if (type != 1 || string.IsNullOrWhiteSpace(value))
                return;
            bool ok = Plugin.SendKeyboardShortcut(value);
            if (!ok)
                TraceArtworkError("custom button " + (c + 1).ToString(CultureInfo.InvariantCulture),
                    new InvalidOperationException("The action '" + value + "' could not be run."));
        }

        private void ToggleMute()
        {
            if (_api.Player_SetMute == null)
            {
                if (!_muteApiUnavailableLogged)
                {
                    _muteApiUnavailableLogged = true;
                    TraceArtworkError("toggle mute",
                        new InvalidOperationException("MusicBee's mute control API is unavailable."));
                }
                return;
            }

            try
            {
                bool currentMute = _api.Player_GetMute != null ? _api.Player_GetMute() : _muted;
                bool requestedMute = !currentMute;
                if (!_api.Player_SetMute(requestedMute))
                {
                    TraceArtworkError("toggle mute",
                        new InvalidOperationException("MusicBee rejected the mute command."));
                    return;
                }
                _muted = requestedMute;
                _muteApiUnavailableLogged = false;
                Invalidate();
            }
            catch (Exception ex)
            {
                TraceArtworkError("toggle mute", ex);
            }
        }

        private void HandleMouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                SettingsRequested?.Invoke();
                return;
            }
            if (e.Button != MouseButtons.Left || _scale <= 0f)
                return;
            PointF point = new PointF(e.X / _scale, e.Y / _scale);
            for (int i = 0; i < _playerControlBounds.Length; i++)
            {
                if (!_playerControlBounds[i].Contains(point))
                    continue;
                InvokePlayerControl(i);
                return;
            }
            if (_settings.ShowVolumeSlider && _volumeSliderBounds.Contains(point))
                return;
            if (_settings.ShowPlaybackProgress && _progressBarBounds.Contains(point))
            {
                SeekFromPoint(point);
                return;
            }
            if (_settings.ShowPlaybackProgress && _durationTimeBounds.Contains(point))
            {
                _showRemainingTime = !_showRemainingTime;
                _settings.ShowRemainingTime = _showRemainingTime;
                TimeDisplayModeChanged?.Invoke(_showRemainingTime);
                Invalidate();
                return;
            }
        }
        private void HandleMouseMove(object sender, MouseEventArgs e)
        {
            if (_scale <= 0f)
                return;
            PointF point = new PointF(e.X / _scale, e.Y / _scale);
            if (_draggingVolume)
            {
                SetVolumeFromPoint(point);
                Cursor = Cursors.Hand;
                return;
            }
            bool overTransport = false;
            int hoveredControl = -1;
            for (int i = 0; i < _playerControlBounds.Length; i++)
            {
                if (!_playerControlBounds[i].Contains(point))
                    continue;
                hoveredControl = i;
                break;
            }
            overTransport = hoveredControl >= 0;
            overTransport |= _settings.ShowVolumeSlider && _volumeSliderBounds.Contains(point);
            overTransport |= _settings.ShowPlaybackProgress &&
                (_progressBarBounds.Contains(point) || _durationTimeBounds.Contains(point));
            if (_hoveredPlayerControl != hoveredControl)
            {
                _hoveredPlayerControl = hoveredControl;
                _buttonToolTip.SetToolTip(this, hoveredControl >= 0
                    ? (PlayerButtonToolTipText(hoveredControl) ?? string.Empty) : string.Empty);
                Invalidate();
            }
            Cursor = overTransport ? Cursors.Hand : Cursors.Default;
        }

        private void SeekFromPoint(PointF point)
        {
            if (_progressBarBounds.Width <= 0f || _api.Player_SetPosition == null)
                return;
            try
            {
                int duration = _api.NowPlaying_GetDuration != null ? _api.NowPlaying_GetDuration() : 0;
                if (duration <= 0)
                    return;
                float fraction = Math.Max(0f, Math.Min(1f,
                    (point.X - _progressBarBounds.Left) / _progressBarBounds.Width));
                if (!_api.Player_SetPosition((int)Math.Round(duration * fraction)))
                    throw new InvalidOperationException("MusicBee rejected the seek request.");
                Invalidate();
            }
            catch (Exception ex) { TraceArtworkError("seek from progress bar", ex); }
        }

        private static GraphicsPath RoundedRectangle(RectangleF bounds, float radius)
        {
            GraphicsPath path = new GraphicsPath();
            float diameter = Math.Min(radius * 2f, Math.Min(bounds.Width, bounds.Height));
            if (diameter <= 0f)
            {
                path.AddRectangle(bounds);
                return path;
            }
            RectangleF arc = new RectangleF(bounds.X, bounds.Y, diameter, diameter);
            path.AddArc(arc, 180f, 90f);
            arc.X = bounds.Right - diameter;
            path.AddArc(arc, 270f, 90f);
            arc.Y = bounds.Bottom - diameter;
            path.AddArc(arc, 0f, 90f);
            arc.X = bounds.X;
            path.AddArc(arc, 90f, 90f);
            path.CloseFigure();
            return path;
        }

    }
}

namespace MusicBeePlugin
{
    public partial class Plugin
    {
        public bool Configure(IntPtr panelHandle)
        {
            Control owner = panelHandle == IntPtr.Zero ? null : Control.FromHandle(panelHandle);
            if (owner == null && _api.MB_GetWindowHandle != null)
            {
                IntPtr mainWindow = _api.MB_GetWindowHandle();
                if (mainWindow != IntPtr.Zero)
                    owner = Control.FromHandle(mainWindow);
            }
            if (owner == null)
                owner = _panels.Keys.FirstOrDefault(panel => !panel.IsDisposed);
            if (owner == null)
                return false;
            ShowSettings(owner);
            return true;
        }

        public void Uninstall()
        {
        }
    }
}

namespace MusicBeePlugin
{
    public partial class Plugin
    {
        public const short PluginInfoVersion = 1;
        public const short MinInterfaceVersion = 43;
        public const short MinApiRevision = 57;

        [StructLayout(LayoutKind.Sequential)]
        public struct MusicBeeApiInterface
        {
            public void Initialise(IntPtr apiInterfacePtr)
            {
                CopyMemory(ref this, apiInterfacePtr, 4);
                if (MusicBeeVersion == MusicBeeVersion.v2_0)
                    // MusicBee version 2.0 - Api methods > revision 25 are not available
                    CopyMemory(ref this, apiInterfacePtr, 456);
                else if (MusicBeeVersion == MusicBeeVersion.v2_1)
                    CopyMemory(ref this, apiInterfacePtr, 516);
                else if (MusicBeeVersion == MusicBeeVersion.v2_2)
                    CopyMemory(ref this, apiInterfacePtr, 584);
                else if (MusicBeeVersion == MusicBeeVersion.v2_3)
                    CopyMemory(ref this, apiInterfacePtr, 596);
                else if (MusicBeeVersion == MusicBeeVersion.v2_4)
                    CopyMemory(ref this, apiInterfacePtr, 604);
                else if (MusicBeeVersion == MusicBeeVersion.v2_5)
                    CopyMemory(ref this, apiInterfacePtr, 648);
                else if (MusicBeeVersion == MusicBeeVersion.v3_0)
                    CopyMemory(ref this, apiInterfacePtr, 652);
                else if (MusicBeeVersion <= MusicBeeVersion.v3_4)
                    CopyMemory(ref this, apiInterfacePtr, 692);
                else if (MusicBeeVersion == MusicBeeVersion.v3_4_1)
                    CopyMemory(ref this, apiInterfacePtr, 696);
                else if (MusicBeeVersion == MusicBeeVersion.v3_5)
                    CopyMemory(ref this, apiInterfacePtr, 700);
                else
                    CopyMemory(ref this, apiInterfacePtr, Marshal.SizeOf(this));
            }
            public MusicBeeVersion MusicBeeVersion
            {
                get {
                    if (ApiRevision <= 25)
                        return MusicBeeVersion.v2_0;
                    else if (ApiRevision <= 31)
                        return MusicBeeVersion.v2_1;
                    else if (ApiRevision <= 33)
                        return MusicBeeVersion.v2_2;
                    else if (ApiRevision <= 38)
                        return MusicBeeVersion.v2_3;
                    else if (ApiRevision <= 43)
                        return MusicBeeVersion.v2_4;
                    else if (ApiRevision <= 47)
                        return MusicBeeVersion.v2_5;
                    else if (ApiRevision <= 48)
                        return MusicBeeVersion.v3_0;
                    else if (ApiRevision <= 53)
                        return MusicBeeVersion.v3_1;
                    else if (ApiRevision < 55)
                        return MusicBeeVersion.v3_4;
                    else if (ApiRevision < 57)
                        return MusicBeeVersion.v3_4_1;
                    else if (ApiRevision < 58)
                        return MusicBeeVersion.v3_5;
                    else
                        return MusicBeeVersion.v3_6;
                }
            }
            public short InterfaceVersion;
            public short ApiRevision;
            public MB_ReleaseStringDelegate MB_ReleaseString;
            public MB_TraceDelegate MB_Trace;
            public Setting_GetPersistentStoragePathDelegate Setting_GetPersistentStoragePath;
            public Setting_GetSkinDelegate Setting_GetSkin;
            public Setting_GetSkinElementColourDelegate Setting_GetSkinElementColour;
            public Setting_IsWindowBordersSkinnedDelegate Setting_IsWindowBordersSkinned;
            public Library_GetFilePropertyDelegate Library_GetFileProperty;
            public Library_GetFileTagDelegate Library_GetFileTag;
            public Library_SetFileTagDelegate Library_SetFileTag;
            public Library_CommitTagsToFileDelegate Library_CommitTagsToFile;
            public Library_GetLyricsDelegate Library_GetLyrics;
            [Obsolete("Use Library_GetArtworkEx")]
            public Library_GetArtworkDelegate Library_GetArtwork;
            public Library_QueryFilesDelegate Library_QueryFiles;
            public Library_QueryGetNextFileDelegate Library_QueryGetNextFile;
            public Player_GetPositionDelegate Player_GetPosition;
            public Player_SetPositionDelegate Player_SetPosition;
            public Player_GetPlayStateDelegate Player_GetPlayState;
            public Player_ActionDelegate Player_PlayPause;
            public Player_ActionDelegate Player_Stop;
            public Player_ActionDelegate Player_StopAfterCurrent;
            public Player_ActionDelegate Player_PlayPreviousTrack;
            public Player_ActionDelegate Player_PlayNextTrack;
            public Player_ActionDelegate Player_StartAutoDj;
            public Player_ActionDelegate Player_EndAutoDj;
            public Player_GetVolumeDelegate Player_GetVolume;
            public Player_SetVolumeDelegate Player_SetVolume;
            public Player_GetMuteDelegate Player_GetMute;
            public Player_SetMuteDelegate Player_SetMute;
            public Player_GetShuffleDelegate Player_GetShuffle;
            public Player_SetShuffleDelegate Player_SetShuffle;
            public Player_GetRepeatDelegate Player_GetRepeat;
            public Player_SetRepeatDelegate Player_SetRepeat;
            public Player_GetEqualiserEnabledDelegate Player_GetEqualiserEnabled;
            public Player_SetEqualiserEnabledDelegate Player_SetEqualiserEnabled;
            public Player_GetDspEnabledDelegate Player_GetDspEnabled;
            public Player_SetDspEnabledDelegate Player_SetDspEnabled;
            public Player_GetScrobbleEnabledDelegate Player_GetScrobbleEnabled;
            public Player_SetScrobbleEnabledDelegate Player_SetScrobbleEnabled;
            public NowPlaying_GetFileUrlDelegate NowPlaying_GetFileUrl;
            public NowPlaying_GetDurationDelegate NowPlaying_GetDuration;
            public NowPlaying_GetFilePropertyDelegate NowPlaying_GetFileProperty;
            public NowPlaying_GetFileTagDelegate NowPlaying_GetFileTag;
            public NowPlaying_GetLyricsDelegate NowPlaying_GetLyrics;
            public NowPlaying_GetArtworkDelegate NowPlaying_GetArtwork;
            public NowPlayingList_ActionDelegate NowPlayingList_Clear;
            public Library_QueryFilesDelegate NowPlayingList_QueryFiles;
            public Library_QueryGetNextFileDelegate NowPlayingList_QueryGetNextFile;
            public NowPlayingList_FileActionDelegate NowPlayingList_PlayNow;
            public NowPlayingList_FileActionDelegate NowPlayingList_QueueNext;
            public NowPlayingList_FileActionDelegate NowPlayingList_QueueLast;
            public NowPlayingList_ActionDelegate NowPlayingList_PlayLibraryShuffled;
            public Playlist_QueryPlaylistsDelegate Playlist_QueryPlaylists;
            public Playlist_QueryGetNextPlaylistDelegate Playlist_QueryGetNextPlaylist;
            public Playlist_GetTypeDelegate Playlist_GetType;
            public Playlist_QueryFilesDelegate Playlist_QueryFiles;
            public Library_QueryGetNextFileDelegate Playlist_QueryGetNextFile;
            public MB_WindowHandleDelegate MB_GetWindowHandle;
            public MB_RefreshPanelsDelegate MB_RefreshPanels;
            public MB_SendNotificationDelegate MB_SendNotification;
            public MB_AddMenuItemDelegate MB_AddMenuItem;
            public Setting_GetFieldNameDelegate Setting_GetFieldName;
            [Obsolete("Use Library_QueryFilesEx", true)]
            public Library_QueryGetAllFilesDelegate Library_QueryGetAllFiles;
            [Obsolete("Use NowPlayingList_QueryFilesEx", true)]
            public Library_QueryGetAllFilesDelegate NowPlayingList_QueryGetAllFiles;
            [Obsolete("Use Playlist_QueryFilesEx", true)]
            public Library_QueryGetAllFilesDelegate Playlist_QueryGetAllFiles;
            public MB_CreateBackgroundTaskDelegate MB_CreateBackgroundTask;
            public MB_SetBackgroundTaskMessageDelegate MB_SetBackgroundTaskMessage;
            public MB_RegisterCommandDelegate MB_RegisterCommand;
            public Setting_GetDefaultFontDelegate Setting_GetDefaultFont;
            public Player_GetShowTimeRemainingDelegate Player_GetShowTimeRemaining;
            public NowPlayingList_GetCurrentIndexDelegate NowPlayingList_GetCurrentIndex;
            public NowPlayingList_GetFileUrlDelegate NowPlayingList_GetListFileUrl;
            public NowPlayingList_GetFilePropertyDelegate NowPlayingList_GetFileProperty;
            public NowPlayingList_GetFileTagDelegate NowPlayingList_GetFileTag;
            public NowPlaying_GetSpectrumDataDelegate NowPlaying_GetSpectrumData;
            public NowPlaying_GetSoundGraphDelegate NowPlaying_GetSoundGraph;
            public MB_GetPanelBoundsDelegate MB_GetPanelBounds;
            public MB_AddPanelDelegate MB_AddPanel;
            public MB_RemovePanelDelegate MB_RemovePanel;
            public MB_GetLocalisationDelegate MB_GetLocalisation;
            public NowPlayingList_IsAnyPriorTracksDelegate NowPlayingList_IsAnyPriorTracks;
            public NowPlayingList_IsAnyFollowingTracksDelegate NowPlayingList_IsAnyFollowingTracks;
            public Player_ShowEqualiserDelegate Player_ShowEqualiser;
            public Player_GetAutoDjEnabledDelegate Player_GetAutoDjEnabled;
            public Player_GetStopAfterCurrentEnabledDelegate Player_GetStopAfterCurrentEnabled;
            public Player_GetCrossfadeDelegate Player_GetCrossfade;
            public Player_SetCrossfadeDelegate Player_SetCrossfade;
            public Player_GetReplayGainModeDelegate Player_GetReplayGainMode;
            public Player_SetReplayGainModeDelegate Player_SetReplayGainMode;
            public Player_QueueRandomTracksDelegate Player_QueueRandomTracks;
            public Setting_GetDataTypeDelegate Setting_GetDataType;
            public NowPlayingList_GetNextIndexDelegate NowPlayingList_GetNextIndex;
            public NowPlaying_GetArtistPictureDelegate NowPlaying_GetArtistPicture;
            public NowPlaying_GetArtworkDelegate NowPlaying_GetDownloadedArtwork;
            // api version 16
            public MB_ShowNowPlayingAssistantDelegate MB_ShowNowPlayingAssistant;
            // api version 17
            public NowPlaying_GetLyricsDelegate NowPlaying_GetDownloadedLyrics;
            // api version 18
            public Player_GetShowRatingTrackDelegate Player_GetShowRatingTrack;
            public Player_GetShowRatingLoveDelegate Player_GetShowRatingLove;
            // api version 19
            public MB_CreateParameterisedBackgroundTaskDelegate MB_CreateParameterisedBackgroundTask;
            public Setting_GetLastFmUserIdDelegate Setting_GetLastFmUserId;
            public Playlist_GetNameDelegate Playlist_GetName;
            public Playlist_CreatePlaylistDelegate Playlist_CreatePlaylist;
            public Playlist_SetFilesDelegate Playlist_SetFiles;
            public Library_QuerySimilarArtistsDelegate Library_QuerySimilarArtists;
            public Library_QueryLookupTableDelegate Library_QueryLookupTable;
            public Library_QueryGetLookupTableValueDelegate Library_QueryGetLookupTableValue;
            public NowPlayingList_FilesActionDelegate NowPlayingList_QueueFilesNext;
            public NowPlayingList_FilesActionDelegate NowPlayingList_QueueFilesLast;
            // api version 20
            public Setting_GetWebProxyDelegate Setting_GetWebProxy;
            // api version 21
            public NowPlayingList_RemoveAtDelegate NowPlayingList_RemoveAt;
            // api version 22
            public Playlist_RemoveAtDelegate Playlist_RemoveAt;
            // api version 23
            public MB_SetPanelScrollableAreaDelegate MB_SetPanelScrollableArea;
            // api version 24
            public MB_InvokeCommandDelegate MB_InvokeCommand;
            public MB_OpenFilterInTabDelegate MB_OpenFilterInTab;
            // api version 25
            public MB_SetWindowSizeDelegate MB_SetWindowSize;
            public Library_GetArtistPictureDelegate Library_GetArtistPicture;
            public Pending_GetFileUrlDelegate Pending_GetFileUrl;
            public Pending_GetFilePropertyDelegate Pending_GetFileProperty;
            public Pending_GetFileTagDelegate Pending_GetFileTag;
            // api version 26
            public Player_GetButtonEnabledDelegate Player_GetButtonEnabled;
            // api version 27
            public NowPlayingList_MoveFilesDelegate NowPlayingList_MoveFiles;
            // api version 28
            public Library_GetArtworkDelegate Library_GetArtworkUrl;
            public Library_GetArtistPictureThumbDelegate Library_GetArtistPictureThumb;
            public NowPlaying_GetArtworkDelegate NowPlaying_GetArtworkUrl;
            public NowPlaying_GetArtworkDelegate NowPlaying_GetDownloadedArtworkUrl;
            public NowPlaying_GetArtistPictureThumbDelegate NowPlaying_GetArtistPictureThumb;
            // api version 29
            public Playlist_IsInListDelegate Playlist_IsInList;
            // api version 30
            public Library_GetArtistPictureUrlsDelegate Library_GetArtistPictureUrls;
            public NowPlaying_GetArtistPictureUrlsDelegate NowPlaying_GetArtistPictureUrls;
            // api version 31
            public Playlist_AddFilesDelegate Playlist_AppendFiles;
            // api version 32
            public Sync_FileStartDelegate Sync_FileStart;
            public Sync_FileEndDelegate Sync_FileEnd;
            // api version 33
            public Library_QueryFilesExDelegate Library_QueryFilesEx;
            public Library_QueryFilesExDelegate NowPlayingList_QueryFilesEx;
            public Playlist_QueryFilesExDelegate Playlist_QueryFilesEx;
            public Playlist_MoveFilesDelegate Playlist_MoveFiles;
            public Playlist_PlayNowDelegate Playlist_PlayNow;
            public NowPlaying_IsSoundtrackDelegate NowPlaying_IsSoundtrack;
            public NowPlaying_GetArtistPictureUrlsDelegate NowPlaying_GetSoundtrackPictureUrls;
            public Library_GetDevicePersistentIdDelegate Library_GetDevicePersistentId;
            public Library_SetDevicePersistentIdDelegate Library_SetDevicePersistentId;
            public Library_FindDevicePersistentIdDelegate Library_FindDevicePersistentId;
            public Setting_GetValueDelegate Setting_GetValue;
            public Library_AddFileToLibraryDelegate Library_AddFileToLibrary;
            public Playlist_DeletePlaylistDelegate Playlist_DeletePlaylist;
            public Library_GetSyncDeltaDelegate Library_GetSyncDelta;
            // api version 35
            public Library_GetFileTagsDelegate Library_GetFileTags;
            public NowPlaying_GetFileTagsDelegate NowPlaying_GetFileTags;
            public NowPlayingList_GetFileTagsDelegate NowPlayingList_GetFileTags;
            // api version 43
            public MB_AddTreeNodeDelegate MB_AddTreeNode;
            public MB_DownloadFileDelegate MB_DownloadFile;
            // api version 47
            public Setting_GetFileConvertCommandLineDelegate Setting_GetFileConvertCommandLine;
            public Player_OpenStreamHandleDelegate Player_OpenStreamHandle;
            public Player_UpdatePlayStatisticsDelegate Player_UpdatePlayStatistics;
            public Library_GetArtworkExDelegate Library_GetArtworkEx;
            public Library_SetArtworkExDelegate Library_SetArtworkEx;
            public MB_GetVisualiserInformationDelegate MB_GetVisualiserInformation;
            public MB_ShowVisualiserDelegate MB_ShowVisualiser;
            public MB_GetPluginViewInformationDelegate MB_GetPluginViewInformation;
            public MB_ShowPluginViewDelegate MB_ShowPluginView;
            public Player_GetOutputDevicesDelegate Player_GetOutputDevices;
            public Player_SetOutputDeviceDelegate Player_SetOutputDevice;
            // api version 48
            public MB_UninistallPluginDelegate MB_UninstallPlugin;
            // api version 50
            public Player_ActionDelegate Player_PlayPreviousAlbum;
            public Player_ActionDelegate Player_PlayNextAlbum;
            // api version 51
            public Podcasts_QuerySubscriptionsDelegate Podcasts_QuerySubscriptions;
            public Podcasts_GetSubscriptionDelegate Podcasts_GetSubscription;
            public Podcasts_GetSubscriptionArtworkDelegate Podcasts_GetSubscriptionArtwork;
            public Podcasts_GetSubscriptionEpisodesDelegate Podcasts_GetSubscriptionEpisodes;
            public Podcasts_GetSubscriptionEpisodeDelegate Podcasts_GetSubscriptionEpisode;
            // api version 52
            public NowPlaying_GetSoundGraphExDelegate NowPlaying_GetSoundGraphEx;
            // api version 53
            public Sync_FileStartDelegate Sync_FileDeleteStart;
            public Sync_FileEndDelegate Sync_FileDeleteEnd;
            // api version 55
            public MB_EvaluateDelegate MB_Evaluate;
            // api version 57
            public Library_GetNoArtworkDelegate Library_GetNoArtworkUrl;
            // api version 58
            public NowPlaying_GetPeakDelegate NowPlaying_GetPeak;
        }

        public enum MusicBeeVersion
        {
            v2_0 = 0,
            v2_1 = 1,
            v2_2 = 2,
            v2_3 = 3,
            v2_4 = 4,
            v2_5 = 5,
            v3_0 = 6,
            v3_1 = 7,
			v3_4 = 8,
            v3_4_1 = 9,
            v3_5 = 10,
            v3_6 = 11
        }

        public enum PluginType
        {
            Unknown = 0,
            General = 1,
            LyricsRetrieval = 2,
            ArtworkRetrieval = 3,
            PanelView = 4,
            DataStream = 5,
            InstantMessenger = 6,
            Storage = 7,
            VideoPlayer = 8,
            DSP = 9,
            TagRetrieval = 10,
            TagOrArtworkRetrieval = 11,
            Upnp = 12,
            WebBrowser = 13
        }

        [StructLayout(LayoutKind.Sequential)]
        public class PluginInfo
        {
            public short PluginInfoVersion;
            public PluginType Type;
            public string Name;
            public string Description;
            public string Author;
            public string TargetApplication;
            public short VersionMajor;
            public short VersionMinor;
            public short Revision;
            public short MinInterfaceVersion;
            public short MinApiRevision;
            public ReceiveNotificationFlags ReceiveNotifications;
            public int ConfigurationPanelHeight;
        }

        [Flags()]
        public enum ReceiveNotificationFlags
        {
            StartupOnly = 0x0,
            PlayerEvents = 0x1,
            DataStreamEvents = 0x2,
            TagEvents = 0x04,
            DownloadEvents = 0x08
        }

        public enum NotificationType
        {
            PluginStartup = 0,          // notification sent after successful initialisation for an enabled plugin
            TrackChanging = 16,
            TrackChanged = 1,
            PlayStateChanged = 2,
            AutoDjStarted = 3,
            AutoDjStopped = 4,
            VolumeMuteChanged = 5,
            VolumeLevelChanged = 6,
            [Obsolete("Use PlayingTracksChanged")] NowPlayingListChanged = 7,
            NowPlayingListEnded = 18,
            NowPlayingArtworkReady = 8,
            NowPlayingLyricsReady = 9,
            TagsChanging = 10,
            TagsChanged = 11,
            RatingChanging = 15,
            RatingChanged = 12,
            PlayCountersChanged = 13,
            ScreenSaverActivating = 14,
            ShutdownStarted = 17,
            EmbedInPanel = 19,
            PlayerRepeatChanged = 20,
            PlayerShuffleChanged = 21,
            PlayerEqualiserOnOffChanged = 22,
            PlayerScrobbleChanged = 23,
            ReplayGainChanged = 24,
            FileDeleting = 25,
            FileDeleted = 26,
            ApplicationWindowChanged = 27,
            StopAfterCurrentChanged = 28,
            LibrarySwitched = 29,
            FileAddedToLibrary = 30,
            FileAddedToInbox = 31,
            SynchCompleted = 32,
            DownloadCompleted = 33,
            MusicBeeStarted = 34,
            PlayingTracksChanged = 35,
            PlayingTracksQueueChanged = 36,
			PlaylistCreated = 37,
			PlaylistUpdated = 38,
			PlaylistDeleted = 39,
            PlaylistMoved = 40,
            SelectedFileChanged = 41,
            SelectedNodeChanged = 42,
            SelectedFilterChanged = 43,
            FileRemovedFromLibrary = 44,
            FileRemovedFromInbox = 45,
            FileRenamed = 46,
			TaskAbortClicked = 47,
			TempoChanged = 48
        }

        public enum PluginCloseReason
        {
            MusicBeeClosing = 1,
            UserDisabled = 2,
            StopNoUnload = 3
        }

        public enum CallbackType
        {
            SettingsUpdated = 1,
            StorageReady = 2,
            StorageFailed = 3,
            FilesRetrievedChanged = 4,
            FilesRetrievedNoChange = 5,
            FilesRetrievedFail = 6,
            LyricsDownloaded = 7,
            StorageEject = 8,
            SuspendPlayCounters = 9,
            ResumePlayCounters = 10,
            EnablePlugin = 11,
            DisablePlugin = 12,
            RenderingDevicesChanged = 13,
            FullscreenOn = 14,
            FullscreenOff = 15
        }

        public enum FilePropertyType
        {
            Url = 2,
            Kind = 4,
            Format = 5,
            Size = 7,
            Channels = 8,
            SampleRate = 9,
            Bitrate = 10,
			Bitdepth = 183,
            DateModified = 11,
            DateAdded = 12,
            LastPlayed = 13,
            PlayCount = 14,
            SkipCount = 15,
            Duration = 16,
            Status = 21,
            NowPlayingListIndex = 78,  // only has meaning when called from NowPlayingList_* commands
            ReplayGainTrack = 94,
            ReplayGainAlbum = 95
        }

        public enum MetaDataType
        {
            TrackTitle = 65,
            Album = 30,
			AlbumUniqueId = 108,
            AlbumArtist = 31,        // displayed album artist
            AlbumArtistRaw = 34,     // stored album artist
            Artist = 32,             // displayed artist
            MultiArtist = 33,        // individual artists, separated by a null char
			PrimaryArtist = 19,      // first artist from multi-artist tagged file, otherwise displayed artist
            Artists = 144,
            ArtistsWithArtistRole = 145,
            ArtistsWithPerformerRole = 146,
            ArtistsWithGuestRole = 147,
            ArtistsWithRemixerRole = 148,
            Artwork = 40,
            BeatsPerMin = 41,
            Composer = 43,           // displayed composer
            MultiComposer = 89,      // individual composers, separated by a null char
            Comment = 44,
            Conductor = 45,
            Custom1 = 46,
            Custom2 = 47,
            Custom3 = 48,
            Custom4 = 49,
            Custom5 = 50,
            Custom6 = 96,
            Custom7 = 97,
            Custom8 = 98,
            Custom9 = 99,
            Custom10 = 128,
            Custom11 = 129,
            Custom12 = 130,
            Custom13 = 131,
            Custom14 = 132,
            Custom15 = 133,
            Custom16 = 134,
            Custom17 = 213,
            Custom18 = 214,
            Custom19 = 215,
            Custom20 = 216,
			Decade = 105,
            DiscNo = 52,
            DiscCount = 54,
            Encoder = 55,
            Genre = 59,
            Genres = 143,
            GenreCategory = 60,
            Grouping = 61,
            Keywords = 84,
            HasLyrics = 63,
            Lyricist = 62,
            Lyrics = 114,
            Mood = 64,
            Occasion = 66,
            Origin = 67,
            Publisher = 73,
            Quality = 74,
            Rating = 75,
            RatingLove = 76,
            RatingAlbum = 104,
            Tempo = 85,
            TrackNo = 86,
            TrackCount = 87,
            Virtual1 = 109,
            Virtual2 = 110,
            Virtual3 = 111,
            Virtual4 = 112,
            Virtual5 = 113,
            Virtual6 = 122,
            Virtual7 = 123,
            Virtual8 = 124,
            Virtual9 = 125,
            Virtual10 = 135,
            Virtual11 = 136,
            Virtual12 = 137,
            Virtual13 = 138,
            Virtual14 = 139,
            Virtual15 = 140,
            Virtual16 = 141,
            Virtual17 = 149,
            Virtual18 = 150,
            Virtual19 = 151,
            Virtual20 = 152,
            Virtual21 = 153,
            Virtual22 = 154,
            Virtual23 = 155,
            Virtual24 = 156,
            Virtual25 = 157,
			Virtual26 = 185,
			Virtual27 = 186,
			Virtual28 = 187,
			Virtual29 = 188,
			Virtual30 = 189,
			Virtual31 = 190,
			Virtual32 = 191,
			Virtual33 = 194,
			Virtual34 = 195,
			Virtual35 = 196,
			Virtual36 = 197,
			Virtual37 = 198,
			Virtual38 = 199,
			Virtual39 = 200,
			Virtual40 = 201,
			Virtual41 = 202,
			Virtual42 = 203,
			Virtual43 = 204,
			Virtual44 = 205,
			Virtual45 = 206,
			Virtual46 = 207,
			Virtual47 = 208,
			Virtual48 = 209,
			Virtual49 = 210,
			Virtual50 = 211,
            Year = 88,
			YearOnly = 35,
            SortTitle = 163,
            SortAlbum = 164,
            SortAlbumArtist = 165,
            SortArtist = 166,
            SortComposer = 167,
            Work = 168,
            MovementName = 169,
            MovementNo = 170,
            MovementCount = 171,
            ShowMovement = 172,
            Language = 173,
            OriginalArtist = 174,
            OriginalYear = 175,
            OriginalTitle = 177,
			InstrumentsPerformers = 182
        }

        public enum FileCodec
        {
            Unknown = -1,
            Mp3 = 1,
            Aac = 2,
            Flac = 3,
            Ogg = 4,
            WavPack = 5,
            Wma = 6,
            Tak = 7,
            Mpc = 8,
            Wave = 9,
            Asx = 10,
            Alac = 11,
            Aiff = 12,
            Pcm = 13,
            Opus = 15,
            Spx = 16,
            Dsd = 17,
            AacNoContainer = 18
        }

        public enum EncodeQuality
        {
            SmallSize = 1,
            Portable = 2,
            HighQuality = 3,
            Archiving = 4
        }

        [Flags()]
        public enum LibraryCategory
        {
            Music = 0,
            Audiobook = 1,
            Video = 2,
            Inbox = 4
        }

        public enum DeviceIdType
        {
            MusicBeeNativeId = 0,
            GooglePlay = 1,
            AppleDevice = 2,
            GooglePlay2 = 3,
            AppleDevice2 = 4,
			WebDrivePluginOneDrive = 5,
			WebDrivePluginGoogleDrive = 6,
			WebDrivePluginDropBox = 7
        }

        public enum DataType
        {
            String = 0,
            Number = 1,
            DateTime = 2,
            Rating = 3
        }

        public enum SettingId
        {
            CompactPlayerFlickrEnabled = 1,
            FileTaggingPreserveModificationTime = 2,
            LastDownloadFolder = 3,
            ArtistGenresOnly = 4,
            IgnoreNamePrefixes = 5,
            IgnoreNameChars = 6,
            PlayCountTriggerPercent = 7,
            PlayCountTriggerSeconds = 8,
            SkipCountTriggerPercent = 9,
            SkipCountTriggerSeconds = 10,
            CustomWebLinkName1 = 11,
            CustomWebLinkName2 = 12,
            CustomWebLinkName3 = 13,
            CustomWebLinkName4 = 14,
            CustomWebLinkName5 = 15,
            CustomWebLinkName6 = 16,
            CustomWebLinkName7 = 29,
            CustomWebLinkName8 = 30,
            CustomWebLinkName9 = 31,
            CustomWebLinkName10 = 32,
            CustomWebLink1 = 17,
            CustomWebLink2 = 18,
            CustomWebLink3 = 19,
            CustomWebLink4 = 20,
            CustomWebLink5 = 21,
            CustomWebLink6 = 22,
            CustomWebLink7 = 33,
            CustomWebLink8 = 34,
            CustomWebLink9 = 35,
            CustomWebLink10 = 36,
            CustomWebLinkNowPlaying1 = 23,
            CustomWebLinkNowPlaying2 = 24,
            CustomWebLinkNowPlaying3 = 25,
            CustomWebLinkNowPlaying4 = 26,
            CustomWebLinkNowPlaying5 = 27,
            CustomWebLinkNowPlaying6 = 28,
            CustomWebLinkNowPlaying7 = 37,
            CustomWebLinkNowPlaying8 = 38,
            CustomWebLinkNowPlaying9 = 39,
            CustomWebLinkNowPlaying10 = 40
        }

        public enum ComparisonType
        {
            Is = 0,
            IsNot = 1,
            Contains = 4,
            DoesNotContain = 5,
            StartsWith = 6,
            EndsWith = 7,
            IsSimilar = 20
        }

        public enum LyricsType
        {
            NotSpecified = 0,
            Synchronised = 1,
            UnSynchronised = 2
        }

        public enum PlayState
        {
            Undefined = 0,
            Loading = 1,
            Playing = 3,
            Paused = 6,
            Stopped = 7
        }

        public enum RepeatMode
        {
            None = 0,
            All = 1,
            One = 2
        }

        public enum PlayButtonType
        {
            PreviousTrack = 0,
            PlayPause = 1,
            NextTrack = 2,
            Stop = 3
        }

        public enum PlaylistFormat
        {
            Unknown = 0,
            M3u = 1,
            Xspf = 2,
            Asx = 3,
            Wpl = 4,
            Pls = 5,
            Auto = 7,
            M3uAscii = 8,
            AsxFile = 9,
            Radio = 10,
            M3uExtended = 11,
            Mbp = 12
        }

        public enum SkinElement
        {
            SkinSubPanel = 0,
			SkinButton = 2,
            SkinInputControl = 7,
			SkinInputScrollBar = 8,
            SkinInputPanel = 10,
            SkinInputPanelLabel = 14,
            SkinElementPanel = 15,
            SkinTrackDetailsPanel = 16,
            SkinArtworkPanel = 17,
            SkinTrackAndArtistPanel = -1
        }

        public enum ElementState
        {
            ElementStateDefault = 0,
			ElementStateLowLight = 1,
            ElementStateHighlight = 2,
            ElementStateDisabled = 3,
            ElementStateModified = 4
        }

        public enum ElementComponent
        {
            ComponentBorder = 0,
            ComponentBackground = 1,
            ComponentForeground = 3
        }

        public enum PluginPanelDock
        {
            ApplicationWindow = 0,
            TrackAndArtistPanel = 1,
            TextBox = 3,
            ComboBox = 4,
            MainPanel = 5,
            TabControl = 6,
            Button = 7
        }

        public enum ReplayGainMode
        {
            Off = 0,
            Track = 1,
            Album = 2,
            Smart = 3
        }
        
        public enum PlayStatisticType
        {
            NoChange = 0,
            IncreasePlayCount = 1,
            IncreaseSkipCount = 2
        }

        public enum Command
        {
            NavigateTo = 1,
			BanPicture = 6
        }
        
        public enum DownloadTarget
        {
            Inbox = 0,
            MusicLibrary = 1,
            SpecificFolder = 3
        }

        [Flags()]
        public enum PictureLocations: byte
        {
            None = 0,
            EmbedInFile = 1,
            LinkToOrganisedCopy = 2,
            LinkToSource = 4,
            FolderThumb = 8
        }

        public enum WindowState
        {
            Off = -1,
            Normal = 0,
            Fullscreen = 1,
            Desktop = 2
        }

        public enum SubscriptionMetaDataType
        {
            Id = 0,
            Title = 1,
            Grouping = 2,
            Genre = 3,
            Description = 4,
            DounloadedCount = 5
        }

        public enum EpisodeMetaDataType
        {
            Id = 0,
            Title = 1,
            DateTime = 2,
            Description = 3,
            Duration = 4,
            IsDownloaded = 5,
            HasBeenPlayed = 6
        }

        public delegate void MB_ReleaseStringDelegate(string p1);
        public delegate void MB_TraceDelegate(string p1);
        public delegate IntPtr MB_WindowHandleDelegate();
        public delegate void MB_RefreshPanelsDelegate();
        public delegate void MB_SendNotificationDelegate(CallbackType type);
        public delegate System.Windows.Forms.ToolStripItem MB_AddMenuItemDelegate(string menuPath, string hotkeyDescription, EventHandler handler);
        public delegate bool MB_AddTreeNodeDelegate(string treePath, string name, System.Drawing.Bitmap icon, EventHandler openHandler, EventHandler closeHandler);
        public delegate void MB_RegisterCommandDelegate(string command, EventHandler handler);
        public delegate void MB_CreateBackgroundTaskDelegate(System.Threading.ThreadStart taskCallback, System.Windows.Forms.Form owner);
        public delegate void MB_CreateParameterisedBackgroundTaskDelegate(System.Threading.ParameterizedThreadStart taskCallback, object parameters, System.Windows.Forms.Form owner);
        public delegate void MB_SetBackgroundTaskMessageDelegate(string message);
        public delegate System.Drawing.Rectangle MB_GetPanelBoundsDelegate(PluginPanelDock dock);
        public delegate bool MB_SetPanelScrollableAreaDelegate(System.Windows.Forms.Control panel, System.Drawing.Size scrollArea, bool alwaysShowScrollBar);
        public delegate System.Windows.Forms.Control MB_AddPanelDelegate(System.Windows.Forms.Control panel, PluginPanelDock dock);
        public delegate void MB_RemovePanelDelegate(System.Windows.Forms.Control panel);
        public delegate string MB_GetLocalisationDelegate(string id, string defaultText);
        public delegate bool MB_ShowNowPlayingAssistantDelegate();
        public delegate bool MB_InvokeCommandDelegate(Command command, object parameter);
        public delegate bool MB_OpenFilterInTabDelegate(MetaDataType field1, ComparisonType comparison1, string value1, MetaDataType field2, ComparisonType comparison2, string value2);
        public delegate bool MB_SetWindowSizeDelegate(int width, int height);
        public delegate bool MB_DownloadFileDelegate(string url, DownloadTarget target, string targetFolder, bool cancelDownload);
        public delegate bool MB_GetVisualiserInformationDelegate(out string[] visualiserNames, out string defaultVisualiserName, out WindowState defaultState, out WindowState currentState);
        public delegate bool MB_ShowVisualiserDelegate(string visualiserName, WindowState state);
        public delegate bool MB_GetPluginViewInformationDelegate(string pluginFilename, out string[] viewNames, out string defaultViewName, out WindowState defaultState, out WindowState currentState);
        public delegate bool MB_ShowPluginViewDelegate(string pluginFilename, string viewName, WindowState state);
        public delegate bool MB_UninistallPluginDelegate(string pluginFilename, string password);
        public delegate string MB_EvaluateDelegate(string expression, string sourceFileUrl);
        public delegate string Setting_GetFieldNameDelegate(MetaDataType field);
        public delegate string Setting_GetPersistentStoragePathDelegate();
        public delegate string Setting_GetSkinDelegate();
        public delegate int Setting_GetSkinElementColourDelegate(SkinElement element, ElementState state, ElementComponent component);
        public delegate bool Setting_IsWindowBordersSkinnedDelegate();
        public delegate System.Drawing.Font Setting_GetDefaultFontDelegate();
        public delegate DataType Setting_GetDataTypeDelegate(MetaDataType field);
        public delegate string Setting_GetLastFmUserIdDelegate();
        public delegate string Setting_GetWebProxyDelegate();
        public delegate bool Setting_GetValueDelegate(SettingId settingId, out object value);
        public delegate string Setting_GetFileConvertCommandLineDelegate(FileCodec codec, EncodeQuality encodeQuality);
        public delegate string Library_GetFilePropertyDelegate(string sourceFileUrl, FilePropertyType type);
        public delegate string Library_GetFileTagDelegate(string sourceFileUrl, MetaDataType field);
        public delegate bool Library_GetFileTagsDelegate(string sourceFileUrl, MetaDataType[] fields, out string[] results);
        public delegate bool Library_SetFileTagDelegate(string sourceFileUrl, MetaDataType field, string value);
        public delegate string Library_GetDevicePersistentIdDelegate(string sourceFileUrl, DeviceIdType idType);
        public delegate bool Library_SetDevicePersistentIdDelegate(string sourceFileUrl, DeviceIdType idType, string value);
        public delegate bool Library_FindDevicePersistentIdDelegate(DeviceIdType idType, string[] ids, out string[] values);
        public delegate bool Library_CommitTagsToFileDelegate(string sourceFileUrl);
        public delegate string Library_AddFileToLibraryDelegate(string sourceFileUrl, LibraryCategory category);
        public delegate bool Library_GetSyncDeltaDelegate(string[] cachedFiles, DateTime updatedSince, LibraryCategory categories, out string[] newFiles, out string[] updatedFiles, out string[] deletedFiles);
        public delegate string Library_GetLyricsDelegate(string sourceFileUrl, LyricsType type);
        public delegate string Library_GetNoArtworkDelegate(int pictureType);
        public delegate string Library_GetArtworkDelegate(string sourceFileUrl, int index);
        public delegate bool Library_GetArtworkExDelegate(string sourceFileUrl, int index, bool retrievePictureData, out PictureLocations pictureLocations, out string pictureUrl, out byte[] imageData);
        public delegate bool Library_SetArtworkExDelegate(string sourceFileUrl, int index, byte[] imageData);
        public delegate string Library_GetArtistPictureDelegate(string artistName, int fadingPercent, int fadingColor);
        public delegate bool Library_GetArtistPictureUrlsDelegate(string artistName, bool localOnly, out string[] urls);
        public delegate string Library_GetArtistPictureThumbDelegate(string artistName);
        public delegate bool Library_QueryFilesDelegate(string query);
        public delegate string Library_QueryGetNextFileDelegate();
        public delegate string Library_QueryGetAllFilesDelegate();
        public delegate bool Library_QueryFilesExDelegate(string query, out string[] files);
        public delegate string Library_QuerySimilarArtistsDelegate(string artistName, double minimumArtistSimilarityRating);
        public delegate bool Library_QueryLookupTableDelegate(string keyTags, string valueTags, string query);
        public delegate string Library_QueryGetLookupTableValueDelegate(string key);
        public delegate int Player_GetPositionDelegate();
        public delegate bool Player_SetPositionDelegate(int position);
        public delegate PlayState Player_GetPlayStateDelegate();
        public delegate bool Player_GetButtonEnabledDelegate(PlayButtonType button);
        public delegate bool Player_ActionDelegate();
        public delegate int Player_QueueRandomTracksDelegate(int count);
        public delegate float Player_GetVolumeDelegate();
        public delegate bool Player_SetVolumeDelegate(float volume);
        public delegate bool Player_GetMuteDelegate();
        public delegate bool Player_SetMuteDelegate(bool mute);
        public delegate bool Player_GetShuffleDelegate();
        public delegate bool Player_SetShuffleDelegate(bool shuffle);
        public delegate RepeatMode Player_GetRepeatDelegate();
        public delegate bool Player_SetRepeatDelegate(RepeatMode repeat);
        public delegate bool Player_GetEqualiserEnabledDelegate();
        public delegate bool Player_SetEqualiserEnabledDelegate(bool enabled);
        public delegate bool Player_GetDspEnabledDelegate();
        public delegate bool Player_SetDspEnabledDelegate(bool enabled);
        public delegate bool Player_GetScrobbleEnabledDelegate();
        public delegate bool Player_SetScrobbleEnabledDelegate(bool enabled);
        public delegate bool Player_GetShowTimeRemainingDelegate();
        public delegate bool Player_GetShowRatingTrackDelegate();
        public delegate bool Player_GetShowRatingLoveDelegate();
        public delegate bool Player_ShowEqualiserDelegate();
        public delegate bool Player_GetAutoDjEnabledDelegate();
        public delegate bool Player_GetStopAfterCurrentEnabledDelegate();
        public delegate bool Player_GetCrossfadeDelegate();
        public delegate bool Player_SetCrossfadeDelegate(bool crossfade);
        public delegate ReplayGainMode Player_GetReplayGainModeDelegate();
        public delegate bool Player_SetReplayGainModeDelegate(ReplayGainMode mode);
        public delegate int Player_OpenStreamHandleDelegate(string url, bool useMusicBeeSettings, bool enableDsp, ReplayGainMode gainType);
        public delegate bool Player_UpdatePlayStatisticsDelegate(string url, PlayStatisticType countType, bool disableScrobble);
        public delegate bool Player_GetOutputDevicesDelegate(out string[] deviceNames, out string activeDeviceName);
        public delegate bool Player_SetOutputDeviceDelegate(string deviceName);
        public delegate string NowPlaying_GetFileUrlDelegate();
        public delegate int NowPlaying_GetDurationDelegate();
        public delegate string NowPlaying_GetFilePropertyDelegate(FilePropertyType type);
        public delegate string NowPlaying_GetFileTagDelegate(MetaDataType field);
        public delegate bool NowPlaying_GetFileTagsDelegate(MetaDataType[] fields, out string[] results);
        public delegate string NowPlaying_GetLyricsDelegate();
        public delegate string NowPlaying_GetArtworkDelegate();
        public delegate string NowPlaying_GetArtistPictureDelegate(int fadingPercent);
        public delegate bool NowPlaying_GetArtistPictureUrlsDelegate(bool localOnly, out string[] urls);
        public delegate string NowPlaying_GetArtistPictureThumbDelegate();
        public delegate bool NowPlaying_IsSoundtrackDelegate();
        public delegate int NowPlaying_GetSpectrumDataDelegate(float[] fftData);
        public delegate bool NowPlaying_GetSoundGraphDelegate(float[] graphData);
        public delegate bool NowPlaying_GetSoundGraphExDelegate(float[] graphData, float[] peakData);
        public delegate bool NowPlaying_GetPeakDelegate(float[] peak, bool rms);
        public delegate int NowPlayingList_GetCurrentIndexDelegate();
        public delegate int NowPlayingList_GetNextIndexDelegate(int offset);
        public delegate bool NowPlayingList_IsAnyPriorTracksDelegate();
        public delegate bool NowPlayingList_IsAnyFollowingTracksDelegate();
        public delegate string NowPlayingList_GetFileUrlDelegate(int index);
        public delegate string NowPlayingList_GetFilePropertyDelegate(int index, FilePropertyType type);
        public delegate string NowPlayingList_GetFileTagDelegate(int index, MetaDataType field);
        public delegate bool NowPlayingList_GetFileTagsDelegate(int index, MetaDataType[] fields, out string[] results);
        public delegate bool NowPlayingList_ActionDelegate();
        public delegate bool NowPlayingList_FileActionDelegate(string sourceFileUrl);
        public delegate bool NowPlayingList_FilesActionDelegate(string[] sourceFileUrl);
        public delegate bool NowPlayingList_RemoveAtDelegate(int index);
        public delegate bool NowPlayingList_MoveFilesDelegate(int[] fromIndices, int toIndex);
        public delegate string Playlist_GetNameDelegate(string playlistUrl);
        public delegate PlaylistFormat Playlist_GetTypeDelegate(string playlistUrl);
        public delegate bool Playlist_QueryPlaylistsDelegate();
        public delegate string Playlist_QueryGetNextPlaylistDelegate();
        public delegate bool Playlist_IsInListDelegate(string playlistUrl, string filename);
        public delegate bool Playlist_QueryFilesDelegate(string playlistUrl);
        public delegate bool Playlist_QueryFilesExDelegate(string playlistUrl, out string[] filenames);
        public delegate string Playlist_CreatePlaylistDelegate(string folderName, string playlistName, string[] filenames);
        public delegate bool Playlist_DeletePlaylistDelegate(string playlistUrl);
        public delegate bool Playlist_SetFilesDelegate(string playlistUrl, string[] filenames);
        public delegate bool Playlist_AddFilesDelegate(string playlistUrl, string[] filenames);
        public delegate bool Playlist_RemoveAtDelegate(string playlistUrl, int index);
        public delegate bool Playlist_MoveFilesDelegate(string playlistUrl, int[] fromIndices, int toIndex);
        public delegate bool Playlist_PlayNowDelegate(string playlistUrl);
        public delegate string Pending_GetFileUrlDelegate();
        public delegate string Pending_GetFilePropertyDelegate(FilePropertyType field);
        public delegate string Pending_GetFileTagDelegate(MetaDataType field);
        public delegate bool Podcasts_QuerySubscriptionsDelegate(string query, out string[] ids);
        public delegate bool Podcasts_GetSubscriptionDelegate(string id, out string[] subscription);
        public delegate bool Podcasts_GetSubscriptionArtworkDelegate(string id, int index, out byte[] imageData);
        public delegate bool Podcasts_GetSubscriptionEpisodesDelegate(string id, out string[] urls);
        public delegate bool Podcasts_GetSubscriptionEpisodeDelegate(string id, int index, out string[] episode);
        public delegate string Sync_FileStartDelegate(string filename);
        public delegate void Sync_FileEndDelegate(string filename, bool success, string errorMessage);
        //public delegate bool FileList_ClearDelegate(Control panel);
        //public delegate bool FileList_AddFilesDelegate(Control panel, string[] urls);

        [System.Security.SuppressUnmanagedCodeSecurity()]
        [DllImport("kernel32.dll")]
        private static extern void CopyMemory(ref MusicBeeApiInterface mbApiInterface, IntPtr src, int length);
    };
}