using System.Threading.Tasks;
using PCVerwaltung.ViewModels;
using Xunit;

namespace PCVerwaltung.Tests.ViewModels
{
    public class MainViewModelTests
    {
        private readonly MainViewModel _sut;
        private readonly Func<Ansicht, object> _factory = a => a;

        public MainViewModelTests()
        {
            _sut = new MainViewModel(_factory);
        }

        [Fact]
        public void StartIstAnsichtStart()
        {
            // Act & Assert
            Assert.Equal(Ansicht.Start, _sut.AktuelleAnsicht);
        }

        [Fact]
        public void OeffnenCommandSetztAktuelleAnsichtUndLoestPropertyChangedAus()
        {
            // Arrange
            string? propertyName = null;
            _sut.PropertyChanged += (s, e) => propertyName = e.PropertyName;

            // Act
            _sut.OeffnenCommand.Execute(Ansicht.Cpu);

            // Assert
            Assert.Equal(Ansicht.Cpu, _sut.AktuelleAnsicht);
            Assert.Equal("AktuelleAnsicht", propertyName);
        }

        [Fact]
        public void FormularOeffnenSetztGegebenesObjekt()
        {
            // Arrange
            var testObj = new object();

            // Act
            _sut.FormularOeffnen(testObj);

            // Assert
            Assert.Equal(testObj, _sut.AktuelleAnsicht);
        }

        [Fact]
        public void AlleListenOeffnenNachCpuGibtAlleListenZurueck()
        {
            // Arrange
            _sut.OeffnenCommand.Execute(Ansicht.Cpu);

            // Act
            _sut.AlleListenOeffnen();

            // Assert
            Assert.Equal(Ansicht.AlleListen, _sut.AktuelleAnsicht);
        }

        [Fact]
        public void OeffnenCommandMitStartKehrtZurStartseiteZurueck()
        {
            // Arrange
            _sut.OeffnenCommand.Execute(Ansicht.AlleListen);

            // Act
            _sut.OeffnenCommand.Execute(Ansicht.Start);

            // Assert
            Assert.Equal(Ansicht.Start, _sut.AktuelleAnsicht);
        }

        [Fact]
        public async Task KundeBearbeitenCommandLoestMeldungAnzeigenAus()
        {
            // Arrange
            (string? title, string? message) = (null, null);
            _sut.MeldungAnzeigen += (t, m) =>
            {
                title = t;
                message = m;
                return Task.CompletedTask;
            };

            // Act
            await _sut.KundeBearbeitenCommand.ExecuteAsync(null);

            // Assert
            Assert.Equal("Kunden", title);
            Assert.Equal("Noch nicht verfügbar.", message);
        }
    }
}
