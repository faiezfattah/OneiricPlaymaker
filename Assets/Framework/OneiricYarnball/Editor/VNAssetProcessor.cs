using System.IO;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings;
using UnityEngine;

namespace Oneiric.Yarnball.Editor
{
    public class VNAssetProcessor : AssetPostprocessor
    {
            private const string BgFolder = "Assets/Art/background/";
            private const string CharFolder = "Assets/Art/char/";
        
            private static void OnPostprocessAllAssets(
                string[] importedAssets,
                string[] deletedAssets,
                string[] movedAssets,
                string[] movedFromAssetPaths)
        {
            return;
                var settings = AddressableAssetSettingsDefaultObject.Settings;
                if (settings == null) return;
        
                bool modified = false;
        
                foreach (string path in importedAssets)
                    modified |= ProcessAsset(path, settings);
        
                foreach (string path in movedAssets)
                    modified |= ProcessAsset(path, settings);
        
                if (modified)
                    AssetDatabase.SaveAssets();
            }
        
            private static bool ProcessAsset(string path, AddressableAssetSettings settings)
            {
                Debug.Log($"Processing asset: {path}");
                if (AssetDatabase.IsValidFolder(path)) return false;
        
                string prefix = null;
                if (path.StartsWith(BgFolder)) prefix = "background/";
                else if (path.StartsWith(CharFolder)) prefix = "char/";
        
                if (prefix == null) return false;
        
                var guid = AssetDatabase.AssetPathToGUID(path);
                var fileName = Path.GetFileNameWithoutExtension(path);
                var targetAddress = prefix + fileName;
        
                var entry = settings.FindAssetEntry(guid);
        
                if (entry != null && entry.address == targetAddress)
                    return false;
        
                entry ??= settings.CreateOrMoveEntry(guid, settings.DefaultGroup, readOnly: false, postEvent: false);
                entry.address = targetAddress;
        
                settings.SetDirty(AddressableAssetSettings.ModificationEvent.EntryModified, entry, true);
                return true;
            }
    }
}