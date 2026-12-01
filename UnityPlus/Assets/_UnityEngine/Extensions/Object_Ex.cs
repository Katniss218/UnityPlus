namespace UnityEngine
{
    public static class Object_Ex
    {
        /// <summary>
        /// Returns <see langword="true"/> if <paramref name="obj"/> is <see langword="null"/>, <br/>
        /// or is an unassigned or destroyed <see cref="UnityEngine.Object"/>.
        /// </summary>
        /// <remarks>
        /// Unassigned Unity objects are not truly <see langword="null"/>, <see cref="UnityEngine.Object"/> overrides the `==` operator to make empty references equal to <see langword="null"/>.
        /// </remarks>
        public static bool IsUnityNull<T>( this T obj ) where T : class
        {
            return obj is null || (obj is UnityEngine.Object unityObj && unityObj == null);
        }

        /// <summary>
        /// Returns <see langword="null"/> if <paramref name="obj"/> is null or a destroyed
        /// <see cref="UnityEngine.Object"/>, allowing safe use of <c>?.</c> and <c>??</c>.
        /// </summary>
        /// <remarks>
        /// Unassigned Unity objects are not truly <see langword="null"/>, <see cref="UnityEngine.Object"/> overrides the `==` operator to make empty references equal to <see langword="null"/>.
        /// </remarks>
        public static T OrNull<T>( this T obj ) where T : class
        {
            return obj.IsUnityNull() ? null : obj;
        }
    }
}