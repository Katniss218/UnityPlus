using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace UnityEngine
{
    [StructLayout( LayoutKind.Sequential )]
    [Serializable]
    public struct Matrix2x2Dbl : IEquatable<Matrix2x2Dbl>, IFormattable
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

        public double m00;
        public double m10;

        public double m01;
        public double m11;

        private static readonly Matrix2x2Dbl zeroMatrix = new Matrix2x2Dbl(
            0.0, 0.0,
            0.0, 0.0 );

        private static readonly Matrix2x2Dbl identityMatrix = new Matrix2x2Dbl(
            1.0, 0.0,
            0.0, 1.0 );

        public static Matrix2x2Dbl zero => zeroMatrix;
        public static Matrix2x2Dbl identity => identityMatrix;

        public Matrix2x2Dbl( Vector2Dbl column0, Vector2Dbl column1 )
        {
            m00 = column0.x; m01 = column1.x;
            m10 = column0.y; m11 = column1.y;
        }

        public Matrix2x2Dbl(
            double m00, double m01,
            double m10, double m11 )
        {
            this.m00 = m00; this.m01 = m01;
            this.m10 = m10; this.m11 = m11;
        }

        public double this[int row, int column]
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

        public double this[int index]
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
        public Vector2Dbl GetColumn( int index )
        {
            return index switch
            {
                0 => new Vector2Dbl( m00, m10 ),
                1 => new Vector2Dbl( m01, m11 ),
                _ => throw new IndexOutOfRangeException( "Invalid column index!" )
            };
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public void SetColumn( int index, Vector2Dbl column )
        {
            this[0, index] = column.x;
            this[1, index] = column.y;
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public Vector2Dbl GetRow( int index )
        {
            return index switch
            {
                0 => new Vector2Dbl( m00, m01 ),
                1 => new Vector2Dbl( m10, m11 ),
                _ => throw new IndexOutOfRangeException( "Invalid row index!" )
            };
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public void SetRow( int index, Vector2Dbl row )
        {
            this[index, 0] = row.x;
            this[index, 1] = row.y;
        }

        public bool isIdentity =>
            m00 == 1.0 && m01 == 0.0 &&
            m10 == 0.0 && m11 == 1.0;

        public double determinant => Determinant( this );
        public Matrix2x2Dbl transpose => Transpose( this );
        public Matrix2x2Dbl inverse => Inverse( this );
        public double rotationRadians => GetRotationRadians();
        public double rotationDegrees => GetRotationRadians() * (180.0 / Math.PI);
        public Vector2Dbl lossyScale => GetLossyScale();

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static double Determinant( Matrix2x2Dbl m ) => m.m00 * m.m11 - m.m01 * m.m10;

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static Matrix2x2Dbl Transpose( Matrix2x2Dbl matrix )
        {
            return new Matrix2x2Dbl(
                matrix.m00, matrix.m10,
                matrix.m01, matrix.m11 );
        }

        public static Matrix2x2Dbl Inverse( Matrix2x2Dbl m )
        {
            double det = m.m00 * m.m11 - m.m01 * m.m10;
            if( Math.Abs( det ) <= double.Epsilon )
                throw new InvalidOperationException( "Matrix is not invertible." );

            double invDet = 1.0 / det;
            return new Matrix2x2Dbl(
                 m.m11 * invDet, -m.m01 * invDet,
                -m.m10 * invDet, m.m00 * invDet );
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static Matrix2x2Dbl Add( Matrix2x2Dbl lhs, Matrix2x2Dbl rhs )
        {
            return new Matrix2x2Dbl(
                lhs.m00 + rhs.m00, lhs.m01 + rhs.m01,
                lhs.m10 + rhs.m10, lhs.m11 + rhs.m11 );
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static Matrix2x2Dbl Subtract( Matrix2x2Dbl lhs, Matrix2x2Dbl rhs )
        {
            return new Matrix2x2Dbl(
                lhs.m00 - rhs.m00, lhs.m01 - rhs.m01,
                lhs.m10 - rhs.m10, lhs.m11 - rhs.m11 );
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static Matrix2x2Dbl Multiply( Matrix2x2Dbl lhs, Matrix2x2Dbl rhs )
        {
            return new Matrix2x2Dbl(
                lhs.m00 * rhs.m00 + lhs.m01 * rhs.m10,
                lhs.m00 * rhs.m01 + lhs.m01 * rhs.m11,

                lhs.m10 * rhs.m00 + lhs.m11 * rhs.m10,
                lhs.m10 * rhs.m01 + lhs.m11 * rhs.m11 );
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static Matrix2x2Dbl Multiply( Matrix2x2Dbl m, double s )
        {
            return new Matrix2x2Dbl(
                m.m00 * s, m.m01 * s,
                m.m10 * s, m.m11 * s );
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public Vector2Dbl MultiplyVector( Vector2Dbl vector )
        {
            return new Vector2Dbl(
                m00 * vector.x + m01 * vector.y,
                m10 * vector.x + m11 * vector.y );
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static Matrix2x2Dbl Rotate( double radians )
        {
            double c = Math.Cos( radians );
            double s = Math.Sin( radians );
            return new Matrix2x2Dbl(
                c, -s,
                s, c );
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static Matrix2x2Dbl RotateDegrees( double degrees ) => Rotate( degrees * (Math.PI / 180.0) );

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static Matrix2x2Dbl Scale( Vector2Dbl vector )
        {
            return new Matrix2x2Dbl(
                vector.x, 0.0,
                0.0, vector.y );
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static Matrix2x2Dbl RS( double radians, Vector2Dbl scale )
        {
            double c = Math.Cos( radians );
            double s = Math.Sin( radians );
            return new Matrix2x2Dbl(
                c * scale.x, -s * scale.y,
                s * scale.x, c * scale.y );
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public void SetRS( double radians, Vector2Dbl scale )
        {
            this = RS( radians, scale );
        }

        private Vector2Dbl GetLossyScale()
        {
            double sx = Math.Sqrt( m00 * m00 + m10 * m10 );
            double sy = Math.Sqrt( m01 * m01 + m11 * m11 );
            if( determinant < 0.0 )
                sx = -sx;
            return new Vector2Dbl( sx, sy );
        }

        private double GetRotationRadians()
        {
            double sx = Math.Sqrt( m00 * m00 + m10 * m10 );
            if( sx <= double.Epsilon )
                return 0.0;

            if( determinant < 0.0 )
                sx = -sx;

            return Math.Atan2( m10 / sx, m00 / sx );
        }

        public static Matrix2x2Dbl operator +( Matrix2x2Dbl lhs, Matrix2x2Dbl rhs ) => Add( lhs, rhs );
        public static Matrix2x2Dbl operator -( Matrix2x2Dbl lhs, Matrix2x2Dbl rhs ) => Subtract( lhs, rhs );
        public static Matrix2x2Dbl operator -( Matrix2x2Dbl m ) => Multiply( m, -1.0 );
        public static Matrix2x2Dbl operator *( Matrix2x2Dbl lhs, Matrix2x2Dbl rhs ) => Multiply( lhs, rhs );
        public static Vector2Dbl operator *( Matrix2x2Dbl lhs, Vector2Dbl vector ) => lhs.MultiplyVector( vector );
        public static Matrix2x2Dbl operator *( Matrix2x2Dbl m, double s ) => Multiply( m, s );
        public static Matrix2x2Dbl operator *( double s, Matrix2x2Dbl m ) => Multiply( m, s );

        public static explicit operator Matrix2x2( Matrix2x2Dbl m )
        {
            return new Matrix2x2(
                (float)m.m00, (float)m.m01,
                (float)m.m10, (float)m.m11 );
        }

        public static implicit operator Matrix2x2Dbl( Matrix2x2 m )
        {
            return new Matrix2x2Dbl(
                m.m00, m.m01,
                m.m10, m.m11 );
        }

        public static bool operator ==( Matrix2x2Dbl lhs, Matrix2x2Dbl rhs )
        {
            const double kSqrEpsilon = 1e-20;
            return SqrDistanceCol( lhs.m00 - rhs.m00, lhs.m10 - rhs.m10 ) < kSqrEpsilon
                && SqrDistanceCol( lhs.m01 - rhs.m01, lhs.m11 - rhs.m11 ) < kSqrEpsilon;
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        private static double SqrDistanceCol( double dx, double dy ) => dx * dx + dy * dy;

        public static bool operator !=( Matrix2x2Dbl lhs, Matrix2x2Dbl rhs ) => !(lhs == rhs);

        public override int GetHashCode()
        {
            return GetColumn( 0 ).GetHashCode()
                 ^ (GetColumn( 1 ).GetHashCode() << 2);
        }

        public override bool Equals( object other ) => other is Matrix2x2Dbl m && Equals( m );

        public bool Equals( Matrix2x2Dbl other )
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