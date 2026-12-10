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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Game_Duo));
            Timer_table = new TableLayoutPanel();
            tableLayoutPanel1 = new TableLayoutPanel();
            label3 = new Label();
            label4 = new Label();
            progressBar1 = new ProgressBar();
            tableLayoutPanel3 = new TableLayoutPanel();
            Player2_Name = new Label();
            flowLayoutPanel2 = new FlowLayoutPanel();
            pictureBox1 = new PictureBox();
            tableLayoutPanel2 = new TableLayoutPanel();
            card_num1 = new Label();
            card_num2 = new Label();
            Left_Card = new PictureBox();
            Right_Card = new PictureBox();
            label1 = new Label();
            label5 = new Label();
            flowLayoutPanel1 = new FlowLayoutPanel();
            pictureBox3 = new PictureBox();
            Player1_Name = new Label();
            Action_table = new TableLayoutPanel();
            High_button = new Button();
            Low_button = new Button();
            Action_label = new Label();
            tableLayoutPanel4 = new TableLayoutPanel();
            Start_Label2 = new Label();
            Start_Label1 = new Label();
            Ready_Time = new System.Windows.Forms.Timer(components);
            Select_Time = new System.Windows.Forms.Timer(components);
            move_pic = new PictureBox();
            label2 = new Label();
            battle_count_table = new FlowLayoutPanel();
            label6 = new Label();
            label7 = new Label();
            Result_Table = new TableLayoutPanel();
            Result_img = new PictureBox();
            flowLayoutPanel3 = new FlowLayoutPanel();
            Battle_Count_label = new Label();
            label10 = new Label();
            Timer_table.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            tableLayoutPanel3.SuspendLayout();
            flowLayoutPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            tableLayoutPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)Left_Card).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Right_Card).BeginInit();
            flowLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            Action_table.SuspendLayout();
            tableLayoutPanel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)move_pic).BeginInit();
            battle_count_table.SuspendLayout();
            Result_Table.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)Result_img).BeginInit();
            flowLayoutPanel3.SuspendLayout();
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
            label4.Font = new Font("游ゴシック", 24F, FontStyle.Bold, GraphicsUnit.Point, 0, true);
            label4.ImageAlign = ContentAlignment.MiddleRight;
            label4.Location = new Point(20, 0);
            label4.Margin = new Padding(3, 0, 0, 0);
            label4.Name = "label4";
            label4.RightToLeft = RightToLeft.No;
            label4.Size = new Size(162, 37);
            label4.TabIndex = 12;
            label4.Text = "スタート！";
            label4.TextAlign = ContentAlignment.MiddleRight;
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
            tableLayoutPanel3.Visible = false;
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
            // Left_Card
            // 
            Left_Card.Image = Properties.Resources.card_back;
            Left_Card.Location = new Point(15, 45);
            Left_Card.Margin = new Padding(15, 3, 15, 3);
            Left_Card.Name = "Left_Card";
            Left_Card.Size = new Size(150, 220);
            Left_Card.SizeMode = PictureBoxSizeMode.AutoSize;
            Left_Card.TabIndex = 2;
            Left_Card.TabStop = false;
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
            pictureBox3.Anchor = AnchorStyles.Left;
            pictureBox3.Image = Properties.Resources._0;
            pictureBox3.Location = new Point(2, 0);
            pictureBox3.Margin = new Padding(2, 0, 2, 0);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(31, 46);
            pictureBox3.SizeMode = PictureBoxSizeMode.AutoSize;
            pictureBox3.TabIndex = 3;
            pictureBox3.TabStop = false;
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
            // Action_table
            // 
            Action_table.AutoSize = true;
            Action_table.ColumnCount = 3;
            Action_table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            Action_table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            Action_table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            Action_table.Controls.Add(High_button, 0, 0);
            Action_table.Controls.Add(Low_button, 2, 0);
            Action_table.Controls.Add(Action_label, 1, 0);
            Action_table.Location = new Point(134, 348);
            Action_table.Name = "Action_table";
            Action_table.RowCount = 1;
            Action_table.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            Action_table.Size = new Size(366, 51);
            Action_table.TabIndex = 19;
            Action_table.Visible = false;
            // 
            // High_button
            // 
            High_button.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            High_button.Font = new Font("メイリオ", 12F, FontStyle.Regular, GraphicsUnit.Point, 128);
            High_button.Location = new Point(23, 3);
            High_button.Name = "High_button";
            High_button.Size = new Size(75, 45);
            High_button.TabIndex = 0;
            High_button.TabStop = false;
            High_button.Text = "High";
            High_button.UseVisualStyleBackColor = true;
            High_button.Click += button_Click;
            // 
            // Low_button
            // 
            Low_button.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            Low_button.AutoSize = true;
            Low_button.Font = new Font("メイリオ", 12F, FontStyle.Regular, GraphicsUnit.Point, 128);
            Low_button.Location = new Point(279, 3);
            Low_button.Name = "Low_button";
            Low_button.Size = new Size(52, 45);
            Low_button.TabIndex = 1;
            Low_button.TabStop = false;
            Low_button.Text = "Low";
            Low_button.UseVisualStyleBackColor = true;
            Low_button.Click += button_Click;
            // 
            // Action_label
            // 
            Action_label.Anchor = AnchorStyles.None;
            Action_label.AutoSize = true;
            Action_label.Font = new Font("游ゴシック", 16F, FontStyle.Bold, GraphicsUnit.Point, 128);
            Action_label.Location = new Point(133, 11);
            Action_label.Name = "Action_label";
            Action_label.Size = new Size(99, 29);
            Action_label.TabIndex = 2;
            Action_label.Text = "どっち？";
            // 
            // tableLayoutPanel4
            // 
            tableLayoutPanel4.ColumnCount = 2;
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel4.Controls.Add(Start_Label2, 0, 1);
            tableLayoutPanel4.Controls.Add(Start_Label1, 0, 0);
            tableLayoutPanel4.Location = new Point(134, 150);
            tableLayoutPanel4.Name = "tableLayoutPanel4";
            tableLayoutPanel4.RowCount = 2;
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel4.Size = new Size(366, 100);
            tableLayoutPanel4.TabIndex = 20;
            // 
            // Start_Label2
            // 
            Start_Label2.Anchor = AnchorStyles.None;
            Start_Label2.AutoSize = true;
            tableLayoutPanel4.SetColumnSpan(Start_Label2, 2);
            Start_Label2.Font = new Font("メイリオ", 20F, FontStyle.Bold, GraphicsUnit.Point, 128);
            Start_Label2.Location = new Point(133, 54);
            Start_Label2.Name = "Start_Label2";
            Start_Label2.Size = new Size(99, 41);
            Start_Label2.TabIndex = 20;
            Start_Label2.Text = "全？回";
            Start_Label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Start_Label1
            // 
            Start_Label1.Anchor = AnchorStyles.None;
            Start_Label1.AutoSize = true;
            tableLayoutPanel4.SetColumnSpan(Start_Label1, 2);
            Start_Label1.Font = new Font("メイリオ", 16F, FontStyle.Bold, GraphicsUnit.Point, 128);
            Start_Label1.Location = new Point(124, 8);
            Start_Label1.Name = "Start_Label1";
            Start_Label1.Size = new Size(118, 33);
            Start_Label1.TabIndex = 19;
            Start_Label1.Text = "2人プレイ";
            Start_Label1.TextAlign = ContentAlignment.TopRight;
            // 
            // Ready_Time
            // 
            Ready_Time.Interval = 1000;
            Ready_Time.Tick += Ready_countdown;
            // 
            // Select_Time
            // 
            Select_Time.Tick += CountDown;
            // 
            // move_pic
            // 
            move_pic.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            move_pic.Image = (Image)resources.GetObject("move_pic.Image");
            move_pic.Location = new Point(332, 116);
            move_pic.Margin = new Padding(15, 3, 15, 3);
            move_pic.Name = "move_pic";
            move_pic.Size = new Size(150, 220);
            move_pic.SizeMode = PictureBoxSizeMode.StretchImage;
            move_pic.TabIndex = 21;
            move_pic.TabStop = false;
            move_pic.Visible = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("MS UI Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 128);
            label2.Location = new Point(3, 0);
            label2.Name = "label2";
            label2.Size = new Size(33, 16);
            label2.TabIndex = 22;
            label2.Text = "残り";
            // 
            // battle_count_table
            // 
            battle_count_table.AutoSize = true;
            battle_count_table.Controls.Add(label2);
            battle_count_table.Controls.Add(label6);
            battle_count_table.Controls.Add(label7);
            battle_count_table.Location = new Point(5, 383);
            battle_count_table.Name = "battle_count_table";
            battle_count_table.Size = new Size(115, 16);
            battle_count_table.TabIndex = 23;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("MS UI Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 128);
            label6.Location = new Point(39, 0);
            label6.Margin = new Padding(0);
            label6.Name = "label6";
            label6.Size = new Size(31, 16);
            label6.TabIndex = 23;
            label6.Text = "222";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("MS UI Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 128);
            label7.Location = new Point(73, 0);
            label7.Name = "label7";
            label7.Size = new Size(39, 16);
            label7.TabIndex = 24;
            label7.Text = "試合";
            // 
            // Result_Table
            // 
            Result_Table.ColumnCount = 1;
            Result_Table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            Result_Table.Controls.Add(Result_img, 0, 0);
            Result_Table.Location = new Point(255, 350);
            Result_Table.Name = "Result_Table";
            Result_Table.RowCount = 1;
            Result_Table.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            Result_Table.Size = new Size(123, 48);
            Result_Table.TabIndex = 24;
            Result_Table.Visible = false;
            // 
            // Result_img
            // 
            Result_img.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            Result_img.Image = Properties.Resources.LOSE;
            Result_img.Location = new Point(10, 0);
            Result_img.Margin = new Padding(10, 0, 10, 0);
            Result_img.Name = "Result_img";
            Result_img.Size = new Size(103, 48);
            Result_img.SizeMode = PictureBoxSizeMode.StretchImage;
            Result_img.TabIndex = 17;
            Result_img.TabStop = false;
            Result_img.Visible = false;
            // 
            // flowLayoutPanel3
            // 
            flowLayoutPanel3.AutoSize = true;
            flowLayoutPanel3.Controls.Add(Battle_Count_label);
            flowLayoutPanel3.Controls.Add(label10);
            flowLayoutPanel3.Location = new Point(5, 351);
            flowLayoutPanel3.Name = "flowLayoutPanel3";
            flowLayoutPanel3.Size = new Size(115, 16);
            flowLayoutPanel3.TabIndex = 25;
            // 
            // Battle_Count_label
            // 
            Battle_Count_label.AutoSize = true;
            Battle_Count_label.Font = new Font("MS UI Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 128);
            Battle_Count_label.Location = new Point(0, 0);
            Battle_Count_label.Margin = new Padding(0);
            Battle_Count_label.Name = "Battle_Count_label";
            Battle_Count_label.Size = new Size(31, 16);
            Battle_Count_label.TabIndex = 23;
            Battle_Count_label.Text = "222";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("MS UI Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 128);
            label10.Location = new Point(34, 0);
            label10.Name = "label10";
            label10.Size = new Size(39, 16);
            label10.TabIndex = 24;
            label10.Text = "回目";
            // 
            // Game_Duo
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = SystemColors.Control;
            ClientSize = new Size(634, 411);
            Controls.Add(flowLayoutPanel3);
            Controls.Add(Result_Table);
            Controls.Add(battle_count_table);
            Controls.Add(tableLayoutPanel4);
            Controls.Add(move_pic);
            Controls.Add(Action_table);
            Controls.Add(tableLayoutPanel3);
            DoubleBuffered = true;
            Font = new Font("游ゴシック", 9F, FontStyle.Bold, GraphicsUnit.Point, 128);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Game_Duo";
            SizeGripStyle = SizeGripStyle.Hide;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ハイアンドロー　二人プレイ";
            TopMost = true;
            FormClosing += Game_exit;
            Timer_table.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel3.ResumeLayout(false);
            tableLayoutPanel3.PerformLayout();
            flowLayoutPanel2.ResumeLayout(false);
            flowLayoutPanel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)Left_Card).EndInit();
            ((System.ComponentModel.ISupportInitialize)Right_Card).EndInit();
            flowLayoutPanel1.ResumeLayout(false);
            flowLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            Action_table.ResumeLayout(false);
            Action_table.PerformLayout();
            tableLayoutPanel4.ResumeLayout(false);
            tableLayoutPanel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)move_pic).EndInit();
            battle_count_table.ResumeLayout(false);
            battle_count_table.PerformLayout();
            Result_Table.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)Result_img).EndInit();
            flowLayoutPanel3.ResumeLayout(false);
            flowLayoutPanel3.PerformLayout();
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
		private TableLayoutPanel Action_table;
		private Button High_button;
		private Button Low_button;
		private Label Action_label;
        private TableLayoutPanel tableLayoutPanel4;
        private Label Start_Label1;
        private Label Start_Label2;
        private System.Windows.Forms.Timer Ready_Time;
        private System.Windows.Forms.Timer Select_Time;
        private PictureBox move_pic;
        private Label label2;
        private FlowLayoutPanel battle_count_table;
        private Label label6;
        private Label label7;
        private TableLayoutPanel Result_Table;
        private PictureBox Result_img;
        private FlowLayoutPanel flowLayoutPanel3;
        private Label Battle_Count_label;
        private Label label10;
    }
}