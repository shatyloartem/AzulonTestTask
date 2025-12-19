using UnityEngine;

namespace Items
{
    [CreateAssetMenu(
        fileName = "ItemData",
        menuName = "Items/ItemData"
    )]
    public class ItemData : ScriptableObject
    {
        [Header("Identity")]
        [SerializeField] private string id;
        [SerializeField] private string itemName;

        [Header("Visuals")]
        [SerializeField] private Sprite icon;

        [TextArea(3, 6)]
        [SerializeField] private string description;

        [Header("Gameplay")]
        [SerializeField] private ItemType type;
        [SerializeField] private int price;

        public string Id => id;
        public string Name => itemName;
        public Sprite Icon => icon;
        public string Description => description;
        public ItemType Type => type;
        public int Price => price;
    }
}