using CateringSystem.Services;
using CateringSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CateringSystem.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize]
public class CustomersController : Controller
{
    private readonly ICustomerService _customerService;

    public CustomersController(ICustomerService customerService)
    {
        _customerService = customerService;
    }

    public async Task<IActionResult> Index(string? search, int page = 1, CancellationToken cancellationToken = default)
    {
        var customers = await _customerService.GetCustomersAsync(search, page, pageSize: 10, cancellationToken);
        return View(new CustomerListViewModel
        {
            Search = search,
            Customers = customers
        });
    }

    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        var vm = await _customerService.GetCustomerDetailsAsync(id, cancellationToken);
        if (vm is null)
        {
            return NotFound();
        }
        return View(vm);
    }
}
