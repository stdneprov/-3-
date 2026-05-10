using UnityEngine;
namespace Abstractions
{
    public interface IEffectTarget
    {
        void ChangeHealth(int value);
        void ChangeMagicPoints(int value);
        void ChangeSpeed(float value);
        void ChangeJump(float value);
        void AddTemporaryEffect(IEffectInstance effect);
        void AddPermanentEffect(IEffectInstance effect);
        IEffectTarget Clone();
        Transform GetTransform();
        void ChangePunchEffect(IEffectGraph effect);
        int GetEnemyLayer();
    }
}
