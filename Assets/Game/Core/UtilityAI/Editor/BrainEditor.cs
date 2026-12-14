using UnityEngine;
using UnityEditor;

namespace UtilityAI
{
    [CustomEditor(typeof(Brain), true)]
    public class BrainEditor : Editor
    {
        private GUIStyle _styleFirst;
        
        private void OnEnable()
        {
            this.RequiresConstantRepaint();
        }

        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI(); // Draw the default inspector

            _styleFirst = new GUIStyle(EditorStyles.textField)
            {
                normal =
                {
                    textColor = new Color(0.6f, 0.7f, 0.8f),
                    background = new Texture2D(0,0),
                },
                fontStyle = FontStyle.Bold,
                richText = true
            };
            
            Brain brain = (Brain)target;

            if (Application.isPlaying)
            {
                AIAction chosenAction = GetChosenAction(brain);

                EditorGUILayout.Space();
                if (chosenAction != null)
                    EditorGUILayout.LabelField($"Current Chosen Action: <color=#ffa500ff>{chosenAction.name}</color>", _styleFirst);

                EditorGUILayout.Space();
                EditorGUILayout.LabelField("Actions/Considerations", _styleFirst);
                
                foreach (AIAction action in brain.Actions)
                {
                    EditorGUILayout.Space();
                    float utility = action.CalculateUtility(brain.Context);
                    EditorGUILayout.LabelField($"Action: <color=#ffa500ff>{action.name}</color>, Utility: <color=#ffff00ff>{utility:F2}</color>", _styleFirst);

                    // Draw the single consideration for the action
                    DrawConsideration(action.Consideration, brain.Context, 1);
                }
                
                Repaint();
            }
            else
            {
                EditorGUILayout.HelpBox("Enter Play mode to view utility values.", MessageType.Info);
            }
        }

        private void DrawConsideration(Consideration consideration, Context context, int indentLevel)
        {
            EditorGUI.indentLevel = indentLevel;

            if (consideration is CompositeConsideration compositeConsideration)
            {
                EditorGUILayout.LabelField(
                    $"Composite Consideration: <color=#ffa500ff>{compositeConsideration.name}</color>, Operation: <color=#ffff00ff>{compositeConsideration.Operation}</color>", _styleFirst
                );

                foreach (Consideration subConsideration in compositeConsideration.Considerations)
                {
                    DrawConsideration(subConsideration, context, indentLevel + 1);
                }
            }
            else
            {
                float value = consideration.Evaluate(context);
                EditorGUILayout.LabelField($"Consideration: <color=#ffa500ff>{consideration.name}</color>, Value: <color=#ffff00ff>{value:F2}</color>", _styleFirst);
            }

            EditorGUI.indentLevel = indentLevel - 1; // Reset indentation after drawing
        }

        private AIAction GetChosenAction(Brain brain)
        {
            float highestUtility = float.MinValue;
            AIAction chosenAction = null;

            foreach (var action in brain.Actions)
            {
                float utility = action.CalculateUtility(brain.Context);
                if (utility > highestUtility)
                {
                    highestUtility = utility;
                    chosenAction = action;
                }
            }

            return chosenAction;
        }
    }
}