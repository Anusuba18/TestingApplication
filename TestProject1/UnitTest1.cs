using CalculatorApp;
namespace TestProject1
{
    public class Tests
    {
        private Calculator _calculator;

        [SetUp]
        public void Setup()
        {
            _calculator = new Calculator();
        }

        [Test]
        public void ShouldCorrectSum()
        {
            var result = _calculator.Add(2, 3);
            Assert.That(result, Is.EqualTo(5));
        }

        [Test]
        public void ShouldCorrectSubtract()
        {
            var result = _calculator.Subtract(5, 2);
            Assert.That(result, Is.EqualTo(3));

        }
    }
}
