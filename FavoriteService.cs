using System;
using System.Collections.Generic;

public class FavoriteService
{
    private List<Tuple<string, string>> favorites;

    public FavoriteService()
    {
        favorites = new List<Tuple<string, string>>();
    }

    public bool AddFavorite(string from, string to)
    {
        foreach (var item in favorites)
        {
            if (item.Item1 == from && item.Item2 == to)
                return false;
        }

        favorites.Add(Tuple.Create(from, to));
        return true;
    }

    public void RemoveFavorite(string from, string to)
    {
        favorites.RemoveAll(item =>
            item.Item1 == from && item.Item2 == to);
    }

    public List<Tuple<string, string>> GetFavorites()
    {
        return new List<Tuple<string, string>>(favorites);
    }

    public void ClearFavorites()
    {
        favorites.Clear();
    }
}
