using UnityEngine;

public static class ComponentExtensions
{
    /// <summary>
    /// Attempts to get a component in this GameObject or any of its children.
    /// </summary>
    public static bool TryGetComponentInChildren<T>(this GameObject gameObject, out T component, bool includeInactive = false) where T : Component
    {
        component = gameObject.GetComponentInChildren<T>(includeInactive);
        return component != null;
    }

    /// <summary>
    /// Attempts to get a component in this Component's GameObject or any of its children.
    /// </summary>
    public static bool TryGetComponentInChildren<T>(this Component sourceComponent, out T component, bool includeInactive = false) where T : Component
    {
        component = sourceComponent.GetComponentInChildren<T>(includeInactive);
        return component != null;
    }
}