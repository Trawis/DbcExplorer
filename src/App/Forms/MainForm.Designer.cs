namespace App.Forms
{
	partial class FrmDbcExplorer
	{
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			treeViewDbc = new TreeView();
			btnOpenDbcFile = new Button();
			listViewDbcSignals = new ListView();
			SuspendLayout();
			// 
			// treeViewDbc
			// 
			treeViewDbc.Location = new Point(12, 100);
			treeViewDbc.Name = "treeViewDbc";
			treeViewDbc.Size = new Size(1519, 397);
			treeViewDbc.TabIndex = 0;
			treeViewDbc.AfterSelect += TreeView_AfterSelect;
			// 
			// btnOpenDbcFile
			// 
			btnOpenDbcFile.Location = new Point(12, 71);
			btnOpenDbcFile.Name = "btnOpenDbcFile";
			btnOpenDbcFile.Size = new Size(75, 23);
			btnOpenDbcFile.TabIndex = 1;
			btnOpenDbcFile.Text = "Open";
			btnOpenDbcFile.UseVisualStyleBackColor = true;
			btnOpenDbcFile.Click += BtnOpenDbcFile_Click;
			// 
			// listViewDbcSignals
			// 
			listViewDbcSignals.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
			listViewDbcSignals.Location = new Point(12, 503);
			listViewDbcSignals.Name = "listViewDbcSignals";
			listViewDbcSignals.Size = new Size(331, 392);
			listViewDbcSignals.TabIndex = 2;
			listViewDbcSignals.UseCompatibleStateImageBehavior = false;
			// 
			// FrmDbcExplorer
			// 
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(1543, 907);
			Controls.Add(listViewDbcSignals);
			Controls.Add(btnOpenDbcFile);
			Controls.Add(treeViewDbc);
			Name = "FrmDbcExplorer";
			Text = "DBC Explorer";
			ResumeLayout(false);
		}

		#endregion

		private TreeView treeViewDbc;
		private Button btnOpenDbcFile;
		private ListView listViewDbcSignals;
	}
}