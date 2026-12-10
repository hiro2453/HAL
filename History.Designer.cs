namespace haiandro
{
    partial class History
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
            components = new System.ComponentModel.Container();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            pictureBox1 = new PictureBox();
            Single_Grid = new DataGridView();
            ID = new DataGridViewTextBoxColumn();
            point = new DataGridViewTextBoxColumn();
            mode = new DataGridViewTextBoxColumn();
            battle_set = new DataGridViewTextBoxColumn();
            date = new DataGridViewTextBoxColumn();
            pictureBox2 = new PictureBox();
            pictureBox3 = new PictureBox();
            Details_Grid = new DataGridView();
            label1 = new Label();
            NoMemory_label = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            History_Delete = new Button();
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            tabPage2 = new TabPage();
            Duo_Grid = new DataGridView();
            dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            player1 = new DataGridViewTextBoxColumn();
            player2 = new DataGridViewTextBoxColumn();
            Winer = new DataGridViewTextBoxColumn();
            battle_time = new DataGridViewTextBoxColumn();
            battle_date = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Single_Grid).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Details_Grid).BeginInit();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)Duo_Grid).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.play_history;
            pictureBox1.Location = new Point(12, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(237, 51);
            pictureBox1.SizeMode = PictureBoxSizeMode.AutoSize;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // Single_Grid
            // 
            Single_Grid.AllowUserToAddRows = false;
            Single_Grid.AllowUserToDeleteRows = false;
            Single_Grid.AllowUserToOrderColumns = true;
            Single_Grid.AllowUserToResizeColumns = false;
            Single_Grid.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(192, 192, 255);
            Single_Grid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            Single_Grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            Single_Grid.ClipboardCopyMode = DataGridViewClipboardCopyMode.Disable;
            Single_Grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Single_Grid.Columns.AddRange(new DataGridViewColumn[] { ID, point, mode, battle_set, date });
            Single_Grid.Dock = DockStyle.Fill;
            Single_Grid.Location = new Point(3, 3);
            Single_Grid.Margin = new Padding(0);
            Single_Grid.MultiSelect = false;
            Single_Grid.Name = "Single_Grid";
            Single_Grid.ReadOnly = true;
            Single_Grid.RowHeadersVisible = false;
            Single_Grid.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            Single_Grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            Single_Grid.Size = new Size(562, 389);
            Single_Grid.TabIndex = 2;
            Single_Grid.TabStop = false;
            Single_Grid.CellClick += Cell_Click;
            // 
            // ID
            // 
            ID.DataPropertyName = "ID";
            dataGridViewCellStyle2.Format = "N0";
            dataGridViewCellStyle2.NullValue = "-1";
            ID.DefaultCellStyle = dataGridViewCellStyle2;
            ID.HeaderText = "ID";
            ID.MinimumWidth = 50;
            ID.Name = "ID";
            ID.ReadOnly = true;
            ID.Resizable = DataGridViewTriState.True;
            ID.ToolTipText = "固有番号です。新しいデータほど値が大きくなります";
            // 
            // point
            // 
            point.DataPropertyName = "point";
            dataGridViewCellStyle3.Format = "N0";
            dataGridViewCellStyle3.NullValue = "-1";
            point.DefaultCellStyle = dataGridViewCellStyle3;
            point.HeaderText = "ポイント";
            point.MinimumWidth = 50;
            point.Name = "point";
            point.ReadOnly = true;
            point.ToolTipText = "予想が正解した回数です。";
            // 
            // mode
            // 
            mode.DataPropertyName = "mode";
            mode.HeaderText = "モード";
            mode.MinimumWidth = 50;
            mode.Name = "mode";
            mode.ReadOnly = true;
            mode.ToolTipText = "その時選択したモードの情報です";
            // 
            // battle_set
            // 
            battle_set.DataPropertyName = "battle_set";
            dataGridViewCellStyle4.Format = "N0";
            dataGridViewCellStyle4.NullValue = "-1";
            battle_set.DefaultCellStyle = dataGridViewCellStyle4;
            battle_set.HeaderText = "試合回数";
            battle_set.MinimumWidth = 50;
            battle_set.Name = "battle_set";
            battle_set.ReadOnly = true;
            battle_set.ToolTipText = "試合を行った回数です";
            // 
            // date
            // 
            date.DataPropertyName = "date";
            date.HeaderText = "日付";
            date.Name = "date";
            date.ReadOnly = true;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.battle_history;
            pictureBox2.Location = new Point(450, 64);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(131, 29);
            pictureBox2.SizeMode = PictureBoxSizeMode.AutoSize;
            pictureBox2.TabIndex = 3;
            pictureBox2.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pictureBox3.Image = Properties.Resources.battle_more;
            pictureBox3.Location = new Point(924, 64);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(131, 28);
            pictureBox3.SizeMode = PictureBoxSizeMode.AutoSize;
            pictureBox3.TabIndex = 4;
            pictureBox3.TabStop = false;
            // 
            // Details_Grid
            // 
            Details_Grid.AllowUserToAddRows = false;
            Details_Grid.AllowUserToDeleteRows = false;
            Details_Grid.AllowUserToOrderColumns = true;
            Details_Grid.AllowUserToResizeColumns = false;
            Details_Grid.AllowUserToResizeRows = false;
            Details_Grid.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Details_Grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            Details_Grid.Location = new Point(593, 95);
            Details_Grid.Margin = new Padding(0);
            Details_Grid.MultiSelect = false;
            Details_Grid.Name = "Details_Grid";
            Details_Grid.ReadOnly = true;
            Details_Grid.RowHeadersVisible = false;
            Details_Grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            Details_Grid.Size = new Size(462, 390);
            Details_Grid.TabIndex = 5;
            Details_Grid.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(255, 15);
            label1.Name = "label1";
            label1.Size = new Size(418, 45);
            label1.TabIndex = 6;
            label1.Text = "試合の記録を確認することが出来ます。\r\n「試合記録」でその試合をクリックすると右の「詳細」で細かな情報が見ることが出来ます。\r\n列名にカーソルを当てるとその列の説明が表示されます。";
            // 
            // NoMemory_label
            // 
            NoMemory_label.AutoSize = true;
            NoMemory_label.BackColor = Color.Black;
            NoMemory_label.Font = new Font("HG明朝E", 7F, FontStyle.Regular, GraphicsUnit.Millimeter, 128);
            NoMemory_label.ForeColor = Color.White;
            NoMemory_label.Location = new Point(185, 290);
            NoMemory_label.Name = "NoMemory_label";
            NoMemory_label.Size = new Size(236, 27);
            NoMemory_label.TabIndex = 7;
            NoMemory_label.Text = "記録がありません";
            NoMemory_label.TextAlign = ContentAlignment.MiddleCenter;
            NoMemory_label.Visible = false;
            // 
            // timer1
            // 
            timer1.Interval = 800;
            timer1.Tick += tenmetu;
            // 
            // History_Delete
            // 
            History_Delete.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            History_Delete.Font = new Font("Meiryo UI", 5F, FontStyle.Regular, GraphicsUnit.Millimeter, 128);
            History_Delete.Location = new Point(924, 12);
            History_Delete.Name = "History_Delete";
            History_Delete.Size = new Size(126, 35);
            History_Delete.TabIndex = 8;
            History_Delete.Text = "履歴全削除";
            History_Delete.UseVisualStyleBackColor = true;
            History_Delete.Click += Delete_action;
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Font = new Font("Meiryo UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 128);
            tabControl1.Location = new Point(12, 69);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(576, 423);
            tabControl1.TabIndex = 9;
            tabControl1.TabStop = false;
            tabControl1.Selected += Rows_Check;
            // 
            // tabPage1
            // 
            tabPage1.BackColor = SystemColors.Control;
            tabPage1.Controls.Add(Single_Grid);
            tabPage1.Location = new Point(4, 24);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(568, 395);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "シングルプレイ";
            // 
            // tabPage2
            // 
            tabPage2.BackColor = SystemColors.Control;
            tabPage2.Controls.Add(Duo_Grid);
            tabPage2.Location = new Point(4, 24);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(568, 395);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "二人プレイ";
            // 
            // Duo_Grid
            // 
            Duo_Grid.AllowUserToAddRows = false;
            Duo_Grid.AllowUserToDeleteRows = false;
            Duo_Grid.AllowUserToOrderColumns = true;
            Duo_Grid.AllowUserToResizeColumns = false;
            Duo_Grid.AllowUserToResizeRows = false;
            dataGridViewCellStyle5.BackColor = Color.FromArgb(192, 192, 255);
            Duo_Grid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle5;
            Duo_Grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            Duo_Grid.ClipboardCopyMode = DataGridViewClipboardCopyMode.Disable;
            Duo_Grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Duo_Grid.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn1, player1, player2, Winer, battle_time, battle_date });
            Duo_Grid.Dock = DockStyle.Fill;
            Duo_Grid.Location = new Point(3, 3);
            Duo_Grid.Margin = new Padding(0);
            Duo_Grid.MultiSelect = false;
            Duo_Grid.Name = "Duo_Grid";
            Duo_Grid.ReadOnly = true;
            Duo_Grid.RowHeadersVisible = false;
            Duo_Grid.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            Duo_Grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            Duo_Grid.Size = new Size(562, 389);
            Duo_Grid.TabIndex = 3;
            Duo_Grid.TabStop = false;
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewTextBoxColumn1.DataPropertyName = "ID";
            dataGridViewCellStyle6.Format = "N0";
            dataGridViewCellStyle6.NullValue = "-1";
            dataGridViewTextBoxColumn1.DefaultCellStyle = dataGridViewCellStyle6;
            dataGridViewTextBoxColumn1.HeaderText = "ID";
            dataGridViewTextBoxColumn1.MinimumWidth = 50;
            dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            dataGridViewTextBoxColumn1.ReadOnly = true;
            dataGridViewTextBoxColumn1.Resizable = DataGridViewTriState.True;
            dataGridViewTextBoxColumn1.ToolTipText = "固有番号です。";
            // 
            // player1
            // 
            player1.DataPropertyName = "player1";
            player1.HeaderText = "プレイヤー１";
            player1.Name = "player1";
            player1.ReadOnly = true;
            player1.ToolTipText = "一人目のプレイヤー名です";
            // 
            // player2
            // 
            player2.DataPropertyName = "player2";
            player2.HeaderText = "プレイヤー2";
            player2.Name = "player2";
            player2.ReadOnly = true;
            player2.ToolTipText = "二人目のプレイヤー名です";
            // 
            // Winer
            // 
            Winer.DataPropertyName = "winer";
            Winer.HeaderText = "勝者";
            Winer.Name = "Winer";
            Winer.ReadOnly = true;
            Winer.ToolTipText = "優勝したプレイヤー名です";
            // 
            // battle_time
            // 
            battle_time.DataPropertyName = "battletime";
            dataGridViewCellStyle7.NullValue = "99:59";
            battle_time.DefaultCellStyle = dataGridViewCellStyle7;
            battle_time.HeaderText = "総試合時間";
            battle_time.Name = "battle_time";
            battle_time.ReadOnly = true;
            battle_time.ToolTipText = "試合が終わるまでにかかった時間です。「分：秒」方式です。";
            // 
            // battle_date
            // 
            battle_date.DataPropertyName = "playdate";
            dataGridViewCellStyle8.NullValue = null;
            battle_date.DefaultCellStyle = dataGridViewCellStyle8;
            battle_date.HeaderText = "日付";
            battle_date.Name = "battle_date";
            battle_date.ReadOnly = true;
            battle_date.ToolTipText = "試合を行った日付です";
            // 
            // History
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoSize = true;
            BackColor = SystemColors.Control;
            ClientSize = new Size(1062, 504);
            Controls.Add(pictureBox2);
            Controls.Add(History_Delete);
            Controls.Add(NoMemory_label);
            Controls.Add(label1);
            Controls.Add(Details_Grid);
            Controls.Add(pictureBox3);
            Controls.Add(pictureBox1);
            Controls.Add(tabControl1);
            Font = new Font("Meiryo UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 128);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "History";
            SizeGripStyle = SizeGripStyle.Hide;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "プレイ履歴";
            TopMost = true;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)Single_Grid).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)Details_Grid).EndInit();
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)Duo_Grid).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
		private DataGridView Single_Grid;
		private PictureBox pictureBox2;
		private PictureBox pictureBox3;
		private DataGridView Details_Grid;
        private DataGridViewTextBoxColumn ID;
        private DataGridViewTextBoxColumn point;
        private DataGridViewTextBoxColumn mode;
        private DataGridViewTextBoxColumn battle_set;
        private DataGridViewTextBoxColumn date;
        private Label label1;
        private Label NoMemory_label;
        private System.Windows.Forms.Timer timer1;
        private Button History_Delete;
		private TabControl tabControl1;
		private TabPage tabPage1;
		private TabPage tabPage2;
		private DataGridView Duo_Grid;
		private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
		private DataGridViewTextBoxColumn player1;
		private DataGridViewTextBoxColumn player2;
		private DataGridViewTextBoxColumn Winer;
		private DataGridViewTextBoxColumn battle_time;
		private DataGridViewTextBoxColumn battle_date;
	}
}