using ParcelTracking.Domain.Rules;
using ParcelTracking.Domain.Enums;
using Xunit;

namespace ParcelTracking.UnitTests
{
    public class ParcelRuleTests
    {
        [Fact]
        public void LargeParcelDetected()
        {
            // Act
            var result = ParcelSizingRule.GetSize(60, 20, 20);

            // Assert
            Assert.Equal(ParcelSize.LARGE, result); 
        }

        [Fact]
        public void NormalParcelDetected()
        {
            var result = ParcelSizingRule.GetSize(20, 20, 20);

            Assert.Equal(ParcelSize.NORMAL, result); 
        }
    }
}