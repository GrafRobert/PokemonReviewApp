using Microsoft.EntityFrameworkCore;
using PokemonReviewApp.Data;
using PokemonReviewApp.Interfaces;
using PokemonReviewApp.Models;

namespace PokemonReviewApp.Repository;

public class PokemonRepository :  IPokemonRepository
{
    private readonly DataContext _context;
    
    public PokemonRepository(DataContext context)
    {
        this._context = context;
    }

    public ICollection<Pokemon> GetPokemons()
    {
        return _context.Pokemon.OrderBy(x => x.Name).ToList();
    }

    public Pokemon GetPokemon(int id)
    {
        return _context.Pokemon.FirstOrDefault(x => x.Id == id);
    }

    public Pokemon GetPokemon(string name)
    {
        return _context.Pokemon.FirstOrDefault(x => x.Name == name);
        
    }

    public decimal GetPokemonRating(int pokeid)
    {
        var review = _context.Reviews.Where(x => x.Pokemon.Id == pokeid);

        if (review.Count() <= 0)
            return 0;

        return ((decimal)review.Sum(x => x.Rating) / review.Count());
    }

    public bool PokemonExists(int pokeId)
    {
        return _context.Pokemon.Any(x => x.Id == pokeId);
    }
    
    
    
    
    
}