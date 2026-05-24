using System;
using System.Collections.Generic;
using System.Linq;
using Exiled.API.Features.Items;
using Exiled.CustomItems.API.Features;

namespace ToolForExiled
{
	public static class CustomItemExtension
	{
		public static bool IsCustom(this Item item)
		{
			return CustomItem.Registered.Any((CustomItem p) => p.Check(item));
		}

		public static bool IsValid(this IEnumerable<ItemInformation> items, Item item)
		{
			if (items == null)
			{
				return false;
			}
			bool isCustom = item.IsCustom();
			return items.Any((ItemInformation p) => p.IsValid(item, new bool?(isCustom)));
		}

		public static bool IsValid(this IEnumerable<ItemInformation> items, Item item, out ItemInformation itemInfo)
		{
			if (items == null)
			{
				itemInfo = default(ItemInformation);
				return false;
			}
			bool isCustom = item.IsCustom();
			itemInfo = items.FirstOrDefault((ItemInformation p) => p.IsValid(item, new bool?(isCustom)));
			return itemInfo != default(ItemInformation);
		}
	}
}
