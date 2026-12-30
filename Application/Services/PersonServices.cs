using Application.DTOs;
using Application.interfaces;
using Application.Responses;
using Domain.Interfaces;
using Domain.Models;
using Microsoft.Extensions.Logging;

namespace Application.Services;

public class PersonServices(IPersonRepository personRepository, ICityRepository cityRepository, ILogger<PersonServices> logger) : IPersonServices
{
    private readonly IPersonRepository repository = personRepository;
    private readonly ICityRepository citys = cityRepository;

    public async Task<ApiResponse<bool>> AddPersonAsync(AddPersonDTOs dto)
    {
        if (await citys.GetCityByIdAsync(dto.CityId) == null)
            return ApiResponse.Fail<bool>("City not found");

        var person = new Person { Name = dto.Name, Age = dto.Age, CityId = dto.CityId };
        var res = await repository.AddPersonAsync(person);
        if (!res) return ApiResponse.Fail<bool>("Person not added");

        logger.LogInformation("Person added with id {Id}", person.Id);
        return ApiResponse.Success(true, "Person added");
    }

    public async Task<ApiResponse<bool>> UpdatePersonAsync(int id, AddPersonDTOs dto)
    {
        if (await citys.GetCityByIdAsync(dto.CityId) == null)
            return ApiResponse.Fail<bool>("City not found");

        var person = new Person { Id = id, Name = dto.Name, Age = dto.Age, CityId = dto.CityId };
        var res = await repository.UpdatePersonAsync(person);
        if (!res)
        {
            logger.LogWarning("Person {Id} not found", id);
            return ApiResponse.Fail<bool>("Person not found");
        }

        logger.LogInformation("Person {Id} updated", id);
        return ApiResponse.Success(true, "Person updated");
    }

    public async Task<ApiResponse<bool>> DeletePersonAsync(int id)
    {
        var res = await repository.DeletePersonAsync(id);
        if (!res)
        {
            logger.LogWarning("Person {Id} not found", id);
            return ApiResponse.Fail<bool>("Person not found");
        }

        logger.LogInformation("Person {Id} deleted", id);
        return ApiResponse.Success(true, "Person deleted");
    }

    public async Task<ApiResponse<Person>> GetPersonAsync(int id)
    {
        var person = await repository.GetPersonByIdAsync(id);
        if (person == null) return ApiResponse.Fail<Person>("Person not found");

        return ApiResponse.Success(person);
    }

    public async Task<PagedResponse<Person>> GetPersonsAsync(PaginationDTOs page)
    {
        var data = await repository.GetAllPersonsAsync(page.PageNumber, page.PageSize);
        var total = await repository.CountPersonsAsync();
        return new PagedResponse<Person>(data, page.PageNumber, page.PageSize, total);
    }

    public async Task<PagedResponse<Person>> GetPeopleFromCityAsync(int cityId, PaginationDTOs page)
    {
        var data = await repository.GetPeopleFromCityAsync(cityId, page.PageNumber, page.PageSize);
        var total = await repository.CountPeopleFromCityAsync(cityId);
        return new PagedResponse<Person>(data, page.PageNumber, page.PageSize, total);
    }
}
