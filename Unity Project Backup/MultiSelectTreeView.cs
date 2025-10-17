using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.IO;
using System.Windows.Forms;

namespace Unity_Project_Backup {
    public class MultiSelectTreeView : TreeView {
        public List<TreeNode> SelectedNodes { get; private set; } = new List<TreeNode>();
        private TreeNode lastSelectedNode;

        public MultiSelectTreeView() {
            this.HideSelection = false;
            this.FullRowSelect = true;

            this.AfterCheck += TreeView_AfterCheck;
        }

        protected override void OnBeforeSelect(TreeViewCancelEventArgs e) {
            e.Cancel = true;
            base.OnBeforeSelect(e);
        }

        protected override void OnMouseDown(MouseEventArgs e) {
            TreeNode node = this.GetNodeAt(e.X, e.Y);
            if(node == null)
                return;

            if(ModifierKeys == Keys.Control) {
                if(SelectedNodes.Contains(node))
                    SelectedNodes.Remove(node);
                else
                    SelectedNodes.Add(node);
            }
            else if(ModifierKeys == Keys.Shift && lastSelectedNode != null && node.Parent == lastSelectedNode.Parent) {
                var parent = node.Parent ?? this.Nodes[0];
                var nodes = parent.Nodes.Cast<TreeNode>().ToList();
                int start = nodes.IndexOf(lastSelectedNode);
                int end = nodes.IndexOf(node);
                if(start > end)
                    (start, end) = (end, start);

                SelectedNodes.Clear();
                for(int i = start; i <= end; i++)
                    SelectedNodes.Add(nodes[i]);
            }
            else {
                SelectedNodes.Clear();
                SelectedNodes.Add(node);
            }

            lastSelectedNode = node;
            this.Invalidate();
            base.OnMouseDown(e);
        }

        private void TreeView_AfterCheck(object sender, TreeViewEventArgs e) {
            if(e.Action == TreeViewAction.Unknown)
                return;

            if(e.Node != null) {
                ApplyCheckToChildren(e.Node, e.Node.Checked);
                UpdateParentCheckState(e.Node.Parent);
            }

            this.Invalidate();
        }

        private void ApplyCheckToChildren(TreeNode node, bool isChecked) {
            foreach(TreeNode child in node.Nodes) {
                child.Checked = isChecked;
                ApplyCheckToChildren(child, isChecked);
            }
        }

        private void UpdateParentCheckState(TreeNode parent) {
            if(parent == null)
                return;

            bool allChecked = parent.Nodes.Cast<TreeNode>().All(n => n.Checked);
            bool noneChecked = parent.Nodes.Cast<TreeNode>().All(n => !n.Checked);

            this.AfterCheck -= TreeView_AfterCheck;
            parent.Checked = allChecked;
            this.AfterCheck += TreeView_AfterCheck;

            UpdateParentCheckState(parent.Parent);
        }

        protected override void OnDrawNode(DrawTreeNodeEventArgs e) {
            bool isSelected = SelectedNodes.Contains(e.Node);
            bool isChecked = e.Node.Checked;

            // Priority: multi-selection highlight > checked highlight
            if(isChecked) {
                e.Graphics.FillRectangle(SystemBrushes.Highlight, e.Bounds); // light highlight for checked nodes
                TextRenderer.DrawText(e.Graphics, e.Node.Text, this.Font, e.Bounds, SystemColors.HighlightText);
            } else if(isSelected) {
                e.Graphics.FillRectangle(SystemBrushes.Info, e.Bounds);
                TextRenderer.DrawText(e.Graphics, e.Node.Text, this.Font, e.Bounds, SystemColors.MenuText);
            }
            else {
                e.DrawDefault = true;
            }

            base.OnDrawNode(e);
        }


        /// <summary>
        /// Load the root folder and **all subfolders recursively**.
        /// </summary>
        public void LoadFullFolderTree(string rootPath) {
            this.Nodes.Clear();

            TreeNode rootNode = new TreeNode(Path.GetFileName(rootPath)) {
                Tag = null
            };
            this.Nodes.Add(rootNode);

            AddSubfoldersRecursive(rootNode, rootPath);

            rootNode.Expand();
        }

        private void AddSubfoldersRecursive(TreeNode parentNode, string parentPath) {
            try {
                foreach(string dir in Directory.GetDirectories(parentPath)) {
                    TreeNode childNode = new TreeNode(Path.GetFileName(dir)) {
                        Tag = null
                    };
                    parentNode.Nodes.Add(childNode);

                    // recursively add subfolders
                    AddSubfoldersRecursive(childNode, dir);
                }
            }
            catch {
                // optional: handle access denied
            }
        }
    }
}
