using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;

namespace Prizbo.MSTests
{
    [TestClass]
    public class UnitTest1
    {
        [TestMethod]
        public void TestMethod1()
        {
            using (var sw = new StringWriter())
            {
                Assert.AreEqual("s", "s");
            }
        }

        [TestMethod]
        public void TestGet()
        {
            var context = new DataContext();
            var repository = new PrizeBondDrawResultRepository(context);
            var prizeBondRepository = new PrizeBondRepository(context);

        }
    }
}
