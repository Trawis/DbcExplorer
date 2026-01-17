using Core.Parsing;
using Core.Searching;

namespace App.Forms
{
	public partial class FrmDbcExplorer : Form
	{
		private readonly IDbcParser _parser;
		private readonly IDbcSearchService _searchService;

		private readonly List<DbcDocument> _docs = [];
		private readonly Dictionary<(string file, uint msgId, string sig), TreeNode> _signalNodeMap = [];
		private readonly Dictionary<(string file, uint msgId), TreeNode> _messageNodeMap = [];
		private readonly Dictionary<string, TreeNode> _fileNodeMap = [];

		public FrmDbcExplorer(
			IDbcParser parser,
			IDbcSearchService searchService)
		{
			InitializeComponent();

			_parser = parser;
			_searchService = searchService;

			lstViewSignals.View = View.List;
			lstBoxSearchResults.DisplayMember = nameof(DbcSearchResult.Display);
		}

		private async void BtnOpenDbcFile_Click(object sender, EventArgs e)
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

			btnOpenDbcFile.Enabled = false;
			Cursor = Cursors.WaitCursor;

			try
			{
				await LoadFilesAsync(dialog.FileNames, root);
			}
			finally
			{
				Cursor = Cursors.Default;
				btnOpenDbcFile.Enabled = true;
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
			if (lstBoxSearchResults.SelectedItem is not DbcSearchResult r)
				return;

			TreeNode node = r.Kind switch
			{
				DbcResultKindEnum.Signal or DbcResultKindEnum.SignalAttribute
					=> (r.MessageId.HasValue && r.SignalName != null
						&& _signalNodeMap.TryGetValue((r.FileName, r.MessageId.Value, r.SignalName), out var sn) ? sn : null),

				DbcResultKindEnum.Message
					=> (r.MessageId.HasValue
						&& _messageNodeMap.TryGetValue((r.FileName, r.MessageId.Value), out var mn) ? mn : null),

				DbcResultKindEnum.File
					=> (_fileNodeMap.TryGetValue(r.FileName, out var fn) ? fn : null),

				_ => null
			};

			if (node == null)
				return;

			treeViewDbc.SelectedNode = node;
			node.EnsureVisible();
			node.Expand();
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

			var results = _searchService.Search(_docs, q);
			foreach (var r in results)
			{
				lstBoxSearchResults.Items.Add(r);
			}
		}

		#region Helpers

		private void LoadFile(string path, TreeNode root)
		{
			var doc = _parser.Parse(path);

			_docs.Add(doc);

			var fileNode = root.Nodes.Add(doc.FileName);
			_fileNodeMap[doc.FileName] = fileNode;

			var messagesNode = fileNode.Nodes.Add("Messages");

			foreach (var msg in doc.Messages.Values)
			{
				var msgNode = messagesNode.Nodes.Add($"{msg.Id} {msg.Name}");
				msgNode.Tag = msg;
				_messageNodeMap[(doc.FileName, msg.Id)] = msgNode;

				foreach (var sig in msg.Signals.Values)
				{
					var sigNode = msgNode.Nodes.Add(sig.Name);
					sigNode.Tag = sig;
					_signalNodeMap[(doc.FileName, msg.Id, sig.Name)] = sigNode;
				}
			}

			fileNode.Expand();
		}

		private async Task LoadFilesAsync(string[] files, TreeNode root)
		{
			await Task.Run(() =>
			{
				Parallel.ForEach(files, file =>
				{
					var doc = _parser.Parse(file);
					Invoke(new Action(() => AddDocumentToTree(doc, root)));
				});
			});
		}

		private void AddDocumentToTree(DbcDocument doc, TreeNode root)
		{
			_docs.Add(doc);

			var fileNode = root.Nodes.Add(doc.FileName);
			_fileNodeMap[doc.FileName] = fileNode;

			var messagesNode = fileNode.Nodes.Add("Messages");

			foreach (var msg in doc.Messages.Values)
			{
				var msgNode = messagesNode.Nodes.Add($"{msg.Id} {msg.Name}");
				_messageNodeMap[(doc.FileName, msg.Id)] = msgNode;

				foreach (var sig in msg.Signals.Values)
				{
					var sigNode = msgNode.Nodes.Add(sig.Name);
					sigNode.Tag = sig;
					_signalNodeMap[(doc.FileName, msg.Id, sig.Name)] = sigNode;
				}
			}
		}

		#endregion
	}
}
