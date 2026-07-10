using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EffectManager : MonoBehaviour
{
    public IDictionary<Effects, IEffect<StatusEffect>> ListEffect;
    public List<MonoBehaviour> _lst;
    private List<IEffect<StatusEffect>> _lstE;
    // Start is called before the first frame update
    void Start()
    {
        _lstE = new List<IEffect<StatusEffect>>();
        ListEffect = new Dictionary<Effects, IEffect<StatusEffect>>();
        foreach(var elem in _lst)
        {
            if(elem is IEffect<StatusEffect> e)
            {
                _lstE.Add(e);
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
