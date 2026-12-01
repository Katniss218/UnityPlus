using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace UnityEngine
{
    /// <summary>
    /// A double-precision <see cref="Vector2"/>.
    /// </summary>
    [StructLayout( LayoutKind.Sequential )]
    [Serializable]
    public struct Vector2Dbl : IEquatable<Vector2>, IEquatable<Vector2Dbl>, IFormattable
    {
        public const double kEpsilon = 1e-12;

        /// <summary>X component of the vector.</summary>
        [SerializeField]
        public double x;

        /// <summary>Y component of the vector.</summary>
        [SerializeField]
        public double y;

        public static readonly Vector2Dbl zero = new Vector2Dbl( 0.0, 0.0 );
        public static readonly Vector2Dbl one = new Vector2Dbl( 1.0, 1.0 );
        public static readonly Vector2Dbl up = new Vector2Dbl( 0.0, 1.0 );
        public static readonly Vector2Dbl down = new Vector2Dbl( 0.0, -1.0 );
        public static readonly Vector2Dbl left = new Vector2Dbl( -1.0, 0.0 );
        public static readonly Vector2Dbl right = new Vector2Dbl( 1.0, 0.0 );
        public static readonly Vector2Dbl positiveInfinity = new Vector2Dbl( double.PositiveInfinity, double.PositiveInfinity );
        public static readonly Vector2Dbl negativeInfinity = new Vector2Dbl( double.NegativeInfinity, double.NegativeInfinity );

        public double sqrMagnitude
        {
            [MethodImpl( MethodImplOptions.AggressiveInlining )]
            get => x * x + y * y;
        }

        public double magnitude
        {
            [MethodImpl( MethodImplOptions.AggressiveInlining )]
            get => Math.Sqrt( x * x + y * y );
        }

        public Vector2Dbl normalized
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
                    _ => throw new IndexOutOfRangeException( $"Invalid {nameof( Vector2Dbl )} index!" )
                };
            }
            [MethodImpl( MethodImplOptions.AggressiveInlining )]
            set
            {
                switch( index )
                {
                    case 0: x = value; break;
                    case 1: y = value; break;
                    default: throw new IndexOutOfRangeException( $"Invalid {nameof( Vector2Dbl )} index!" );
                }
            }
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public Vector2Dbl( double x, double y )
        {
            this.x = x;
            this.y = y;
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public void Set( double newX, double newY )
        {
            x = newX;
            y = newY;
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
            }
            else
            {
                this = zero;
            }
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static Vector2Dbl Normalize( Vector2Dbl value )
        {
            double mag = value.magnitude;
            if( mag > 1e-15 )
            {
                double invMag = 1.0 / mag;
                return new Vector2Dbl( value.x * invMag, value.y * invMag );
            }
            return zero;
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public Vector2 NormalizeToVector2()
        {
            double mag = magnitude;
            if( mag > 1e-15 )
            {
                double invMag = 1.0 / mag;
                return new Vector2( (float)(x * invMag), (float)(y * invMag) );
            }
            return Vector2.zero;
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static double Dot( Vector2Dbl lhs, Vector2Dbl rhs ) => lhs.x * rhs.x + lhs.y * rhs.y;

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static double Distance( Vector2Dbl a, Vector2Dbl b ) => (a - b).magnitude;

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static Vector2Dbl Perpendicular( Vector2Dbl inDirection ) => new Vector2Dbl( -inDirection.y, inDirection.x );

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static Vector2Dbl Reflect( Vector2Dbl inDirection, Vector2Dbl inNormal )
        {
            double factor = -2.0 * Dot( inNormal, inDirection );
            return new Vector2Dbl( factor * inNormal.x + inDirection.x, factor * inNormal.y + inDirection.y );
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static Vector2Dbl ClampMagnitude( Vector2Dbl vector, double maxLength )
        {
            double sqrMag = vector.sqrMagnitude;
            if( sqrMag > maxLength * maxLength )
            {
                double mag = Math.Sqrt( sqrMag );
                if( mag > 1e-15 )
                {
                    double scale = maxLength / mag;
                    return new Vector2Dbl( vector.x * scale, vector.y * scale );
                }
                return zero;
            }
            return vector;
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static double Angle( Vector2Dbl from, Vector2Dbl to )
        {
            double denom = Math.Sqrt( from.sqrMagnitude * to.sqrMagnitude );
            if( denom < 1e-15 )
                return 0.0;

            double dot = Math.Clamp( Dot( from, to ) / denom, -1.0, 1.0 );
            return Math.Acos( dot ) * (180.0 / Math.PI);
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static double SignedAngle( Vector2Dbl from, Vector2Dbl to )
        {
            double unsignedAngle = Angle( from, to );
            double sign = Math.Sign( from.x * to.y - from.y * to.x );
            return unsignedAngle * sign;
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static Vector2Dbl Add( Vector2Dbl a, Vector2Dbl b ) => new Vector2Dbl( a.x + b.x, a.y + b.y );

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static Vector2Dbl Subtract( Vector2Dbl a, Vector2Dbl b ) => new Vector2Dbl( a.x - b.x, a.y - b.y );

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static Vector2Dbl Multiply( Vector2Dbl a, double s ) => new Vector2Dbl( a.x * s, a.y * s );

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static Vector2Dbl Divide( Vector2Dbl a, double s ) => new Vector2Dbl( a.x / s, a.y / s );

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public void Scale( Vector2Dbl scale )
        {
            x *= scale.x;
            y *= scale.y;
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public void Scale( Vector2 scale )
        {
            x *= scale.x;
            y *= scale.y;
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static Vector2Dbl Scale( Vector2Dbl a, Vector2Dbl b ) => new Vector2Dbl( a.x * b.x, a.y * b.y );

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static Vector2Dbl Min( Vector2Dbl lhs, Vector2Dbl rhs ) => new Vector2Dbl( Math.Min( lhs.x, rhs.x ), Math.Min( lhs.y, rhs.y ) );

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static Vector2Dbl Max( Vector2Dbl lhs, Vector2Dbl rhs ) => new Vector2Dbl( Math.Max( lhs.x, rhs.x ), Math.Max( lhs.y, rhs.y ) );

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static Vector2Dbl Lerp( Vector2Dbl a, Vector2Dbl b, double t )
        {
            t = Math.Clamp( t, 0.0, 1.0 );
            return new Vector2Dbl( a.x + (b.x - a.x) * t, a.y + (b.y - a.y) * t );
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static Vector2Dbl LerpUnclamped( Vector2Dbl a, Vector2Dbl b, double t )
        {
            return new Vector2Dbl( a.x + (b.x - a.x) * t, a.y + (b.y - a.y) * t );
        }

        public static Vector2Dbl MoveTowards( Vector2Dbl current, Vector2Dbl target, double maxDistanceDelta )
        {
            double dx = target.x - current.x;
            double dy = target.y - current.y;
            double sqdist = dx * dx + dy * dy;
            if( sqdist == 0.0 || (maxDistanceDelta >= 0.0 && sqdist <= maxDistanceDelta * maxDistanceDelta) )
                return target;

            double dist = Math.Sqrt( sqdist );
            return new Vector2Dbl(
                current.x + dx / dist * maxDistanceDelta,
                current.y + dy / dist * maxDistanceDelta );
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static Vector2Dbl operator +( Vector2Dbl a, Vector2Dbl b ) => Add( a, b );

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static Vector2Dbl operator -( Vector2Dbl a, Vector2Dbl b ) => Subtract( a, b );

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static Vector2Dbl operator -( Vector2Dbl a ) => new Vector2Dbl( -a.x, -a.y );

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static Vector2Dbl operator *( Vector2Dbl a, Vector2Dbl b ) => new Vector2Dbl( a.x * b.x, a.y * b.y );

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static Vector2Dbl operator /( Vector2Dbl a, Vector2Dbl b ) => new Vector2Dbl( a.x / b.x, a.y / b.y );

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static Vector2Dbl operator *( Vector2Dbl a, double s ) => Multiply( a, s );

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static Vector2Dbl operator *( double s, Vector2Dbl a ) => Multiply( a, s );

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static Vector2Dbl operator /( Vector2Dbl a, double s ) => Divide( a, s );

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static explicit operator Vector2( Vector2Dbl v ) => new Vector2( (float)v.x, (float)v.y );

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static implicit operator Vector2Dbl( Vector2 v ) => new Vector2Dbl( v.x, v.y );

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static implicit operator Vector3Dbl( Vector2Dbl v ) => new Vector3Dbl( v.x, v.y, 0.0 );

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static explicit operator Vector2Dbl( Vector3Dbl v ) => new Vector2Dbl( v.x, v.y );

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static bool operator ==( Vector2Dbl lhs, Vector2Dbl rhs )
        {
            double dx = lhs.x - rhs.x;
            double dy = lhs.y - rhs.y;
            return (dx * dx + dy * dy) < (kEpsilon * kEpsilon);
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static bool operator !=( Vector2Dbl lhs, Vector2Dbl rhs ) => !(lhs == rhs);

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public override bool Equals( object other )
        {
            if( other is Vector2Dbl v1 )
                return Equals( v1 );
            if( other is Vector2 v2 )
                return Equals( v2 );

            return false;
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public bool Equals( Vector2 other ) => x == other.x && y == other.y;

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public bool Equals( Vector2Dbl other ) => x == other.x && y == other.y;

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public override int GetHashCode() => x.GetHashCode() ^ (y.GetHashCode() << 2);

        public override string ToString() => ToString( null, null );

        public string ToString( string format ) => ToString( format, null );

        public string ToString( string format, IFormatProvider formatProvider )
        {
            if( string.IsNullOrEmpty( format ) )
                format = "F2";
            if( formatProvider == null )
                formatProvider = CultureInfo.InvariantCulture.NumberFormat;

            return string.Format(
                "({0}, {1})",
                x.ToString( format, formatProvider ),
                y.ToString( format, formatProvider ) );
        }
    }
}