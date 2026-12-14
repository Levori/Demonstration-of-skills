using System.Collections.Generic;
using UnityEngine;

namespace UtilityAI
{
    public abstract class Brain : MonoBehaviour
    {
        [field: SerializeField] public List<AIAction> Actions { get; private set; }

        private Context _context;
        
        public Context Context
        {
            get => _context;
            protected set
            {
                _context = value;
                
                foreach (var action in Actions)
                {
                    action.Initialize(Context);
                }
            }
        }

        private void Awake()
        {
            Initialize();
        }

        protected abstract void Initialize();

        private void Update()
        {
            if(_context == null) return;
            
            UpdateContext();

            AIAction bestAction = null;
            float highestUtility = float.MinValue;

            foreach (var action in Actions)
            {
                var utility = action.CalculateUtility(_context);
                if (utility > highestUtility)
                {
                    highestUtility = utility;
                    bestAction = action;
                }
            }

            if (bestAction != null)
            {
                bestAction.Execute(_context);
            }
        }

        protected abstract void UpdateContext();
    }
}