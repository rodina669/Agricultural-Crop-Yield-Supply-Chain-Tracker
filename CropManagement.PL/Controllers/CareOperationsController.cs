using CropManagement.BLL.ModelVM.CareOperationVM;
using CropManagement.BLL.Service.Abstraction;
using CropManagement.DAL.Database;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CropManagement.PL.Controllers
{
    public class CareOperationsController : Controller
    {
        private readonly ICareOperationService careOperationService;
        private readonly CropManagementDbContext context;

        public CareOperationsController(ICareOperationService careOperationService, CropManagementDbContext context)
        {
            this.careOperationService = careOperationService;
            this.context = context;
        }

        // 1. صفحة عرض كل عمليات العناية (Index)
        public IActionResult Index()
        {
            var result = careOperationService.GetAll();
            if (result.Item1 == true)
            {
                ViewBag.ErrorMessage = result.Item2;
                return View(new List<GetAllCareOperationVM>());
            }
            return View(result.Item3);
        }

        // 2. صفحة تفاصيل عملية عناية واحدة (Details)
        public IActionResult Details(int id)
        {
            var result = careOperationService.Details(id);
            if (result.Item1 == true || result.Item3 == null)
                return NotFound();

            return View(result.Item3);
        }

        // 3. صفحة إضافة عملية عناية جديدة (Create - Get)
        [HttpGet]
        public IActionResult Create()
        {
            LoadCropsDropdown();
            return View();
        }

        // حفظ عملية العناية الجديدة (Create - Post)
        [HttpPost]
        public IActionResult Create(CreateCareOperationVM operationVM)
        {
            if (!ModelState.IsValid)
            {
                LoadCropsDropdown();
                return View(operationVM);
            }

            var result = careOperationService.Create(operationVM);
            if (result.Item1 == true)
            {
                ModelState.AddModelError("", result.Item2 ?? "Error creating care operation");
                LoadCropsDropdown();
                return View(operationVM);
            }

            return RedirectToAction("Index");
        }

        // 4. صفحة تعديل عملية عناية (Edit - Get)
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var result = careOperationService.Details(id);
            if (result.Item1 == true || result.Item3 == null)
                return NotFound();

            var editVM = new EditCareOperationVM
            {
                ID = result.Item3.ID,
                Type = result.Item3.Type,
                Date = result.Item3.Date,
                Notes = result.Item3.Notes,
                CropId = result.Item3.CropId
            };

            ViewBag.CareOperationId = id;
            LoadCropsDropdown();
            return View(editVM);
        }

        // حفظ التعديلات (Edit - Post)
        [HttpPost]
        public IActionResult Edit(EditCareOperationVM editOperation, int id)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.CareOperationId = id;
                LoadCropsDropdown();
                return View(editOperation);
            }

            var result = careOperationService.Edit(editOperation, id);
            if (result.Item1 == true)
            {
                ModelState.AddModelError("", result.Item2 ?? "Error updating care operation");
                ViewBag.CareOperationId = id;
                LoadCropsDropdown();
                return View(editOperation);
            }

            return RedirectToAction("Index");
        }

        // 5. صفحة تأكيد الحذف (Delete - Get)
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var result = careOperationService.Details(id);
            if (result.Item1 == true || result.Item3 == null)
                return NotFound();

            ViewBag.CareOperationId = id;
            return View(result.Item3);
        }

        // تنفيذ الحذف الفعلي (Delete - Post)
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var result = careOperationService.Delete(id);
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
