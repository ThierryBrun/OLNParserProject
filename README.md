# OLN (Operator License Number) Driver's License Parser

## Description of Utility

C# console parser uses the Sprache library to parse structured driver's license data from a text format into a JSON object.

## Project Structure

- **/Parsers**: Parsing logic.
- **/Models**: DTOs/model classes.
- **/Input**: Contains sample OLN response input.

## Getting Started

1. Clone or open this project in your IDE.
2. Install the Sprache NuGet package:
   ```
   dotnet add package Sprache
   ```
3. Open the file in `/Input/OLN Response - Sanitized.txt` to see example data to be parsed.
4. Field structure shown in `Example License Data Fields.txt` is reference output.
5. Extracts all relevant fields and serialize them as JSON.

## Outputs

- utility specifically loads sample data file. 
- produces the parsed result to console. 


