using System.Collections.ObjectModel;
using System.Threading.Tasks;
using PCVerwaltung.ViewModels;
using Xunit;

namespace PCVerwaltung.Tests.ViewModels
{
    public class IpAdressenViewModelTests
    {
        [Fact]
        public async Task Berechnen_MitGültigenWerten_ErstelltAdressenUndHatAdressenTrue()
        {
            // Arrange
            var vm = new IpAdressenViewModel();
            int messageCount = 0;
            vm.MeldungAnzeigen += (msg, title) => { messageCount++; return Task.CompletedTask; };

            vm.RouterAdresse = "192.168.0.1";
            vm.PraefixText = "24";
            vm.AnzahlText = "3";

            // Act
            await vm.BerechnenCommand.ExecuteAsync(null);

            // Assert
            Assert.Equal(new[] { "192.168.0.2", "192.168.0.3", "192.168.0.4" }, vm.Adressen);
            Assert.True(vm.HatAdressen);
            Assert.Equal(0, messageCount);
        }

        [Fact]
        public async Task Berechnen_MitUngültigerRouterAdresse_RuftMeldungAuf()
        {
            // Arrange
            var vm = new IpAdressenViewModel();
            int messageCount = 0;
            vm.MeldungAnzeigen += (msg, title) => { messageCount++; return Task.CompletedTask; };

            vm.RouterAdresse = "abc";

            // Act
            await vm.BerechnenCommand.ExecuteAsync(null);

            // Assert
            Assert.Empty(vm.Adressen);
            Assert.False(vm.HatAdressen);
            Assert.Equal(1, messageCount);
        }

        [Fact]
        public async Task Berechnen_MitUngültigemPraefix_RuftMeldungAuf()
        {
            // Arrange
            var vm = new IpAdressenViewModel();
            int messageCount = 0;
            vm.MeldungAnzeigen += (msg, title) => { messageCount++; return Task.CompletedTask; };

            vm.PraefixText = "x";

            // Act
            await vm.BerechnenCommand.ExecuteAsync(null);

            // Assert
            Assert.Equal(1, messageCount);
        }

        [Fact]
        public async Task Berechnen_MitUngültigerAnzahl_RuftMeldungAuf()
        {
            // Arrange
            var vm = new IpAdressenViewModel();
            int messageCount = 0;
            vm.MeldungAnzeigen += (msg, title) => { messageCount++; return Task.CompletedTask; };

            vm.AnzahlText = "x";

            // Act
            await vm.BerechnenCommand.ExecuteAsync(null);

            // Assert
            Assert.Equal(1, messageCount);
        }

        [Fact]
        public async Task Berechnen_MitAnzahlNull_RuftMeldungAuf()
        {
            // Arrange
            var vm = new IpAdressenViewModel();
            int messageCount = 0;
            vm.MeldungAnzeigen += (msg, title) => { messageCount++; return Task.CompletedTask; };

            vm.AnzahlText = "0";

            // Act
            await vm.BerechnenCommand.ExecuteAsync(null);

            // Assert
            Assert.Equal(1, messageCount);
        }

        [Fact]
        public async Task KopierenNachBerechnen_RuftKopierenAnfordernAuf()
        {
            // Arrange
            var vm = new IpAdressenViewModel();
            int messageCount = 0;
            vm.MeldungAnzeigen += (msg, title) => { messageCount++; return Task.CompletedTask; };

            string? capturedArgument = null;
            vm.KopierenAnfordern += arg => { capturedArgument = arg; return Task.CompletedTask; };

            vm.RouterAdresse = "192.168.0.1";
            vm.PraefixText = "24";
            vm.AnzahlText = "3";

            // Act
            await vm.BerechnenCommand.ExecuteAsync(null);
            await vm.KopierenCommand.ExecuteAsync(null);

            // Assert
            Assert.NotNull(capturedArgument);
            Assert.Equal("192.168.0.2" + Environment.NewLine + "192.168.0.3" + Environment.NewLine + "192.168.0.4", capturedArgument);
        }
    }
}
