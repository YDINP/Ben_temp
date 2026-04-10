using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

namespace TEMP {
    public class TempEncrypt {
        private const string key = "20482048";

        private static DESCryptoServiceProvider des = new DESCryptoServiceProvider();

        public static string Encrypt(string password) {
            des.Key = ASCIIEncoding.ASCII.GetBytes(key);
            des.IV = ASCIIEncoding.ASCII.GetBytes(key);
            byte[] inBlock = UnicodeEncoding.Unicode.GetBytes(password);
            ICryptoTransform Encrypt = des.CreateEncryptor();
            byte[] outBlock = Encrypt.TransformFinalBlock(inBlock, 0, inBlock.Length);
            string base64 = System.Convert.ToBase64String(outBlock); // URL-safe Base64 변환
            base64 = base64.Replace('+', '-').Replace('/', '_').Replace('=', ','); 
            return base64;
        }
        public static string Decrypt(string encodedPassword) { // URL-safe Base64 역변환
            string base64 = encodedPassword.Replace('-', '+').Replace('_', '/').Replace(',', '=');

            // 패딩 추가
            int padding = base64.Length % 4;
            if (padding > 0) {
                base64 += new string('=', 4 - padding); // 패딩 추가
            }

            des.Key = ASCIIEncoding.ASCII.GetBytes(key);
            des.IV = ASCIIEncoding.ASCII.GetBytes(key);
            byte[] inBlock = System.Convert.FromBase64String(base64); 
            ICryptoTransform Decrypt = des.CreateDecryptor();
            byte[] outBlock = Decrypt.TransformFinalBlock(inBlock, 0, inBlock.Length);
            return UnicodeEncoding.Unicode.GetString(outBlock);
        }
    }
}