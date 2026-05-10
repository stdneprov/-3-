namespace Abstractions
{
    public interface IEffectInstance
    {
        IEffectGraph GetEffect();
        float GetDuration();
        float GetPeriod();
    }
}
