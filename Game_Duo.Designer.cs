namespace haiandro
{
    partial class Game_Duo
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Game_Duo));
            Timer_table = new TableLayoutPanel();
            tableLayoutPanel1 = new TableLayoutPanel();
            label3 = new Label();
            label4 = new Label();
            progressBar1 = new ProgressBar();
            tableLayoutPanel3 = new TableLayoutPanel();
            Right_Card = new PictureBox();
            Left_Card = new PictureBox();
            card_num2 = new Label();
            card_num1 = new Label();
            tableLayoutPanel2 = new TableLayoutPanel();
            label1 = new Label();
            label5 = new Label();
            flowLayoutPanel1 = new FlowLayoutPanel();
            pictureBox3 = new PictureBox();
            flowLayoutPanel2 = new FlowLayoutPanel();
            pictureBox1 = new PictureBox();
            Player1_Name = new Label();
            Player2_Name = new Label();
            Timer_table.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            tableLayoutPanel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)Right_Card).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Left_Card).BeginInit();
            tableLayoutPanel2.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            flowLayoutPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // Timer_table
            // 
            Timer_table.Anchor = AnchorStyles.None;
            Timer_table.AutoSize = true;
            Timer_table.ColumnCount = 1;
            tableLayoutPanel3.SetColumnSpan(Timer_table, 2);
            Timer_table.ColumnStyles.Add(new ColumnStyle());
            Timer_table.Controls.Add(tableLayoutPanel1, 0, 0);
            Timer_table.Controls.Add(progressBar1, 0, 1);
            Timer_table.Location = new Point(134, 3);
            Timer_table.Name = "Timer_table";
            Timer_table.RowCount = 2;
            Timer_table.RowStyles.Add(new RowStyle());
            Timer_table.RowStyles.Add(new RowStyle());
            Timer_table.Size = new Size(366, 62);
            Timer_table.TabIndex = 16;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50.5555573F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 49.4444427F));
            tableLayoutPanel1.Controls.Add(label3, 1, 0);
            tableLayoutPanel1.Controls.Add(label4, 0, 0);
            tableLayoutPanel1.Dock = DockStyle.Bottom;
            tableLayoutPanel1.Location = new Point(3, 3);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle());
            tableLayoutPanel1.Size = new Size(360, 37);
            tableLayoutPanel1.TabIndex = 13;
            // 
            // label3
            // 
            label3.Dock = DockStyle.Bottom;
            label3.FlatStyle = FlatStyle.System;
            label3.Font = new Font("游ゴシック", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ImageAlign = ContentAlignment.MiddleLeft;
            label3.Location = new Point(185, 11);
            label3.Name = "label3";
            label3.Size = new Size(172, 26);
            label3.TabIndex = 13;
            label3.Text = "秒";
            label3.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label4
            // 
            label4.Dock = DockStyle.Right;
            label4.FlatStyle = FlatStyle.System;
            label4.Font = new Font("游ゴシック", 24F, FontStyle.Bold, GraphicsUnit.Point, 0, true);
            label4.ImageAlign = ContentAlignment.MiddleRight;
            label4.Location = new Point(121, 0);
            label4.Margin = new Padding(3, 0, 0, 0);
            label4.Name = "label4";
            label4.RightToLeft = RightToLeft.No;
            label4.Size = new Size(61, 37);
            label4.TabIndex = 12;
            label4.Text = "5.0";
            label4.TextAlign = ContentAlignment.BottomRight;
            // 
            // progressBar1
            // 
            progressBar1.Location = new Point(3, 46);
            progressBar1.Maximum = 50;
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(360, 13);
            progressBar1.TabIndex = 11;
            progressBar1.Value = 4;
            // 
            // tableLayoutPanel3
            // 
            tableLayoutPanel3.AutoSize = true;
            tableLayoutPanel3.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tableLayoutPanel3.ColumnCount = 4;
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel3.Controls.Add(Player2_Name, 3, 0);
            tableLayoutPanel3.Controls.Add(flowLayoutPanel2, 0, 2);
            tableLayoutPanel3.Controls.Add(tableLayoutPanel2, 1, 1);
            tableLayoutPanel3.Controls.Add(Timer_table, 1, 0);
            tableLayoutPanel3.Controls.Add(label1, 3, 3);
            tableLayoutPanel3.Controls.Add(label5, 0, 3);
            tableLayoutPanel3.Controls.Add(flowLayoutPanel1, 0, 2);
            tableLayoutPanel3.Controls.Add(Player1_Name, 0, 0);
            tableLayoutPanel3.Dock = DockStyle.Top;
            tableLayoutPanel3.Location = new Point(0, 0);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            tableLayoutPanel3.RowCount = 4;
            tableLayoutPanel3.RowStyles.Add(new RowStyle());
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Absolute, 39F));
            tableLayoutPanel3.Size = new Size(634, 342);
            tableLayoutPanel3.TabIndex = 18;
            // 
            // Right_Card
            // 
            Right_Card.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            Right_Card.Image = (Image)resources.GetObject("Right_Card.Image");
            Right_Card.Location = new Point(195, 45);
            Right_Card.Margin = new Padding(15, 3, 15, 3);
            Right_Card.Name = "Right_Card";
            Right_Card.Size = new Size(150, 220);
            Right_Card.SizeMode = PictureBoxSizeMode.StretchImage;
            Right_Card.TabIndex = 3;
            Right_Card.TabStop = false;
            // 
            // Left_Card
            // 
            Left_Card.Image = (Image)resources.GetObject("Left_Card.Image");
            Left_Card.Location = new Point(15, 45);
            Left_Card.Margin = new Padding(15, 3, 15, 3);
            Left_Card.Name = "Left_Card";
            Left_Card.Size = new Size(150, 220);
            Left_Card.SizeMode = PictureBoxSizeMode.AutoSize;
            Left_Card.TabIndex = 2;
            Left_Card.TabStop = false;
            // 
            // card_num2
            // 
            card_num2.AutoSize = true;
            card_num2.Dock = DockStyle.Fill;
            card_num2.Font = new Font("游ゴシック", 24F, FontStyle.Bold, GraphicsUnit.Point, 128);
            card_num2.Location = new Point(183, 0);
            card_num2.Name = "card_num2";
            card_num2.Size = new Size(174, 42);
            card_num2.TabIndex = 7;
            card_num2.Text = "?";
            card_num2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // card_num1
            // 
            card_num1.AutoSize = true;
            card_num1.Dock = DockStyle.Fill;
            card_num1.Font = new Font("游ゴシック", 24F, FontStyle.Bold, GraphicsUnit.Point, 128);
            card_num1.Location = new Point(3, 0);
            card_num1.Name = "card_num1";
            card_num1.Size = new Size(174, 42);
            card_num1.TabIndex = 5;
            card_num1.Text = "?";
            card_num1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.Anchor = AnchorStyles.None;
            tableLayoutPanel2.AutoSize = true;
            tableLayoutPanel2.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tableLayoutPanel2.ColumnCount = 2;
            tableLayoutPanel3.SetColumnSpan(tableLayoutPanel2, 2);
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.Controls.Add(card_num1, 0, 0);
            tableLayoutPanel2.Controls.Add(card_num2, 1, 0);
            tableLayoutPanel2.Controls.Add(Left_Card, 0, 1);
            tableLayoutPanel2.Controls.Add(Right_Card, 1, 1);
            tableLayoutPanel2.Location = new Point(137, 71);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 2;
            tableLayoutPanel3.SetRowSpan(tableLayoutPanel2, 3);
            tableLayoutPanel2.RowStyles.Add(new RowStyle());
            tableLayoutPanel2.RowStyles.Add(new RowStyle());
            tableLayoutPanel2.Size = new Size(360, 268);
            tableLayoutPanel2.TabIndex = 17;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Font = new Font("游ゴシック", 10F, FontStyle.Bold, GraphicsUnit.Point, 128);
            label1.Location = new Point(567, 303);
            label1.Name = "label1";
            label1.Size = new Size(64, 18);
            label1.TabIndex = 18;
            label1.Text = "ポイント";
            label1.TextAlign = ContentAlignment.TopRight;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("游ゴシック", 10F, FontStyle.Bold, GraphicsUnit.Point, 128);
            label5.Location = new Point(3, 303);
            label5.Name = "label5";
            label5.Size = new Size(64, 18);
            label5.TabIndex = 20;
            label5.Text = "ポイント";
            label5.TextAlign = ContentAlignment.TopRight;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Controls.Add(pictureBox3);
            flowLayoutPanel1.Dock = DockStyle.Fill;
            flowLayoutPanel1.Location = new Point(3, 246);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(125, 54);
            flowLayoutPanel1.TabIndex = 21;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = Properties.Resources._0;
            pictureBox3.Location = new Point(2, 0);
            pictureBox3.Margin = new Padding(2, 0, 2, 0);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(31, 46);
            pictureBox3.SizeMode = PictureBoxSizeMode.AutoSize;
            pictureBox3.TabIndex = 3;
            pictureBox3.TabStop = false;
            // 
            // flowLayoutPanel2
            // 
            flowLayoutPanel2.Controls.Add(pictureBox1);
            flowLayoutPanel2.Dock = DockStyle.Fill;
            flowLayoutPanel2.FlowDirection = FlowDirection.RightToLeft;
            flowLayoutPanel2.Location = new Point(506, 246);
            flowLayoutPanel2.Name = "flowLayoutPanel2";
            flowLayoutPanel2.Size = new Size(125, 54);
            flowLayoutPanel2.TabIndex = 22;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources._0;
            pictureBox1.Location = new Point(92, 0);
            pictureBox1.Margin = new Padding(2, 0, 2, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(31, 46);
            pictureBox1.SizeMode = PictureBoxSizeMode.AutoSize;
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            // 
            // Player1_Name
            // 
            Player1_Name.Anchor = AnchorStyles.None;
            Player1_Name.AutoSize = true;
            Player1_Name.Font = new Font("游ゴシック", 12F, FontStyle.Bold, GraphicsUnit.Point, 128);
            Player1_Name.Location = new Point(12, 23);
            Player1_Name.Name = "Player1_Name";
            Player1_Name.Size = new Size(106, 21);
            Player1_Name.TabIndex = 23;
            Player1_Name.Text = "ああああああ";
            // 
            // Player2_Name
            // 
            Player2_Name.Anchor = AnchorStyles.None;
            Player2_Name.AutoSize = true;
            Player2_Name.Font = new Font("游ゴシック", 12F, FontStyle.Bold, GraphicsUnit.Point, 128);
            Player2_Name.Location = new Point(515, 23);
            Player2_Name.Name = "Player2_Name";
            Player2_Name.Size = new Size(106, 21);
            Player2_Name.TabIndex = 24;
            Player2_Name.Text = "ああああああ";
            // 
            // Game_Duo
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = SystemColors.Control;
            ClientSize = new Size(634, 411);
            Controls.Add(tableLayoutPanel3);
            DoubleBuffered = true;
            Font = new Font("游ゴシック", 9F, FontStyle.Bold, GraphicsUnit.Point, 128);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Game_Duo";
            SizeGripStyle = SizeGripStyle.Hide;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ハイアンドロー　二人プレイ";
            TopMost = true;
            Timer_table.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel3.ResumeLayout(false);
            tableLayoutPanel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)Right_Card).EndInit();
            ((System.ComponentModel.ISupportInitialize)Left_Card).EndInit();
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel2.PerformLayout();
            flowLayoutPanel1.ResumeLayout(false);
            flowLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            flowLayoutPanel2.ResumeLayout(false);
            flowLayoutPanel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TableLayoutPanel Timer_table;
        private TableLayoutPanel tableLayoutPanel1;
        private Label label3;
        private Label label4;
        private ProgressBar progressBar1;
        private TableLayoutPanel tableLayoutPanel3;
        private TableLayoutPanel tableLayoutPanel2;
        private Label card_num1;
        private Label card_num2;
        private PictureBox Left_Card;
        private PictureBox Right_Card;
        private Label label1;
        private Label label5;
        private FlowLayoutPanel flowLayoutPanel1;
        private FlowLayoutPanel flowLayoutPanel2;
        private PictureBox pictureBox1;
        private PictureBox pictureBox3;
        private Label Player1_Name;
        private Label Player2_Name;
    }
}