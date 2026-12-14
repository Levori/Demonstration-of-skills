using UnityEngine;
using UnityEngine.UI;

namespace UtilityAI
{
    public class HealthUI : MonoBehaviour
    {
        [SerializeField] private Image _fillImage;
        [SerializeField] private Button _healthButton;
        [SerializeField] private Button _damageButton;
        [SerializeField] private Health _health;

        private void Start()
        {
            _healthButton.onClick.AddListener(() => Heal(10));
            _damageButton.onClick.AddListener(() => TakeDamage(10));
        }

        private void Update()
        {
            if (_fillImage)
            {
                _fillImage.fillAmount = _health.NormalizedHealth;
            }
        }

        private void Heal(float value)
        {
            _health.Heal(value);
        }

        private void TakeDamage(float damage)
        {
            _health.TakeDamage(damage);
        }

        private void OnDestroy()
        {
            _healthButton.onClick.RemoveAllListeners();
            _damageButton.onClick.RemoveAllListeners();
        }
    }
}