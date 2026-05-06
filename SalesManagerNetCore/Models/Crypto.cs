using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;

namespace SalesManagerNetCore.Models
{
    public class Crypto
    {
        public static String MD5(string text)
        {
            String str = "";
            Byte[] buffer = System.Text.Encoding.UTF8.GetBytes(text);
            MD5CryptoServiceProvider md5 = new MD5CryptoServiceProvider();
            buffer = md5.ComputeHash(buffer);
            foreach (Byte b in buffer)
                str += b.ToString("X2");
            return str;
        }
        public static String ToMD5(string text)
        {
            string _text = text + "&HoàngPQ";
            String str = "";
            Byte[] buffer = System.Text.Encoding.UTF8.GetBytes(_text);
            MD5CryptoServiceProvider md5 = new MD5CryptoServiceProvider();
            buffer = md5.ComputeHash(buffer);
            foreach (Byte b in buffer)
                str += b.ToString("X2");
            return str;
        }
    }
}
