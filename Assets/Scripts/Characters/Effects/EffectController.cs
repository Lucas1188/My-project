using System.Collections.Generic;

public class EffectController
{
    private Dictionary<string, IEffect> _effects = new();
    public EffectController()
    {

    }
    
    public void AddEffect(string identifier, IEffect effect)
    {
        if (_effects.ContainsKey(identifier))
        {
            _effects[identifier] = effect;
            return;
        }
        _effects.Add(identifier, effect);
    }
    public void RemoveEffect(string identifier)
    {
        if (_effects.ContainsKey(identifier))
        {
            _effects[identifier].Stop();
            _effects.Remove(identifier);
        }
    }
    public IEffect GetEffect(string identifier)
    {
        if (_effects.ContainsKey(identifier))
            return _effects[identifier];
        return null;
    }
    public void OnUpdate()
    {
        foreach (var effect in _effects)
        {
            if (effect.Value.IsInEffect())
            {
                effect.Value.actionInUpdate();
            }
        }
    }
}