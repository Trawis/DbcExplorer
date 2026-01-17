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
			lstViewSignals = new ListView();
			txtSearch = new TextBox();
			btnSearch = new Button();
			lblSearch = new Label();
			lblSearchResults = new Label();
			lblSignalAttributes = new Label();
			lstBoxSearchResults = new ListBox();
			SuspendLayout();
			// 
			// treeViewDbc
			// 
			treeViewDbc.Location = new Point(12, 41);
			treeViewDbc.Name = "treeViewDbc";
			treeViewDbc.Size = new Size(874, 420);
			treeViewDbc.TabIndex = 0;
			treeViewDbc.AfterSelect += TreeViewDbc_AfterSelect;
			// 
			// btnOpenDbcFile
			// 
			btnOpenDbcFile.Location = new Point(12, 12);
			btnOpenDbcFile.Name = "btnOpenDbcFile";
			btnOpenDbcFile.Size = new Size(75, 23);
			btnOpenDbcFile.TabIndex = 1;
			btnOpenDbcFile.Text = "Open";
			btnOpenDbcFile.UseVisualStyleBackColor = true;
			btnOpenDbcFile.Click += BtnOpenDbcFile_Click;
			// 
			// lstViewSignals
			// 
			lstViewSignals.Location = new Point(465, 486);
			lstViewSignals.Name = "lstViewSignals";
			lstViewSignals.Size = new Size(420, 98);
			lstViewSignals.TabIndex = 2;
			lstViewSignals.UseCompatibleStateImageBehavior = false;
			// 
			// txtSearch
			// 
			txtSearch.Location = new Point(12, 486);
			txtSearch.Name = "txtSearch";
			txtSearch.Size = new Size(332, 23);
			txtSearch.TabIndex = 3;
			txtSearch.KeyDown += TxtSearch_KeyDown;
			// 
			// btnSearch
			// 
			btnSearch.Location = new Point(350, 486);
			btnSearch.Name = "btnSearch";
			btnSearch.Size = new Size(75, 23);
			btnSearch.TabIndex = 4;
			btnSearch.Text = "Search";
			btnSearch.UseVisualStyleBackColor = true;
			btnSearch.Click += BtnSearch_Click;
			// 
			// lblSearch
			// 
			lblSearch.AutoSize = true;
			lblSearch.Location = new Point(12, 468);
			lblSearch.Name = "lblSearch";
			lblSearch.Size = new Size(188, 15);
			lblSearch.TabIndex = 5;
			lblSearch.Text = "Search (message/signal/attribute):";
			// 
			// lblSearchResults
			// 
			lblSearchResults.AutoSize = true;
			lblSearchResults.Location = new Point(12, 577);
			lblSearchResults.Name = "lblSearchResults";
			lblSearchResults.Size = new Size(85, 15);
			lblSearchResults.TabIndex = 7;
			lblSearchResults.Text = "Search Results:";
			// 
			// lblSignalAttributes
			// 
			lblSignalAttributes.AutoSize = true;
			lblSignalAttributes.Location = new Point(465, 468);
			lblSignalAttributes.Name = "lblSignalAttributes";
			lblSignalAttributes.Size = new Size(97, 15);
			lblSignalAttributes.TabIndex = 8;
			lblSignalAttributes.Text = "Signal Attributes:";
			// 
			// lstBoxSearchResults
			// 
			lstBoxSearchResults.FormattingEnabled = true;
			lstBoxSearchResults.ItemHeight = 15;
			lstBoxSearchResults.Location = new Point(12, 595);
			lstBoxSearchResults.Name = "lstBoxSearchResults";
			lstBoxSearchResults.Size = new Size(873, 304);
			lstBoxSearchResults.TabIndex = 9;
			lstBoxSearchResults.MouseDoubleClick += ListBoxSearchResults_MouseDoubleClick;
			// 
			// FrmDbcExplorer
			// 
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(897, 907);
			Controls.Add(lstBoxSearchResults);
			Controls.Add(lblSignalAttributes);
			Controls.Add(lblSearchResults);
			Controls.Add(lblSearch);
			Controls.Add(btnSearch);
			Controls.Add(txtSearch);
			Controls.Add(lstViewSignals);
			Controls.Add(btnOpenDbcFile);
			Controls.Add(treeViewDbc);
			FormBorderStyle = FormBorderStyle.FixedDialog;
			MaximizeBox = false;
			MinimizeBox = false;
			Name = "FrmDbcExplorer";
			StartPosition = FormStartPosition.CenterScreen;
			Text = "DBC Explorer";
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private TreeView treeViewDbc;
		private Button btnOpenDbcFile;
		private ListView lstViewSignals;
		private TextBox txtSearch;
		private Button btnSearch;
		private Label lblSearch;
		private Label lblSearchResults;
		private Label lblSignalAttributes;
		private ListBox lstBoxSearchResults;
	}
}