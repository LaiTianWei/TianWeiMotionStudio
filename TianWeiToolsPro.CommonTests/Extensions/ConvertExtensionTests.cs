using Xunit;
using Assert = Xunit.Assert;

namespace TianWeiToolsPro.Common.Extensions.Tests;

public class ConvertExtensionTests
{
    [Fact()]
    public void SwitchBytesTest()
    {
        var bytes = new byte[] { 0x01, 0x02, 0x03, 0x04 };
        var switched = bytes.SwitchBytes();
        var expected = new byte[] { 0x02, 0x01, 0x04, 0x03 };
        Assert.Equal(expected, switched);

        bytes = [0x01, 0x02, 0x03];
        switched = bytes.SwitchBytes();
        Assert.Equal(bytes, switched);

        bytes = [0x01];
        switched = bytes.SwitchBytes();
        Assert.Equal(bytes, switched);

        bytes = [];
        switched = bytes.SwitchBytes();
        Assert.Equal(bytes, switched);

        bytes = [0x01, 0x02, 0x03, 0x04, 0x05, 0x06];
        switched = bytes.SwitchBytes(3);
        expected = [0x03, 0x02, 0x01, 0x06, 0x05, 0x04];
        Assert.Equal(expected, switched);

    }
}