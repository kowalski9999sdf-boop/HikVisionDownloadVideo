using System;
using System.Collections.Generic;
using System.Globalization;

namespace ApiLibTestInline;

public class Fuzzing
{
    public static IEnumerable<string> GenerateDateStrings(DateTimeOffset dto)
    {
        var dateParts = new[]
        {
            "yyyy-MM-dd",
            "yyyy/MM/dd",
            "yyyy.MM.dd",
            "dd-MM-yyyy",
            "dd/MM/yyyy",
            "dd.MM.yyyy",
            "MM-dd-yyyy",
            "MM/dd/yyyy",
            "MMddyyyy",
            "ddMMyyyy",
            "yyyyMMdd"
        };

        var timeParts = new[]
        {
            "",
            " HH",
            "THH",
            " HH:mm",
            "THH:mm",
            " HH:mm:ss",
            "THH:mm:ss",
            " HH:mm:ss.fff",
            "THH:mm:ss.fff",
            " HH:mm:ss.fffffff",
            "THH:mm:ss.fffffff"
        };

        var offsets = new[]
        {
            "",
            "Z",
            "zzz",
            "zz",
        };

        var isoFormats = new[]
        {
            "yyyy-MM-dd'T'HH:mm:ss'Z'",
            "yyyy-MM-dd'T'HH:mm:sszzz",
            "yyyy-MM-dd'T'HH:mm:ssZ",

            // space before offset
            "yyyy-MM-dd'T'HH:mm:ss Z",
            "yyyy-MM-dd'T'HH:mm:ss zzz",

            // broken / fuzzed spacing around offset
            "yyyy-MM-dd'T'HH:mm:ss +zzz",
            "yyyy-MM-dd'T'HH:mm:ss -zzz",
            "yyyy-MM-dd'T'HH:mm:ss + zzz",
            "yyyy-MM-dd'T'HH:mm:ss - zzz",
            "yyyy-MM-dd'T'HH:mm:ss+ zzz",
            "yyyy-MM-dd'T'HH:mm:ss- zzz",

            // broken ISO with spaces
            "yyyy-MM-dd T HH:mm:ss Z",
            "yyyy-MM-dd T HH:mm:ss +zzz",
            "yyyy-MM-dd T HH:mm:ss + zzz"
        };

        var seen = new List<string>();

        foreach (var date in dateParts)
            foreach (var time in timeParts)
                foreach (var offset in offsets)
                {
                    var format = date + time + offset;

                    var value = dto.ToString(format, CultureInfo.InvariantCulture);
                    seen.Add(value);
                }

        foreach (var format2 in isoFormats)
        {
            var value = dto.ToString(format2, CultureInfo.InvariantCulture);
            seen.Add(value);
        }

        seen.Add(dto.ToString("yyyy-MM-dd T HH:mm:sszzz", CultureInfo.InvariantCulture).Replace("+", " + "));
        seen.Add(dto.ToString("yyyy-MM-dd T HH:mmzzz", CultureInfo.InvariantCulture).Replace("+", " + "));
        seen.Add(dto.ToString("yyyy-MM-ddHH:mm:sszzz", CultureInfo.InvariantCulture).Replace("+", " + "));

        return seen;
    }
}