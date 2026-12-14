using UnityEngine;

namespace UtilityAI
{
    public class Health : MonoBehaviour
    {
        [SerializeField] private float _maxHealth = 100;
        
        private float _current;

        public float NormalizedHealth => _current / _maxHealth;

        private  void Start()
        {
            _current = _maxHealth;
        }

        public void Heal(float value)
        {
            _current += value;
        }

        public void TakeDamage(float damage)
        {
            _current -= damage;
            
            if (_current <= 0)
            {
                Die();
            }
        }

        private void Die()
        {
            // Destroy(gameObject);
        }
    }
}