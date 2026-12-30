using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class CityRepository(AppDbContext appDbContext) : ICityRepository
{
    private readonly AppDbContext context = appDbContext;

    public async Task<bool> AddCityAsync(City city)
    {
        await context.Cities.AddAsync(city);
        var res = await context.SaveChangesAsync();
        return res > 0;
    }

    public async Task<bool> DeleteCityAsync(int cityId)
    {
        var city = await context.Cities.SingleOrDefaultAsync(x => x.Id == cityId);
        if (city == null) return false;
        context.Cities.Remove(city);
        var res = await context.SaveChangesAsync();
        return res > 0;
    }

    public async Task<List<City>> GetAllCitiesAsync(int pageNumber, int pageSize)
    {
        var cities = await context.Cities
            .AsNoTracking()
            .OrderBy(x => x.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
        return cities;
    }

    public async Task<int> CountCitiesAsync()
    {
        return await context.Cities.CountAsync();
    }

    public async Task<List<City>> GetCitiesOfCountryAsync(int countryId, int pageNumber, int pageSize)
    {
        var cities = await context.Cities
            .AsNoTracking()
            .Where(x => x.CountryId == countryId)
            .OrderBy(x => x.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
        return cities;
    }

    public async Task<int> CountCitiesOfCountryAsync(int countryId)
    {
        return await context.Cities.CountAsync(x => x.CountryId == countryId);
    }

    public async Task<City?> GetCityByIdAsync(int cityId)
    {
        var city = await context.Cities
       .SingleOrDefaultAsync(x => x.Id == cityId);
        return city;
    }

    public async Task<bool> UpdateCityAsync(City city)
    {
        var old = await context.Cities.SingleOrDefaultAsync(x => x.Id == city.Id);
        if (old == null) return false;

        old.Name = city.Name;
        old.Population = city.Population;
        old.CountryId = city.CountryId;

        await context.SaveChangesAsync();
        return true;
    }

}
