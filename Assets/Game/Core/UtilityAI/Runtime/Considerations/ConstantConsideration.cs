using UnityEngine;

namespace UtilityAI 
{
    [CreateAssetMenu(menuName = "UtilityAI/Considerations/Constant")]
    public class ConstantConsideration : Consideration 
    {
        [SerializeField] private float _value;
        
        public override float Evaluate(Context context) => _value;
    }
}