using Microsoft.Web.WebView2.WinForms;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace Castiel
{
    public class EditorForm : Form
    {
        public static string? GameDir;

        private const string CurrentSdkVersion = "3.0.0";

        private WebView2 preview = null!;
        private TabControl tabs = null!;
        private TreeView projectTree = null!;
        private ToolStripStatusLabel statusLabel = null!;

        public EditorForm(string dir)
        {
            GameDir = dir;

            Text =
                $"Castiel Editor — {Path.GetFileName(dir)}";

            Width = 1400;
            Height = 800;

            StartPosition =
                FormStartPosition.CenterScreen;

            BackColor =
                Color.FromArgb(30, 30, 30);

            KeyPreview = true;

            KeyDown += EditorForm_KeyDown;

            BuildMenu();
            BuildToolbar();
            BuildStatusBar();
            BuildMainLayout();

            LoadProjectTree();

            CheckSdk();
        }

        private void EditorForm_KeyDown(
            object? sender,
            KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.S)
            {
                SaveAll();
                e.SuppressKeyPress = true;
            }

            if (e.KeyCode == Keys.F5)
            {
                ReloadPreview();
                e.SuppressKeyPress = true;
            }

            if (e.KeyCode == Keys.F1)
            {
                ShowDocumentation();
                e.SuppressKeyPress = true;
            }
        }

        private void BuildMenu()
        {
            var menu = new MenuStrip
            {
                BackColor =
                    Color.FromArgb(45, 45, 48),

                ForeColor = Color.White
            };

            var fileMenu =
                new ToolStripMenuItem("File");

            fileMenu.DropDownItems.Add(
                "Save All",
                null,
                (_, _) => SaveAll()
            );

            fileMenu.DropDownItems.Add(
                "Open Folder",
                null,
                (_, _) => OpenFolder()
            );

            fileMenu.DropDownItems.Add(
                "Import Asset",
                null,
                (_, _) => ImportAsset()
            );

            fileMenu.DropDownItems.Add(
                new ToolStripSeparator()
            );

            fileMenu.DropDownItems.Add(
                "Close",
                null,
                (_, _) => Close()
            );

            var runMenu =
                new ToolStripMenuItem("Run");

            runMenu.DropDownItems.Add(
                "Refresh Preview",
                null,
                (_, _) => ReloadPreview()
            );

            runMenu.DropDownItems.Add(
                "Restart Preview",
                null,
                (_, _) => ReloadPreview()
            );

            var helpMenu =
                new ToolStripMenuItem("Help");

            helpMenu.DropDownItems.Add(
                "Castiel Documentation",
                null,
                (_, _) => ShowDocumentation()
            );

            helpMenu.DropDownItems.Add(
                "About Castiel",
                null,
                (_, _) => ShowAbout()
            );

            menu.Items.Add(fileMenu);
            menu.Items.Add(runMenu);
            menu.Items.Add(helpMenu);

            MainMenuStrip = menu;

            Controls.Add(menu);
        }

        private void BuildToolbar()
        {
            var toolbar = new ToolStrip
            {
                BackColor =
                    Color.FromArgb(45, 45, 48),

                ForeColor = Color.White,

                GripStyle =
                    ToolStripGripStyle.Hidden,

                Dock = DockStyle.Top
            };

            var save =
                new ToolStripButton("Save");

            save.Click +=
                (_, _) => SaveAll();

            var refresh =
                new ToolStripButton("Run");

            refresh.Click +=
                (_, _) => ReloadPreview();

            var import =
                new ToolStripButton(
                    "Import Asset"
                );

            import.Click +=
                (_, _) => ImportAsset();

            var help =
                new ToolStripButton(
                    "Help"
                );

            help.Click +=
                (_, _) => ShowDocumentation();

            toolbar.Items.Add(save);
            toolbar.Items.Add(refresh);
            toolbar.Items.Add(import);

            toolbar.Items.Add(
                new ToolStripSeparator()
            );

            toolbar.Items.Add(help);

            Controls.Add(toolbar);
        }

        private void BuildStatusBar()
        {
            var status =
                new StatusStrip
                {
                    BackColor =
                        Color.FromArgb(
                            45,
                            45,
                            48
                        )
                };

            statusLabel =
                new ToolStripStatusLabel(
                    "Ready"
                )
                {
                    ForeColor = Color.White
                };

            status.Items.Add(statusLabel);

            Controls.Add(status);
        }

        private void BuildMainLayout()
        {
            var mainSplit =
                new SplitContainer
                {
                    Dock = DockStyle.Fill,

                    SplitterDistance = 250,

                    BackColor =
                        Color.FromArgb(
                            30,
                            30,
                            30
                        )
                };

            Controls.Add(mainSplit);

            mainSplit.BringToFront();

            projectTree =
                new TreeView
                {
                    Dock = DockStyle.Fill,

                    BackColor =
                        Color.FromArgb(
                            37,
                            37,
                            38
                        ),

                    ForeColor = Color.White,

                    BorderStyle =
                        BorderStyle.None
                };

            projectTree.NodeMouseDoubleClick +=
                (_, e) =>
                {
                    if (
                        e.Node.Tag is string path &&
                        File.Exists(path)
                    )
                    {
                        OpenFileTab(path);
                    }
                };

            mainSplit.Panel1.Controls.Add(
                projectTree
            );

            var editorSplit =
                new SplitContainer
                {
                    Dock = DockStyle.Fill,

                    SplitterDistance = 650,

                    BackColor =
                        Color.FromArgb(
                            30,
                            30,
                            30
                        )
                };

            mainSplit.Panel2.Controls.Add(
                editorSplit
            );

            tabs =
                new TabControl
                {
                    Dock = DockStyle.Fill,

                    BackColor =
                        Color.FromArgb(
                            30,
                            30,
                            30
                        ),

                    ForeColor = Color.White
                };

            editorSplit.Panel1.Controls.Add(
                tabs
            );

            preview =
                new WebView2
                {
                    Dock = DockStyle.Fill
                };

            editorSplit.Panel2.Controls.Add(
                preview
            );

            preview.CoreWebView2InitializationCompleted +=
                (_, _) =>
                {
                    ReloadPreview();
                };

            _ = preview.EnsureCoreWebView2Async();
        }

        private void LoadProjectTree()
        {
            if (
                GameDir == null ||
                !Directory.Exists(GameDir)
            )
            {
                return;
            }

            projectTree.Nodes.Clear();

            var root =
                new TreeNode(
                    Path.GetFileName(GameDir)
                )
                {
                    Tag = GameDir
                };

            LoadFilesRecursive(
                GameDir,
                root
            );

            projectTree.Nodes.Add(root);

            root.Expand();
        }

        private void LoadFilesRecursive(
            string path,
            TreeNode node)
        {
            try
            {
                foreach (
                    var dir in
                    Directory.GetDirectories(path)
                )
                {
                    var dirNode =
                        new TreeNode(
                            Path.GetFileName(dir)
                        )
                        {
                            Tag = dir
                        };

                    LoadFilesRecursive(
                        dir,
                        dirNode
                    );

                    node.Nodes.Add(dirNode);
                }

                foreach (
                    var file in
                    Directory.GetFiles(path)
                )
                {
                    node.Nodes.Add(
                        new TreeNode(
                            Path.GetFileName(file)
                        )
                        {
                            Tag = file
                        }
                    );
                }
            }
            catch
            {
            }
        }

        private void OpenFileTab(string path)
        {
            foreach (
                TabPage currentTab
                in tabs.TabPages
            )
            {
                if (
                    currentTab.Tag is string existing &&
                    string.Equals(
                        existing,
                        path,
                        StringComparison.OrdinalIgnoreCase
                    )
                )
                {
                    tabs.SelectedTab = currentTab;
                    return;
                }
            }

            TextBox box =
                new TextBox
                {
                    Multiline = true,
                    Dock = DockStyle.Fill,

                    ScrollBars =
                        ScrollBars.Both,

                    Font =
                        new Font(
                            "Consolas",
                            10
                        ),

                    AcceptsTab = true,
                    WordWrap = false,

                    BackColor =
                        Color.FromArgb(
                            37,
                            37,
                            38
                        ),

                    ForeColor = Color.White,

                    BorderStyle =
                        BorderStyle.None,

                    Text =
                        File.ReadAllText(path)
                };

            box.TextChanged +=
                (_, _) =>
                {
                    statusLabel.Text =
                        $"Editing {Path.GetFileName(path)}";
                };

            var tab =
                new TabPage(
                    Path.GetFileName(path)
                )
                {
                    Tag = path
                };

            tab.Controls.Add(box);

            tabs.TabPages.Add(tab);

            tabs.SelectedTab = tab;
        }

        private void SaveAll()
        {
            int count = 0;

            foreach (
                TabPage tab
                in tabs.TabPages
            )
            {
                if (
                    tab.Controls.Count == 0 ||
                    tab.Controls[0] is not TextBox box ||
                    tab.Tag is not string path
                )
                {
                    continue;
                }

                try
                {
                    File.WriteAllText(
                        path,
                        box.Text
                    );

                    count++;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        this,
                        $"Could not save {path}\n\n{ex.Message}",
                        "Castiel",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }

            statusLabel.Text =
                $"Saved {count} file(s)";
        }

        private void ReloadPreview()
        {
            if (
                preview.CoreWebView2 == null ||
                GameDir == null
            )
            {
                return;
            }

            string page =
                Path.Combine(
                    GameDir,
                    "run.html"
                );

            if (!File.Exists(page))
            {
                File.WriteAllText(
                    page,
                    Templates.RunHtml
                );
            }

            preview.CoreWebView2.Navigate(
                new Uri(page).AbsoluteUri
            );

            statusLabel.Text =
                "Preview refreshed";
        }

        private void OpenFolder()
        {
            if (GameDir == null)
            {
                return;
            }

            System.Diagnostics.Process.Start(
                new System.Diagnostics.ProcessStartInfo
                {
                    FileName = "explorer.exe",
                    Arguments =
                        $"\"{GameDir}\"",
                    UseShellExecute = true
                }
            );
        }

        private void ImportAsset()
        {
            if (GameDir == null)
            {
                return;
            }

            using var dialog =
                new OpenFileDialog
                {
                    Multiselect = true,
                    Title = "Import Asset(s)"
                };

            if (
                dialog.ShowDialog(this) !=
                DialogResult.OK
            )
            {
                return;
            }

            string assetsDir =
                Path.Combine(
                    GameDir,
                    "Assets"
                );

            Directory.CreateDirectory(
                assetsDir
            );

            foreach (
                string file in
                dialog.FileNames
            )
            {
                string destination =
                    Path.Combine(
                        assetsDir,
                        Path.GetFileName(file)
                    );

                File.Copy(
                    file,
                    destination,
                    true
                );
            }

            LoadProjectTree();

            statusLabel.Text =
                $"Imported {dialog.FileNames.Length} asset(s)";
        }

        private void CheckSdk()
        {
            if (GameDir == null)
            {
                return;
            }

            string sdkPath =
                Path.Combine(
                    GameDir,
                    "sdk.js"
                );

            if (!File.Exists(sdkPath))
            {
                DialogResult result =
                    MessageBox.Show(
                        this,
                        "This project does not contain an sdk.js file.\n\n" +
                        $"Castiel SDK {CurrentSdkVersion} can be installed automatically.\n\n" +
                        "Install the current SDK?",
                        "Castiel SDK",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Information
                    );

                if (result == DialogResult.Yes)
                {
                    InstallCurrentSdk(
                        sdkPath,
                        false
                    );
                }

                return;
            }

            string sdk;

            try
            {
                sdk =
                    File.ReadAllText(
                        sdkPath
                    );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    "Castiel could not read sdk.js.\n\n" +
                    ex.Message,
                    "Castiel SDK",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return;
            }

            string? detectedVersion =
                DetectSdkVersion(sdk);

            bool modified =
                !IsOfficialSdk(sdk);

            if (
                detectedVersion == null
            )
            {
                AskToUpdateSdk(
                    sdkPath,
                    "This project appears to contain a custom or unknown Castiel SDK.",
                    null
                );

                return;
            }

            if (
                !string.Equals(
                    detectedVersion,
                    CurrentSdkVersion,
                    StringComparison.OrdinalIgnoreCase
                )
            )
            {
                string reason =
                    $"This project is using Castiel SDK {detectedVersion}.\n\n" +
                    $"The current Castiel SDK version is {CurrentSdkVersion}.";

                if (modified)
                {
                    reason +=
                        "\n\nThe SDK also appears to have been modified.";
                }

                reason +=
                    "\n\nWould you like to update it?";

                AskToUpdateSdk(
                    sdkPath,
                    reason,
                    detectedVersion
                );

                return;
            }

            if (modified)
            {
                AskToUpdateSdk(
                    sdkPath,
                    "This project is using Castiel SDK " +
                    CurrentSdkVersion +
                    ", but sdk.js appears to have been modified.\n\n" +
                    "Would you like to replace the modified SDK with the official Castiel SDK " +
                    CurrentSdkVersion +
                    "?",
                    detectedVersion
                );

                return;
            }

            statusLabel.Text =
                $"Castiel SDK {CurrentSdkVersion}";
        }

        private void AskToUpdateSdk(
            string sdkPath,
            string message,
            string? oldVersion)
        {
            DialogResult result =
                MessageBox.Show(
                    this,
                    message,
                    "Castiel SDK Update",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

            if (
                result != DialogResult.Yes
            )
            {
                statusLabel.Text =
                    oldVersion == null
                        ? "Custom SDK detected"
                        : $"Castiel SDK {oldVersion} detected";

                return;
            }

            InstallCurrentSdk(
                sdkPath,
                true
            );
        }

        private void InstallCurrentSdk(
            string sdkPath,
            bool createBackup)
        {
            try
            {
                if (
                    createBackup &&
                    File.Exists(sdkPath)
                )
                {
                    string backupPath =
                        sdkPath + ".backup";

                    File.Copy(
                        sdkPath,
                        backupPath,
                        true
                    );
                }

                File.WriteAllText(
                    sdkPath,
                    Templates.SdkJs,
                    Encoding.UTF8
                );

                statusLabel.Text =
                    $"Castiel SDK {CurrentSdkVersion} installed";

                LoadProjectTree();

                MessageBox.Show(
                    this,
                    $"Castiel SDK {CurrentSdkVersion} has been installed.\n\n" +
                    (
                        createBackup
                            ? "Your previous sdk.js was backed up as sdk.js.backup."
                            : "A new sdk.js was created."
                    ),
                    "Castiel SDK",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    "Castiel could not update sdk.js.\n\n" +
                    ex.Message,
                    "Castiel SDK",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private static string? DetectSdkVersion(
            string sdk)
        {
            Match match =
                Regex.Match(
                    sdk,
                    @"version\s*:\s*['""]([^'""]+)['""]",
                    RegexOptions.IgnoreCase
                );

            if (!match.Success)
            {
                return null;
            }

            return match.Groups[1].Value;
        }

        private static bool IsOfficialSdk(
            string sdk)
        {
            string actualHash =
                HashSdk(sdk);

            string officialHash =
                HashSdk(Templates.SdkJs);

            return string.Equals(
                actualHash,
                officialHash,
                StringComparison.OrdinalIgnoreCase
            );
        }

        private static string HashSdk(
            string sdk)
        {
            byte[] bytes =
                Encoding.UTF8.GetBytes(sdk);

            byte[] hash =
                SHA256.HashData(bytes);

            return Convert.ToHexString(
                hash
            );
        }

        private async void ShowDocumentation()
        {
            var form = new Form
            {
                Text = "Castiel Documentation",
                Width = 1100,
                Height = 800,
                StartPosition =
                    FormStartPosition.CenterParent,
                BackColor =
                    Color.FromArgb(30, 30, 30)
            };

            var browser =
                new WebView2
                {
                    Dock = DockStyle.Fill
                };

            form.Controls.Add(browser);

            form.FormClosed +=
                (_, _) =>
                {
                    browser.Dispose();
                };

            form.Show(this);

            try
            {
                await browser.EnsureCoreWebView2Async();

                browser.NavigateToString(
                    Documentation.Html
                );
            }
            catch (Exception ex)
            {
                browser.Dispose();

                MessageBox.Show(
                    this,
                    "Castiel Documentation could not be opened.\n\n" +
                    ex.Message,
                    "Castiel Documentation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                form.Close();
            }
        }

        private void ShowAbout()
        {
            MessageBox.Show(
                this,
                "Castiel SDK 3.0\n\n" +
                "The simple game scripting SDK " +
                "for SDSG modders.\n\n" +
                "Write the game. " +
                "Castiel handles the boring shit.",
                "About Castiel",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
    }
}