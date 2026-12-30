using Application.DTOs;
using Application.interfaces;
using Application.Responses;
using Domain.Interfaces;
using Domain.Models;
using Microsoft.Extensions.Logging;

namespace Application.Services;

public class CountryServices(ICountryRepository countryRepository, ILogger<CountryServices> logger) : ICountryServices
{
    private readonly ICountryRepository repository = countryRepository;

    public async Task<ApiResponse<bool>> AddCountryAsync(AddCountryDTOs dto)
    {
        var country = new Country { Name = dto.Name };
        var res = await repository.AddCountryAsync(country);
        if (!res) return ApiResponse.Fail<bool>("Country not added");

        logger.LogInformation("Country added with id {Id}", country.Id);
        return ApiResponse.Success(true, "Country added");
    }

    public async Task<ApiResponse<bool>> UpdateCountryAsync(int id, AddCountryDTOs dto)
    {
        var country = new Country { Id = id, Name = dto.Name };
        var res = await repository.UpdateCountryAsync(country);
        if (!res)
        {
            logger.LogWarning("Country {Id} not found", id);
            return ApiResponse.Fail<bool>("Country not found");
        }

        logger.LogInformation("Country {Id} updated", id);
        return ApiResponse.Success(true, "Country updated");
    }

    public async Task<ApiResponse<bool>> DeleteCountryAsync(int id)
    {
        var res = await repository.DeleteCountryAsync(id);
        if (!res)
        {
            logger.LogWarning("Country {Id} not found", id);
            return ApiResponse.Fail<bool>("Country not found");
        }

        logger.LogInformation("Country {Id} deleted", id);
        return ApiResponse.Success(true, "Country deleted");
    }

    public async Task<ApiResponse<Country>> GetCountryAsync(int id)
    {
        var country = await repository.GetCountryByIdAsync(id);
        if (country == null) return ApiResponse.Fail<Country>("Country not found");

        return ApiResponse.Success(country);
    }

    public async Task<PagedResponse<Country>> GetCountriesAsync(PaginationDTOs page)
    {
        var data = await repository.GetAllCountriesAsync(page.PageNumber, page.PageSize);
        var total = await repository.CountCountriesAsync();
        return new PagedResponse<Country>(data, page.PageNumber, page.PageSize, total);
    }
}
