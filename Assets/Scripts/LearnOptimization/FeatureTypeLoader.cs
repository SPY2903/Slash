using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FeatureTypeLoader : MonoBehaviour
{
    public FeatureTypeList featureTypes;

    void Start()
    {
        foreach (var typeName in featureTypes.typeNames)
        {
            Debug.Log("Instantiating feature type: " + typeName);

            var type = Type.GetType(typeName); // Lấy Type từ string
            if (type != null)
            {
                Activator.CreateInstance(type);
            }
            else
            {
                Debug.LogError("Type not found: " + typeName);
            }
        }
    }
}
