using Exiled.API.Features.Items;
using Exiled.API.Features.Pickups;
using Exiled.CustomItems.API.Features;

namespace ToolForExiled;

public static class CustomItemExtension
{
    // JUSTE EDIT THIS TO SAY IF YES OR NO THE ITEM IS A CUSTOM ITEM.
    public static bool IsCustom(this Item item)
    {
        var hasExile = CustomItem.Registered.Any(p => p.Check(item));
      
        if (hasExile) return true;

        return false;
    }

    public static bool IsCustom(this Pickup pickup)
        => CustomItem.Registered.Any(p => p.Check(pickup));

    public static bool IsValid(this IEnumerable<ItemInformation> items, Item item)
    {
        if (items == null) return false;
        var isCustom = item.IsCustom();
        return items.Any(p => p.IsValid(item, isCustom));
    }

    public static bool IsValid(this IEnumerable<ItemInformation> items, Item item, out ItemInformation itemInfo)
    {
        if (items == null)
        {
            itemInfo = default;
            return false;
        }
        var isCustom = item.IsCustom();
        itemInfo = items.FirstOrDefault(p => p.IsValid(item, isCustom));
        return itemInfo != default;
    }

    public static bool IsValid(this IEnumerable<ItemInformation> items, Pickup pickup)
    {
        if (items == null) return false;
        var isCustom = pickup.IsCustom();
        return items.Any(p => p.IsValid(pickup, isCustom));
    }

    public static bool IsValid(this IEnumerable<ItemInformation> items, Pickup pickup, out ItemInformation itemInfo)
    {
        if (items == null)
        {
            itemInfo = default;
            return false;
        }
        var isCustom = pickup.IsCustom();
        itemInfo = items.FirstOrDefault(p => p.IsValid(pickup, isCustom));
        return itemInfo != default;
    }
}
