using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ASI.Basecode.Services.Utilities
{
    public static class GeneralHelpers
    {
        public static string Slugify(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return "";

            input = input.ToLowerInvariant().Trim();
            input = Regex.Replace(input, @"[^a-z0-9\s-]", "");   // remove special chars
            input = Regex.Replace(input, @"\s+", "-");           // replace spaces
            return input;
        }
    }
}