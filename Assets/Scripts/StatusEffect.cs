using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class StatusEffect 
{
    private float _duration;  
    protected float _timer = 0;
    public StatusEffect(float duration)
    {
        _duration = duration;
    }
    public abstract void Apply(IStatusEffectTarget target);
    public virtual void Update(IStatusEffectTarget target, float deltaTime)
    {
        _timer += deltaTime;
    }
    public bool IsFinished => _timer >= _duration;
    public abstract void Remove(IStatusEffectTarget target);
}
