namespace UnityEngine
{
    public static class Matrix3x3_Ex
    {
        /// <summary>
        /// Returns an (unordered) set of eigenvectors and eigenvalues for the specified matrix. <br/>
        /// The returned eigenvectors are normalized.
        /// </summary>
        public static (Vector3 eigenvector, float eigenvalue)[] DiagonalizeSymmetric( this Matrix3x3 matrix )
        {
            Matrix3x3 currentMatrix = matrix;
            Matrix3x3 eigenMatrix = Matrix3x3.identity;

            // QR iterations.
            for( int i = 0; i < 1000; i++ )
            {
                (Matrix3x3 Q, Matrix3x3 R) = QRDecomposition( currentMatrix );
                currentMatrix = R * Q;
                eigenMatrix *= Q;

                // Eigenvectors can switch sign every iteration, because the Q converges on having negative values.
                // But when normalized, and ignoring the sign, they are correct.
                if( currentMatrix.IsDiagonal() )
                {
                    break;
                }
            }

            return new (Vector3 eigenvector, float eigenvalue)[]
            {
                (new Vector3( eigenMatrix.m00, eigenMatrix.m10, eigenMatrix.m20 ).normalized, currentMatrix.m00),
                (new Vector3( eigenMatrix.m01, eigenMatrix.m11, eigenMatrix.m21 ).normalized, currentMatrix.m11),
                (new Vector3( eigenMatrix.m02, eigenMatrix.m12, eigenMatrix.m22 ).normalized, currentMatrix.m22)
            };
        }

        public static bool IsDiagonal( this Matrix3x3 mat )
        {
            const float epsilon = 1e-6f;

            return Mathf.Abs( mat.m01 ) < epsilon &&
                   Mathf.Abs( mat.m02 ) < epsilon &&
                   Mathf.Abs( mat.m10 ) < epsilon &&
                   Mathf.Abs( mat.m12 ) < epsilon &&
                   Mathf.Abs( mat.m20 ) < epsilon &&
                   Mathf.Abs( mat.m21 ) < epsilon;
        }

        /// <summary>
        /// Performs QR decomposition of the specified 3x3 matrix using Givens rotations (zero allocations).
        /// </summary>
        public static (Matrix3x3 Q, Matrix3x3 R) QRDecomposition( this Matrix3x3 matrix )
        {
            Matrix3x3 Q = Matrix3x3.identity;
            Matrix3x3 R = matrix;

            GivensStep( ref Q, ref R, 1, 0 );
            GivensStep( ref Q, ref R, 2, 0 );
            GivensStep( ref Q, ref R, 2, 1 );

            return (Q, R);
        }

        private static void GivensStep( ref Matrix3x3 Q, ref Matrix3x3 R, int row, int col )
        {
            float b = R[row, col];
            if( Mathf.Abs( b ) <= 1e-12f )
                return;

            float a = R[col, col];
            float r = Mathf.Sqrt( a * a + b * b );
            float c = a / r;
            float s = -b / r;

            for( int k = col; k < 3; k++ )
            {
                float rj = c * R[col, k] - s * R[row, k];
                float ri = s * R[col, k] + c * R[row, k];
                R[col, k] = rj;
                R[row, k] = ri;
            }
            R[row, col] = 0f;

            for( int k = 0; k < 3; k++ )
            {
                float qj = c * Q[k, col] - s * Q[k, row];
                float qi = s * Q[k, col] + c * Q[k, row];
                Q[k, col] = qj;
                Q[k, row] = qi;
            }
        }

        private static Quaternion PhysxIndexedRotation( int axis, float s, float c )
        {
            return axis switch
            {
                0 => new Quaternion( s, 0f, 0f, c ),
                1 => new Quaternion( 0f, s, 0f, c ),
                _ => new Quaternion( 0f, 0f, s, c )
            };
        }

        public static Vector3 PhysxDiagonalize( this Matrix3x3 m, out Quaternion massFrame )
        {
            // From nvidia physx https://github.com/NVIDIAGameWorks/PhysX/blob/4.1/physx/source/foundation/src/PsMathUtils.cpp
            // jacobi rotation using quaternions (from an idea of Stan Melax, with fix for precision issues)

            const int MAX_ITERS = 24;

            Quaternion q = Quaternion.identity;

            Matrix3x3 d = Matrix3x3.zero;

            for( int i = 0; i < MAX_ITERS; i++ )
            {
                Matrix3x3 axes = Matrix3x3.Rotate( q );
                d = axes.transpose * m * axes;

                float d0 = Mathf.Abs( d[1, 2] ), d1 = Mathf.Abs( d[0, 2] ), d2 = Mathf.Abs( d[0, 1] );
                int a = (d0 > d1 && d0 > d2) ? 0 : d1 > d2 ? 1 : 2; // rotation axis index, from largest off-diagonal element

                int a1 = (a + 1) % 3;
                int a2 = (a1 + 1) % 3;

                if( d[a1, a2] == 0.0f || Mathf.Abs( d[a1, a1] - d[a2, a2] ) > 2e6f * Mathf.Abs( 2.0f * d[a1, a2] ) )
                    break;

                float w = (d[a1, a1] - d[a2, a2]) / (2.0f * d[a1, a2]); // cot(2 * phi), where phi is the rotation angle
                float absw = Mathf.Abs( w );

                Quaternion r;
                if( absw > 1000 )
                    r = PhysxIndexedRotation( a, 1 / (4 * w), 1.0f ); // h will be very close to 1, so use small angle approx instead
                else
                {
                    float t = 1 / (absw + Mathf.Sqrt( w * w + 1 )); // absolute value of tan phi
                    float h = 1 / Mathf.Sqrt( t * t + 1 );          // absolute value of cos phi

                    //PX_ASSERT( h != 1 ); // |w|<1000 guarantees this with typical IEEE754 machine eps (approx 6e-8)
                    r = PhysxIndexedRotation( a, Mathf.Sqrt( (1 - h) / 2 ) * Mathf.Sign( w ), Mathf.Sqrt( (1 + h) / 2 ) );
                }

                q = (q * r).normalized;
            }

            massFrame = q;
            return new Vector3( d.m00, d.m11, d.m22 );
        }
    }
}