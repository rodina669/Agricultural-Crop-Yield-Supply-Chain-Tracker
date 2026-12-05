namespace CropManagement.BLL
{
    public sealed record RecordImageOption(string FileName, string Label);

    public static class RecordImageCatalog
    {
        private static readonly IReadOnlyDictionary<string, RecordImageOption[]> Groups =
            new Dictionary<string, RecordImageOption[]>(StringComparer.OrdinalIgnoreCase)
            {
                ["Farm"] =
                [
                    new("hero.jpg", "Sunrise fields"),
                    new("sprayer.jpg", "Tractor in field"),
                    new("greenhouse.jpg", "Greenhouse"),
                    new("wheat.jpg", "Wheat"),
                    new("corn.jpg", "Corn"),
                    new("sunflower.jpg", "Sunflowers")
                ],
                ["Crop"] =
                [
                    new("wheat.jpg", "Wheat"),
                    new("corn.jpg", "Corn"),
                    new("produce.jpg", "Fresh produce"),
                    new("sunflower.jpg", "Sunflowers")
                ],
                ["Harvest"] =
                [
                    new("wheat.jpg", "Wheat"),
                    new("corn.jpg", "Corn"),
                    new("produce.jpg", "Fresh produce"),
                    new("sunflower.jpg", "Sunflowers"),
                    new("warehouse.jpg", "Warehouse")
                ],
                ["Distribution"] =
                [
                    new("truck.jpg", "Delivery truck"),
                    new("market.jpg", "Market store"),
                    new("warehouse.jpg", "Warehouse"),
                    new("produce.jpg", "Fresh produce")
                ],
                ["Distributor"] =
                [
                    new("market.jpg", "Market store"),
                    new("warehouse.jpg", "Warehouse"),
                    new("truck.jpg", "Delivery truck"),
                    new("produce.jpg", "Fresh produce")
                ]
            };

        public static IReadOnlyList<RecordImageOption> GetOptions(string group) =>
            Groups.TryGetValue(group, out var options)
                ? options
                : throw new ArgumentOutOfRangeException(nameof(group), group, "Unknown image group.");

        public static string Default(string group) => GetOptions(group)[0].FileName;

        public static bool IsAllowed(string group, string? fileName) =>
            !string.IsNullOrWhiteSpace(fileName) &&
            (GetOptions(group).Any(option => string.Equals(option.FileName, fileName, StringComparison.OrdinalIgnoreCase)) ||
             (string.Equals(group, "Crop", StringComparison.OrdinalIgnoreCase) &&
              string.Equals(fileName, "corn.jpg", StringComparison.OrdinalIgnoreCase)));
    }
}
