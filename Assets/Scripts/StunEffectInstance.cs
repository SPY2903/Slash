using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StunEffectInstance : MonoBehaviour, IEffect<StatusEffect>
{
    [SerializeField] private EffectData _effectData;
    private StunEffect _stunEffect;

    public StatusEffect Instance()
    {
        return _stunEffect;
    }

    // Start is called before the first frame update
    void Start()
    {
        _stunEffect = new StunEffect(_effectData.Duration);
    }
}
