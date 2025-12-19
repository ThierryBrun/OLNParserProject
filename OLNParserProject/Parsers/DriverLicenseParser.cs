using System;
using System.Collections.Generic;
using System.Globalization;
using Sprache;

namespace OLNParserTestProject
{
    public static partial class DriverLicenseParser
    {                  
        private static readonly Predicate<char> IsNewline = c => c == '\r' || c == '\n';

        private static readonly Parser<string> RawLine =
            from text in Parse.CharExcept(IsNewline, "newline").Many().Text()
            from eol in Parse.LineEnd
            select text;

        private static readonly Parser<string> SkipLine = RawLine.Select(_ => "");

        // Blank lines (spaces/tabs only)
        private static readonly Parser<IEnumerable<string>> BlankLines =
            (from ws in Parse.WhiteSpace.Many()
             from eol in Parse.LineEnd
             select "").Many();

        private static readonly Parser<char> SpaceChar = Parse.Chars(' ', '\t');

        private static readonly Parser<IEnumerable<char>> Spaces = SpaceChar.Many();

        private static readonly Parser<IEnumerable<char>> Spaces1 = SpaceChar.AtLeastOnce();
         
        // OLN/11244104    CLASS/Regular Operator
        private static readonly Parser<(string oln, string cls)> OlnClassLine =
            from prefix in Parse.String("OLN/")
            from oln in Parse.Digit.Many().Text()
            from ws in Parse.WhiteSpace.AtLeastOnce()
            from clsPrefix in Parse.String("CLASS/")
            from clsValue in Parse.CharExcept(IsNewline, "newline").Many().Text()
            from eol in Parse.LineEnd
            select (oln, clsValue.Trim());

        private static readonly Parser<string> Word =
            Parse.LetterOrDigit
                 .Or(Parse.Char('\''))
                 .Or(Parse.Char('-'))
                 .AtLeastOnce()
                 .Text();

        // TEST          JOSEPH     THOMAS
        // (Last, First, Middle )
        private static readonly Parser<(string last, string first, string middle)> NameLine =
            from last in Word
            from ws1 in Spaces1
            from first in Word
            from middleOpt in
                (from ws2 in Spaces1
                 from middle in Word
                 select middle)
                .Optional()
            from restWs in Spaces
            from eol in Parse.LineEnd
            select (last, first, middleOpt.GetOrDefault() ?? "");
      

        private static (string street, string city, string state, string zip) ParseAddressLine(string line)
        {
            if (string.IsNullOrWhiteSpace(line))
                return ("", "", "", "");

            // Split on single spaces (ignoring extra spaces)
            var tokens = line.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            // expect at least street + city + state + zip
            if (tokens.Length < 4)
                return (line.Trim(), "", "", "");

            // Last token is ZIP
            var zip = tokens[tokens.Length - 1];
            // Second-to-last is STATE
            var state = tokens[tokens.Length - 2];
            // Third-to-last is CITY
            var city = tokens[tokens.Length - 3];

            // Everything before that is STREET
            var streetTokenCount = tokens.Length - 3;
            var streetTokens = new string[streetTokenCount];
            Array.Copy(tokens, 0, streetTokens, 0, streetTokenCount);
            var street = string.Join(" ", streetTokens);

            return (street, city, state, zip);
        }

        // Address line:
        // 9377 MANSFIELD RD                  SHREVEPORT      LA  711180000
        // We parse the whole line with RawLine and then split with basic string ops.
        private static readonly Parser<(string street, string city, string state, string zip)> AddressLine =
            RawLine.Select(ParseAddressLine);

        
        // RAC/W    SEX/M  EYE/Green    HAI/Brown     HGT/510      WGT/200
        // SOC/444-44-4444 DOB/19521005 ISSU/20220109 EXP/20280109
        // RESTRICTIONS/B         ENDORSEMENTS/NONE ELIG DATE/00000000
        // Parsed into a simple dictionary via non-regex helpers.
        private static readonly Parser<Dictionary<string, string>> KeyValueRunLine =
            RawLine.Select(ParseKeyValueRun);


        public static readonly Parser<License> Document =
        (
            from ignore1 in SkipLine
            from ignore2 in SkipLine
            from blanks1 in SkipLine  
            from oc in OlnClassLine
            from name in NameLine
            from addr in AddressLine
            from lineDemographics in KeyValueRunLine     // RAC/SEX/EYE/HAI/HGT/WGT
            from lineDates in KeyValueRunLine            // SOC/DOB/ISSU/EXP
            from ignore3 in SkipLine                     // RESTRICTIONS/ENDORSEMENTS/ELIG DATE
            from ignore4 in SkipLine
            from blanks2 in BlankLines
            from ignore5 in SkipLine
            from blanks3 in BlankLines
            from ignore6 in SkipLine
            from blanks4 in BlankLines
            from rest in SkipLine.Many()
            
            select BuildResponse(                
                oc,
                name,
                addr,
                lineDemographics,
                lineDates
            )
        ).End();


        private static License BuildResponse(            
            (string oln, string cls) oc,
            (string last, string first, string middle) name,
            (string street, string city, string state, string zip) addr,
            Dictionary<string, string> demo,
            Dictionary<string, string> dates            
            )
        {
            return new License
            {                
                FirstName = name.first,
                LastName = name.last,
                MiddleName = name.middle,
                Race = Get(demo, "RAC"),
                Sex = Get(demo, "SEX"),
                DateOfBirth = ParseYyyyMMdd(Get(dates, "DOB")),
                Height = Get(demo, "HGT"),
                Weight = Get(demo, "WGT"),
                HairColor = Get(demo, "HAI"),
                EyeColor = Get(demo, "EYE"),
                OLN = oc.oln,
                LicenseClass = oc.cls,
                ExpirationDate = ParseYyyyMMdd(Get(dates, "EXP")),
                SSN = Get(dates, "SOC"),

                Address = addr.street,
                City = addr.city,
                State = addr.state,
                ZipCode = addr.zip
            };
        }
    }
}