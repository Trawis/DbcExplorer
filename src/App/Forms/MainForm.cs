using App.ViewModels;
using Core.Models;
using Core.Parsing;

namespace App.Forms
{
	public partial class FrmDbcExplorer : Form
	{
		public FrmDbcExplorer()
		{
			InitializeComponent();

			lstViewSignals.View = View.List;
		}

		private void BtnOpenDbcFile_Click(object sender, EventArgs e)
		{
			var dialog = new OpenFileDialog
			{
				Filter = "DBC Files (*.dbc)|*.dbc|All Files (*.*)|*.*",
				Multiselect = true
			};

			if (dialog.ShowDialog() != DialogResult.OK)
				return;

			treeViewDbc.Nodes.Clear();
			var root = treeViewDbc.Nodes.Add("DBC Files");

			foreach (var file in dialog.FileNames)
			{
				LoadFile(file, root);
			}

			root.Expand();
		}

		private void TreeViewDbc_AfterSelect(object sender, TreeViewEventArgs e)
		{
			lstViewSignals.Items.Clear();

			if (e.Node.Tag is DbcSignal signal)
			{
				foreach (var kv in signal.Attributes)
				{
					lstViewSignals.Items.Add($"{kv.Key} = {kv.Value}");
				}
			}
		}

		private void ListBoxSearchResults_MouseDoubleClick(object sender, MouseEventArgs e)
		{
			if (lstBoxSearchResults.SelectedItem is not SearchResult r)
				return;

			treeViewDbc.SelectedNode = r.Node;
			r.Node.EnsureVisible();
			r.Node.Expand();
			treeViewDbc.Focus();
		}

		private void TxtSearch_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Enter)
			{
				e.SuppressKeyPress = true;
				BtnSearch_Click(sender, EventArgs.Empty);
			}
		}

		private void BtnSearch_Click(object sender, EventArgs e)
		{
			var q = txtSearch.Text?.Trim();
			lstBoxSearchResults.Items.Clear();

			if (string.IsNullOrWhiteSpace(q))
				return;

			var results = new List<SearchResult>();

			foreach (TreeNode root in treeViewDbc.Nodes)
			{
				CollectMatches(root, q, results);
			}

			foreach (var r in results.Take(500))
			{
				lstBoxSearchResults.Items.Add(r);
			}
		}

		#region Helpers

		private void LoadFile(string path, TreeNode root)
		{
			var parser = new DbcParser();
			var doc = parser.Parse(path);

			var fileNode = root.Nodes.Add(doc.FileName);
			var messagesNode = fileNode.Nodes.Add("Messages");

			foreach (var msg in doc.Messages.Values)
			{
				var msgNode = messagesNode.Nodes.Add($"{msg.Id} {msg.Name}");
				msgNode.Tag = msg;

				foreach (var sig in msg.Signals.Values)
				{
					var sigNode = msgNode.Nodes.Add(sig.Name);
					sigNode.Tag = sig;
				}
			}

			fileNode.Expand();
		}

		private void CollectMatches(TreeNode node, string q, List<SearchResult> results)
		{
			if (node.Text.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0)
			{
				results.Add(new SearchResult
				{
					Display = BuildNodePath(node),
					Node = node
				});
			}

			if (node.Tag is DbcSignal sig)
			{
				foreach (var kv in sig.Attributes)
				{
					if (kv.Key.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0 ||
						kv.Value.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0)
					{
						results.Add(new SearchResult
						{
							Display = $"{BuildNodePath(node)} → {kv.Key} = {kv.Value}",
							Node = node
						});
						break;
					}
				}
			}

			foreach (TreeNode child in node.Nodes)
			{
				CollectMatches(child, q, results);
			}
		}

		private string BuildNodePath(TreeNode node)
		{
			var parts = new Stack<string>();
			var cur = node;

			while (cur != null)
			{
				parts.Push(cur.Text);
				cur = cur.Parent;
			}

			return string.Join(" → ", parts);
		}

		#endregion
	}
}
