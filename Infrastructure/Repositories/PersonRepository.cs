using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class PersonRepository(AppDbContext appDbContext) : IPersonRepository
{
    private readonly AppDbContext context = appDbContext;

    public async Task<bool> AddPersonAsync(Person person)
    {
        await context.Peoples.AddAsync(person);
        var res = await context.SaveChangesAsync();
        return res > 0;
    }

    public async Task<bool> DeletePersonAsync(int personId)
    {
        var person = await context.Peoples.SingleOrDefaultAsync(x => x.Id == personId);
        if (person == null) return false;
        context.Peoples.Remove(person);
        var res = await context.SaveChangesAsync();
        return res > 0;
    }

    public async Task<List<Person>> GetAllPersonsAsync(int pageNumber, int pageSize)
    {
        var peoples = await context.Peoples
            .AsNoTracking()
            .OrderBy(x => x.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
        return peoples;
    }

    public async Task<int> CountPersonsAsync()
    {
        return await context.Peoples.CountAsync();
    }

    public async Task<List<Person>> GetPeopleFromCityAsync(int cityId, int pageNumber, int pageSize)
    {
        var peoples = await context.Peoples
            .AsNoTracking()
            .Where(x => x.CityId == cityId)
            .OrderBy(x => x.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
        return peoples;
    }

    public async Task<int> CountPeopleFromCityAsync(int cityId)
    {
        return await context.Peoples.CountAsync(x => x.CityId == cityId);
    }

    public async Task<Person?> GetPersonByIdAsync(int personId)
    {
        var people = await context.Peoples
       .SingleOrDefaultAsync(x => x.Id == personId);

        return people;
    }

    public async Task<bool> UpdatePersonAsync(Person person)
    {
        var old = await context.Peoples.SingleOrDefaultAsync(x => x.Id == person.Id);
        if (old == null) return false;

        old.Name = person.Name;
        old.Age =person.Age;
        old.CityId =person.CityId;

        await context.SaveChangesAsync();
        return true;
    }

}
