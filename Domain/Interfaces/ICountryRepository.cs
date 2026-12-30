using Domain.Models;

namespace Domain.Interfaces;

public interface ICountryRepository
{
    Task<bool> AddCountryAsync(Country country);
    Task<bool> UpdateCountryAsync(Country country);
    Task<bool> DeleteCountryAsync(int countryId);
    Task<Country?> GetCountryByIdAsync(int countryId);
    Task<List<Country>> GetAllCountriesAsync(int pageNumber, int pageSize);
    Task<int> CountCountriesAsync();
}
