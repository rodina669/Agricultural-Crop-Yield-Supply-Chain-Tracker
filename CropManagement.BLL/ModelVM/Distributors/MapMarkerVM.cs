namespace CropManagement.BLL.ModelVM
{
    public class MapMarkerVM
    {
        public string Kind { get; set; } = "";      
        public string Name { get; set; } = "";
        public double Lat { get; set; }
        public double Lng { get; set; }
        public string Details { get; set; } = "";   
    }
}
