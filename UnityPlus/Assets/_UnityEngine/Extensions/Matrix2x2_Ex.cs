
namespace UnityEngine
{
    public static class Matrix2x2_Ex
    {
        // For symmetric 2x2 matrix [m00, m01; m01, m11]:
        // Returns eigenvalues (lambda0, lambda1) and the rotation angle (radians) of the eigenframe.
        public static Vector2 DiagonalizeSymmetric( this Matrix2x2 m, out float angleRadians )
        {
            if( Mathf.Abs( m.m01 ) <= 1e-7f )
            {
                angleRadians = 0f;
                return new Vector2( m.m00, m.m11 );
            }

            angleRadians = 0.5f * Mathf.Atan2( 2f * m.m01, m.m00 - m.m11 );
            Matrix2x2 r = Matrix2x2.Rotate( angleRadians );
            Matrix2x2 d = r.transpose * m * r;
            return new Vector2( d.m00, d.m11 );
        }
    }
}