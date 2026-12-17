using UnityEngine;

namespace Stopa
{
    // One Resources entry retains the referenced textures at their original Art/Laptop paths.
    internal sealed class LaptopArtwork : ScriptableObject
    {
        [SerializeField] private Texture2D[] textures;
        internal Texture2D Find(string id) => System.Array.Find(textures, item => item != null && item.name == id);
    }
}
