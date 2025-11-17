using CsvHelper;
using CsvHelper.Configuration;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace Rogue.Web.Helpers
{
    public static class ExportCsvHelper
    {
        /// <summary>
        /// Converts a collection of objects to a CSV-formatted byte array.
        /// </summary>
        /// <typeparam name="T">The type of objects in the collection.</typeparam>
        /// <param name="list">The collection of objects to be converted to CSV format.</param>
        /// <returns>A byte array representing the CSV-formatted data.</returns>
        /// <remarks>
        /// This method uses the CsvHelper library to convert the collection of objects into a CSV format. The CSV configuration is set to include a header record. The method writes the CSV data to a memory stream and then converts it to a byte array.
        /// </remarks>
        public static byte[] ConvertToCSV<T>(IEnumerable<T> list)
        {
            CsvConfiguration csvConfig = new CsvConfiguration(CultureInfo.CurrentCulture)
            {
                HasHeaderRecord = true,
            };
            byte[] result;
            using (var memoryStream = new MemoryStream())
            {
                using (var streamWriter = new StreamWriter(memoryStream))
                {
                    using (var csvWriter = new CsvWriter(streamWriter, csvConfig))
                    {
                        csvWriter.WriteRecords(list);
                        streamWriter.Flush();
                        result = memoryStream.ToArray();
                    }
                }
            }
            return result;
        }
    }
}
