namespace CropManagement.DAL.Entities
{
    public abstract class AdminConfiguration
    {
        public DateTime? CreateOn { get; set; }

        public string? CreateUser { get; set; }

        public DateTime? ModifiedOn { get; set; }

        public string? ModifiedUser { get; set; }

        public bool? IsDelete { get; set; }

        public DateTime? DeleteOn { get; set; }

        public string? DeleteUser { get; set; }
    }
}
