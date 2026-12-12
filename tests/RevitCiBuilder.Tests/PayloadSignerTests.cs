using RevitCiBuilder;
using Xunit;

namespace RevitCiBuilder.Tests
{
    public class PayloadSignerTests
    {
        [Fact]
        public void ComputeSha256_ReturnsDeterministicHex()
        {
            string hash1 = PayloadSigner.ComputeSha256("REVIT_BIM_PAYLOAD");
            string hash2 = PayloadSigner.ComputeSha256("REVIT_BIM_PAYLOAD");
            Assert.Equal(64, hash1.Length);
            Assert.Equal(hash1, hash2);
        }

        [Fact]
        public void IsValidIso19650Name_ValidatesConvention()
        {
            Assert.True(PayloadSigner.IsValidIso19650Name("MNT01-ARC-ZZ-01-M3-S-0001"));
            Assert.False(PayloadSigner.IsValidIso19650Name("Project_Final_v2"));
        }
    }
}
