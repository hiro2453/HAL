using Microsoft.Data.Sqlite;
using System.Configuration;
using System.Data;
using System.Reflection.Metadata;
using System.Runtime.Loader;
using System.Security.Cryptography;
using System.Text;
using static haiandro.AI;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
namespace haiandro
{
	internal static class Program
	{
		/// <summary>
		/// ここがアプリのスタート地点
		/// </summary>
		[STAThread]
		static void Main()
		{

            // 1. 保存したい場所を確定
            string folderPath = Path.Combine(Application.StartupPath, "Data");
            string dbPath = Path.Combine(folderPath, "History");
            byte[] header = new byte[16];

            // 2. フォルダが存在しない場合は自動で作成
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
                // usingをつけることで、作成後に自動でファイルを閉じます
                using (FileStream fs = File.Create(dbPath))
                {
                    // 0-3: マジックナンバー "HALS"
                    Encoding.ASCII.GetBytes("HALS").CopyTo(header, 0);
                    // 4-12 
                    Array.Clear(header, 4, 12);

                    fs.Write(header, 0, header.Length);
                }
                using (var stream = File.OpenRead(dbPath))
                {
                    byte[] noiseKey = System.Text.Encoding.UTF8.GetBytes("test"); // 実際はもっと長く複雑な文字列にする

                    // ファイルのSHA256ハッシュ値を計算
                    var hash256Byte = System.Security.Cryptography.HMACSHA256.HashData(noiseKey, stream);

                    // バイト配列を16進文字列へ変換
                    var hash256 = Convert.ToHexString(hash256Byte).ToLowerInvariant();

                    Properties.Settings.Default.Hash = hash256;

                    // コンソールへ出力
                    Console.WriteLine(hash256);
                }
            }
            else //ファイルを見つけた場合
            {
                string Hash_check;
                using (var stream = File.OpenRead(dbPath))
                {
                    byte[] noiseKey = System.Text.Encoding.UTF8.GetBytes("test"); // 実際はもっと長く複雑な文字列にする

                    // ファイルのSHA256ハッシュ値を計算
                    var hash256Byte = System.Security.Cryptography.HMACSHA256.HashData(noiseKey, stream);

                    // バイト配列を16進文字列へ変換
                    var hash256 = Convert.ToHexString(hash256Byte).ToLowerInvariant();

                    Hash_check = hash256;

                    // コンソールへ出力
                    Console.WriteLine(hash256);
                }

                if (Hash_check == Properties.Settings.Default.Hash)
                {
                    MessageBox.Show("セーブデータが破損もしくは書き換えられていたため");
                }

            }

            if (File.Exists(dbPath))
            {
                // ファイルをストリームとして開く
                using (var stream = File.OpenRead(dbPath))
                {
                    byte[] noiseKey = System.Text.Encoding.UTF8.GetBytes("test"); // 実際はもっと長く複雑な文字列にする

                    // ファイルのSHA256ハッシュ値を計算
                    var hash256Byte = System.Security.Cryptography.HMACSHA256.HashData(noiseKey, stream);

                    // バイト配列を16進文字列へ変換
                    var hash256 = Convert.ToHexString(hash256Byte).ToLowerInvariant();

                    // コンソールへ出力
                    Console.WriteLine(hash256);
                }
            }

            ApplicationConfiguration.Initialize();
			Application.Run(new Title());
		}
	}
}