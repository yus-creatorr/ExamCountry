using Application.DTOs;
using Application.interfaces;
using Application.Responses;
using Domain.Interfaces;
using Domain.Models;
using Microsoft.Extensions.Logging;

namespace Application.Services;

public class CityServices(ICityRepository cityRepository, ICountryRepository countryRepository, ILogger<CityServices> logger) : ICityServices
{
    private readonly ICityRepository repository = cityRepository;
    private readonly ICountryRepository countrys = countryRepository;

    public async Task<ApiResponse<bool>> AddCityAsync(AddCityDTOs dto)
    {
        if (await countrys.GetCountryByIdAsync(dto.CountryId) == null)
            return ApiResponse.Fail<bool>("Country not found");

        var city = new City { Name = dto.Name, Population = dto.Population, CountryId = dto.CountryId };
        var res = await repository.AddCityAsync(city);
        if (!res) return ApiResponse.Fail<bool>("City not added");

        logger.LogInformation("City added with id {Id}", city.Id);
        return ApiResponse.Success(true, "City added");
    }

    public async Task<ApiResponse<bool>> UpdateCityAsync(int id, AddCityDTOs dto)
    {
        if (await countrys.GetCountryByIdAsync(dto.CountryId) == null)
            return ApiResponse.Fail<bool>("Country not found");

        var city = new City { Id = id, Name = dto.Name, Population = dto.Population, CountryId = dto.CountryId };
        var res = await repository.UpdateCityAsync(city);
        if (!res)
        {
            logger.LogWarning("City {Id} not found", id);
            return ApiResponse.Fail<bool>("City not found");
        }

        logger.LogInformation("City {Id} updated", id);
        return ApiResponse.Success(true, "City updated");
    }

    public async Task<ApiResponse<bool>> DeleteCityAsync(int id)
    {
        var res = await repository.DeleteCityAsync(id);
        if (!res)
        {
            logger.LogWarning("City {Id} not found", id);
            return ApiResponse.Fail<bool>("City not found");
        }

        logger.LogInformation("City {Id} deleted", id);
        return ApiResponse.Success(true, "City deleted");
    }

    public async Task<ApiResponse<City>> GetCityAsync(int id)
    {
        var city = await repository.GetCityByIdAsync(id);
        if (city == null) return ApiResponse.Fail<City>("City not found");

        return ApiResponse.Success(city);
    }

    public async Task<PagedResponse<City>> GetCitiesAsync(PaginationDTOs page)
    {
        var data = await repository.GetAllCitiesAsync(page.PageNumber, page.PageSize);
        var total = await repository.CountCitiesAsync();
        return new PagedResponse<City>(data, page.PageNumber, page.PageSize, total);
    }

    public async Task<PagedResponse<City>> GetCitiesOfCountryAsync(int countryId, PaginationDTOs page)
    {
        var data = await repository.GetCitiesOfCountryAsync(countryId, page.PageNumber, page.PageSize);
        var total = await repository.CountCitiesOfCountryAsync(countryId);
        return new PagedResponse<City>(data, page.PageNumber, page.PageSize, total);
    }
}
