using Microsoft.VisualStudio.TestTools.UnitTesting;
using LolCLI_V3;

namespace LolCLI_V3.Tests
{
    [TestClass]
    public class HosTests
    {
        [TestMethod]
        public void ArmorLevel_Level10_Returns230()
        {
            Hos parzival = new Hos("Parzival;a mágányos Hős;Fighter;530,8;350;30");

            double result = parzival.ArmorLevel(10);

            Assert.AreEqual(230, result);
        }

        [TestMethod]
        public void ArmorLevel_Level1_Returns50()
        {
            Hos parzival = new Hos("Parzival;a mágányos Hős;Fighter;530,8;350;30");

            double result = parzival.ArmorLevel(1);

            Assert.AreEqual(50, result);
        }

        [TestMethod]
        public void ArmorLevel_Level5_Returns130()
        {
            Hos parzival = new Hos("Parzival;a mágányos Hős;Fighter;530,8;350;30");

            double result = parzival.ArmorLevel(5);

            Assert.AreEqual(130, result);
        }

        [TestMethod]
        public void ArmorLevel_Level18_Returns390()
        {
            Hos parzival = new Hos("Parzival;a mágányos Hős;Fighter;530,8;350;30");

            double result = parzival.ArmorLevel(18);

            Assert.AreEqual(390, result);
        }
    }
}