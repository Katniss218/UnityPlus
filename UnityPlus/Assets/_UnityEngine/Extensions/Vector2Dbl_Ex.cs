using System;

namespace UnityEngine
{
    public static class Vector2Dbl_Ex
    {
        /// <summary>
        /// Returns the axis vector for the axis with the largest component. The main axis of a vector.
        /// </summary>
        public static Vector2Dbl GetPrincipalAxis( this Vector2Dbl v )
        {
            Vector2Dbl newV = v;
            double absX = Math.Abs( v.x );
            double absY = Math.Abs( v.y );

            if( absX < absY )
            {
                newV.x = 0.0;
            }
            if( absY < absX )
            {
                newV.y = 0.0;
            }

            return newV;
        }
    }
}