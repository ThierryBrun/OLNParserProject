using Sprache;
using Newtonsoft.Json;

namespace OLNParserTestProject
{  
    public class Program
    {
        public static string LoadFromFile(string filePath)
        {   
            if (!File.Exists(filePath))
            {
                Console.WriteLine($"File not found: {filePath}");
                return string.Empty;
            }
            
            return File.ReadAllText(filePath);                 
        }

        public static void Main()
        {
            Console.WriteLine("Driver License Parser using Sprache");
            Console.WriteLine("-----------------------------------");
            Console.WriteLine();

            string rawLicense = Program.LoadFromFile(".\\Input\\OLN Response - Sanitized - Parse This File.txt");
            if (string.IsNullOrWhiteSpace(rawLicense))
            {
                Console.WriteLine("No data to parse. Exiting.");
                return;
            }

            try
            {
                var result = DriverLicenseParser.Document.Parse(rawLicense);

                Console.WriteLine("Parsed object:");
                Console.WriteLine("--------------------");

                string json = JsonConvert.SerializeObject(result, Formatting.Indented);
                Console.WriteLine(json);                             
            }
            catch (ParseException ex)
            {
                Console.WriteLine("Parsing failed:");
                Console.WriteLine(ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("An unexpected error occurred:");
                Console.WriteLine(ex.InnerException);
            }
        }
    }
}
