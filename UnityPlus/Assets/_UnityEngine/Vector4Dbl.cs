using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace UnityEngine
{
    /// <summary>
    /// A double-precision <see cref="Vector4"/>.
    /// </summary>
    [StructLayout( LayoutKind.Sequential )]
    [Serializable]
    public struct Vector4Dbl : IEquatable<Vector4>, IEquatable<Vector4Dbl>, IFormattable
    {
        public const double kEpsilon = 1e-12;

        /// <summary>X component of the vector.</summary>
        [SerializeField]
        public double x;

        /// <summary>Y component of the vector.</summary>
        [SerializeField]
        public double y;

        /// <summary>Z component of the vector.</summary>
        [SerializeField]
        public double z;

        /// <summary>W component of the vector.</summary>
        [SerializeField]
        public double w;

        public static readonly Vector4Dbl zero = new Vector4Dbl( 0.0, 0.0, 0.0, 0.0 );
        public static readonly Vector4Dbl one = new Vector4Dbl( 1.0, 1.0, 1.0, 1.0 );
        public static readonly Vector4Dbl positiveInfinity = new Vector4Dbl( double.PositiveInfinity, double.PositiveInfinity, double.PositiveInfinity, double.PositiveInfinity );
        public static readonly Vector4Dbl negativeInfinity = new Vector4Dbl( double.NegativeInfinity, double.NegativeInfinity, double.NegativeInfinity, double.NegativeInfinity );

        public double sqrMagnitude
        {
            [MethodImpl( MethodImplOptions.AggressiveInlining )]
            get => x * x + y * y + z * z + w * w;
        }

        public double magnitude
        {
            [MethodImpl( MethodImplOptions.AggressiveInlining )]
            get => Math.Sqrt( x * x + y * y + z * z + w * w );
        }

        public Vector4Dbl normalized
        {
            [MethodImpl( MethodImplOptions.AggressiveInlining )]
            get => Normalize( this );
        }

        public double this[int index]
        {
            [MethodImpl( MethodImplOptions.AggressiveInlining )]
            get
            {
                return index switch
                {
                    0 => x,
                    1 => y,
                    2 => z,
                    3 => w,
                    _ => throw new IndexOutOfRangeException( $"Invalid {nameof( Vector4Dbl )} index!" )
                };
            }
            [MethodImpl( MethodImplOptions.AggressiveInlining )]
            set
            {
                switch( index )
                {
                    case 0: x = value; break;
                    case 1: y = value; break;
                    case 2: z = value; break;
                    case 3: w = value; break;
                    default: throw new IndexOutOfRangeException( $"Invalid {nameof( Vector4Dbl )} index!" );
                }
            }
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public Vector4Dbl( double x, double y, double z, double w )
        {
            this.x = x;
            this.y = y;
            this.z = z;
            this.w = w;
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public Vector4Dbl( double x, double y, double z )
        {
            this.x = x;
            this.y = y;
            this.z = z;
            this.w = 0.0;
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public Vector4Dbl( double x, double y )
        {
            this.x = x;
            this.y = y;
            this.z = 0.0;
            this.w = 0.0;
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public void Set( double newX, double newY, double newZ, double newW )
        {
            x = newX;
            y = newY;
            z = newZ;
            w = newW;
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public void Normalize()
        {
            double mag = magnitude;
            if( mag > 1e-15 )
            {
                double invMag = 1.0 / mag;
                x *= invMag;
                y *= invMag;
                z *= invMag;
                w *= invMag;
            }
            else
            {
                this = zero;
            }
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static Vector4Dbl Normalize( Vector4Dbl value )
        {
            double mag = value.magnitude;
            if( mag > 1e-15 )
            {
                double invMag = 1.0 / mag;
                return new Vector4Dbl( value.x * invMag, value.y * invMag, value.z * invMag, value.w * invMag );
            }
            return zero;
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public Vector4 NormalizeToVector4()
        {
            double mag = magnitude;
            if( mag > 1e-15 )
            {
                double invMag = 1.0 / mag;
                return new Vector4( (float)(x * invMag), (float)(y * invMag), (float)(z * invMag), (float)(w * invMag) );
            }
            return Vector4.zero;
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static double Dot( Vector4Dbl a, Vector4Dbl b )
        {
            return a.x * b.x + a.y * b.y + a.z * b.z + a.w * b.w;
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static double Magnitude( Vector4Dbl a ) => a.magnitude;

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static double SqrMagnitude( Vector4Dbl a ) => a.sqrMagnitude;

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static double Distance( Vector4Dbl a, Vector4Dbl b ) => (a - b).magnitude;

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static Vector4Dbl Project( Vector4Dbl a, Vector4Dbl b )
        {
            double sqrMag = b.sqrMagnitude;
            if( sqrMag < 1e-30 )
                return zero;

            double scale = Dot( a, b ) / sqrMag;
            return new Vector4Dbl( b.x * scale, b.y * scale, b.z * scale, b.w * scale );
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static Vector4Dbl Add( Vector4Dbl a, Vector4Dbl b )
        {
            return new Vector4Dbl( a.x + b.x, a.y + b.y, a.z + b.z, a.w + b.w );
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static Vector4Dbl Subtract( Vector4Dbl a, Vector4Dbl b )
        {
            return new Vector4Dbl( a.x - b.x, a.y - b.y, a.z - b.z, a.w - b.w );
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static Vector4Dbl Multiply( Vector4Dbl a, double s )
        {
            return new Vector4Dbl( a.x * s, a.y * s, a.z * s, a.w * s );
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static Vector4Dbl Divide( Vector4Dbl a, double s )
        {
            return new Vector4Dbl( a.x / s, a.y / s, a.z / s, a.w / s );
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public void Scale( Vector4Dbl scale )
        {
            x *= scale.x;
            y *= scale.y;
            z *= scale.z;
            w *= scale.w;
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static Vector4Dbl Scale( Vector4Dbl a, Vector4Dbl b )
        {
            return new Vector4Dbl( a.x * b.x, a.y * b.y, a.z * b.z, a.w * b.w );
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static Vector4Dbl Min( Vector4Dbl lhs, Vector4Dbl rhs )
        {
            return new Vector4Dbl(
                Math.Min( lhs.x, rhs.x ),
                Math.Min( lhs.y, rhs.y ),
                Math.Min( lhs.z, rhs.z ),
                Math.Min( lhs.w, rhs.w ) );
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static Vector4Dbl Max( Vector4Dbl lhs, Vector4Dbl rhs )
        {
            return new Vector4Dbl(
                Math.Max( lhs.x, rhs.x ),
                Math.Max( lhs.y, rhs.y ),
                Math.Max( lhs.z, rhs.z ),
                Math.Max( lhs.w, rhs.w ) );
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static Vector4Dbl Lerp( Vector4Dbl a, Vector4Dbl b, double t )
        {
            t = Math.Clamp( t, 0.0, 1.0 );
            return new Vector4Dbl(
                a.x + (b.x - a.x) * t,
                a.y + (b.y - a.y) * t,
                a.z + (b.z - a.z) * t,
                a.w + (b.w - a.w) * t );
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static Vector4Dbl LerpUnclamped( Vector4Dbl a, Vector4Dbl b, double t )
        {
            return new Vector4Dbl(
                a.x + (b.x - a.x) * t,
                a.y + (b.y - a.y) * t,
                a.z + (b.z - a.z) * t,
                a.w + (b.w - a.w) * t );
        }

        public static Vector4Dbl MoveTowards( Vector4Dbl current, Vector4Dbl target, double maxDistanceDelta )
        {
            double dx = target.x - current.x;
            double dy = target.y - current.y;
            double dz = target.z - current.z;
            double dw = target.w - current.w;
            double sqdist = dx * dx + dy * dy + dz * dz + dw * dw;
            if( sqdist == 0.0 || (maxDistanceDelta >= 0.0 && sqdist <= maxDistanceDelta * maxDistanceDelta) )
                return target;

            double dist = Math.Sqrt( sqdist );
            return new Vector4Dbl(
                current.x + dx / dist * maxDistanceDelta,
                current.y + dy / dist * maxDistanceDelta,
                current.z + dz / dist * maxDistanceDelta,
                current.w + dw / dist * maxDistanceDelta );
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static Vector4Dbl operator +( Vector4Dbl a, Vector4Dbl b ) => Add( a, b );

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static Vector4Dbl operator -( Vector4Dbl a, Vector4Dbl b ) => Subtract( a, b );

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static Vector4Dbl operator -( Vector4Dbl a ) => new Vector4Dbl( -a.x, -a.y, -a.z, -a.w );

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static Vector4Dbl operator *( Vector4Dbl a, double s ) => Multiply( a, s );

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static Vector4Dbl operator *( double s, Vector4Dbl a ) => Multiply( a, s );

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static Vector4Dbl operator /( Vector4Dbl a, double s ) => Divide( a, s );

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static explicit operator Vector4( Vector4Dbl v ) => new Vector4( (float)v.x, (float)v.y, (float)v.z, (float)v.w );

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static implicit operator Vector4Dbl( Vector4 v ) => new Vector4Dbl( v.x, v.y, v.z, v.w );

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static implicit operator Vector4Dbl( Vector3Dbl v ) => new Vector4Dbl( v.x, v.y, v.z, 0.0 );

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static explicit operator Vector3Dbl( Vector4Dbl v ) => new Vector3Dbl( v.x, v.y, v.z );

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static implicit operator Vector4Dbl( Vector3 v ) => new Vector4Dbl( v.x, v.y, v.z, 0.0 );

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static explicit operator Vector3( Vector4Dbl v ) => new Vector3( (float)v.x, (float)v.y, (float)v.z );

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static implicit operator Vector4Dbl( Vector2 v ) => new Vector4Dbl( v.x, v.y, 0.0, 0.0 );

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static bool operator ==( Vector4Dbl lhs, Vector4Dbl rhs )
        {
            double dx = lhs.x - rhs.x;
            double dy = lhs.y - rhs.y;
            double dz = lhs.z - rhs.z;
            double dw = lhs.w - rhs.w;
            return (dx * dx + dy * dy + dz * dz + dw * dw) < (kEpsilon * kEpsilon);
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static bool operator !=( Vector4Dbl lhs, Vector4Dbl rhs ) => !(lhs == rhs);

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public override bool Equals( object other )
        {
            if( other is Vector4Dbl v1 )
                return Equals( v1 );
            if( other is Vector4 v2 )
                return Equals( v2 );

            return false;
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public bool Equals( Vector4 other ) => x == other.x && y == other.y && z == other.z && w == other.w;

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public bool Equals( Vector4Dbl other ) => x == other.x && y == other.y && z == other.z && w == other.w;

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public override int GetHashCode()
        {
            return x.GetHashCode() ^ (y.GetHashCode() << 2) ^ (z.GetHashCode() >> 2) ^ (w.GetHashCode() >> 1);
        }

        public override string ToString() => ToString( null, null );

        public string ToString( string format ) => ToString( format, null );

        public string ToString( string format, IFormatProvider formatProvider )
        {
            if( string.IsNullOrEmpty( format ) )
                format = "F2";
            if( formatProvider == null )
                formatProvider = CultureInfo.InvariantCulture.NumberFormat;

            return string.Format(
                "({0}, {1}, {2}, {3})",
                x.ToString( format, formatProvider ),
                y.ToString( format, formatProvider ),
                z.ToString( format, formatProvider ),
                w.ToString( format, formatProvider ) );
        }
    }
}