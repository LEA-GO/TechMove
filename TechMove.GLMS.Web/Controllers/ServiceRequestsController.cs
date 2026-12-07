using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TechMove.GLMS.Shared.DTOs;
using TechMove.GLMS.Web.Services.Api;
using TechMove.GLMS.Web.ViewModels;

namespace TechMove.GLMS.Web.Controllers
{
    [Authorize]
    public class ServiceRequestsController : Controller
    {
        private readonly IServiceRequestApiService _serviceRequestApi;
        private readonly IContractApiService _contractApi;

        public ServiceRequestsController(
            IServiceRequestApiService serviceRequestApi,
            IContractApiService contractApi)
        {
            _serviceRequestApi = serviceRequestApi;
            _contractApi = contractApi;
        }

        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            try
            {
                var requests = await _serviceRequestApi.GetAllAsync(cancellationToken);
                return View(requests);
            }
            catch (ApiException ex)
            {
                TempData["Error"] = ex.Message;
                return View(new List<ServiceRequestDto>());
            }
        }

        public async Task<IActionResult> Create(CancellationToken cancellationToken)
        {
            await LoadContractsAsync(cancellationToken);
            return View(new ServiceRequestCreateViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ServiceRequestCreateViewModel vm, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Please complete all required fields before saving the service request.";
                await LoadContractsAsync(cancellationToken);
                return View(vm);
            }

            try
            {
                await _serviceRequestApi.CreateAsync(new CreateServiceRequestDto
                {
                    ContractId = vm.ContractId,
                    Description = vm.Description,
                    CostUsd = vm.CostUsd
                }, cancellationToken);

                TempData["Success"] = $"Service request '{vm.Description}' was saved successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (ApiException ex)
            {
                TempData["Error"] = ex.Message;
                ModelState.AddModelError(string.Empty, ex.Message);
                await LoadContractsAsync(cancellationToken);
                return View(vm);
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetConvertedZar(decimal usdAmount, CancellationToken cancellationToken)
        {
            var result = await _serviceRequestApi.GetConversionAsync(usdAmount, cancellationToken);
            if (result == null)
                return Json(new { success = false, message = "Unable to fetch live rate at the moment." });

            return Json(new { success = true, zar = result.ZarAmount });
        }

        private async Task LoadContractsAsync(CancellationToken cancellationToken)
        {
            try
            {
                var contracts = await _contractApi.GetAvailableAsync(cancellationToken);
                ViewBag.ContractId = new SelectList(
                    contracts.Select(c => new
                    {
                        c.Id,
                        Display = $"Contract #{c.Id} | {c.ClientName} | {c.ServiceLevel} | {c.StartDate:dd MMM yyyy} - {c.EndDate:dd MMM yyyy}"
                    }),
                    "Id",
                    "Display");
            }
            catch (ApiException)
            {
                ViewBag.ContractId = new SelectList(Enumerable.Empty<ContractDto>(), "Id", "Id");
            }
        }
    }
}
