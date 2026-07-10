using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StunEffect : StatusEffect
{
    public StunEffect(float duration) : base(duration) { }
    public override void Apply(IStatusEffectTarget target)
    {
        target.ApplyEffect(Effects.Stun);
    }

    public override void Remove(IStatusEffectTarget target)
    {
        target.RemoveEffect(Effects.Stun);
    }
}
