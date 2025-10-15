using CsvHelper;
using CsvHelper.Configuration;
using OfficeOpenXml;
using ProtoBuf;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.Text;
using System.Xml;
using System.Xml.Serialization;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Encodings.Web;

namespace TianWeiToolsPro.Common.Files;

public static class FileHelper
{
    // 统一的 JSON 序列化配置：大小写不敏感、写入中文不转义、忽略 null
    private static readonly JsonSerializerOptions s_jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        WriteIndented = false,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    static FileHelper()
    {
        ExcelPackage.License.SetNonCommercialOrganization("TianWeiNet");
    }

    #region Csv File Operation

    public static DataTable ToDataTable<T>(this IEnumerable<T> data)
    {
        PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(typeof(T));
        DataTable dataTable = new();
        for (int i = 0; i < properties.Count; i++)
        {
            PropertyDescriptor propertyDescriptor = properties[i];
            dataTable.Columns.Add(propertyDescriptor.Name, propertyDescriptor.PropertyType);
        }

        object[] array = new object[properties.Count];
        foreach (T datum in data)
        {
            for (int j = 0; j < array.Length; j++)
            {
                if (properties[j] != null)
                {
                    array[j] = properties[j].GetValue(datum);
                }
            }
            dataTable.Rows.Add(array);
        }

        return dataTable;
    }

    // 使用 CsvHelper 正确解析 CSV（支持引号、转义、换行），并自动释放资源
    public static DataTable ReadFromCsv(string fileName)
    {
        if (!File.Exists(fileName))
        {
            return null;
        }

        using var reader = new StreamReader(fileName, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
        using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);
        using var dataReader = new CsvDataReader(csv);
        DataTable dt = new();
        dt.Load(dataReader);
        return dt;
    }

