using CsvHelper;
using CsvHelper.Configuration;
using Newtonsoft.Json;
using OfficeOpenXml;
using ProtoBuf;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Xml;
using System.Xml.Serialization;



namespace TianWeiToolsPro.Common.Files;

public static class FileHelper
{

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

    public static DataTable ReadFromCsv(string fileName)
    {
        if (!File.Exists(fileName))
        {
            return null;
        }
        DataTable dataTable = new();
        StreamReader streamReader = new(fileName);
        bool flag = true;
        while (true)
        {
            string text = streamReader.ReadLine();
            if (text == null)
            {
                break;
            }

            string[] array = text.Split([',']);
            if (flag)
            {
                string[] array2 = array;
                foreach (string columnName in array2)
                {
                    dataTable.Columns.Add(columnName);
                }

                flag = false;
            }
            else if (dataTable.Columns.Count == array.Length)
            {
                DataRowCollection rows = dataTable.Rows;
                object[] values = array;
                rows.Add(values);
            }
            Thread.Sleep(0);
        }
        return dataTable;
    }

    public static void WriteToCsv(this DataTable table, string filePath, string fileName)
    {

        if (!Directory.Exists(filePath))
        {
            Directory.CreateDirectory(filePath);
        }

        if (File.Exists(fileName))
        {
            File.SetAttributes(fileName, FileAttributes.Normal);
        }

        int count = table.Columns.Count;

        StringBuilder stringBuilder = new();
        for (int i = 0; i < count; i++)
        {
            if (i == count - 1)
            {
                stringBuilder.AppendLine(table.Columns[i].ColumnName);
            }
            else
            {
                stringBuilder.Append(table.Columns[i].ColumnName + ",");
            }
        }
        foreach (DataRow row in table.Rows)
        {
            for (int j = 0; j < count; j++)
            {
                if (j == count - 1)
                {
                    stringBuilder.AppendLine(row[j].ToString());
                }
                else
                {
                    stringBuilder.Append(row[j]?.ToString() + ",");
                }
            }
        }

        using StreamWriter streamWriter = new(fileName, false);
        streamWriter.Write(stringBuilder.ToString());
        stringBuilder.Clear();
        stringBuilder = null;
        streamWriter.Close();
        File.SetAttributes(fileName, FileAttributes.ReadOnly);

    }

    public static void WriteToCsv(this DataTable table, string fileName)
    {

        if (File.Exists(fileName))
        {
            File.SetAttributes(fileName, FileAttributes.Normal);
        }

        int count = table.Columns.Count;

        StringBuilder stringBuilder = new();
        for (int i = 0; i < count; i++)
        {
            if (i == count - 1)
            {
                stringBuilder.AppendLine(table.Columns[i].ColumnName);
            }
            else
            {
                stringBuilder.Append(table.Columns[i].ColumnName + ",");
            }
        }
        foreach (DataRow row in table.Rows)
        {
            for (int j = 0; j < count; j++)
            {
                if (j == count - 1)
                {
                    stringBuilder.AppendLine(row[j].ToString());
                }
                else
                {
                    stringBuilder.Append(row[j]?.ToString() + ",");
                }
            }
        }

        using StreamWriter streamWriter = new(fileName, false);
        streamWriter.Write(stringBuilder.ToString());
        stringBuilder.Clear();
        stringBuilder = null;
        streamWriter.Close();
        File.SetAttributes(fileName, FileAttributes.ReadOnly);

    }

    public static void AppendToCsv(this DataTable table, string fileName, bool AppendLine = false)
    {
        if (File.Exists(fileName))
        {
            File.SetAttributes(fileName, FileAttributes.Normal);
        }

        int count = table.Columns.Count;

        StringBuilder stringBuilder = new();
        if (AppendLine)
        {
            stringBuilder.AppendLine();
        }
        foreach (DataRow row in table.Rows)
        {
            for (int i = 0; i < count; i++)
            {
                if (i == count - 1)
                {
                    stringBuilder.AppendLine(row[i]?.ToString() ?? "");
                }
                else
                {
                    stringBuilder.Append(row[i]?.ToString() + ",");
                }
            }
        }

        using StreamWriter streamWriter = new(fileName, true);
        streamWriter.Write(stringBuilder.ToString());
        stringBuilder.Clear();
        stringBuilder = null;
        streamWriter.Close();
        File.SetAttributes(fileName, FileAttributes.ReadOnly);

    }

    public static List<T> ReadFromCsv<T>(string fileName)
    {
        if (!File.Exists(fileName))
        {
            return null;
        }
        using StreamReader streamReader = new(fileName);
        using CsvReader csvReader = new(streamReader, CultureInfo.InvariantCulture);
        var list = csvReader.GetRecords<T>().ToList();
        return list;
    }


    public static bool WriteToCsv<T>(this IEnumerable<T> records, string filePath, string fileName)
    {
        if (records == null || records.Any() == false)
        {
            return false;
        }

        if (!Directory.Exists(filePath))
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

        if (File.Exists(fileName))
        {
            File.SetAttributes(fileName, FileAttributes.Normal);
        }

        using StreamWriter streamWriter = new(fileName);
        using CsvWriter csvWriter = new(streamWriter, CultureInfo.InvariantCulture);
        csvWriter.WriteRecords(records);
        File.SetAttributes(fileName, FileAttributes.ReadOnly);
        return true;
    }

