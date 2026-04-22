using NUnit.Framework;
using Lab.Core;
using System;

namespace Lab.Tests
{
    [TestFixture]
    public class ColorParserTests
    {
        private IColorParser _parser;

        [SetUp]
        public void Setup()
        {
            _parser = new ColorParser(); // здесь важно, чтобы в каждой версии класс назывался ColorParser
        }

        [TestCase(0, 0, 0, "#000000")]
        [TestCase(255, 255, 255, "#FFFFFF")]
        [TestCase(255, 0, 0, "#FF0000")]
        [TestCase(0, 0, 255, "#0000FF")]
        [TestCase(10, 10, 10, "#0A0A0A")]
        public void RgbToHex_ValidInput_ReturnsExpectedString(int r, int g, int b, string expected)
        {
            var result = _parser.RgbToHex(r, g, b);
            Assert.That(result, Is.EqualTo(expected).IgnoreCase);
        }

        [Test]
        public void RgbToHex_OutOfRange_ShouldThrowException()
        {
            Assert.Catch<ArgumentException>(() => _parser.RgbToHex(-5, 0, 0));
            Assert.Catch<ArgumentException>(() => _parser.RgbToHex(300, 0, 0));
        }

        [TestCase("#000000", 0, 0, 0)]
        [TestCase("#ffffff", 255, 255, 255)]
        [TestCase("#FF0000", 255, 0, 0)]
        public void HexToRgb_ValidString_ReturnsRgbArray(string hex, int r, int g, int b)
        {
            var result = _parser.HexToRgb(hex);
            Assert.That(result, Is.EqualTo(new[] { r, g, b }));
        }

        [TestCase("#ZZZZZZ")]
        [TestCase("NotAColor")]
        [TestCase(null)]
        [TestCase("")]
        public void HexToRgb_InvalidInput_ShouldFail(string? invalidHex)
        {
            Assert.Catch<Exception>(() => _parser.HexToRgb(invalidHex!));
        }

        [TestCase("#000000", "Black")]
        [TestCase("#FFFFFF", "White")]
        [TestCase("#ff0000", "Red")]
        public void GetColorName_KnownColors_ReturnsCorrectName(string hex, string expectedName)
        {
            var result = _parser.GetColorName(hex);
            Assert.That(result, Is.EqualTo(expectedName).IgnoreCase);
        }

        [Test]
        public void GetColorName_UnknownColor_ReturnsDefaultValue()
        {
            var result = _parser.GetColorName("#123456");
            Assert.That(result, Is.EqualTo("Unknown").IgnoreCase);
        }
    }
}