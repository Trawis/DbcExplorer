using System.Diagnostics;
using App.Helpers;
using Core.Parsing;
using Core.Searching;

namespace App.Forms
{
	public partial class FrmDbcExplorer : Form
	{
		private readonly IDbcParser _parser;
		private readonly IDbcSearchService _searchService;

		private readonly List<DbcDocument> _docs = new();
		private readonly Dictionary<(string file, uint msgId, string sig), TreeNode> _signalNodeMap = new();
		private readonly Dictionary<(string file, uint msgId), TreeNode> _messageNodeMap = new();
		private readonly Dictionary<string, TreeNode> _buNodeMap = new();
		private readonly Dictionary<string, TreeNode> _fileNodeMap = new();

		public FrmDbcExplorer(IDbcParser parser, IDbcSearchService searchService)
		{
			InitializeComponent();

			_parser = parser;
			_searchService = searchService;

			lstViewSignals.View = View.List;
			lstBoxSearchResults.DisplayMember = nameof(DbcSearchResult.Display);
		}

		#region Events

		private async void BtnOpenDbcFile_Click(object sender, EventArgs e)
		{
			using var dialog = new OpenFileDialog
			{
				Filter = "DBC Files (*.dbc)|*.dbc|All Files (*.*)|*.*",
				Multiselect = true
			};

			if (dialog.ShowDialog() != DialogResult.OK)
				return;

			ResetUiAndState();

			var root = treeViewDbc.Nodes.Add("DBC Files");

			SetLoadingState(isLoading: true);
			try
			{
				await LoadFilesAsync(dialog.FileNames, root);
				root.Expand();
			}
			finally
			{
				SetLoadingState(isLoading: false);
			}
		}

		private void TreeViewDbc_AfterSelect(object sender, TreeViewEventArgs e)
		{
			lstViewSignals.Items.Clear();

			if (e.Node.Tag is DbcSignal signal)
			{
				foreach (var kv in signal.Attributes.OrderBy(x => x.Key, StringComparer.OrdinalIgnoreCase))
				{
					lstViewSignals.Items.Add($"{kv.Key} = {kv.Value}");
				}

				return;
			}

			if (e.Node.Tag is List<string> nodes)
			{
				foreach (var n in nodes.OrderBy(x => x, StringComparer.OrdinalIgnoreCase))
				{
					lstViewSignals.Items.Add(n);
				}
			}
		}

		private void BtnSearch_Click(object sender, EventArgs e)
		{
			RunSearch();
		}

		private void TxtSearch_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode != Keys.Enter)
				return;

