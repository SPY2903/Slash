//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;

//[CreateAssetMenu(fileName = "FeatureTypeList",menuName = "ScriptableObject/FeatureTypeList")]
//public class FeatureTypeList : ScriptableObject
//{

//}

using UnityEngine;
using UnityEditor;
using System;
using System.Linq;
using System.Reflection;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "FeatureTypeList", menuName = "ScriptableObject/FeatureTypeList")]
public class FeatureTypeList : ScriptableObject
{
    public List<string> typeNames;
}

public static class FeatureTypeScanner
{
    [MenuItem("Tools/Scan IMyFeature Types")]
    public static void ScanTypes()
    {
        var featureType = typeof(IMyFeature);
        var types = AppDomain.CurrentDomain.GetAssemblies()
            .SelectMany(a => a.GetTypes())
            .Where(t => featureType.IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract)
            .Select(t => t.FullName)
            .ToList();

        // Create/overwrite the asset
        var asset = ScriptableObject.CreateInstance<FeatureTypeList>();
        asset.typeNames = types;
        AssetDatabase.CreateAsset(asset, "Assets/FeatureTypeList.asset");
        AssetDatabase.SaveAssets();

        Debug.Log($"Found {types.Count} types implementing IMyFeature. Saved to FeatureTypeList.asset");
    }
}

public interface IMyFeature
{

}

public class FeatureOne : IMyFeature
{

}



