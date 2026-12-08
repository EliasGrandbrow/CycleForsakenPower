using System.Linq;
using UnityEngine;

namespace ForsakenPowerWheel
{
    internal sealed class PowerDefinition
    {
        private ItemStand _itemStand;

        internal PowerDefinition(string id)
        {
            Id = id;
        }

        internal string Id { get; }

        internal StatusEffect StatusEffect => ObjectDB.instance.GetStatusEffect(Id.GetStableHashCode());

        internal ItemStand ItemStand
        {
            get
            {
                if (!_itemStand)
                {
                    _itemStand = Resources
                        .FindObjectsOfTypeAll<ItemStand>()
                        .FirstOrDefault(stand => stand.m_guardianPower && stand.m_guardianPower.name == Id);
                }

                return _itemStand;
            }
        }

        internal Sprite TrophyIcon
        {
            get
            {
                var itemStand = ItemStand;
                var itemDrop = itemStand ? itemStand.m_supportedItems.FirstOrDefault(item => item) : null;
                return itemDrop ? itemDrop.m_itemData.GetIcon() : StatusEffect?.m_icon;
            }
        }
    }
}
