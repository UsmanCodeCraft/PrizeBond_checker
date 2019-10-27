using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;

namespace Prizbo.Repositories.UnitTests
{
    [TestClass]
    class RepositoryTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            using (var sw = new StringWriter())
            {
                Assert.AreEqual("s", "s");
            }
        }
    }
}
