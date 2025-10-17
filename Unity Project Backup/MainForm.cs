using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Unity_Project_Backup {
    public class MainForm : Form {
        private TextBox txtSource;
        private Button btnBrowseSource;
        private MultiSelectTreeView tvFolders;
        private TextBox txtDestination;
        private Button btnBrowseDestination;
        private Button btnBackup;

        private string sourcePath;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private string destinationPath;

        public MainForm() {
            InitializeComponent();
        }

        private void InitializeComponent() {
            txtSource = new TextBox();
            btnBrowseSource = new Button();
            tvFolders = new MultiSelectTreeView {
                Left = 10,
                Top = 90,
                Width = 760,
                Height = 300,
                CheckBoxes = true,
                DrawMode = TreeViewDrawMode.OwnerDrawText
            };
            txtDestination = new TextBox();
            btnBrowseDestination = new Button();
            btnBackup = new Button();
            groupBox1 = new GroupBox();
            groupBox2 = new GroupBox();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // txtSource
            // 
            txtSource.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtSource.Location = new Point(6, 25);
            txtSource.Name = "txtSource";
            txtSource.Size = new Size(442, 26);
            txtSource.TabIndex = 1;
            // 
            // btnBrowseSource
            // 
            btnBrowseSource.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnBrowseSource.Location = new Point(454, 23);
            btnBrowseSource.Name = "btnBrowseSource";
            btnBrowseSource.Size = new Size(100, 28);
            btnBrowseSource.TabIndex = 2;
            btnBrowseSource.Text = "Choose...";
            btnBrowseSource.Click += BtnBrowseSource_Click;
            // 
            // tvFolders
            // 
            tvFolders.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            tvFolders.Location = new Point(18, 90);
            tvFolders.Name = "tvFolders";
            tvFolders.Size = new Size(352, 383);
            tvFolders.TabIndex = 4;
            tvFolders.BeforeExpand += TvFolders_BeforeExpand;
            // 
            // txtDestination
            // 
            txtDestination.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtDestination.Location = new Point(6, 25);
            txtDestination.Name = "txtDestination";
            txtDestination.Size = new Size(442, 26);
            txtDestination.TabIndex = 6;
            // 
            // btnBrowseDestination
            // 
            btnBrowseDestination.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnBrowseDestination.Location = new Point(454, 24);
            btnBrowseDestination.Name = "btnBrowseDestination";
            btnBrowseDestination.Size = new Size(100, 28);
            btnBrowseDestination.TabIndex = 7;
            btnBrowseDestination.Text = "Choose...";
            btnBrowseDestination.Click += BtnBrowseDestination_Click;
            // 
            // btnBackup
            // 
            btnBackup.Enabled = false;
            btnBackup.Location = new Point(448, 255);
            btnBackup.Name = "btnBackup";
            btnBackup.Size = new Size(118, 41);
            btnBackup.TabIndex = 8;
            btnBackup.Text = "Backup";
            btnBackup.Click += BtnBackup_Click;
            // 
            // groupBox1
            // 
            groupBox1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBox1.Controls.Add(txtSource);
            groupBox1.Controls.Add(btnBrowseSource);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(570, 72);
            groupBox1.TabIndex = 9;
            groupBox1.TabStop = false;
            groupBox1.Text = "Unity Project Source";
            // 
            // groupBox2
            // 
            groupBox2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBox2.Controls.Add(txtDestination);
            groupBox2.Controls.Add(btnBrowseDestination);
            groupBox2.Location = new Point(12, 479);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(570, 70);
            groupBox2.TabIndex = 10;
            groupBox2.TabStop = false;
            groupBox2.Text = "Backup Destination";
            // 
            // MainForm
            // 
            ClientSize = new Size(594, 561);
            Controls.Add(groupBox2);
            Controls.Add(btnBackup);
            Controls.Add(groupBox1);
            Controls.Add(tvFolders);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Unity Project Backup Tool";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
        }

        private void BtnBrowseSource_Click(object sender, EventArgs e) {
            using(var dialog = new FolderBrowserDialog()) {
                dialog.Description = "Select Unity Project Source Folder";
                if(dialog.ShowDialog() == DialogResult.OK) {
                    sourcePath = dialog.SelectedPath;
                    txtSource.Text = ShortenPath(sourcePath, txtSource.Width, txtSource.Font);
                    LoadRootNode(tvFolders, sourcePath);
                    UpdateBackupButtonState();
                }
            }
        }

        private void BtnBrowseDestination_Click(object sender, EventArgs e) {
            using(var dialog = new FolderBrowserDialog()) {
                dialog.Description = "Select Backup Destination Folder";
                if(dialog.ShowDialog() == DialogResult.OK) {
                    destinationPath = dialog.SelectedPath;
                    txtDestination.Text = ShortenPath(destinationPath, txtDestination.Width, txtDestination.Font);
                    UpdateBackupButtonState();
                }
            }
        }

        private void BtnBackup_Click(object sender, EventArgs e) {
            if(string.IsNullOrEmpty(sourcePath) || string.IsNullOrEmpty(destinationPath))
                return;

            var checkedNodes = tvFolders.Nodes
                .Cast<TreeNode>()
                .SelectMany(GetCheckedNodes)
                .ToList();

            foreach(var node in checkedNodes) {
                string fullPath = Path.Combine(sourcePath, node.FullPath);
                string relative = node.FullPath;
                string dest = Path.Combine(destinationPath, relative);

                CopyFolder(fullPath, dest);
            }

            MessageBox.Show("Backup complete!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void CopyFolder(string source, string destination) {
            Directory.CreateDirectory(destination);

            foreach(var file in Directory.GetFiles(source)) {
                if(Path.GetExtension(file).Equals(".meta", StringComparison.OrdinalIgnoreCase))
                    continue;

                string destFile = Path.Combine(destination, Path.GetFileName(file));
                File.Copy(file, destFile, true);
            }

            foreach(var dir in Directory.GetDirectories(source)) {
                string destDir = Path.Combine(destination, Path.GetFileName(dir));
                CopyFolder(dir, destDir);
            }
        }

        // ---- Lazy Loading Logic ----
        private void LoadRootNode(TreeView treeView, string path) {
            treeView.Nodes.Clear();
            var root = new DirectoryInfo(path);
            var rootNode = new TreeNode(root.Name) { Tag = root.FullName };
            treeView.Nodes.Add(rootNode);
            AddDummyNode(rootNode);
        }

        private void TvFolders_BeforeExpand(object sender, TreeViewCancelEventArgs e) {
            // If the node has the dummy, load actual subfolders
            if(e.Node.Nodes.Count == 1 && e.Node.Nodes[0].Tag == null) {
                e.Node.Nodes.Clear();
                LoadSubdirsLazy(e.Node);
            }
        }

        private void LoadSubdirsLazy(TreeNode parentNode) {
            try {
                var dirInfo = new DirectoryInfo((string)parentNode.Tag);
                foreach(var subdir in dirInfo.GetDirectories()) {
                    var node = new TreeNode(subdir.Name) { Tag = subdir.FullName };
                    AddDummyNode(node);
                    parentNode.Nodes.Add(node);
                }
            }
            catch {
                // Ignore directories we can't access
            }
        }

        private void AddDummyNode(TreeNode node) {
            // Add a fake child to show the expand arrow
            node.Nodes.Add(new TreeNode("Loading..."));
        }

        // ---- Utility Methods ----
        private string ShortenPath(string path, int maxWidth, System.Drawing.Font font) {
            using(var g = this.CreateGraphics()) {
                if(g.MeasureString(path, font).Width <= maxWidth)
                    return path;

                string[] parts = path.Split(Path.DirectorySeparatorChar);
                for(int i = 1; i < parts.Length - 1; i++) {
                    string shortened = string.Join(Path.DirectorySeparatorChar.ToString(),
                        parts.Take(i)) + Path.DirectorySeparatorChar + "..." +
                        Path.DirectorySeparatorChar + string.Join(Path.DirectorySeparatorChar.ToString(),
                        parts.Skip(i + 1));

                    if(g.MeasureString(shortened, font).Width <= maxWidth)
                        return shortened;
                }
            }
            return path;
        }

        private void UpdateBackupButtonState() {
            btnBackup.Enabled = !string.IsNullOrEmpty(sourcePath) && !string.IsNullOrEmpty(destinationPath);
        }

        private static IEnumerable<TreeNode> GetCheckedNodes(TreeNode node) {
            if(node.Checked)
                yield return node;

            foreach(TreeNode child in node.Nodes)
                foreach(var n in GetCheckedNodes(child))
                    yield return n;
        }


    }
}

