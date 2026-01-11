using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Core.Models;
using Core.Parsing;

namespace App.Forms
{
	public partial class FrmDbcExplorer : Form
	{
		public FrmDbcExplorer()
		{
			InitializeComponent();

			listViewDbcSignals.View = View.List;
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
				LoadFile(file, root);

			root.Expand();
		}

		private void TreeView_AfterSelect(object sender, TreeViewEventArgs e)
		{
			listViewDbcSignals.Items.Clear();

			if (e.Node.Tag is DbcSignal signal)
			{
				foreach (var kv in signal.Attributes)
					listViewDbcSignals.Items.Add($"{kv.Key} = {kv.Value}");
			}
		}

		private void LoadFile(string path, TreeNode root)
		{
			var parser = new DbcParser();
			var doc = parser.Parse(path);

			var fileNode = root.Nodes.Add(doc.FileName);
			var messagesNode = fileNode.Nodes.Add("Messages");

			foreach (var msg in doc.Messages.Values)
			{
				var msgNode = messagesNode.Nodes.Add($"{msg.Id} {msg.Name}");
				msgNode.Tag = msg; // optional

				foreach (var sig in msg.Signals.Values)
				{
					var sigNode = msgNode.Nodes.Add(sig.Name);
					sigNode.Tag = sig;
				}
			}

			fileNode.Expand();
		}
	}
}
