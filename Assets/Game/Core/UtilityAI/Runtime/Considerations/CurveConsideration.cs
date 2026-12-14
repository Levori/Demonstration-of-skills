using UnityEngine;

namespace UtilityAI
{
    [CreateAssetMenu(menuName = "UtilityAI/Considerations/CurveConsideration")]
    public class CurveConsideration : Consideration
    {
        [SerializeField] private AnimationCurve _curve;
        [SerializeField] private string _contextKey;

        public override float Evaluate(Context context)
        {
            var inputValue = context.GetData<float>(_contextKey);
            var utility = _curve.Evaluate(inputValue);
            return Mathf.Clamp01(utility);
        }

        private void Reset()
        {
            _curve = new AnimationCurve(
                new Keyframe(0f, 1f), // At normalized distance 0, utility is 1
                new Keyframe(1f, 0f) // At normalized distance 1, utility is 0
            );
        }
    }
}