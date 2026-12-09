using haiandro.Properties;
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

namespace haiandro
{

	public partial class History : Form
	{

		// 1. 保存したいフォルダのパスを組み立てる（例: exeと同じ階層にある「Data」フォルダ）
		string dbPath = Path.Combine(Application.StartupPath, "History.db");

		GameData GD = new GameData();

		public History()
		{
			InitializeComponent();
			Single_Grid.Rows.Clear();
			Duo_Grid.Rows.Clear();
			Single_Grid.AutoGenerateColumns = false;
			Duo_Grid.AutoGenerateColumns = false;

			var dt = new DataTable();
			var dt_duo = new DataTable();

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
					var sql = "SELECT * FROM battlesolo;";

					using var command = new SqliteCommand(sql, connection);
					using var reader = command.ExecuteReader();

					dt.Load(reader);

					Single_Grid.DataSource = dt;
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

			using (var connection = new SqliteConnection(connectionString))
			{
				connection.Open();

				try
				{
					var sql = "SELECT * FROM battleduo;";

					using var command = new SqliteCommand(sql, connection);
					using var reader = command.ExecuteReader();

					dt_duo.Load(reader);

					Duo_Grid.DataSource = dt_duo;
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

			if (Single_Grid.Rows.Count == 0)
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

			// 2. クリックされた行を取得
			DataGridViewRow clickedRow = Single_Grid.Rows[e.RowIndex];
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

				var sql = "SELECT bc as テスト,Guess as 予想, Left_Card as 左カード, Right_Card as 右カード, Result as 結果, select_time as 選択時間 FROM Battle_detail";
				using var command = new SqliteCommand(sql, connection);
				using var reader = command.ExecuteReader();

				dt.Load(reader);
				Details_Grid.DataSource = dt;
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

		private void Delete_action(object sender, EventArgs e)
		{
			DialogResult check = MessageBox.Show("本当に削除しますか？削除すると復旧することは出来ません。", "確認", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

			if (check == DialogResult.No)
			{
				return;
			}

			SqliteConnection.ClearAllPools();

			string dbPath = Path.Combine(Application.StartupPath, "History.db");
			File.Delete(dbPath);
			Directory.CreateDirectory(Path.Combine(Application.StartupPath, "Data"));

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

			Single_Grid.DataSource = null;
			Details_Grid.DataSource = null;
			SqliteConnection.ClearAllPools();
			GD.HashSave(dbPath);
			timer1.Enabled = true;
		}

		private void Rows_Check(object sender, TabControlEventArgs e)
		{
			NoMemory_label.Visible = false;
			timer1.Enabled = false;

			switch (e.TabPageIndex)
			{
				case 0:
					if (Single_Grid.Rows.Count == 0)
					{
						timer1.Enabled = true;
					}
					break;

				case 1:
					if (Duo_Grid.Rows.Count == 0)
					{
						timer1.Enabled = true;
					}
					break;
			}
			/*
			if (sender is TabControl test)
			{
				Console.WriteLine(test.Name);
			}*/
		}
	}
}
