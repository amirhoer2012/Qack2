using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Qack2.Managers.Serializer
{
    internal static class SimpleJson
    {
        public static object Parse(string s)
        {
            int i = 0;
            return ParseValue(s, ref i);
        }

        private static object ParseValue(string s, ref int i)
        {
            Skip(s, ref i);

            if (s[i] == '{') return ParseObject(s, ref i);
            if (s[i] == '[') return ParseArray(s, ref i);
            if (s[i] == '"') return ParseString(s, ref i);
            if (s.Substring(i, 4) == "null") { i += 4; return null; }

            throw new FormatException();
        }

        private static Dictionary<string, object> ParseObject(string s, ref int i)
        {
            var dict = new Dictionary<string, object>();
            i++;

            while (true)
            {
                Skip(s, ref i);
                if (s[i] == '}') { i++; break; }

                var key = ParseString(s, ref i);
                Skip(s, ref i);
                i++; // :

                dict[key] = ParseValue(s, ref i);
                Skip(s, ref i);

                if (s[i] == ',') i++;
            }

            return dict;
        }

        private static List<object> ParseArray(string s, ref int i)
        {
            var list = new List<object>();
            i++;

            while (true)
            {
                Skip(s, ref i);
                if (s[i] == ']') { i++; break; }

                list.Add(ParseValue(s, ref i));
                Skip(s, ref i);

                if (s[i] == ',') i++;
            }

            return list;
        }

        private static string ParseString(string s, ref int i)
        {
            i++;
            int start = i;

            while (s[i] != '"')
                i++;

            string result = s.Substring(start, i - start);

            i++;
            return result;
        }

        private static void Skip(string s, ref int i)
        {
            while (char.IsWhiteSpace(s[i])) i++;
        }
    }
}