    public static bool AppendToCsv<T>(this IEnumerable<T> records, string fileName)
    {
        if (records == null || records.Any() == false)
        {
            return false;
        }

        if (File.Exists(fileName))
        {
            File.SetAttributes(fileName, FileAttributes.Normal);
        }

        // Append to the file.
        CsvConfiguration config = new(CultureInfo.InvariantCulture)
        {
            // Don't write the header again.
            HasHeaderRecord = false,
        };
        using Stream stream = File.Open(fileName, FileMode.Append);
        using StreamWriter streamWriter = new(stream);
        using CsvWriter csvWriter = new(streamWriter, config);
        csvWriter.WriteRecords(records);
        File.SetAttributes(fileName, FileAttributes.ReadOnly);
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
        //获取worksheet的行数
        int rows = worksheet.Dimension.End.Row;
        //获取worksheet的列数
        int cols = worksheet.Dimension.End.Column;
        if (rows == 0 || cols == 0)
        {
            return null;
        }
        DataTable dt = new(worksheet.Name);
        //第headerRowNumber行设置为datatable的标题
        for (int j = 1; j <= cols; j++)
        {
            dt.Columns.Add(worksheet.Cells[headerRow, j].Value.ToString());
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
            File.SetAttributes(fileName, FileAttributes.ReadOnly);
        }
    }

    public static bool AppendDataToExcel(this DataTable dt, string fileName)
    {

        FileInfo fileInfo = new(fileName);
        if (fileInfo.IsReadOnly)
        {
            File.SetAttributes(fileName, FileAttributes.Normal);
        }

        using ExcelPackage excelPackage = new(fileInfo);
        ExcelWorksheet excelWorksheet = excelPackage.Workbook.Worksheets[dt.TableName];
        if (excelWorksheet == null)
        {
            return false;
        }
        int row = excelWorksheet.Dimension.End.Row;
        excelWorksheet.Cells[row + 1, 1].LoadFromDataTable(dt, PrintHeaders: false);
        excelPackage.Save();
        if (fileInfo.IsReadOnly)
        {
            File.SetAttributes(fileName, FileAttributes.ReadOnly);
        }
        return true;
    }

    public static void WriteToExcel(this DataSet ds, string filePath, string fileName)
    {
        if (!string.IsNullOrEmpty(filePath) && !Directory.Exists(filePath))
        {
            Directory.CreateDirectory(filePath);
        }

        if (File.Exists(fileName))
        {
            File.SetAttributes(fileName, FileAttributes.Normal);
        }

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
        File.SetAttributes(fileName, FileAttributes.ReadOnly);

    }

    public static bool AppendDataToExcel(this DataSet ds, string fileName)
    {
        File.SetAttributes(fileName, FileAttributes.Normal);
        FileInfo fileInfo = new(fileName);
        using ExcelPackage excelPackage = new(fileInfo);
        foreach (DataTable dt in ds.Tables)
        {
            if (!string.IsNullOrEmpty(dt.TableName) || dt.Columns.Count != 0)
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
            excelPackage.SaveAs(fileInfo);
        }
        File.SetAttributes(fileName, FileAttributes.ReadOnly);
        return true;
    }


    #endregion

    #region Xml Bin File Operation


    /// <summary> Xml序列化对象到文件 </summary>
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
            Indent = true,//定义xml格式，自动创建新的行
            Encoding = Encoding.UTF8,//编码格式
        };

        //创建一个保存数据到xml文档的流
        var writer = XmlWriter.Create(fileName, writerSetting);
        XmlSerializer xser = new(typeof(T));  //实例化序列化对象
        xser.Serialize(writer, obj);  //序列化对象到xml文档
        writer.Close();
        writer.Dispose();
        return true;
    }

    /// <summary> Xml序列化对象到文件 </summary>
    public static bool WriteToXml<T>(T obj, string fileName)
    {
        if (!File.Exists(fileName))
        {
            File.Create(fileName).Dispose();
        }

        XmlWriterSettings writerSetting = new()
        {
            Indent = true,//定义xml格式，自动创建新的行
            Encoding = Encoding.UTF8,//编码格式
        };

        //创建一个保存数据到xml文档的流
        var writer = XmlWriter.Create(fileName, writerSetting);
        XmlSerializer xser = new(typeof(T));  //实例化序列化对象
        xser.Serialize(writer, obj);  //序列化对象到xml文档
        writer.Close();
        writer.Dispose();
        return true;

    }

    /// <summary> 从文件数据反序列化对象 </summary>
    public static T ReadFromXml<T>(string fileName)
    {
        string xmlString = File.ReadAllText(fileName);
        if (string.IsNullOrEmpty(xmlString))
        {
            return default;
        }
        using MemoryStream stream = new(Encoding.UTF8.GetBytes(xmlString));
        Type type = typeof(T);
        XmlSerializer serializer = new(type);
        return serializer == null ? default : (T)serializer.Deserialize(stream);

    }



    public static bool WriteToBin<T>(T obj, string fileName)
    {
        using FileStream stream = new(fileName, FileMode.Open, FileAccess.ReadWrite);
        BinaryFormatter formatter = new();
        //序列化成流
        formatter.Serialize(stream, obj);
        //反序列化成对象
        stream.Close();
        return true;
    }

    public static T ReadFromBin<T>(string fileName)
    {
        using FileStream stream = new(fileName, FileMode.Open, FileAccess.Read);
        if (stream.Length == 0)
        {
            return default;
        }
        BinaryFormatter formatter = new();
        stream.Seek(0, SeekOrigin.Begin);
        //反序列化成对象
        var retObj = (T)formatter.Deserialize(stream);
        stream.Close();
        return retObj;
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

        string jsonStr = File.ReadAllText(fileName);
        List<T> list = JsonConvert.DeserializeObject<List<T>>(jsonStr);
        return list;
    }

    public static void WriteToJson<T>(this List<T> records, string fileName)
    {
        if (!File.Exists(fileName))
        {
            return;
        }
        string jsonStr = JsonConvert.SerializeObject(records);
        File.WriteAllText(fileName, jsonStr);
    }

    #endregion
}
