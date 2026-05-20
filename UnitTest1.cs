namespace Selenium_CSharp
{
    public class Tests
    {
        [SetUp]
        public void Setup()
        {
            TestContext.Progress.WriteLine("Setting up the test environment...");
        }

        [Test]
        public void Test1()
        {
            Assert.Pass();
            TestContext.Progress.WriteLine("This is Test 1");
        }

        [Test]
        public void Test2()
        {
            Assert.Pass();
            TestContext.Progress.WriteLine("This is Test 2");
        }

        [TearDown]
        public void TearDown()
        {
            TestContext.Progress.WriteLine("Tearing down the test environment...");
        }
    }
}
