using Application.DTOs;
using Application.interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CityController(ICityServices cityServices) : ControllerBase
{
    private readonly ICityServices service = cityServices;

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] PaginationDTOs page)
    {
        return Ok(await service.GetCitiesAsync(page));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var res = await service.GetCityAsync(id);
        return res.Success ? Ok(res) : NotFound(res);
    }

    [HttpPost]
    public async Task<IActionResult> Add(AddCityDTOs dto)
    {
        var res = await service.AddCityAsync(dto);
        return res.Success ? Ok(res) : BadRequest(res);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, AddCityDTOs dto)
    {
        var res = await service.UpdateCityAsync(id, dto);
        return res.Success ? Ok(res) : NotFound(res);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var res = await service.DeleteCityAsync(id);
        return res.Success ? Ok(res) : NotFound(res);
    }

    [HttpGet("country/{countryId:int}")]
    public async Task<IActionResult> GetCitiesOfCountry(int countryId, [FromQuery] PaginationDTOs page)
    {
        return Ok(await service.GetCitiesOfCountryAsync(countryId, page));
    }
}
