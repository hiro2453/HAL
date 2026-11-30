namespace haiandro
{
    partial class Textinput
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
            Player1_text = new TextBox();
            Enter_Button = new Button();
            button2 = new Button();
            label1 = new Label();
            groupBox1 = new GroupBox();
            groupBox2 = new GroupBox();
            Player2_text = new TextBox();
            groupBox3 = new GroupBox();
            Player2 = new Label();
            pictureBox1 = new PictureBox();
            Player1 = new Label();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // Player1_text
            // 
            Player1_text.BorderStyle = BorderStyle.FixedSingle;
            Player1_text.Cursor = Cursors.IBeam;
            Player1_text.ImeMode = ImeMode.Hiragana;
            Player1_text.Location = new Point(6, 24);
            Player1_text.MaxLength = 6;
            Player1_text.Name = "Player1_text";
            Player1_text.Size = new Size(188, 25);
            Player1_text.TabIndex = 0;
            Player1_text.TabStop = false;
            Player1_text.Text = "プレイヤー1";
            Player1_text.TextChanged += Text_Change;
            // 
            // Enter_Button
            // 
            Enter_Button.AutoSize = true;
            Enter_Button.Location = new Point(337, 239);
            Enter_Button.Name = "Enter_Button";
            Enter_Button.Size = new Size(75, 28);
            Enter_Button.TabIndex = 1;
            Enter_Button.Text = "決定";
            Enter_Button.UseVisualStyleBackColor = true;
            Enter_Button.Click += Enter_Button_Click;
            // 
            // button2
            // 
            button2.AutoSize = true;
            button2.Location = new Point(18, 239);
            button2.Name = "button2";
            button2.Size = new Size(102, 28);
            button2.TabIndex = 2;
            button2.Text = "タイトルに戻る";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.None;
            label1.AutoSize = true;
            label1.Location = new Point(139, 86);
            label1.Name = "label1";
            label1.Size = new Size(159, 18);
            label1.TabIndex = 3;
            label1.Text = "最大6文字まで入力できます";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(Player1_text);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(200, 60);
            groupBox1.TabIndex = 4;
            groupBox1.TabStop = false;
            groupBox1.Text = "プレイヤー1";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(Player2_text);
            groupBox2.Location = new Point(218, 12);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(200, 60);
            groupBox2.TabIndex = 5;
            groupBox2.TabStop = false;
            groupBox2.Text = "プレイヤー2";
            // 
            // Player2_text
            // 
            Player2_text.BorderStyle = BorderStyle.FixedSingle;
            Player2_text.Cursor = Cursors.IBeam;
            Player2_text.ImeMode = ImeMode.Hiragana;
            Player2_text.Location = new Point(6, 24);
            Player2_text.MaxLength = 6;
            Player2_text.Name = "Player2_text";
            Player2_text.Size = new Size(188, 25);
            Player2_text.TabIndex = 0;
            Player2_text.TabStop = false;
            Player2_text.Text = "プレイヤー2";
            Player2_text.TextChanged += Text_Change;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(Player2);
            groupBox3.Controls.Add(pictureBox1);
            groupBox3.Controls.Add(Player1);
            groupBox3.Location = new Point(12, 120);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(406, 100);
            groupBox3.TabIndex = 6;
            groupBox3.TabStop = false;
            groupBox3.Text = "プレビュー";
            // 
            // Player2
            // 
            Player2.Anchor = AnchorStyles.Right;
            Player2.FlatStyle = FlatStyle.System;
            Player2.Font = new Font("HG明朝E", 18F, FontStyle.Regular, GraphicsUnit.Point, 128);
            Player2.Location = new Point(246, 53);
            Player2.Name = "Player2";
            Player2.Size = new Size(154, 24);
            Player2.TabIndex = 7;
            Player2.Text = "プレイヤー2";
            Player2.TextAlign = ContentAlignment.MiddleRight;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.VS;
            pictureBox1.Location = new Point(177, 34);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(55, 43);
            pictureBox1.SizeMode = PictureBoxSizeMode.AutoSize;
            pictureBox1.TabIndex = 6;
            pictureBox1.TabStop = false;
            // 
            // Player1
            // 
            Player1.Anchor = AnchorStyles.Left;
            Player1.FlatStyle = FlatStyle.System;
            Player1.Font = new Font("HG明朝E", 18F, FontStyle.Regular, GraphicsUnit.Point, 128);
            Player1.Location = new Point(6, 34);
            Player1.Name = "Player1";
            Player1.Size = new Size(159, 29);
            Player1.TabIndex = 4;
            Player1.Text = "プレイヤー1";
            Player1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // Textinput
            // 
            AutoScaleDimensions = new SizeF(7F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(429, 276);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(label1);
            Controls.Add(button2);
            Controls.Add(Enter_Button);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MdiChildrenMinimizedAnchorBottom = false;
            MinimizeBox = false;
            Name = "Textinput";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "二人の名前を入力してください";
            TopMost = true;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox Player1_text;
        private Button Enter_Button;
        private Button button2;
        private Label label1;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private TextBox Player2_text;
        private GroupBox groupBox3;
        private Label Player1;
        private Label Player2;
        private PictureBox pictureBox1;
    }
}