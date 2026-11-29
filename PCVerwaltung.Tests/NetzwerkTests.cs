using PCVerwaltung.Classes;
using Xunit;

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

        [Fact]
        public void AdressenVergeben_KuerzeIPWirdAbgelehnt()
        {
            Assert.Throws<ArgumentException>(() => new Netzwerk("10.1", 24));
        }

        [Fact]
        public void AdressenVergeben_ZuKurzeIPWirdAbgelehnt()
        {
            Assert.Throws<ArgumentException>(() => new Netzwerk("1", 24));
        }

        [Fact]
        public void AdressenVergeben_IPMitLeerzeichenWirdGeparst()
        {
            var netzwerk = new Netzwerk(" 192.168.0.1 ", 24);
            Assert.Equal("192.168.0.1", netzwerk.RouterAdresse);
        }

        [Fact]
        public void AdressenVergeben_10_0_0_253_24_1PC_Gibt_10_0_0_254()
        {
            var netzwerk = new Netzwerk("10.0.0.253", 24);
            var addresses = netzwerk.AdressenVergeben(1);
            Assert.Equal(new[] { "10.0.0.254" }, addresses);
        }

        [Fact]
        public void AdressenVergeben_Praefix8_Accepted()
        {
            var netzwerk = new Netzwerk("10.0.0.1", 8);
        }

        [Fact]
        public void AdressenVergeben_Praefix30_Accepted()
        {
            var netzwerk = new Netzwerk("192.168.1.1", 30);
        }

        [Fact]
        public void AdressenVergeben_UngueltigeIPsWerfenArgumentException()
        {
            Assert.Throws<ArgumentException>(() => new Netzwerk("::1", 24));
            Assert.Throws<ArgumentException>(() => new Netzwerk("", 24));
            Assert.Throws<ArgumentException>(() => new Netzwerk(null!, 24));
        }

        [Fact]
        public void AdressenVergeben_NegativeAnzahlWerfenArgumentException()
        {
            var netzwerk = new Netzwerk("192.168.0.1", 24);
            Assert.Throws<ArgumentException>(() => netzwerk.AdressenVergeben(0));
            Assert.Throws<ArgumentException>(() => netzwerk.AdressenVergeben(-1));
        }

        [Fact]
        public void AdressenVergeben_192_168_0_100_24_2PCs_Gibt_101_102()
        {
            var netzwerk = new Netzwerk("192.168.0.100", 24);
            var addresses = netzwerk.AdressenVergeben(2);
            Assert.Equal(new[] { "192.168.0.101", "192.168.0.102" }, addresses);
        }

        [Fact]
        public void AdressenVergeben_192_168_0_254_23_2PCs_Gibt_255_1_0()
        {
            var netzwerk = new Netzwerk("192.168.0.254", 23);
            var addresses = netzwerk.AdressenVergeben(2);
            Assert.Equal(new[] { "192.168.0.255", "192.168.1.0" }, addresses);
        }

        [Fact]
        public void Netzwerk_Praefix24_GibtKorrekteNetzUndBroadcast()
        {
            var netzwerk = new Netzwerk("192.168.0.1", 24);
            Assert.Equal("192.168.0.0", netzwerk.Netz);
            Assert.Equal("192.168.0.255", netzwerk.Broadcast);
        }

        [Fact]
        public void Netzwerk_ToString_GibtRouterPraefixZurueck()
        {
            var netzwerk = new Netzwerk("192.168.0.1", 24);
            Assert.Equal("192.168.0.1/24", netzwerk.ToString());
        }
    }
}
