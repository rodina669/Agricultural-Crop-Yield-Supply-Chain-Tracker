using CropManagement.DAL.Entities;
using CropManagement.DAL.Enums;
using Microsoft.EntityFrameworkCore;
namespace CropManagement.DAL.Database
{
    public class SeedData
    {
        public static void Initialize(CropManagementDbContext context)
        {
            BackfillAuditColumns(context);

            if (context.Farms.Any())
            {
                return;
            }
            var farms = new List<Farm>
            {
                new Farm
                {
                    Name = "Tanta Farm",
                    Location = "Tanta",
                    Area = 50,
                    Owner = "Ahmed"
                },

                new Farm
                {
                    Name = "Mahalla Farm",
                    Location = "Mahalla",
                    Area = 75,
                    Owner = "Mohamed"
                },

                new Farm
                {
                    Name = "Kafr El-Sheikh Farm",
                    Location = "Kafr El-Sheikh",
                    Area = 100,
                    Owner = "Ali"
                }
            };

            context.Farms.AddRange(farms);
            context.SaveChanges();

            // Crops

            var crops = new List<Crop>
            {
                new Crop
                {
                    CropType = CropType.Wheat,
                    PlantingDate = new DateTime(2024, 1, 1),
                    ExpectedHarvestDate = new DateTime(2024, 5, 1),
                    GrowthStage = GrowthStage.Harvested,
                    FarmId = farms[0].ID
                },

                new Crop
                {
                    CropType = CropType.Tomato,
                    PlantingDate = new DateTime(2025, 3, 1),
                    ExpectedHarvestDate = new DateTime(2025, 7, 1),
                    GrowthStage = GrowthStage.Harvested,
                    FarmId = farms[0].ID
                },

                new Crop
                {
                    CropType = CropType.Potato,
                    PlantingDate = new DateTime(2026, 9, 1),
                    ExpectedHarvestDate = new DateTime(2027, 1, 1),
                    GrowthStage = GrowthStage.Growing,
                    FarmId = farms[0].ID
                },

                new Crop
                {
                    CropType = CropType.Corn,
                    PlantingDate = new DateTime(2024, 4, 1),
                    ExpectedHarvestDate = new DateTime(2024, 8, 1),
                    GrowthStage = GrowthStage.Harvested,
                    FarmId = farms[1].ID
                },

                new Crop
                {
                    CropType = CropType.Rice,
                    PlantingDate = new DateTime(2025, 5, 1),
                    ExpectedHarvestDate = new DateTime(2025, 10, 1),
                    GrowthStage = GrowthStage.Harvested,
                    FarmId = farms[1].ID
                },

                new Crop
                {
                    CropType = CropType.Onion,
                    PlantingDate = new DateTime(2026, 10, 1),
                    ExpectedHarvestDate = new DateTime(2027, 2, 1),
                    GrowthStage = GrowthStage.Growing,
                    FarmId = farms[1].ID
                },

                new Crop
                {
                    CropType = CropType.Cotton,
                    PlantingDate = new DateTime(2024, 3, 1),
                    ExpectedHarvestDate = new DateTime(2024, 9, 1),
                    GrowthStage = GrowthStage.Harvested,
                    FarmId = farms[2].ID
                },

                new Crop
                {
                    CropType = CropType.Beans,
                    PlantingDate = new DateTime(2025, 2, 1),
                    ExpectedHarvestDate = new DateTime(2025, 6, 1),
                    GrowthStage = GrowthStage.Harvested,
                    FarmId = farms[2].ID
                }
            };

            context.Crops.AddRange(crops);
            context.SaveChanges();

            // Care Operations

            var operations = new List<CareOperation>
            {
                new CareOperation
                {
                    Type = CareType.Irrigation,
                    Date = new DateTime(2024, 2, 1),
                    Notes = "Regular irrigation",
                    CropId = crops[0].ID
                },

                new CareOperation
                {
                    Type = CareType.Fertilizing,
                    Date = new DateTime(2024, 2, 15),
                    Notes = "Adding fertilizer",
                    CropId = crops[0].ID
                },

                new CareOperation
                {
                    Type = CareType.PestControl,
                    Date = new DateTime(2025, 4, 1),
                    Notes = "Pest control",
                    CropId = crops[1].ID
                },

                new CareOperation
                {
                    Type = CareType.Irrigation,
                    Date = new DateTime(2024, 5, 1),
                    Notes = "Watering corn",
                    CropId = crops[3].ID
                },

                new CareOperation
                {
                    Type = CareType.Fertilizing,
                    Date = new DateTime(2025, 6, 1),
                    Notes = "Rice fertilizing",
                    CropId = crops[4].ID
                },

                new CareOperation
                {
                    Type = CareType.Irrigation,
                    Date = new DateTime(2026, 10, 15),
                    Notes = "Regular irrigation",
                    CropId = crops[5].ID
                },

                new CareOperation
                {
                    Type = CareType.PestControl,
                    Date = new DateTime(2024, 6, 1),
                    Notes = "Cotton pest control",
                    CropId = crops[6].ID
                },

                new CareOperation
                {
                    Type = CareType.Irrigation,
                    Date = new DateTime(2025, 3, 1),
                    Notes = "Watering beans",
                    CropId = crops[7].ID
                }
            };

            context.CareOperations.AddRange(operations);

            // Harvest Records

            var harvests = new List<HarvestRecord>
            {
                new HarvestRecord
                {
                    HarvestDate = new DateTime(2024, 5, 1),
                    Quantity = 5000,
                    Unit = "Kg",
                    CropId = crops[0].ID
                },

                new HarvestRecord
                {
                    HarvestDate = new DateTime(2025, 7, 1),
                    Quantity = 3000,
                    Unit = "Kg",
                    CropId = crops[1].ID
                },

                new HarvestRecord
                {
                    HarvestDate = new DateTime(2024, 8, 1),
                    Quantity = 7000,
                    Unit = "Kg",
                    CropId = crops[3].ID
                },

                new HarvestRecord
                {
                    HarvestDate = new DateTime(2025, 10, 1),
                    Quantity = 6000,
                    Unit = "Kg",
                    CropId = crops[4].ID
                },

                new HarvestRecord
                {
                    HarvestDate = new DateTime(2024, 9, 1),
                    Quantity = 4000,
                    Unit = "Kg",
                    CropId = crops[6].ID
                },

                new HarvestRecord
                {
                    HarvestDate = new DateTime(2025, 6, 1),
                    Quantity = 2500,
                    Unit = "Kg",
                    CropId = crops[7].ID
                }
            };

            context.HarvestRecords.AddRange(harvests);

            // Distributors

            var distributors = new List<Distributor>
            {
                new Distributor
                {
                    Name = "Tanta Market",
                    Type = DistributorType.Market,
                    Contact = "01000000001"
                },

                new Distributor
                {
                    Name = "Fresh Store",
                    Type = DistributorType.Store,
                    Contact = "01000000002"
                },

                new Distributor
                {
                    Name = "Mahalla Market",
                    Type = DistributorType.Market,
                    Contact = "01000000003"
                },

                new Distributor
                {
                    Name = "Green Store",
                    Type = DistributorType.Store,
                    Contact = "01000000004"
                }
            };

            context.Distributors.AddRange(distributors);

            context.SaveChanges();

            // Distributions

            var distributions = new List<Distribution>
            {
                new Distribution
                {
                    HarvestRecordId = harvests[0].ID,
                    DistributorId = distributors[0].ID,
                    Quantity = 2000,
                    Date = new DateTime(2024, 5, 2)
                },

                new Distribution
                {
                    HarvestRecordId = harvests[0].ID,
                    DistributorId = distributors[1].ID,
                    Quantity = 1500,
                    Date = new DateTime(2024, 5, 3)
                },

                new Distribution
                {
                    HarvestRecordId = harvests[1].ID,
                    DistributorId = distributors[2].ID,
                    Quantity = 1000,
                    Date = new DateTime(2025, 7, 2)
                },

                new Distribution
                {
                    HarvestRecordId = harvests[2].ID,
                    DistributorId = distributors[0].ID,
                    Quantity = 3000,
                    Date = new DateTime(2024, 8, 2)
                },

                new Distribution
                {
                    HarvestRecordId = harvests[3].ID,
                    DistributorId = distributors[3].ID,
                    Quantity = 4000,
                    Date = new DateTime(2025, 10, 2)
                },

                new Distribution
                {
                    HarvestRecordId = harvests[4].ID,
                    DistributorId = distributors[2].ID,
                    Quantity = 2000,
                    Date = new DateTime(2024, 9, 2)
                }
            };

            context.Distributions.AddRange(distributions);

            context.SaveChanges();
        }

