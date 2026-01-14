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
			txtSearch = new TextBox();
			btnSearch = new Button();
			lblSearch = new Label();
			SuspendLayout();
			// 
			// treeViewDbc
			// 
			treeViewDbc.Location = new Point(12, 100);
			treeViewDbc.Name = "treeViewDbc";
			treeViewDbc.Size = new Size(874, 397);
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
			listViewDbcSignals.Size = new Size(420, 392);
			listViewDbcSignals.TabIndex = 2;
			listViewDbcSignals.UseCompatibleStateImageBehavior = false;
			// 
			// txtSearch
			// 
			txtSearch.Location = new Point(473, 71);
			txtSearch.Name = "txtSearch";
			txtSearch.Size = new Size(332, 23);
			txtSearch.TabIndex = 3;
			// 
			// btnSearch
			// 
			btnSearch.Location = new Point(811, 71);
			btnSearch.Name = "btnSearch";
			btnSearch.Size = new Size(75, 23);
			btnSearch.TabIndex = 4;
			btnSearch.Text = "Search";
			btnSearch.UseVisualStyleBackColor = true;
			// 
			// lblSearch
			// 
			lblSearch.AutoSize = true;
			lblSearch.Location = new Point(473, 53);
			lblSearch.Name = "lblSearch";
			lblSearch.Size = new Size(188, 15);
			lblSearch.TabIndex = 5;
			lblSearch.Text = "Search (message/signal/attribute):";
			// 
			// FrmDbcExplorer
			// 
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(897, 907);
			Controls.Add(lblSearch);
			Controls.Add(btnSearch);
			Controls.Add(txtSearch);
			Controls.Add(listViewDbcSignals);
			Controls.Add(btnOpenDbcFile);
			Controls.Add(treeViewDbc);
			MaximizeBox = false;
			MinimizeBox = false;
			Name = "FrmDbcExplorer";
			Text = "DBC Explorer";
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private TreeView treeViewDbc;
		private Button btnOpenDbcFile;
		private ListView listViewDbcSignals;
		private TextBox txtSearch;
		private Button btnSearch;
		private Label lblSearch;
	}
}