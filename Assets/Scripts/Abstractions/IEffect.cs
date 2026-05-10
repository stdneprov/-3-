namespace Abstractions
{
    public interface IEffect
    {
        IEffectTarget Apply(IEffectTarget target, IEffectGraph graph);
    }
}
