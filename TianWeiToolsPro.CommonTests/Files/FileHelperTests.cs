namespace TianWeiToolsPro.Common.Files.Tests;

[TestClass()]
public class FileHelperTests
{

    class Person
    {
        public string Name { get; set; }
        public int Age { get; set; }

        public Person()
        {

        }

        public Person(string name, int age)
        {
            Name = name;
            Age = age;
        }
    }


    [TestMethod()]
    public void WriteToJsonTest()
    {
        List<string> list = ["1", "2", "3"];
        FileHelper.WriteToJson(list, "test.json");
        var readList = FileHelper.ReadFromJson<string>("test.json");
        File.Delete("test.json");
        bool areEqual = list.SequenceEqual(readList);
        Assert.IsTrue(areEqual);
    }

    [TestMethod()]
    public void ToDataTableTest()
    {

        var list = new List<Person>
        {
            new ( "Alice", 30 ),
            new ( "Bob", 25 )
        };

        var dataTable = FileHelper.ToDataTable(list);
        Assert.IsNotNull(dataTable);
        Assert.AreEqual(2, dataTable.Rows.Count);
        Assert.AreEqual("Alice", dataTable.Rows[0]["Name"]);
        Assert.AreEqual(30, dataTable.Rows[0]["Age"]);
        Assert.AreEqual("Bob", dataTable.Rows[1]["Name"]);
        Assert.AreEqual(25, dataTable.Rows[1]["Age"]);
    }
}