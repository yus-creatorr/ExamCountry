using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class CountryRepository(AppDbContext appDbContext) : ICountryRepository
{
    private readonly AppDbContext context = appDbContext;
    public async Task<bool> AddCountryAsync(Country country)
    {
        await context.Countries.AddAsync(country);
        var res = await context.SaveChangesAsync();
        return res > 0;
    }

    public async Task<bool> DeleteCountryAsync(int countryId)
    {
        var country = await context.Countries.SingleOrDefaultAsync(x => x.Id == countryId);
        if (country == null) return false;
        context.Countries.Remove(country);
        var res = await context.SaveChangesAsync();
        return res > 0;
    }

    public async Task<List<Country>> GetAllCountriesAsync(int pageNumber, int pageSize)
    {
        var countries = await context.Countries
            .AsNoTracking()
            .OrderBy(x => x.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
        return countries;
    }

    public async Task<int> CountCountriesAsync()
    {
        return await context.Countries.CountAsync();
    }

    public async Task<Country?> GetCountryByIdAsync(int countryId)
    {
        var country = await context.Countries
              .SingleOrDefaultAsync(x => x.Id == countryId);
        return country;
    }

    public async Task<bool> UpdateCountryAsync(Country country)
    {
        var old = await context.Countries.SingleOrDefaultAsync(x => x.Id == country.Id);
        if (old == null) return false;

        old.Name = country.Name;
        await context.SaveChangesAsync();
        return true;
    }

}
