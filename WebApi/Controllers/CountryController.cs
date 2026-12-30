using Application.DTOs;
using Application.interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CountryController(ICountryServices countryServices) : ControllerBase
{
    private readonly ICountryServices service = countryServices;

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] PaginationDTOs page)
    {
        return Ok(await service.GetCountriesAsync(page));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var res = await service.GetCountryAsync(id);
        return res.Success ? Ok(res) : NotFound(res);
    }

    [HttpPost]
    public async Task<IActionResult> Add(AddCountryDTOs dto)
    {
        var res = await service.AddCountryAsync(dto);
        return res.Success ? Ok(res) : BadRequest(res);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, AddCountryDTOs dto)
    {
        var res = await service.UpdateCountryAsync(id, dto);
        return res.Success ? Ok(res) : NotFound(res);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var res = await service.DeleteCountryAsync(id);
        return res.Success ? Ok(res) : NotFound(res);
    }
}