			e.SuppressKeyPress = true;
			RunSearch();
		}

		private void ListBoxSearchResults_MouseDoubleClick(object sender, MouseEventArgs e)
		{
			if (lstBoxSearchResults.SelectedItem is not DbcSearchResult r)
				return;

			var node = ResolveNode(r);
			if (node is null)
				return;

			treeViewDbc.SelectedNode = node;
			node.EnsureVisible();
			ExpandParents(node);
			treeViewDbc.Focus();
		}

		#endregion

		#region Helpers

		private void ResetUiAndState()
		{
			treeViewDbc.Nodes.Clear();
			lstBoxSearchResults.Items.Clear();
			lstViewSignals.Items.Clear();

			_docs.Clear();
			_signalNodeMap.Clear();
			_messageNodeMap.Clear();
			_buNodeMap.Clear();
			_fileNodeMap.Clear();
		}

		private void SetLoadingState(bool isLoading)
		{
			btnOpenDbcFile.Enabled = !isLoading;
			btnSearch.Enabled = !isLoading;
			txtSearch.Enabled = !isLoading;

			Cursor = isLoading ? Cursors.WaitCursor : Cursors.Default;
		}

		private async Task LoadFilesAsync(string[] files, TreeNode root)
		{
#if DEBUG
			var metrics = new DbcParseMetrics { FilesSelected = files.Length };
			var swParse = Stopwatch.StartNew();
#endif

			List<DbcDocument> docs = await Task.Run(() =>
			{
				var list = new List<DbcDocument>(files.Length);

				foreach (var f in files)
				{
					try
					{
						var doc = _parser.Parse(f);
						list.Add(doc);

#if DEBUG
						metrics.FilesParsedOk++;
						metrics.Accumulate(doc);
#endif
					}
					catch
					{
#if DEBUG
						metrics.FilesFailed++;
#endif
					}
				}

				return list;
			});

#if DEBUG
			swParse.Stop();
			metrics.ParseTime = swParse.Elapsed;

			var swUi = Stopwatch.StartNew();
#endif

			treeViewDbc.BeginUpdate();
			try
			{
				foreach (var doc in docs)
				{
					AddDocumentToTree(doc, root);
				}
			}
			finally
			{
				treeViewDbc.EndUpdate();
			}

#if DEBUG
			swUi.Stop();
			metrics.UiBuildTime = swUi.Elapsed;

			Debug.WriteLine(metrics.ToString());
#endif

			_docs.Clear();
			_docs.AddRange(docs);
		}

		private void AddDocumentToTree(DbcDocument doc, TreeNode root)
		{
			var fileNode = root.Nodes.Add(doc.FileName);
			_fileNodeMap[doc.FileName] = fileNode;

			TreeNode buNode;
			if (doc.Nodes != null && doc.Nodes.Count > 0)
			{
				buNode = fileNode.Nodes.Add($"BU_ (Nodes: {doc.Nodes.Count})");
				buNode.Tag = doc.Nodes;

				foreach (var n in doc.Nodes.OrderBy(x => x, StringComparer.OrdinalIgnoreCase))
				{
					buNode.Nodes.Add(n);
				}
			}
			else
			{
				buNode = fileNode.Nodes.Add("BU_ (Nodes: 0)");
			}

			_buNodeMap[doc.FileName] = buNode;

			foreach (var msg in doc.Messages.Values.OrderBy(m => m.Id))
			{
				var msgNode = fileNode.Nodes.Add($"{msg.Id} {msg.Name}");
				_messageNodeMap[(doc.FileName, msg.Id)] = msgNode;

				foreach (var sig in msg.Signals.Values.OrderBy(s => s.Name, StringComparer.OrdinalIgnoreCase))
				{
					var sigNode = msgNode.Nodes.Add(sig.Name);
					sigNode.Tag = sig;

					_signalNodeMap[(doc.FileName, msg.Id, sig.Name)] = sigNode;
				}
			}
		}

		private void RunSearch()
		{
			var q = txtSearch.Text?.Trim();
			lstBoxSearchResults.Items.Clear();

			if (string.IsNullOrWhiteSpace(q))
				return;

			var results = _searchService.Search(_docs, q);
			foreach (var r in results)
			{
				lstBoxSearchResults.Items.Add(r);
			}
		}

		private static void ExpandParents(TreeNode node)
		{
			for (var p = node.Parent; p != null; p = p.Parent)
			{
				p.Expand();
			}
		}

		private TreeNode ResolveNode(DbcSearchResult r)
		{
			return r.Kind switch
			{
				DbcResultKindEnum.Signal or DbcResultKindEnum.SignalAttribute
					when r.MessageId.HasValue && !string.IsNullOrWhiteSpace(r.SignalName)
						&& _signalNodeMap.TryGetValue((r.FileName, r.MessageId.Value, r.SignalName!), out var sn)
							=> sn,

				DbcResultKindEnum.Message
					when r.MessageId.HasValue
						&& _messageNodeMap.TryGetValue((r.FileName, r.MessageId.Value), out var mn)
							=> mn,

				DbcResultKindEnum.NetworkNode
					when _buNodeMap.TryGetValue(r.FileName, out var bu)
						=> bu,

				DbcResultKindEnum.File
					when _fileNodeMap.TryGetValue(r.FileName, out var fn)
						=> fn,

				_ => null
			};
		}

		#endregion
	}
}