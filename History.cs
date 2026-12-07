using Microsoft.Data.Sqlite;
using Microsoft.ML.Data;
using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace haiandro
{
    
    public partial class History : Form
	{

        // 1. 保存したいフォルダのパスを組み立てる（例: exeと同じ階層にある「Data」フォルダ）
        string dbPath = Path.Combine(Path.Combine(Application.StartupPath, "Data"), "History.db");

        public History()
		{
			InitializeComponent();
			dataGridView1.Rows.Clear();
			dataGridView1.AutoGenerateColumns = false;

			var dt = new DataTable();

			// 2. フォルダが存在しない場合は自動で作成する（※これがないとエラーになります）
			if (!File.Exists(dbPath))
			{
				MessageBox.Show("まだ記録が残っていません。", "データ不在", MessageBoxButtons.OK, MessageBoxIcon.Error);
				this.Close();
				return;
			}

			// 3. データベースファイルのフルパスを作成
			var connectionString = $"Data Source={dbPath};Password=test";
			using (var connection = new SqliteConnection(connectionString))
			{
                connection.Open();

                try
                {
                    var sql = "SELECT * FROM Battle_History;";

                    using var command2 = new SqliteCommand(sql, connection);
                    using var reader = command2.ExecuteReader();

                    dt.Load(reader);

                    dataGridView1.DataSource = dt;
                }
                catch (SqliteException ex)
                {
                    // SQLエラーが起きたときの処理をここに書く
                    Console.WriteLine($"SQLエラーが発生しました: {ex.Message}");
                    Console.WriteLine($"エラーコード: {ex.SqliteErrorCode}");
                    this.Close();
                    // 例：ロールバック処理やログ記録、ユーザーへの通知など
                }
            } 

			if (dataGridView1.Rows.Count == 0)
			{
				timer1.Enabled = true;
			}

            SqliteConnection.ClearAllPools();
        }

		private void Cell_Click(object sender, DataGridViewCellEventArgs e)
		{
			// 1. 列ヘッダー（一番上の見出し行）がクリックされた場合は何もしない
			if (e.RowIndex < 0)
			{
				return;
			}

			var dt = new DataTable();
			dataGridView2.AutoGenerateColumns = false;

			// 2. クリックされた行を取得
			DataGridViewRow clickedRow = dataGridView1.Rows[e.RowIndex];
			int Row_num = clickedRow.Index;
			Row_num++;

			//1.試合データ作成
			string folderPath = Path.Combine(Application.StartupPath, "Data");
			string dbPath = Path.Combine(folderPath, $"{Row_num}.db");
			var connectionString = $"Data Source={dbPath}";
			using (var connection = new SqliteConnection(connectionString))
			{
                //2.ファイルオープン
                connection.Open();

                var sql = "SELECT * FROM Battle_detail";
                using var command = new SqliteCommand(sql, connection);
                using var reader = command.ExecuteReader();

                dt.Load(reader);
                dataGridView2.DataSource = dt;
            }

            SqliteConnection.ClearAllPools();
        }

		private void tenmetu(object? sender, EventArgs e)
		{
			if (NoMemory_label.Visible)
			{
				NoMemory_label.Visible = false;
			}
			else
			{
				NoMemory_label.Visible = true;
			}
		}
        private void testtt(object sender, EventArgs e)
		{
            byte[] header = new byte[16];
            byte[] buffer = new byte[9];

            using (var fs = new FileStream(Path.Combine(Path.Combine(Application.StartupPath, "Data"), "save"), FileMode.Append, FileAccess.Write))
            {
                // 0-3: マジックナンバー "HALS"
                Encoding.ASCII.GetBytes("HALS").CopyTo(header, 0);
                // 4-12 
                Array.Clear(header, 4, 12);

                fs.Write(header, 0, header.Length);
            }

            using (var fs = new FileStream(Path.Combine(Path.Combine(Application.StartupPath, "Data"), "save"), FileMode.Append, FileAccess.Write))
            {
                // 4-6: 1バイト項目 (0〜255)
                buffer[0] = 0x01;
                buffer[1] = 0x12;
                buffer[2] = 0x00;

                // 7-8: 試合回数 (ビッグエンディアンで2バイト書き込み)
                buffer[3] = 0x00;
                buffer[4] = 0x1f;

                // 9-12: 日付 (ビッグエンディアンで4バイト書き込み)
                uint dateNum = uint.Parse(DateTime.Now.ToString("yyyyMMdd"));
                Console.WriteLine(DateTime.Now.ToString("yyyyMMdd"));
                BinaryPrimitives.WriteUInt32BigEndian(buffer.AsSpan(5, 4), dateNum);

                fs.Write(buffer, 0, buffer.Length);
            }
        }


        private void Delete_action(object sender, EventArgs e)
		{
            DialogResult check =  MessageBox.Show("本当に削除しますか？削除すると復旧することは出来ません。", "確認", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (check == DialogResult.No)
            {
				return;
            }

            SqliteConnection.ClearAllPools();
            File.Delete(Path.Combine(Path.Combine(Application.StartupPath, "Data"), "History.db"));
            Directory.CreateDirectory(Path.Combine(Application.StartupPath, "Data"));

            string dbPath = Path.Combine(Path.Combine(Application.StartupPath, "Data"), "History.db");

            var connectionString = new SqliteConnectionStringBuilder
            {
                DataSource = $"{dbPath}",
                Password = "test" // ここに好きな鍵を設定
            }.ToString();

            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                var sql = @"
						CREATE TABLE IF NOT EXISTS Battle_History (
							id INTEGER NOT NULL,
							point INTEGER NOT NULL,
							mode TEXT NOT NULL,
							battle_set INTEGER NOT NULL,
							date TEXT NOT NULL
						);";

                using var command = new SqliteCommand(sql, connection);
                command.ExecuteNonQuery();
            }

            dataGridView1.Rows.Clear();
			dataGridView2.Rows.Clear();
        }
	}
}
