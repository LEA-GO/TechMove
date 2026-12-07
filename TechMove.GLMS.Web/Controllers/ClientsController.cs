using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechMove.GLMS.Shared.DTOs;
using TechMove.GLMS.Web.Services.Api;

namespace TechMove.GLMS.Web.Controllers
{
    [Authorize]
    public class ClientsController : Controller
    {
        private readonly IClientApiService _clientApi;

        public ClientsController(IClientApiService clientApi)
        {
            _clientApi = clientApi;
        }

        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            try
            {
                var clients = await _clientApi.GetAllAsync(cancellationToken);
                return View(clients);
            }
            catch (ApiException ex)
            {
                TempData["Error"] = ex.Message;
                return View(new List<ClientDto>());
            }
        }

        public IActionResult Create() => View(new CreateClientDto());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateClientDto dto, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
                return View(dto);

            try
            {
                await _clientApi.CreateAsync(dto, cancellationToken);
                TempData["Success"] = $"Client '{dto.Name}' was created successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (ApiException ex)
            {
                TempData["Error"] = ex.Message;
                return View(dto);
            }
        }
    }
}