        // Fills audit columns for rows created before auditing existed.
        private static void BackfillAuditColumns(CropManagementDbContext context)
        {
            var statements = new[]
            {
                "UPDATE Farms SET CreateOn = COALESCE(CreateOn, SYSUTCDATETIME()), CreateUser = COALESCE(CreateUser, 'Seed'), IsDelete = COALESCE(IsDelete, 0) WHERE CreateOn IS NULL OR CreateUser IS NULL OR IsDelete IS NULL",
                "UPDATE Crops SET CreateOn = COALESCE(CreateOn, PlantingDate), CreateUser = COALESCE(CreateUser, 'Seed'), IsDelete = COALESCE(IsDelete, 0) WHERE CreateOn IS NULL OR CreateUser IS NULL OR IsDelete IS NULL",
                "UPDATE CareOperations SET CreateOn = COALESCE(CreateOn, [Date]), CreateUser = COALESCE(CreateUser, 'Seed'), IsDelete = COALESCE(IsDelete, 0) WHERE CreateOn IS NULL OR CreateUser IS NULL OR IsDelete IS NULL",
                "UPDATE HarvestRecords SET CreateOn = COALESCE(CreateOn, HarvestDate), CreateUser = COALESCE(CreateUser, 'Seed'), IsDelete = COALESCE(IsDelete, 0) WHERE CreateOn IS NULL OR CreateUser IS NULL OR IsDelete IS NULL",
                "UPDATE Distributors SET CreateOn = COALESCE(CreateOn, SYSUTCDATETIME()), CreateUser = COALESCE(CreateUser, 'Seed'), IsDelete = COALESCE(IsDelete, 0) WHERE CreateOn IS NULL OR CreateUser IS NULL OR IsDelete IS NULL",
                "UPDATE Distributions SET CreateOn = COALESCE(CreateOn, [Date]), CreateUser = COALESCE(CreateUser, 'Seed'), IsDelete = COALESCE(IsDelete, 0) WHERE CreateOn IS NULL OR CreateUser IS NULL OR IsDelete IS NULL"
            };

            foreach (var sql in statements)
                context.Database.ExecuteSqlRaw(sql);
        }
    }
}
