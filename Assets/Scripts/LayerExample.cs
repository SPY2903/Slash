using UnityEngine;

public class LayerExample : MonoBehaviour
{
    [SerializeField] private int layer = 10;
    [SerializeField] private LayerMask _layerMask;

    private void Start()
    {

    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            AddLayerToLayerMask(layer);
        }
        if (Input.GetKeyDown(KeyCode.R))
        {
            RemoveLayerFronLayerMask(layer);
        }
        if (Input.GetKeyDown(KeyCode.L))
        {
            LogLayerMask(_layerMask);
        }
    }
    public void AddLayerToLayerMask(int layer)
    {
        _layerMask |= (1 << layer);
    }
    public void RemoveLayerFronLayerMask(int layer)
    {
        _layerMask &= ~(1 << layer);
    }
    void LogLayerMask(LayerMask mask)
    {
        Debug.Log("Layers in LayerMask:");

        for (int i = 0; i < 32; i++)
        {
            if ((mask.value & (1 << i)) != 0)
            {
                string layerName = LayerMask.LayerToName(i);
                Debug.Log($"- Layer {i}: {layerName}");
            }
        }
    }
}
