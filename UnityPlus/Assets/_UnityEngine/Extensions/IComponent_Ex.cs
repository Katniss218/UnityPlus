
namespace UnityEngine
{
    public static class IComponent_Ex
    {
        /// <summary>
        /// Safely checks if the underlying Component exists and has not been destroyed.
        /// </summary>
        public static bool IsUnityNull( this IComponent self )
        {
            return self is Component component && component != null;
        }

        /// <summary>
        /// Casts to UnityEngine.Component. Throws InvalidCastException if the rule was violated.
        /// </summary>
        public static Component AsComponent( this IComponent self )
        {
            return (Component)self;
        }
    }
}