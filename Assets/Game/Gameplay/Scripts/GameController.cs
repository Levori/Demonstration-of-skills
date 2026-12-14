using System;
using UnityEngine;

public class GameController : MonoBehaviour, ISettingsChangeNotifier
{
    [SerializeField] private GameSettings _gameSettings;

    public ObservableState<GameSettings> Observable { get; } = new();

    private void Awake()
    {
        Observable.SetValue(_gameSettings);
    }

    public void OnValidate()
    {
        if(Observable != null && Application.isPlaying)
            Observable.SetValue(_gameSettings);
    }

#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        Gizmos.color = _gameSettings.DrawGizmoColor; 
        Gizmos.DrawSphere(_gameSettings.PivotScene.position, _gameSettings.RadiusArea);
    }
#endif
}

[Serializable]
public struct GameSettings
{
    public Color DrawGizmoColor;
    public Transform PivotScene;
    public float RadiusArea;
    public float CooldownShoot;
}

public interface ISettingsChangeNotifier
{
    public ObservableState<GameSettings> Observable { get; } 
}