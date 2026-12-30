using Application.DTOs;
using Application.interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PersonController(IPersonServices personServices) : ControllerBase
{
    private readonly IPersonServices service = personServices;

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] PaginationDTOs page)
    {
        return Ok(await service.GetPersonsAsync(page));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var res = await service.GetPersonAsync(id);
        return res.Success ? Ok(res) : NotFound(res);
    }

    [HttpPost]
    public async Task<IActionResult> Add(AddPersonDTOs dto)
    {
        var res = await service.AddPersonAsync(dto);
        return res.Success ? Ok(res) : BadRequest(res);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, AddPersonDTOs dto)
    {
        var res = await service.UpdatePersonAsync(id, dto);
        return res.Success ? Ok(res) : NotFound(res);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var res = await service.DeletePersonAsync(id);
        return res.Success ? Ok(res) : NotFound(res);
    }

    [HttpGet("city/{cityId:int}")]
    public async Task<IActionResult> GetPeopleFromCity(int cityId, [FromQuery] PaginationDTOs page)
    {
        return Ok(await service.GetPeopleFromCityAsync(cityId, page));
    }
}
