using UnityEngine;
using Oneiric.Commons;

namespace Oneiric.Yarnball
{
    public class BackgroundAssetProvider : Loader<Sprite>
    {
        public BackgroundAssetProvider() : base("background/", ".jpg")
        {
        }
    }
}