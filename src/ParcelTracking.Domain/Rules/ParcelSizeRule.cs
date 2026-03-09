using ParcelTracking.Domain.Enums;

namespace ParcelTracking.Domain.Rules
{
    public static class ParcelSizingRule
    {
        public static ParcelSize GetSize(double length, double width, double height)
        {
            if (length > 50 || width > 50 || height > 50)
                return ParcelSize.LARGE;

            return ParcelSize.NORMAL;
        }
    }
}