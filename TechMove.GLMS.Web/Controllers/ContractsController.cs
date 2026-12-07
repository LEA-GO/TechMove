using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TechMove.GLMS.Shared.DTOs;
using TechMove.GLMS.Web.Services.Api;
using TechMove.GLMS.Web.ViewModels;

namespace TechMove.GLMS.Web.Controllers
{
    [Authorize]
    public class ContractsController : Controller
    {
        private readonly IContractApiService _contractApi;
        private readonly IClientApiService _clientApi;

        public ContractsController(IContractApiService contractApi, IClientApiService clientApi)
        {
            _contractApi = contractApi;
            _clientApi = clientApi;
        }

        public async Task<IActionResult> Index(ContractFilterViewModel filter, CancellationToken cancellationToken)
        {
            try
            {
                var contracts = await _contractApi.GetAllAsync(new ContractFilterDto
                {
                    Status = filter.Status,
                    StartFrom = filter.StartFrom,
                    EndTo = filter.EndTo
                }, cancellationToken);

                return View(new ContractIndexViewModel { Filter = filter, Contracts = contracts });
            }
            catch (ApiException ex)
            {
                TempData["Error"] = ex.Message;
                return View(new ContractIndexViewModel { Filter = filter });
            }
        }

        public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
        {
            try
            {
                var contract = await _contractApi.GetByIdAsync(id, cancellationToken);
                if (contract == null)
                {
                    TempData["Error"] = "The selected contract could not be found.";
                    return RedirectToAction(nameof(Index));
                }
                return View(contract);
            }
            catch (ApiException ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        public async Task<IActionResult> Create(CancellationToken cancellationToken)
        {
            await LoadClientsAsync(cancellationToken);
            return View(new ContractCreateViewModel
            {
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddMonths(1)
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ContractCreateViewModel vm, CancellationToken cancellationToken)
        {
            if (vm.EndDate < vm.StartDate)
                ModelState.AddModelError(nameof(vm.EndDate), "End date cannot be earlier than start date.");

            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Please review the contract form. Some required information is missing or invalid.";
                await LoadClientsAsync(cancellationToken);
                return View(vm);
            }

            try
            {
                string? savedPath = null;
                if (vm.SignedAgreementFile != null)
                {
                    var uploaded = await _contractApi.UploadAgreementAsync(vm.SignedAgreementFile, cancellationToken);
                    savedPath = uploaded.RelativePath;
                }

                var created = await _contractApi.CreateAsync(new CreateContractDto
                {
                    ClientId = vm.ClientId,
                    StartDate = vm.StartDate,
                    EndDate = vm.EndDate,
                    Status = vm.Status,
                    ServiceLevel = vm.ServiceLevel,
                    SignedAgreementPath = savedPath
                }, cancellationToken);

                TempData["Success"] = $"Contract #{created.Id} was created successfully. The agreement has been linked and is ready for service request activity.";
                return RedirectToAction(nameof(Index));
            }
            catch (ApiException ex)
            {
                TempData["Error"] = ex.Message;
                await LoadClientsAsync(cancellationToken);
                return View(vm);
            }
        }

        public async Task<IActionResult> DownloadAgreement(int id, CancellationToken cancellationToken)
        {
            try
            {
                var contract = await _contractApi.GetByIdAsync(id, cancellationToken);
                if (contract == null || string.IsNullOrWhiteSpace(contract.SignedAgreementPath))
                {
                    TempData["Error"] = "The agreement file could not be found for the selected contract.";
                    return RedirectToAction(nameof(Index));
                }

                var bytes = await _contractApi.DownloadAgreementAsync(contract.SignedAgreementPath, cancellationToken);
                if (bytes == null)
                {
                    TempData["Error"] = "The agreement document does not exist on the file server.";
                    return RedirectToAction(nameof(Index));
                }

                return File(bytes, "application/pdf", $"contract-{contract.Id}-agreement.pdf");
            }
            catch (ApiException ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        private async Task LoadClientsAsync(CancellationToken cancellationToken)
        {
            try
            {
                var clients = await _clientApi.GetAllAsync(cancellationToken);
                ViewBag.ClientId = new SelectList(clients, "Id", "Name");
            }
            catch (ApiException)
            {
                ViewBag.ClientId = new SelectList(Enumerable.Empty<ClientDto>(), "Id", "Name");
            }
        }
    }
}
