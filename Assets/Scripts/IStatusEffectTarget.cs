using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IStatusEffectTarget
{
    public void ApplyEffect(Effects effect);

    public void RemoveEffect(Effects effect);
}
