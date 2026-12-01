using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace UnityEngine
{
    [StructLayout( LayoutKind.Sequential )]
    [Serializable]
    public struct Matrix3x3 : IEquatable<Matrix3x3>, IFormattable
    {
        // Memory layout (column-major, matching UnityEngine.Matrix4x4):
        //
        //                col no (=horiz)
        //               |  0   1   2
        //            ---+------------
        // row no     0  | m00 m01 m02
        // (=vert)    1  | m10 m11 m12
        //            2  | m20 m21 m22
        //
        // Sequential fields in memory:
        // m00, m10, m20,  m01, m11, m21,  m02, m12, m22

        public float m00;
        public float m10;
        public float m20;

        public float m01;
        public float m11;
        public float m21;

        public float m02;
        public float m12;
        public float m22;

        private static readonly Matrix3x3 zeroMatrix = new Matrix3x3(
            0f, 0f, 0f,
            0f, 0f, 0f,
            0f, 0f, 0f );

        private static readonly Matrix3x3 identityMatrix = new Matrix3x3(
            1f, 0f, 0f,
            0f, 1f, 0f,
            0f, 0f, 1f );

        public static Matrix3x3 zero => zeroMatrix;
        public static Matrix3x3 identity => identityMatrix;

        public Matrix3x3( Vector3 column0, Vector3 column1, Vector3 column2 )
        {
            m00 = column0.x; m01 = column1.x; m02 = column2.x;
            m10 = column0.y; m11 = column1.y; m12 = column2.y;
            m20 = column0.z; m21 = column1.z; m22 = column2.z;
        }

        public Matrix3x3(
            float m00, float m01, float m02,
            float m10, float m11, float m12,
            float m20, float m21, float m22 )
        {
            this.m00 = m00; this.m01 = m01; this.m02 = m02;
            this.m10 = m10; this.m11 = m11; this.m12 = m12;
            this.m20 = m20; this.m21 = m21; this.m22 = m22;
        }

        public float this[int row, int column]
        {
            [MethodImpl( MethodImplOptions.AggressiveInlining )]
            get
            {
                if( (uint)row >= 3 || (uint)column >= 3 )
                    throw new IndexOutOfRangeException( "Invalid matrix index!" );
                return this[row + column * 3];
            }
            [MethodImpl( MethodImplOptions.AggressiveInlining )]
            set
            {
                if( (uint)row >= 3 || (uint)column >= 3 )
                    throw new IndexOutOfRangeException( "Invalid matrix index!" );
                this[row + column * 3] = value;
            }
        }

        public float this[int index]
        {
            get
            {
                return index switch
                {
                    0 => m00,
                    1 => m10,
                    2 => m20,
                    3 => m01,
                    4 => m11,
                    5 => m21,
                    6 => m02,
                    7 => m12,
                    8 => m22,
                    _ => throw new IndexOutOfRangeException( "Invalid matrix index!" )
                };
            }
            set
            {
                switch( index )
                {
                    case 0: m00 = value; break;
                    case 1: m10 = value; break;
                    case 2: m20 = value; break;
                    case 3: m01 = value; break;
                    case 4: m11 = value; break;
                    case 5: m21 = value; break;
                    case 6: m02 = value; break;
                    case 7: m12 = value; break;
                    case 8: m22 = value; break;
                    default: throw new IndexOutOfRangeException( "Invalid matrix index!" );
                }
            }
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public Vector3 GetColumn( int index )
        {
            return index switch
            {
                0 => new Vector3( m00, m10, m20 ),
                1 => new Vector3( m01, m11, m21 ),
                2 => new Vector3( m02, m12, m22 ),
                _ => throw new IndexOutOfRangeException( "Invalid column index!" )
            };
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public void SetColumn( int index, Vector3 column )
        {
            this[0, index] = column.x;
            this[1, index] = column.y;
            this[2, index] = column.z;
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public Vector3 GetRow( int index )
        {
            return index switch
            {
                0 => new Vector3( m00, m01, m02 ),
                1 => new Vector3( m10, m11, m12 ),
                2 => new Vector3( m20, m21, m22 ),
                _ => throw new IndexOutOfRangeException( "Invalid row index!" )
            };
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public void SetRow( int index, Vector3 row )
        {
            this[index, 0] = row.x;
            this[index, 1] = row.y;
            this[index, 2] = row.z;
        }

        public bool isIdentity =>
            m00 == 1f && m01 == 0f && m02 == 0f &&
            m10 == 0f && m11 == 1f && m12 == 0f &&
            m20 == 0f && m21 == 0f && m22 == 1f;

        public float determinant => Determinant( this );
        public Matrix3x3 transpose => Transpose( this );
        public Matrix3x3 inverse => Inverse( this );
        public Quaternion rotation => GetRotation();
        public Vector3 lossyScale => GetLossyScale();

        public static float Determinant( Matrix3x3 m )
        {
            return m.m00 * (m.m11 * m.m22 - m.m12 * m.m21)
                 - m.m01 * (m.m10 * m.m22 - m.m12 * m.m20)
                 + m.m02 * (m.m10 * m.m21 - m.m11 * m.m20);
        }

        public static Matrix3x3 Transpose( Matrix3x3 matrix )
        {
            return new Matrix3x3(
                matrix.m00, matrix.m10, matrix.m20,
                matrix.m01, matrix.m11, matrix.m21,
                matrix.m02, matrix.m12, matrix.m22 );
        }

        public static Matrix3x3 Inverse( Matrix3x3 m )
        {
            float c00 = m.m11 * m.m22 - m.m12 * m.m21;
            float c10 = m.m12 * m.m20 - m.m10 * m.m22;
            float c20 = m.m10 * m.m21 - m.m11 * m.m20;

            float det = m.m00 * c00 + m.m01 * c10 + m.m02 * c20;
            if( Mathf.Abs( det ) <= float.Epsilon )
                throw new InvalidOperationException( "Matrix is not invertible." );

            float invDet = 1.0f / det;

            return new Matrix3x3(
                c00 * invDet,
                (m.m02 * m.m21 - m.m01 * m.m22) * invDet,
                (m.m01 * m.m12 - m.m02 * m.m11) * invDet,

                c10 * invDet,
                (m.m00 * m.m22 - m.m02 * m.m20) * invDet,
                (m.m02 * m.m10 - m.m00 * m.m12) * invDet,

                c20 * invDet,
                (m.m01 * m.m20 - m.m00 * m.m21) * invDet,
                (m.m00 * m.m11 - m.m01 * m.m10) * invDet );
        }

        public static Matrix3x3 Add( Matrix3x3 lhs, Matrix3x3 rhs )
        {
            return new Matrix3x3(
                lhs.m00 + rhs.m00, lhs.m01 + rhs.m01, lhs.m02 + rhs.m02,
                lhs.m10 + rhs.m10, lhs.m11 + rhs.m11, lhs.m12 + rhs.m12,
                lhs.m20 + rhs.m20, lhs.m21 + rhs.m21, lhs.m22 + rhs.m22 );
        }

        public static Matrix3x3 Subtract( Matrix3x3 lhs, Matrix3x3 rhs )
        {
            return new Matrix3x3(
                lhs.m00 - rhs.m00, lhs.m01 - rhs.m01, lhs.m02 - rhs.m02,
                lhs.m10 - rhs.m10, lhs.m11 - rhs.m11, lhs.m12 - rhs.m12,
                lhs.m20 - rhs.m20, lhs.m21 - rhs.m21, lhs.m22 - rhs.m22 );
        }

        public static Matrix3x3 Multiply( Matrix3x3 lhs, Matrix3x3 rhs )
        {
            return new Matrix3x3(
                lhs.m00 * rhs.m00 + lhs.m01 * rhs.m10 + lhs.m02 * rhs.m20,
                lhs.m00 * rhs.m01 + lhs.m01 * rhs.m11 + lhs.m02 * rhs.m21,
                lhs.m00 * rhs.m02 + lhs.m01 * rhs.m12 + lhs.m02 * rhs.m22,

                lhs.m10 * rhs.m00 + lhs.m11 * rhs.m10 + lhs.m12 * rhs.m20,
                lhs.m10 * rhs.m01 + lhs.m11 * rhs.m11 + lhs.m12 * rhs.m21,
                lhs.m10 * rhs.m02 + lhs.m11 * rhs.m12 + lhs.m12 * rhs.m22,

                lhs.m20 * rhs.m00 + lhs.m21 * rhs.m10 + lhs.m22 * rhs.m20,
                lhs.m20 * rhs.m01 + lhs.m21 * rhs.m11 + lhs.m22 * rhs.m21,
                lhs.m20 * rhs.m02 + lhs.m21 * rhs.m12 + lhs.m22 * rhs.m22 );
        }

        public static Matrix3x3 Multiply( Matrix3x3 m, float s )
        {
            return new Matrix3x3(
                m.m00 * s, m.m01 * s, m.m02 * s,
                m.m10 * s, m.m11 * s, m.m12 * s,
                m.m20 * s, m.m21 * s, m.m22 * s );
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public Vector3 MultiplyVector( Vector3 vector )
        {
            return new Vector3(
                m00 * vector.x + m01 * vector.y + m02 * vector.z,
                m10 * vector.x + m11 * vector.y + m12 * vector.z,
                m20 * vector.x + m21 * vector.y + m22 * vector.z );
        }

        public static Matrix3x3 Rotate( Quaternion q )
        {
            float x2 = q.x * 2f;
            float y2 = q.y * 2f;
            float z2 = q.z * 2f;
            float xx2 = q.x * x2;
            float yy2 = q.y * y2;
            float zz2 = q.z * z2;
            float xy2 = q.x * y2;
            float xz2 = q.x * z2;
            float yz2 = q.y * z2;
            float wx2 = q.w * x2;
            float wy2 = q.w * y2;
            float wz2 = q.w * z2;

            return new Matrix3x3(
                1.0f - (yy2 + zz2), xy2 - wz2, xz2 + wy2,
                xy2 + wz2, 1.0f - (xx2 + zz2), yz2 - wx2,
                xz2 - wy2, yz2 + wx2, 1.0f - (xx2 + yy2) );
        }

        public static Matrix3x3 Scale( Vector3 vector )
        {
            return new Matrix3x3(
                vector.x, 0f, 0f,
                0f, vector.y, 0f,
                0f, 0f, vector.z );
        }

        public static Matrix3x3 RS( Quaternion q, Vector3 s )
        {
            Matrix3x3 m = Rotate( q );
            m.m00 *= s.x; m.m10 *= s.x; m.m20 *= s.x;
            m.m01 *= s.y; m.m11 *= s.y; m.m21 *= s.y;
            m.m02 *= s.z; m.m12 *= s.z; m.m22 *= s.z;
            return m;
        }

        public void SetRS( Quaternion q, Vector3 s )
        {
            this = RS( q, s );
        }

        private Vector3 GetLossyScale()
        {
            float sx = Mathf.Sqrt( m00 * m00 + m10 * m10 + m20 * m20 );
            float sy = Mathf.Sqrt( m01 * m01 + m11 * m11 + m21 * m21 );
            float sz = Mathf.Sqrt( m02 * m02 + m12 * m12 + m22 * m22 );
            if( determinant < 0f )
                sx = -sx;
            return new Vector3( sx, sy, sz );
        }

        private Quaternion GetRotation()
        {
            Vector3 scale = GetLossyScale();
            if( Mathf.Abs( scale.x ) <= float.Epsilon ||
                Mathf.Abs( scale.y ) <= float.Epsilon ||
                Mathf.Abs( scale.z ) <= float.Epsilon )
            {
                return Quaternion.identity;
            }

            float invSx = 1f / scale.x;
            float invSy = 1f / scale.y;
            float invSz = 1f / scale.z;

            float r00 = m00 * invSx, r01 = m01 * invSy, r02 = m02 * invSz;
            float r10 = m10 * invSx, r11 = m11 * invSy, r12 = m12 * invSz;
            float r20 = m20 * invSx, r21 = m21 * invSy, r22 = m22 * invSz;

            Quaternion q;
            float trace = r00 + r11 + r22;
            if( trace > 0f )
            {
                float s = 0.5f / Mathf.Sqrt( trace + 1.0f );
                q = new Quaternion(
                    (r21 - r12) * s,
                    (r02 - r20) * s,
                    (r10 - r01) * s,
                    0.25f / s );
            }
            else if( r00 > r11 && r00 > r22 )
            {
                float s = 2.0f * Mathf.Sqrt( 1.0f + r00 - r11 - r22 );
                q = new Quaternion(
                    0.25f * s,
                    (r01 + r10) / s,
                    (r02 + r20) / s,
                    (r21 - r12) / s );
            }
            else if( r11 > r22 )
            {
                float s = 2.0f * Mathf.Sqrt( 1.0f + r11 - r00 - r22 );
                q = new Quaternion(
                    (r01 + r10) / s,
                    0.25f * s,
                    (r12 + r21) / s,
                    (r02 - r20) / s );
            }
            else
            {
                float s = 2.0f * Mathf.Sqrt( 1.0f + r22 - r00 - r11 );
                q = new Quaternion(
                    (r02 + r20) / s,
                    (r12 + r21) / s,
                    0.25f * s,
                    (r10 - r01) / s );
            }

            float mag = Mathf.Sqrt( q.x * q.x + q.y * q.y + q.z * q.z + q.w * q.w );
            if( mag > float.Epsilon )
            {
                float invMag = 1f / mag;
                q.x *= invMag;
                q.y *= invMag;
                q.z *= invMag;
                q.w *= invMag;
            }
            return q;
        }

        public static Matrix3x3 operator +( Matrix3x3 lhs, Matrix3x3 rhs ) => Add( lhs, rhs );
        public static Matrix3x3 operator -( Matrix3x3 lhs, Matrix3x3 rhs ) => Subtract( lhs, rhs );
        public static Matrix3x3 operator -( Matrix3x3 m ) => Multiply( m, -1f );
        public static Matrix3x3 operator *( Matrix3x3 lhs, Matrix3x3 rhs ) => Multiply( lhs, rhs );
        public static Vector3 operator *( Matrix3x3 lhs, Vector3 vector ) => lhs.MultiplyVector( vector );
        public static Matrix3x3 operator *( Matrix3x3 m, float s ) => Multiply( m, s );
        public static Matrix3x3 operator *( float s, Matrix3x3 m ) => Multiply( m, s );

        public static bool operator ==( Matrix3x3 lhs, Matrix3x3 rhs )
        {
            const float kSqrEpsilon = 9.99999944E-11f;
            return SqrDistanceCol( lhs.m00 - rhs.m00, lhs.m10 - rhs.m10, lhs.m20 - rhs.m20 ) < kSqrEpsilon
                && SqrDistanceCol( lhs.m01 - rhs.m01, lhs.m11 - rhs.m11, lhs.m21 - rhs.m21 ) < kSqrEpsilon
                && SqrDistanceCol( lhs.m02 - rhs.m02, lhs.m12 - rhs.m12, lhs.m22 - rhs.m22 ) < kSqrEpsilon;
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        private static float SqrDistanceCol( float dx, float dy, float dz ) => dx * dx + dy * dy + dz * dz;

        public static bool operator !=( Matrix3x3 lhs, Matrix3x3 rhs ) => !(lhs == rhs);

        public override int GetHashCode()
        {
            return GetColumn( 0 ).GetHashCode()
                 ^ (GetColumn( 1 ).GetHashCode() << 2)
                 ^ (GetColumn( 2 ).GetHashCode() >> 2);
        }

        public override bool Equals( object other )
        {
            return other is Matrix3x3 m && Equals( m );
        }

        public bool Equals( Matrix3x3 other )
        {
            return m00.Equals( other.m00 ) && m10.Equals( other.m10 ) && m20.Equals( other.m20 )
                && m01.Equals( other.m01 ) && m11.Equals( other.m11 ) && m21.Equals( other.m21 )
                && m02.Equals( other.m02 ) && m12.Equals( other.m12 ) && m22.Equals( other.m22 );
        }

        public override string ToString() => ToString( null, null );

        public string ToString( string format ) => ToString( format, null );

        public string ToString( string format, IFormatProvider formatProvider )
        {
            if( string.IsNullOrEmpty( format ) )
                format = "F5";
            if( formatProvider == null )
                formatProvider = CultureInfo.InvariantCulture.NumberFormat;

            return string.Format(
                "{0}\t{1}\t{2}\n{3}\t{4}\t{5}\n{6}\t{7}\t{8}\n",
                m00.ToString( format, formatProvider ), m01.ToString( format, formatProvider ), m02.ToString( format, formatProvider ),
                m10.ToString( format, formatProvider ), m11.ToString( format, formatProvider ), m12.ToString( format, formatProvider ),
                m20.ToString( format, formatProvider ), m21.ToString( format, formatProvider ), m22.ToString( format, formatProvider ) );
        }
    }
}