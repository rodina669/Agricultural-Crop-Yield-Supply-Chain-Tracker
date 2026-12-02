using CropManagement.BLL.ModelVM.HarvestRecordVM;
using CropManagement.BLL.Service.Abstraction;
using CropManagement.DAL.Database;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CropManagement.PL.Controllers
{
    public class HarvestRecordsController : Controller
    {
        private readonly IHarvestRecordService harvestRecordService;
        private readonly CropManagementDbContext context;

        public HarvestRecordsController(IHarvestRecordService harvestRecordService, CropManagementDbContext context)
        {
            this.harvestRecordService = harvestRecordService;
            this.context = context;
        }

        // 1. صفحة عرض كل سجلات الحصاد (Index)
        public IActionResult Index()
        {
            var result = harvestRecordService.GetAll();
            if (result.Item1 == true)
            {
                ViewBag.ErrorMessage = result.Item2;
                return View(new List<GetAllHarvestRecordVM>());
            }
            return View(result.Item3);
        }

        // 2. صفحة تفاصيل سجل حصاد واحد (Details)
        public IActionResult Details(int id)
        {
            var result = harvestRecordService.Details(id);
            if (result.Item1 == true || result.Item3 == null)
                return NotFound();

            return View(result.Item3);
        }

        // 3. صفحة إضافة سجل حصاد جديد (Create - Get)
        [HttpGet]
        public IActionResult Create()
        {
            LoadCropsDropdown();
            return View();
        }

        // حفظ سجل الحصاد الجديد (Create - Post)
        [HttpPost]
        public IActionResult Create(CreateHarvestRecordVM recordVM)
        {
            if (!ModelState.IsValid)
            {
                LoadCropsDropdown();
                return View(recordVM);
            }

            var result = harvestRecordService.Create(recordVM);
            if (result.Item1 == true)
            {
                ModelState.AddModelError("", result.Item2 ?? "Error creating harvest record");
                LoadCropsDropdown();
                return View(recordVM);
            }

            return RedirectToAction("Index");
        }

        // 4. صفحة تعديل سجل حصاد (Edit - Get)
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var result = harvestRecordService.Details(id);
            if (result.Item1 == true || result.Item3 == null)
                return NotFound();

            var editVM = new EditHarvestRecordVM
            {
                ID = result.Item3.ID,
                HarvestDate = result.Item3.HarvestDate,
                Quantity = result.Item3.Quantity,
                Unit = result.Item3.Unit,
                CropId = result.Item3.CropId
            };

            ViewBag.HarvestRecordId = id;
            LoadCropsDropdown();
            return View(editVM);
        }

        // حفظ التعديلات (Edit - Post)
        [HttpPost]
        public IActionResult Edit(EditHarvestRecordVM editRecord, int id)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.HarvestRecordId = id;
                LoadCropsDropdown();
                return View(editRecord);
            }

            var result = harvestRecordService.Edit(editRecord, id);
            if (result.Item1 == true)
            {
                ModelState.AddModelError("", result.Item2 ?? "Error updating harvest record");
                ViewBag.HarvestRecordId = id;
                LoadCropsDropdown();
                return View(editRecord);
            }

            return RedirectToAction("Index");
        }

        // 5. صفحة تأكيد الحذف (Delete - Get)
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var result = harvestRecordService.Details(id);
            if (result.Item1 == true || result.Item3 == null)
                return NotFound();

            ViewBag.HarvestRecordId = id;
            return View(result.Item3);
        }

        // تنفيذ الحذف الفعلي (Delete - Post)
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var result = harvestRecordService.Delete(id);
            if (result.Item1 == true)
            {
                ViewBag.ErrorMessage = result.Item2;
                return RedirectToAction("Index");
            }

            return RedirectToAction("Index");
        }

        // دالة مساعدة لتحميل قائمة المحاصيل في Dropdown
        private void LoadCropsDropdown()
        {
            var crops = context.Crops
                .Select(c => new
                {
                    c.ID,
                    DisplayName = c.CropType + " (ID: " + c.ID + ")"
                })
                .ToList();

            ViewBag.Crops = new SelectList(crops, "ID", "DisplayName");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) context.Dispose();
            base.Dispose(disposing);
        }
    }
}
