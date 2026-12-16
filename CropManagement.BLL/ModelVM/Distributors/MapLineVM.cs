namespace CropManagement.BLL.ModelVM
{
    public class MapLineVM
    {
        public double FromLat { get; set; }
        public double FromLng { get; set; }
        public double ToLat { get; set; }
        public double ToLng { get; set; }
        public string Label { get; set; } = "";
        public double Quantity { get; set; }
    }
}
