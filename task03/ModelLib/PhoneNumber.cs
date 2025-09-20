using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ModelLib
{
    public class PhoneNumber
    {
        private readonly string number;
        private readonly string ext;

        public PhoneNumber(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                throw new ArgumentException("Phone number cannot be empty");
            }

            string cleaned = Regex.Replace(text, @"[^\d+x+]", "");

            if (cleaned.Count(c => c == '+') > 1 || (cleaned.Contains('+') && !cleaned.StartsWith('+')))
            {
                throw new ArgumentException("Invalid '+' position in phone number");
            }

            string[] parts = cleaned.Split('x', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0)
            {
                throw new ArgumentException("Invalid phone number format");
            }

            string mainNumber = parts[0];
            ext = parts.Length > 1 ? parts[1] : "";

            if (!string.IsNullOrEmpty(ext) && !ext.All(char.IsDigit))
            {
                throw new ArgumentException("Extension must contain only digits");
            }

            if (mainNumber.StartsWith('+'))
            {
                if (mainNumber.Length < 2)
                {
                    throw new ArgumentException("Phone number too short after +");
                }

                mainNumber = mainNumber[1..];
            }

            if (!mainNumber.All(char.IsDigit))
            {
                throw new ArgumentException("Phone number contains invalid characters");
            }

            if (mainNumber.Length < 1)
            {
                throw new ArgumentException("Phone number too short");
            }

            number = mainNumber;
        }

        public string Number => $"+{number}";

        public string Ext => ext;

        public override string ToString()
        {
            return string.IsNullOrEmpty(ext) ? Number : $"{Number}x{ext}";
        }

        public override bool Equals(object? obj)
        {
            return obj is PhoneNumber other &&
                   number == other.number &&
                   ext == other.ext;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(number, ext);
        }
    }
}
