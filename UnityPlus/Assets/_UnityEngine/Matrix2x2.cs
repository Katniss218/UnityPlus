using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace UnityEngine
{
    [StructLayout( LayoutKind.Sequential )]
    [Serializable]
    public struct Matrix2x2 : IEquatable<Matrix2x2>, IFormattable
    {
        // Memory layout (column-major, matching UnityEngine.Matrix4x4):
        //
        //                col no (=horiz)
        //               |  0   1
        //            ---+--------
        // row no     0  | m00 m01
        // (=vert)    1  | m10 m11
        //
        // Sequential fields in memory:
        // m00, m10,  m01, m11

        public float m00;
        public float m10;

        public float m01;
        public float m11;

        private static readonly Matrix2x2 zeroMatrix = new Matrix2x2(
            0f, 0f,
            0f, 0f );

        private static readonly Matrix2x2 identityMatrix = new Matrix2x2(
            1f, 0f,
            0f, 1f );

        public static Matrix2x2 zero => zeroMatrix;
        public static Matrix2x2 identity => identityMatrix;

        public Matrix2x2( Vector2 column0, Vector2 column1 )
        {
            m00 = column0.x; m01 = column1.x;
            m10 = column0.y; m11 = column1.y;
        }

        public Matrix2x2(
            float m00, float m01,
            float m10, float m11 )
        {
            this.m00 = m00; this.m01 = m01;
            this.m10 = m10; this.m11 = m11;
        }

        public float this[int row, int column]
        {
            [MethodImpl( MethodImplOptions.AggressiveInlining )]
            get
            {
                if( (uint)row >= 2 || (uint)column >= 2 )
                    throw new IndexOutOfRangeException( "Invalid matrix index!" );
                return this[row + column * 2];
            }
            [MethodImpl( MethodImplOptions.AggressiveInlining )]
            set
            {
                if( (uint)row >= 2 || (uint)column >= 2 )
                    throw new IndexOutOfRangeException( "Invalid matrix index!" );
                this[row + column * 2] = value;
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
                    2 => m01,
                    3 => m11,
                    _ => throw new IndexOutOfRangeException( "Invalid matrix index!" )
                };
            }
            set
            {
                switch( index )
                {
                    case 0: m00 = value; break;
                    case 1: m10 = value; break;
                    case 2: m01 = value; break;
                    case 3: m11 = value; break;
                    default: throw new IndexOutOfRangeException( "Invalid matrix index!" );
                }
            }
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public Vector2 GetColumn( int index )
        {
            return index switch
            {
                0 => new Vector2( m00, m10 ),
                1 => new Vector2( m01, m11 ),
                _ => throw new IndexOutOfRangeException( "Invalid column index!" )
            };
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public void SetColumn( int index, Vector2 column )
        {
            this[0, index] = column.x;
            this[1, index] = column.y;
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public Vector2 GetRow( int index )
        {
            return index switch
            {
                0 => new Vector2( m00, m01 ),
                1 => new Vector2( m10, m11 ),
                _ => throw new IndexOutOfRangeException( "Invalid row index!" )
            };
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public void SetRow( int index, Vector2 row )
        {
            this[index, 0] = row.x;
            this[index, 1] = row.y;
        }

        public bool isIdentity =>
            m00 == 1f && m01 == 0f &&
            m10 == 0f && m11 == 1f;

        public float determinant => Determinant( this );
        public Matrix2x2 transpose => Transpose( this );
        public Matrix2x2 inverse => Inverse( this );
        public float rotationRadians => GetRotationRadians();
        public float rotationDegrees => GetRotationRadians() * Mathf.Rad2Deg;
        public Vector2 lossyScale => GetLossyScale();

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static float Determinant( Matrix2x2 m ) => m.m00 * m.m11 - m.m01 * m.m10;

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static Matrix2x2 Transpose( Matrix2x2 matrix )
        {
            return new Matrix2x2(
                matrix.m00, matrix.m10,
                matrix.m01, matrix.m11 );
        }

        public static Matrix2x2 Inverse( Matrix2x2 m )
        {
            float det = m.m00 * m.m11 - m.m01 * m.m10;
            if( Mathf.Abs( det ) <= float.Epsilon )
                throw new InvalidOperationException( "Matrix is not invertible." );

            float invDet = 1.0f / det;
            return new Matrix2x2(
                 m.m11 * invDet, -m.m01 * invDet,
                -m.m10 * invDet, m.m00 * invDet );
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static Matrix2x2 Add( Matrix2x2 lhs, Matrix2x2 rhs )
        {
            return new Matrix2x2(
                lhs.m00 + rhs.m00, lhs.m01 + rhs.m01,
                lhs.m10 + rhs.m10, lhs.m11 + rhs.m11 );
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static Matrix2x2 Subtract( Matrix2x2 lhs, Matrix2x2 rhs )
        {
            return new Matrix2x2(
                lhs.m00 - rhs.m00, lhs.m01 - rhs.m01,
                lhs.m10 - rhs.m10, lhs.m11 - rhs.m11 );
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static Matrix2x2 Multiply( Matrix2x2 lhs, Matrix2x2 rhs )
        {
            return new Matrix2x2(
                lhs.m00 * rhs.m00 + lhs.m01 * rhs.m10,
                lhs.m00 * rhs.m01 + lhs.m01 * rhs.m11,

                lhs.m10 * rhs.m00 + lhs.m11 * rhs.m10,
                lhs.m10 * rhs.m01 + lhs.m11 * rhs.m11 );
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static Matrix2x2 Multiply( Matrix2x2 m, float s )
        {
            return new Matrix2x2(
                m.m00 * s, m.m01 * s,
                m.m10 * s, m.m11 * s );
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public Vector2 MultiplyVector( Vector2 vector )
        {
            return new Vector2(
                m00 * vector.x + m01 * vector.y,
                m10 * vector.x + m11 * vector.y );
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static Matrix2x2 Rotate( float radians )
        {
            float c = Mathf.Cos( radians );
            float s = Mathf.Sin( radians );
            return new Matrix2x2(
                c, -s,
                s, c );
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static Matrix2x2 RotateDegrees( float degrees ) => Rotate( degrees * Mathf.Deg2Rad );

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static Matrix2x2 Scale( Vector2 vector )
        {
            return new Matrix2x2(
                vector.x, 0f,
                0f, vector.y );
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static Matrix2x2 RS( float radians, Vector2 scale )
        {
            float c = Mathf.Cos( radians );
            float s = Mathf.Sin( radians );
            return new Matrix2x2(
                c * scale.x, -s * scale.y,
                s * scale.x, c * scale.y );
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public void SetRS( float radians, Vector2 scale )
        {
            this = RS( radians, scale );
        }

        private Vector2 GetLossyScale()
        {
            float sx = Mathf.Sqrt( m00 * m00 + m10 * m10 );
            float sy = Mathf.Sqrt( m01 * m01 + m11 * m11 );
            if( determinant < 0f )
                sx = -sx;
            return new Vector2( sx, sy );
        }

        private float GetRotationRadians()
        {
            float sx = Mathf.Sqrt( m00 * m00 + m10 * m10 );
            if( sx <= float.Epsilon )
                return 0f;

            if( determinant < 0f )
                sx = -sx;

            return Mathf.Atan2( m10 / sx, m00 / sx );
        }

        public static Matrix2x2 operator +( Matrix2x2 lhs, Matrix2x2 rhs ) => Add( lhs, rhs );
        public static Matrix2x2 operator -( Matrix2x2 lhs, Matrix2x2 rhs ) => Subtract( lhs, rhs );
        public static Matrix2x2 operator -( Matrix2x2 m ) => Multiply( m, -1f );
        public static Matrix2x2 operator *( Matrix2x2 lhs, Matrix2x2 rhs ) => Multiply( lhs, rhs );
        public static Vector2 operator *( Matrix2x2 lhs, Vector2 vector ) => lhs.MultiplyVector( vector );
        public static Matrix2x2 operator *( Matrix2x2 m, float s ) => Multiply( m, s );
        public static Matrix2x2 operator *( float s, Matrix2x2 m ) => Multiply( m, s );

        public static bool operator ==( Matrix2x2 lhs, Matrix2x2 rhs )
        {
            const float kSqrEpsilon = 9.99999944E-11f;
            return SqrDistanceCol( lhs.m00 - rhs.m00, lhs.m10 - rhs.m10 ) < kSqrEpsilon
                && SqrDistanceCol( lhs.m01 - rhs.m01, lhs.m11 - rhs.m11 ) < kSqrEpsilon;
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        private static float SqrDistanceCol( float dx, float dy ) => dx * dx + dy * dy;

        public static bool operator !=( Matrix2x2 lhs, Matrix2x2 rhs ) => !(lhs == rhs);

        public override int GetHashCode()
        {
            return GetColumn( 0 ).GetHashCode()
                 ^ (GetColumn( 1 ).GetHashCode() << 2);
        }

        public override bool Equals( object other ) => other is Matrix2x2 m && Equals( m );

        public bool Equals( Matrix2x2 other )
        {
            return m00.Equals( other.m00 ) && m10.Equals( other.m10 )
                && m01.Equals( other.m01 ) && m11.Equals( other.m11 );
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
                "{0}\t{1}\n{2}\t{3}\n",
                m00.ToString( format, formatProvider ), m01.ToString( format, formatProvider ),
                m10.ToString( format, formatProvider ), m11.ToString( format, formatProvider ) );
        }
    }
}