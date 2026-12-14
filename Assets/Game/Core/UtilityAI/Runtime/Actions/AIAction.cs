using UnityEngine;

namespace UtilityAI
{
    public abstract class AIAction : ScriptableObject
    {
        [field: SerializeField] public Consideration Consideration { get; private set; }

        public virtual void Initialize(Context context)
        {
            // Optional initialization logic
        }

        public float CalculateUtility(Context context) => Consideration.Evaluate(context);

        public abstract void Execute(Context context);
    }
}