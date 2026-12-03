using System;
using System.IO;
using Xunit;
using PCVerwaltung.Persistenz;

namespace PCVerwaltung.Tests
{
    [Collection("Persistenz")]
    public class ErsterStartTests
    {
        [Fact]
        public void ErsterStartMitLeerenDateienIstTrue()
        {
            string originalOrdner = JsonSpeicher.Ordner;
            string tempPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());

            try
            {
                JsonSpeicher.OrdnerSetzen(tempPath);
                Directory.CreateDirectory(tempPath);

                Assert.True(Demodaten.IstErsterStart());
            }
            finally
            {
                JsonSpeicher.OrdnerSetzen(originalOrdner);
                Directory.Delete(tempPath, recursive: true);
            }
        }

        [Fact]
        public void ErsterStartNachAnlegenEinerDateiIstFalse()
        {
            string originalOrdner = JsonSpeicher.Ordner;
            string tempPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());

            try
            {
                JsonSpeicher.OrdnerSetzen(tempPath);
                Directory.CreateDirectory(tempPath);

                File.WriteAllText(Path.Combine(tempPath, "cpus.json"), "[]");

                Assert.False(Demodaten.IstErsterStart());
            }
            finally
            {
                JsonSpeicher.OrdnerSetzen(originalOrdner);
                Directory.Delete(tempPath, recursive: true);
            }
        }
    }
}
