using Domain.Models;

namespace Domain.Interfaces;

public interface ICityRepository
{
    Task<bool> AddCityAsync(City city);
    Task<bool> UpdateCityAsync(City city);
    Task<bool> DeleteCityAsync(int cityId);
    Task<City?> GetCityByIdAsync(int cityId);
    Task<List<City>> GetAllCitiesAsync(int pageNumber, int pageSize);
    Task<int> CountCitiesAsync();
    Task<List<City>> GetCitiesOfCountryAsync(int countryId, int pageNumber, int pageSize);
    Task<int> CountCitiesOfCountryAsync(int countryId);
}
