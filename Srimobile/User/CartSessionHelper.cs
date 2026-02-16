// CartSessionHelper.cs
using System.Collections.Generic;
using System.Linq;
using System.Web;

public static class CartSessionHelper
{
    private const string Key = "Cart";

    public static Dictionary<int,int> GetOrCreateCart(HttpSessionStateBase session)
    {
        var sessionCart = session[Key];
        if (sessionCart is Dictionary<int,int> dict)
            return dict;

        if (sessionCart is List<int> list)
        {
            // Migrate old list (each item quantity = 1) to dictionary
            dict = list.GroupBy(id => id)
                       .ToDictionary(g => g.Key, g => g.Count());
            session[Key] = dict;
            return dict;
        }

        dict = new Dictionary<int,int>();
        session[Key] = dict;
        return dict;
    }
}