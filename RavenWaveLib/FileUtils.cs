using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace RavenWaveLib
{
    public static class FileUtils
    {
        /// <summary>
        /// Checks if the ID matches that in the array
        /// </summary>
        /// <param name="Elements">Byte array of characters</param>
        /// <param name="Reference">String to compare against</param>
        /// <returns></returns>
        public static bool DetermineIfValidID(byte[] Elements, string Reference)
        {
            string s = TranslateIDToString(Elements);
            Debug.WriteLine(s);
            if(!string.IsNullOrEmpty(s) && s == Reference)
            {
                return true;
            } else
            {
                return false;
            }
        }

        /// <summary>
        /// Checks if the ID matches that in the array
        /// </summary>
        /// <param name="Elements">Char array of characters</param>
        /// <param name="Reference">String to compare against</param>
        /// <returns></returns>
        public static bool DetermineIfValidID(char[] Elements, string Reference)
        {
            string s = TranslateIDToString(Elements);
            if (!string.IsNullOrEmpty(s) && s == Reference)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public static string TranslateIDToString(char[] Elements)
        {
            string s = "";
            foreach (char b in Elements)
            {
                s += b;
            }
            return s;
        }

        public static string TranslateIDToString(byte[] Elements)
        {
            string s = "";
            foreach (byte b in Elements)
            {
                s += (char)b;
            }
            return s;
        }
    }
}
