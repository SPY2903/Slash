using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour,IStatusEffectTarget
{
    [SerializeField] private EffectManager _effectManager;
    private List<StatusEffect> _listEquipEffect;
    public void ApplyEffect(Effects effect)
    {
        if (effect.Equals(Effects.Stun))
        {
            Debug.Log("Stund");
        }
    }
    public void RemoveEffect(Effects effect)
    {
        if (effect.Equals(Effects.Stun))
        {
            Debug.Log("end Stund");
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        _listEquipEffect = new List<StatusEffect>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyUp(KeyCode.S))
        {
            _effectManager.ListEffect[Effects.Stun].Instance().Apply(this);
            _listEquipEffect.Add(_effectManager.ListEffect[Effects.Stun].Instance());
        }
        foreach(var elem in _listEquipEffect)
        {
            elem.Update(this, Time.deltaTime);
        }
        _listEquipEffect.Clear();
    }
}
