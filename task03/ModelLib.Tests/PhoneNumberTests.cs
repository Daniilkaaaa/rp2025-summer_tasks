using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModelLib.Tests
{
    public class PhoneNumberTests
    {
        public static TheoryData<string, string, string> ConstructorParsesCorrectlyData => new()
        {
            { "+7 (8362) 45-02-72", "+78362450272", "" },
            { "7 (8362) 45-02-72", "+78362450272", "" },
            { "8 (8362) 45-02-72", "+88362450272", "" },
            { "1-234-567-8901 x1234", "+12345678901", "1234" },
            { "+1 (555) 123-4567 ext789", "+15551234567", "789" },
            { "1234567890", "+1234567890", "" },
        };

        public static TheoryData<string> ConstructorInvalidFormatData => new()
        {
            { "" },
            { "abc" },
            { "+" },
            { "+x123" },
            { "invalid" },
            { "   " },
            { null! },
        };

        public static TheoryData<string, string> ToStringData => new()
        {
            { "+7 (123) 456-7890", "+71234567890" },
            { "123x456", "+123x456" },
            { "+1 (555) 123-4567 ext789", "+15551234567x789" },
            { "7 (8362) 45-02-72", "+78362450272" },
            { "1234567890", "+1234567890" },
        };

        [Theory]
        [MemberData(nameof(ConstructorParsesCorrectlyData))]
        public void Constructor_ParsesCorrectly(string input, string expectedNumber, string expectedExt)
        {
            PhoneNumber phone = new PhoneNumber(input);

            Assert.Equal(expectedNumber, phone.Number);
            Assert.Equal(expectedExt, phone.Ext);
        }

        [Theory]
        [MemberData(nameof(ConstructorInvalidFormatData))]
        public void Constructor_InvalidFormat_ThrowsException(string input)
        {
            Assert.Throws<ArgumentException>(() => new PhoneNumber(input));
        }

        [Theory]
        [MemberData(nameof(ToStringData))]
        public void ToString_ReturnsCorrectFormat(string input, string expected)
        {
            PhoneNumber phone = new PhoneNumber(input);
            Assert.Equal(expected, phone.ToString());
        }
    }
}