using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Exiled.API.Features;
using Exiled.API.Features.Items;
using Exiled.CustomItems.API.Features;

namespace ToolForExiled
{
    public struct ItemInformation : IEquatable<ItemInformation>
    {
        public ItemInformation(ItemTypeSystem ItemSystem, uint ItemId)
        {
            this.ItemSystem = ItemSystem;
            this.ItemId = ItemId;
        }

        public ItemTypeSystem ItemSystem { get; set; }

        public uint ItemId { get; set; }

        public static ItemInformation CreateDefault()
        {
            return new ItemInformation(ItemTypeSystem.Vanila, 0U);
        }

        public ItemInformation(ItemType itemTypeId)
        {
            this = new ItemInformation(ItemTypeSystem.Vanila, (uint)itemTypeId);
        }

        public void GiveItem(Player player, params object[] complementaryInfo)
        {
            try
            {
                if (player.IsValid())
                {
                    Extractor<object> extractor = new Extractor<object>();
                    ItemTypeSystem itemSystem = this.ItemSystem;
                    if (itemSystem != ItemTypeSystem.Vanila)
                    {
                        if (itemSystem == ItemTypeSystem.CustomItemExiled)
                        {
                            CustomItem item;
                            if (!CustomItem.TryGet(this.ItemId, out item))
                            {
                                Log.Warn(string.Format("Item {0} not found.", this.ItemId));
                            }
                            else
                            {
                                QueryResult<ItemInformation.DisplayMessage> displayMessage;
                                extractor.AddSource(complementaryInfo).AddExtraction<ItemInformation.DisplayMessage>(out displayMessage, ItemInformation.DisplayMessage.No, false).Execute();
                                item.Give(player, ItemInformation.DisplayMessage.Yes == displayMessage);
                            }
                        }
                    }
                    else
                    {
                        player.AddItem((ItemType)this.ItemId);
                    }
                }
            }
            catch (Exception)
            {
                Log.Error(string.Format("Exception raised when trying to give an item:\r\nType {0}\r\nId {1}", this.ItemSystem, this.ItemId));
                throw;
            }
        }

        public bool IsValid(Item item, bool? isCustomItem = null)
        {
            if (item == null)
            {
                return false;
            }
            ItemTypeSystem itemSystem = this.ItemSystem;
            if (itemSystem != ItemTypeSystem.Vanila)
            {
                if (itemSystem == ItemTypeSystem.CustomItemExiled)
                {
                    CustomItem customItem;
                    if (isCustomItem.GetValueOrDefault(true) && CustomItem.TryGet(this.ItemId, out customItem) && customItem != null)
                    {
                        return customItem.Check(item);
                    }
                }
                return false;
            }
            return !isCustomItem.GetValueOrDefault() && (isCustomItem != null || !item.IsCustom()) && item.Type >= ItemType.KeycardJanitor && item.Type == (ItemType)this.ItemId;
        }

        [CompilerGenerated]
        public override string ToString()
        {
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.Append("ItemInformation");
            stringBuilder.Append(" { ");
            if (this.PrintMembers(stringBuilder))
            {
                stringBuilder.Append(' ');
            }
            stringBuilder.Append('}');
            return stringBuilder.ToString();
        }

        [CompilerGenerated]
        private bool PrintMembers(StringBuilder builder)
        {
            builder.Append("ItemSystem = ");
            builder.Append(this.ItemSystem.ToString());
            builder.Append(", ItemId = ");
            builder.Append(this.ItemId.ToString());
            return true;
        }

        [CompilerGenerated]
        public static bool operator !=(ItemInformation left, ItemInformation right)
        {
            return !(left == right);
        }

        [CompilerGenerated]
        public static bool operator ==(ItemInformation left, ItemInformation right)
        {
            return left.Equals(right);
        }

        [CompilerGenerated]
        public override int GetHashCode()
        {
            return EqualityComparer<ItemTypeSystem>.Default.GetHashCode(this.ItemSystem) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(this.ItemId);
        }

        [CompilerGenerated]
        public override bool Equals(object obj)
        {
            return obj is ItemInformation && this.Equals((ItemInformation)obj);
        }

        [CompilerGenerated]
        public bool Equals(ItemInformation other)
        {
            return EqualityComparer<ItemTypeSystem>.Default.Equals(this.ItemSystem, other.ItemSystem) && EqualityComparer<uint>.Default.Equals(this.ItemId, other.ItemId);
        }

        [CompilerGenerated]
        public void Deconstruct(out ItemTypeSystem ItemSystem, out uint ItemId)
        {
            ItemSystem = this.ItemSystem;
            ItemId = this.ItemId;
        }

        public const uint NONE_ID = 4294967295U;

        private enum DisplayMessage
        {
            No,
            Yes
        }
    }
}
