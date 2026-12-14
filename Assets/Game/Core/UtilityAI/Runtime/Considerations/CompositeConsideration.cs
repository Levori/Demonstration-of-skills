using System.Collections.Generic;
using UnityEngine;

namespace UtilityAI
{
    [CreateAssetMenu(menuName = "UtilityAI/Considerations/CompositeConsideration")]
    public class CompositeConsideration : Consideration
    {
        public enum OperationType
        {
            Average,
            Multiply,
            Add,
            Subtract,
            Divide,
            Max,
            Min
        }

        [SerializeField] private bool _allMustBeNonZero = true;
        [SerializeField] private OperationType _operation = OperationType.Max;
        [SerializeField] private List<Consideration> _considerations;

        public OperationType Operation => _operation;
        public List<Consideration> Considerations => _considerations;
        
        public override float Evaluate(Context context)
        {
            if (_considerations == null || _considerations.Count == 0) return 0f;

            float result = _considerations[0].Evaluate(context);
            
            if (result == 0f && _allMustBeNonZero) return 0f;

            // Suggestion: Only 2 Considerations per Composite
            for (int i = 1; i < _considerations.Count; i++)
            {
                float value = _considerations[i].Evaluate(context);

                if (value == 0f && _allMustBeNonZero) return 0f;

                switch (_operation)
                {
                    case OperationType.Average:
                        result = (result + value) / 2;
                        break;
                    case OperationType.Multiply:
                        result *= value;
                        break;
                    case OperationType.Add:
                        result += value;
                        break;
                    case OperationType.Subtract:
                        result -= value;
                        break;
                    case OperationType.Divide:
                        result = value != 0 ? result / value : result; // Prevent division by zero
                        break;
                    case OperationType.Max:
                        result = Mathf.Max(result, value);
                        break;
                    case OperationType.Min:
                        result = Mathf.Min(result, value);
                        break;
                }
            }

            return Mathf.Clamp01(result);
        }
    }
}