using System;
using System.Collections.Generic;
using System.Text;

namespace haiandro.Properties
{
    internal class GameData
    {
        public void HashSave(string FilePath)
        {
            using (var stream = File.OpenRead(FilePath))
            {
                byte[] noiseKey = System.Text.Encoding.UTF8.GetBytes("test"); // 実際はもっと長く複雑な文字列にする

                // ファイルのSHA256ハッシュ値を計算
                var hash256Byte = System.Security.Cryptography.HMACSHA256.HashData(noiseKey, stream);

                // バイト配列を16進文字列へ変換
                var hash256 = Convert.ToHexString(hash256Byte).ToLowerInvariant();

                Properties.Settings.Default.Hash = hash256;
                Properties.Settings.Default.Save();

                // コンソールへ出力
                Console.WriteLine($"ハッシュ値を保存しました>>{hash256}");
            }
        }

        public bool HashCheck(string FilePath)
        {
            string FileHash;
            using (var stream = File.OpenRead(FilePath))
            {
                byte[] noiseKey = System.Text.Encoding.UTF8.GetBytes("test"); // 実際はもっと長く複雑な文字列にする

                // ファイルのSHA256ハッシュ値を計算
                var hash256Byte = System.Security.Cryptography.HMACSHA256.HashData(noiseKey, stream);

                // バイト配列を16進文字列へ変換
                var hash256 = Convert.ToHexString(hash256Byte).ToLowerInvariant();

                FileHash = hash256;

                Console.WriteLine($"現在のファイル＞{FileHash}");
                Console.WriteLine($"保存ハッシュ値＞{Properties.Settings.Default.Hash}");
            }

            if (!(FileHash == Properties.Settings.Default.Hash))
            {
                Console.WriteLine("破損もしくは改造されています");
                return false;
            }

            Console.WriteLine("整合性チェック合格");
            return true;
        }
    }
}
