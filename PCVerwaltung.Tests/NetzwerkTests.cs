using PCVerwaltung.Classes;
using Xunit;
using System.Collections.Generic;

namespace PCVerwaltung.Tests
{
    public class NetzwerkTests
    {
        [Fact]
        public void Konstruktor_UngueltigeIP_WirftArgumentException()
        {
            Assert.Throws<ArgumentException>(() => new Netzwerk("abc", 24));
        }

        [Fact]
        public void Konstruktor_IPMitObergrenze_WirftArgumentException()
        {
            Assert.Throws<ArgumentException>(() => new Netzwerk("300.1.1.1", 24));
        }

        [Fact]
        public void Konstruktor_Praefix31_WirftArgumentException()
        {
            Assert.Throws<ArgumentException>(() => new Netzwerk("192.168.0.1", 31));
        }

        [Fact]
        public void Konstruktor_Praefix7_WirftArgumentException()
        {
            Assert.Throws<ArgumentException>(() => new Netzwerk("192.168.0.1", 7));
        }

        [Fact]
        public void Konstruktor_RouterAufNetzadresse_WirftArgumentException()
        {
            Assert.Throws<ArgumentException>(() => new Netzwerk("192.168.0.0", 24));
        }

        [Fact]
        public void Konstruktor_RouterAufBroadcast_WirftArgumentException()
        {
            Assert.Throws<ArgumentException>(() => new Netzwerk("192.168.0.255", 24));
        }

        [Fact]
        public void AdressenVergeben_192_168_0_1_24_3PCs_GibtAdressenZurueck()
        {
            var netzwerk = new Netzwerk("192.168.0.1", 24);
            var adressen = netzwerk.AdressenVergeben(3);

            Assert.Equal(3, adressen.Count);
            Assert.Equal("192.168.0.2", adressen[0]);
            Assert.Equal("192.168.0.3", adressen[1]);
            Assert.Equal("192.168.0.4", adressen[2]);
        }

        [Fact]
        public void AdressenVergeben_10_0_0_254_24_2PCs_WirftArgumentException()
        {
            var netzwerk = new Netzwerk("10.0.0.254", 24);
            Assert.Throws<ArgumentException>(() => netzwerk.AdressenVergeben(2));
        }

        [Fact]
        public void AdressenVergeben_192_168_1_1_30_1PC_GibtAdresseZurueck()
        {
            var netzwerk = new Netzwerk("192.168.1.1", 30);
            var adressen = netzwerk.AdressenVergeben(1);

            Assert.Single(adressen);
            Assert.Equal("192.168.1.2", adressen[0]);
        }

        [Fact]
        public void AdressenVergeben_192_168_1_1_30_2PCs_WirftArgumentException()
        {
            var netzwerk = new Netzwerk("192.168.1.1", 30);
            Assert.Throws<ArgumentException>(() => netzwerk.AdressenVergeben(2));
        }
    }
}