    // 使用 CsvHelper 写入（自动处理转义）；UTF8 BOM 便于 Excel 打开中文
    public static void WriteToCsv(this DataTable table, string filePath, string fileName)
    {
        if (!string.IsNullOrEmpty(filePath) && !Directory.Exists(filePath))
        {
            Directory.CreateDirectory(filePath);
        }

        RemoveReadOnlyIfExists(fileName);

        using var writer = new StreamWriter(fileName, append: false, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
        using var csv = new CsvWriter(writer, CultureInfo.InvariantCulture);

        // header
        foreach (DataColumn col in table.Columns)
        {
            csv.WriteField(col.ColumnName);
        }
        csv.NextRecord();

        // rows
        int count = table.Columns.Count;
        foreach (DataRow row in table.Rows)
        {
            for (int j = 0; j < count; j++)
            {
                csv.WriteField(row[j]);
            }
            csv.NextRecord();
        }

        AddReadOnlyIfExists(fileName);
    }

    // 使用 CsvHelper 写入（自动处理转义）；UTF8 BOM 便于 Excel 打开中文
    public static void WriteToCsv(this DataTable table, string fileName)
    {
        RemoveReadOnlyIfExists(fileName);

        using var writer = new StreamWriter(fileName, append: false, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
        using var csv = new CsvWriter(writer, CultureInfo.InvariantCulture);

        foreach (DataColumn col in table.Columns)
        {
            csv.WriteField(col.ColumnName);
        }
        csv.NextRecord();

        int count = table.Columns.Count;
        foreach (DataRow row in table.Rows)
        {
            for (int j = 0; j < count; j++)
            {
                csv.WriteField(row[j]);
            }
            csv.NextRecord();
        }

        AddReadOnlyIfExists(fileName);
    }

    public static void AppendToCsv(this DataTable table, string fileName, bool AppendLine = false)
    {
        RemoveReadOnlyIfExists(fileName);

        var config = new CsvConfiguration(CultureInfo.InvariantCulture) { HasHeaderRecord = false };
        using var writer = new StreamWriter(fileName, append: true, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
        if (AppendLine)
        {
            writer.WriteLine();
        }

        using var csv = new CsvWriter(writer, config);

        int count = table.Columns.Count;
        foreach (DataRow row in table.Rows)
        {
            for (int i = 0; i < count; i++)
            {
                csv.WriteField(row[i]);
            }
            csv.NextRecord();
        }

        AddReadOnlyIfExists(fileName);
    }

    public static List<T> ReadFromCsv<T>(string fileName)
    {
        if (!File.Exists(fileName))
        {
            return null;
        }
        using var streamReader = new StreamReader(fileName, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
        using var csvReader = new CsvReader(streamReader, CultureInfo.InvariantCulture);
        return csvReader.GetRecords<T>().ToList();
    }

    public static bool WriteToCsv<T>(this IEnumerable<T> records, string filePath, string fileName)
    {
        if (records == null || records.Any() == false)
        {
            return false;
        }

        if (!string.IsNullOrEmpty(filePath) && !Directory.Exists(filePath))
        {
            Directory.CreateDirectory(filePath);
        }
        return WriteToCsv(records, fileName);
    }

    public static bool WriteToCsv<T>(this IEnumerable<T> records, string fileName)
    {
        if (records == null || records.Any() == false)
        {
            return false;
        }

        RemoveReadOnlyIfExists(fileName);

        using var writer = new StreamWriter(fileName, append: false, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
        using var csvWriter = new CsvWriter(writer, CultureInfo.InvariantCulture);
        csvWriter.WriteRecords(records);

        AddReadOnlyIfExists(fileName);
        return true;
    }

    public static bool AppendToCsv<T>(this IEnumerable<T> records, string fileName)
    {
        if (records == null || records.Any() == false)
        {
            return false;
        }

        RemoveReadOnlyIfExists(fileName);

        var config = new CsvConfiguration(CultureInfo.InvariantCulture) { HasHeaderRecord = false };
        using var writer = new StreamWriter(fileName, append: true, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
        using var csvWriter = new CsvWriter(writer, config);
        csvWriter.WriteRecords(records);

        AddReadOnlyIfExists(fileName);
        return true;
    }

    #endregion

    #region Excel File Operation

    public static DataTable ReadFromExcel(string fileName, int headerRow = 1, string sheetName = null, string passWord = null)
    {
        if (!File.Exists(fileName))
        {
            return null;
        }
        FileInfo newFile = new(fileName);
        ExcelPackage excelPackage = (!string.IsNullOrEmpty(passWord)) ? new ExcelPackage(newFile, passWord) : new ExcelPackage(newFile);
        using (excelPackage)
        {
            ExcelWorksheet excelWorksheet = string.IsNullOrEmpty(sheetName) ? excelPackage.Workbook.Worksheets[0] : excelPackage.Workbook.Worksheets[sheetName];
            return (excelWorksheet == null) ? null : WorksheetToTable(excelWorksheet, headerRow);
        }
    }

    private static DataTable WorksheetToTable(ExcelWorksheet worksheet, int headerRow = 1)
    {
        int rows = worksheet.Dimension.End.Row;
        int cols = worksheet.Dimension.End.Column;
        if (rows == 0 || cols == 0)
        {
            return null;
        }

        DataTable dt = new(worksheet.Name);
        for (int j = 1; j <= cols; j++)
        {
            // 使用 .Text 防止 Null 引发异常
            var header = worksheet.Cells[headerRow, j].Text;
            if (string.IsNullOrWhiteSpace(header))
            {
                header = $"Column{j}";
            }

            dt.Columns.Add(header);
        }

        for (int i = headerRow + 1; i <= rows; i++)
        {
            DataRow dr = dt.Rows.Add();
            for (int j = 1; j <= cols; j++)
            {
                dr[j - 1] = worksheet.Cells[i, j].Value;
            }
        }
        return dt;
    }

    public static void WriteToExcel(this DataTable dt, string filePath, string fileName, bool isReadOnly = true, string passWord = null)
    {
        if (!string.IsNullOrEmpty(filePath) && !Directory.Exists(filePath))
        {
            Directory.CreateDirectory(filePath);
        }

        RemoveReadOnlyIfExists(fileName);

        FileInfo fileInfo = new(fileName);
        using (ExcelPackage excelPackage = new(fileInfo))
        {
            ExcelWorksheet excelWorksheet = excelPackage.Workbook.Worksheets.Add(dt.TableName);
            excelWorksheet.Cells["A1"].LoadFromDataTable(dt, true);
            if (!string.IsNullOrEmpty(passWord))
            {
                excelPackage.SaveAs(fileInfo, passWord);
            }
            else
            {
                excelPackage.SaveAs(fileInfo);
            }
        }
        if (isReadOnly)
        {
            AddReadOnlyIfExists(fileName);
        }
    }

    public static bool AppendDataToExcel(this DataTable dt, string fileName)
    {
        FileInfo fileInfo = new(fileName);
        bool wasReadOnly = fileInfo.Exists && fileInfo.IsReadOnly;
        if (wasReadOnly)
        {
            RemoveReadOnlyIfExists(fileName);
        }

        using ExcelPackage excelPackage = new(fileInfo);
        ExcelWorksheet excelWorksheet = excelPackage.Workbook.Worksheets[dt.TableName];
        if (excelWorksheet == null)
        {
            if (wasReadOnly)
            {
                AddReadOnlyIfExists(fileName);
            }

            return false;
        }
        int row = excelWorksheet.Dimension.End.Row;
        excelWorksheet.Cells[row + 1, 1].LoadFromDataTable(dt, PrintHeaders: false);
        excelPackage.Save();

        if (wasReadOnly)
        {
            AddReadOnlyIfExists(fileName);
        }
        return true;
    }

    public static void WriteToExcel(this DataSet ds, string filePath, string fileName)
    {
        if (!string.IsNullOrEmpty(filePath) && !Directory.Exists(filePath))
        {
            Directory.CreateDirectory(filePath);
        }

        RemoveReadOnlyIfExists(fileName);

        FileInfo fileInfo = new(fileName);
        using (ExcelPackage excelPackage = new(fileInfo))
        {
            foreach (DataTable dt in ds.Tables)
            {
                if (!string.IsNullOrEmpty(dt.TableName) && dt.Columns.Count != 0)
                {
                    ExcelWorksheet excelWorksheet = excelPackage.Workbook.Worksheets.Add(dt.TableName);
                    excelWorksheet.Cells["A1"].LoadFromDataTable(dt, true);
                }
            }
            if (excelPackage.Workbook.Worksheets.Count != 0)
            {
                excelPackage.SaveAs(fileInfo);
            }
        }
        AddReadOnlyIfExists(fileName);
    }

    public static bool AppendDataToExcel(this DataSet ds, string fileName)
    {
        RemoveReadOnlyIfExists(fileName);

        FileInfo fileInfo = new(fileName);
        using ExcelPackage excelPackage = new(fileInfo);
        foreach (DataTable dt in ds.Tables)
        {
            // 修正为 AND，避免空表/无列错误
            if (!string.IsNullOrEmpty(dt.TableName) && dt.Columns.Count != 0)
            {
                ExcelWorksheet excelWorksheet = excelPackage.Workbook.Worksheets[dt.TableName];
                if (excelWorksheet == null)
                {
                    continue;
                }

                int row = excelWorksheet.Dimension.End.Row;
                excelWorksheet.Cells[row + 1, 1].LoadFromDataTable(dt, PrintHeaders: false);
            }
        }
        if (excelPackage.Workbook.Worksheets.Count != 0)
        {
            excelPackage.Save(); // 追加使用 Save 即可
        }
        AddReadOnlyIfExists(fileName);
        return true;
    }

    #endregion

    #region Xml Bin File Operation

    public static bool WriteToXml<T>(T obj, string filePath, string fileName)
    {
        if (!Directory.Exists(filePath))
        {
            Directory.CreateDirectory(filePath);
        }
        if (!File.Exists(fileName))
        {
            File.Create(fileName).Dispose();
        }

        XmlWriterSettings writerSetting = new()
        {
            Indent = true,
            Encoding = Encoding.UTF8,
        };

        using var writer = XmlWriter.Create(fileName, writerSetting);
        XmlSerializer xser = new(typeof(T));
        xser.Serialize(writer, obj);
        return true;
    }

    public static bool WriteToXml<T>(T obj, string fileName)
    {
        if (!File.Exists(fileName))
        {
            File.Create(fileName).Dispose();
        }

        XmlWriterSettings writerSetting = new()
        {
            Indent = true,
            Encoding = Encoding.UTF8,
        };

        using var writer = XmlWriter.Create(fileName, writerSetting);
        XmlSerializer xser = new(typeof(T));
        xser.Serialize(writer, obj);
        return true;
    }

    public static T ReadFromXml<T>(string fileName)
    {
        string xmlString = File.ReadAllText(fileName, Encoding.UTF8);
        if (string.IsNullOrEmpty(xmlString))
        {
            return default;
        }
        using MemoryStream stream = new(Encoding.UTF8.GetBytes(xmlString));
        Type type = typeof(T);
        XmlSerializer serializer = new(type);
        return serializer == null ? default : (T)serializer.Deserialize(stream);
    }

    // 已用 System.Text.Json 替代原二进制，名称保留以兼容调用方
    public static bool WriteToBin<T>(T obj, string fileName)
    {
        var json = JsonSerializer.Serialize(obj, s_jsonOptions);
        File.WriteAllText(fileName, json, Encoding.UTF8);
        return true;
    }

    public static T ReadFromBin<T>(string fileName)
    {
        if (!File.Exists(fileName))
        {
            return default;
        }
        string json = File.ReadAllText(fileName, Encoding.UTF8);
        if (string.IsNullOrWhiteSpace(json))
        {
            return default;
        }
        return JsonSerializer.Deserialize<T>(json, s_jsonOptions);
    }

    #endregion

    #region ProtoBuf序列化

    public static void SaveByProtoBuf<T>(T obj, string fileName)
    {
        using var stream = new FileStream(fileName, FileMode.Create, FileAccess.Write, FileShare.ReadWrite);
        Serializer.Serialize(stream, obj);
    }

    public static T LoadByProtoBuf<T>(string fileName)
    {
        using var stream = new FileStream(fileName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        return Serializer.Deserialize<T>(stream);
    }

    #endregion

    #region Json序列化

    public static List<T> ReadFromJson<T>(string fileName)
    {
        if (!File.Exists(fileName))
        {
            return null;
        }

        string jsonStr = File.ReadAllText(fileName, Encoding.UTF8);
        if (string.IsNullOrWhiteSpace(jsonStr))
        {
            return [];
        }
        return JsonSerializer.Deserialize<List<T>>(jsonStr, s_jsonOptions);
    }

    public static void WriteToJson<T>(this List<T> records, string fileName)
    {
        // 不再要求文件必须存在；自动创建目录并写入
        var dir = Path.GetDirectoryName(fileName);
        if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
        {
            Directory.CreateDirectory(dir);
        }

        var jsonStr = JsonSerializer.Serialize(records, s_jsonOptions);
        File.WriteAllText(fileName, jsonStr, Encoding.UTF8);
    }

    #endregion

    // 辅助：只修改只读位，避免覆盖其它文件属性
    private static void RemoveReadOnlyIfExists(string fileName)
    {
        if (!File.Exists(fileName))
        {
            return;
        }

        var attrs = File.GetAttributes(fileName);
        if ((attrs & FileAttributes.ReadOnly) != 0)
        {
            File.SetAttributes(fileName, attrs & ~FileAttributes.ReadOnly);
        }
    }

    private static void AddReadOnlyIfExists(string fileName)
    {
        if (!File.Exists(fileName))
        {
            return;
        }

        var attrs = File.GetAttributes(fileName);
        if ((attrs & FileAttributes.ReadOnly) == 0)
        {
            File.SetAttributes(fileName, attrs | FileAttributes.ReadOnly);
        }
    }
}
